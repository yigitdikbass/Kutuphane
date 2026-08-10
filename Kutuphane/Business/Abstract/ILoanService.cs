using Core.DTOs;
using Core.Entities;
using Core.Results;

namespace Business.Abstract;

public interface ILoanService
{
    DataResult<List<Loan>> GetAll();
    DataResult<List<LoanDetailDto>> GetAllDetailed();
    DataResult<List<LoanDetailDto>> GetOverdueLoans();
    Task<Result> AddWithUserIdAsync(int userId, LoanCreateDto loanDto);
    Task<Result> AddAsync(LoanCreateDto loanDto);
    Task<Result> ReturnBookAsync(int loanId);
    Task<Result> DeleteAsync(int loanId);
    DataResult<List<LoanDetailDto>> GetActiveLoansByStudentId(int studentId);
    Task<DataResult<int>> BorrowBookAsync(int studentId, int bookId, DateTime dueDate);
}