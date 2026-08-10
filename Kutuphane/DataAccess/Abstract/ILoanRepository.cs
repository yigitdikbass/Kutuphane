using Core.DTOs;
using Core.Entities;
using System.Linq.Expressions;

namespace DataAccess.Abstract;

public interface ILoanRepository
{
    List<Loan> GetAll();
    Loan? GetById(int id);
    void Add(Loan loan);
    void Update(Loan loan);
    void Delete(Loan loan);
    List<LoanDetailDto> GetLoanDetails(Expression<Func<Loan, bool>>? filter = null);

  
    List<LoanDetailDto> GetOverdueLoansFromStoredProcedure();
}