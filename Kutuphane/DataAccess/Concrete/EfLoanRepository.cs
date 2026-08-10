using Core.DTOs;
using Core.Entities;
using DataAccess.Abstract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace DataAccess.Concrete;

public class EfLoanRepository : ILoanRepository
{
    private readonly LibraryDbContext _context;

    public EfLoanRepository(LibraryDbContext context)
    {
        _context = context;
    }

    public List<Loan> GetAll()
    {
        return _context.Loans.ToList();
    }

    public Loan? GetById(int id)
    {
        return _context.Loans.FirstOrDefault(l => l.Id == id);
    }

    public void Add(Loan loan)
    {
        _context.Loans.Add(loan);
        _context.SaveChanges();
    }

    public void Update(Loan loan)
    {
        _context.Loans.Update(loan);
        _context.SaveChanges();
    }

    public void Delete(Loan loan)
    {
        _context.Loans.Remove(loan);
        _context.SaveChanges();
    }

    public List<LoanDetailDto> GetLoanDetails(Expression<Func<Loan, bool>>? filter = null)
    {
        var loans = filter == null ? _context.Loans : _context.Loans.Where(filter);

        var query = from loan in loans
                    join book in _context.Books on loan.BookId equals book.Id
                    join student in _context.Students on loan.StudentId equals student.Id
                    select new LoanDetailDto
                    {
                        Id = loan.Id,
                        BookId = loan.BookId,
                        BookTitle = book.Title,
                        StudentId = loan.StudentId,
                        StudentFullName = student.FirstName + " " + student.LastName,
                        LoanDate = loan.LoanDate,
                        DueDate = loan.DueDate,
                        ReturnDate = loan.ReturnDate,
                        IsReturned = loan.ReturnDate != null,
                        Content = book.Content
                    };

        return query.ToList();
    }


    public List<LoanDetailDto> GetOverdueLoansFromStoredProcedure()
    {
        return _context.Database
            .SqlQueryRaw<LoanDetailDto>("EXEC sp_GetOverdueLoans")
            .ToList();
    }
}