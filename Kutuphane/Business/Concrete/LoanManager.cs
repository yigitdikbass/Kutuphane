using Business.Abstract;
using Core.Constants;
using Core.DTOs;
using Core.Entities;
using Core.Results;
using DataAccess.Abstract;
using DataAccess.Concrete;
using Microsoft.EntityFrameworkCore;

namespace Business.Concrete;

public class LoanManager : ILoanService
{
    private readonly ILoanRepository _loanRepository;
    private readonly IBookRepository _bookRepository;
    private readonly IStudentRepository _studentRepository;
    private readonly IBookService _bookService;
    private readonly ICacheService _cacheService;
    private readonly LibraryDbContext _context;

    public LoanManager(
        ILoanRepository loanRepository,
        IBookRepository bookRepository,
        IStudentRepository studentRepository,
        IBookService bookService,
        ICacheService cacheService,
        LibraryDbContext context)
    {
        _loanRepository = loanRepository;
        _bookRepository = bookRepository;
        _studentRepository = studentRepository;
        _bookService = bookService;
        _cacheService = cacheService;
        _context = context;
    }

    public DataResult<List<Loan>> GetAll()
    {
        var loans = _loanRepository.GetAll();
        return new DataResult<List<Loan>>(loans, true, "Ödünç kayıtları başarıyla listelendi.");
    }

    public DataResult<List<LoanDetailDto>> GetAllDetailed()
    {
        var detailedLoans = _loanRepository.GetLoanDetails(l => l.ReturnDate == null);
        return new DataResult<List<LoanDetailDto>>(detailedLoans, true, "Aktif ödünç kayıtları başarıyla listelendi.");
    }

    public DataResult<List<LoanDetailDto>> GetOverdueLoans()
    {
        
        var overdue = _loanRepository.GetOverdueLoansFromStoredProcedure();

        var message = overdue.Any()
            ? $"{overdue.Count} adet gecikmiş ödünç kaydı bulundu."
            : "Gecikmiş kitap bulunmuyor.";

        return new DataResult<List<LoanDetailDto>>(overdue, true, message);
    }

    public DataResult<List<LoanDetailDto>> GetActiveLoansByStudentId(int studentId)
    {
        var activeLoans = _loanRepository.GetLoanDetails(l => l.StudentId == studentId && l.ReturnDate == null);
        return new DataResult<List<LoanDetailDto>>(activeLoans, true, "Öğrencinin aktif ödünçleri getirildi.");
    }

    public async Task<Result> AddWithUserIdAsync(int userId, LoanCreateDto loanDto)
    {
        var student = _studentRepository.GetByUserId(userId);
        if (student == null)
            return new Result(false, "Bu kullanıcıya ait bir öğrenci profili bulunamadı.");

        loanDto.StudentId = student.Id;

        return await AddAsync(loanDto);
    }

    public async Task<Result> AddAsync(LoanCreateDto loanDto)
    {
        var bookDetailResult = _bookService.GetBookDetail(loanDto.BookId);

        if (!bookDetailResult.Success || bookDetailResult.Data == null)
            return new Result(false, "Kitap bulunamadı.");

        if (bookDetailResult.Data.CurrentStock <= 0)
        {
            return new Result(false, "Bu kitabın stoğu tükenmiştir, şu an kiralanamaz.");
        }

        if (loanDto.DueDate.Date < DateTime.Today)
            return new Result(false, "Teslim tarihi geçmişten seçilemez!");

        
        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var loan = new Loan
            {
                StudentId = loanDto.StudentId,
                BookId = loanDto.BookId,
                DueDate = loanDto.DueDate,
                LoanDate = DateTime.Now
            };
            _loanRepository.Add(loan);

            var book = _bookRepository.GetById(loanDto.BookId);
            if (book != null)
            {
                book.Stock -= 1;
                if (book.Stock <= 0)
                    book.IsAvailable = false;

                _bookRepository.Update(book);
            }

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }

     
        await _cacheService.RemoveAsync(CacheKeys.AllBooks);
        await _cacheService.RemoveAsync(CacheKeys.Top3Books);

        return new Result(true, "Kitap başarıyla kiralandı.");
    }

    private static readonly SemaphoreSlim _lock = new SemaphoreSlim(1, 1);

    public async Task<DataResult<int>> BorrowBookAsync(int studentId, int bookId, DateTime dueDate)
    {
        if (dueDate.Date < DateTime.Today)
        {
            return new DataResult<int>(default, false, "Teslim tarihi geçmişten seçilemez.");
        }

        await _lock.WaitAsync();

        try
        {
            var studentExists = await _context.Students.AnyAsync(s => s.Id == studentId);
            if (!studentExists)
            {
                return new DataResult<int>(default, false, "Öğrenci bulunamadı.");
            }

            var book = await _context.Books.FindAsync(bookId);
            if (book == null)
            {
                return new DataResult<int>(default, false, "Kitap bulunamadı.");
            }

            if (book.Stock <= 0)
            {
                return new DataResult<int>(default, false, "Kitabın stoğu tükenmiş.");
            }

            book.Stock -= 1;
            book.IsAvailable = book.Stock > 0;

            var loan = new Loan
            {
                BookId = bookId,
                StudentId = studentId,
                LoanDate = DateTime.Now,
                DueDate = dueDate,
                ReturnDate = null
            };

            _context.Loans.Add(loan);
            await _context.SaveChangesAsync();

            return new DataResult<int>(loan.Id, true, "Kitap başarıyla ödünç verildi.");
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<Result> ReturnBookAsync(int loanId)
    {
        var loan = _loanRepository.GetById(loanId);
        if (loan == null) return new Result(false, "Ödünç kaydı bulunamadı.");
        if (loan.ReturnDate != null) return new Result(false, "Bu kitap zaten iade edilmiş.");

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            loan.ReturnDate = DateTime.Now;
            _loanRepository.Update(loan);

            var book = _bookRepository.GetById(loan.BookId);
            if (book != null)
            {
                book.Stock += 1;
                book.IsAvailable = true;
                _bookRepository.Update(book);
            }

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }

        await _cacheService.RemoveAsync(CacheKeys.AllBooks);
        await _cacheService.RemoveAsync(CacheKeys.Top3Books);

        return new Result(true, "Kitap başarıyla iade edildi.");
    }

    public async Task<Result> DeleteAsync(int loanId)
    {
        var loan = _loanRepository.GetById(loanId);
        if (loan == null)
            return new Result(false, "Silinecek ödünç kaydı bulunamadı.");

        if (loan.ReturnDate == null)
            return new Result(false, "Bu kayıt henüz iade edilmemiş, önce iade işlemi yapılmalı.");

        _loanRepository.Delete(loan);

        return new Result(true, "Ödünç kaydı başarıyla silindi.");
    }
}