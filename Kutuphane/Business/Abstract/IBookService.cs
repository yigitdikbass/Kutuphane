using Core.DTOs;
using Core.Entities;
using Core.Results;

namespace Business.Abstract;

public interface IBookService
{
    DataResult<BookDetailDto> GetBookDetail(int id);
    Task<DataResult<List<BookDetailDto>>> GetAll();
    DataResult<List<BookDetailDto>> GetPagedList(int pageNumber, int pageSize);
    DataResult<int> GetTotalCount();
    DataResult<Book> GetById(int id);
    Task<Result> AddAsync(BookCreateDto bookDto);
    Task<Result> UpdateAsync(BookUpdateDto bookDto);
    Task<Result> DeleteAsync(int id);
    Task<DataResult<List<BookDetailDto>>> GetTop3PopularBooks();
}