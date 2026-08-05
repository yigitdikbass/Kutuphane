using Business.Abstract;
using Core.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableRateLimiting("RateLimiter")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;
        private readonly IAuditEventProducer _auditEventProducer;

        public BooksController(IBookService bookService, IAuditEventProducer auditEventProducer)
        {
            _bookService = bookService;
            _auditEventProducer = auditEventProducer;
        }

        [HttpGet("getallBooks")]
        public async Task<IActionResult> GetAll([FromQuery] int? pageNumber, [FromQuery] int? pageSize)
        {
            // Eğer sayfalama parametreleri gönderildiyse sayfalanmış veriyi dön
            if (pageNumber.HasValue && pageSize.HasValue)
            {
                var pagedResult = _bookService.GetPagedList(pageNumber.Value, pageSize.Value);
                var totalCountResult = _bookService.GetTotalCount(); // Toplam kitap sayısını dönen metot

                return Ok(new
                {
                    success = pagedResult.Success,
                    message = pagedResult.Message,
                    data = pagedResult.Data,
                    totalCount = totalCountResult.Data
                });
            }

            // Parametre yoksa eskisi gibi tüm listeyi dön
            return Ok(await _bookService.GetAll());
        }

        [HttpGet("getbyid/Book")]
        public IActionResult GetById(int id)
        {
            var result = _bookService.GetById(id);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("addBooks")]
        public async Task<IActionResult> Add([FromForm] BookCreateDto bookDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return BadRequest(new { Success = false, Message = string.Join(" | ", errors) });
            }

            var result = await _bookService.AddAsync(bookDto);

            if (result.Success)
            {
                var (email, ip) = this.GetAuditContext();
                await _auditEventProducer.PublishAsync("Kitap Eklendi", $"'{bookDto.Title}' kitabı eklendi.", email, ip);
            }

            return result.Success ? Ok(result) : BadRequest(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("updateBooks")]
        public async Task<IActionResult> Update([FromBody] BookUpdateDto bookDto)
        {
            var result = await _bookService.UpdateAsync(bookDto);

            if (result.Success)
            {
                var (email, ip) = this.GetAuditContext();
                await _auditEventProducer.PublishAsync("Kitap Güncellendi", $"'{bookDto.Title}' (ID: {bookDto.Id}) güncellendi.", email, ip);
            }

            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet("top3popular")]
        public async Task<IActionResult> GetTop3PopularBooks()
        {
            var result = await _bookService.GetTop3PopularBooks();
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpDelete("delete/Book")]
        public async Task<IActionResult> Delete(int id)
        {
            var bookResult = _bookService.GetById(id);
            if (!bookResult.Success || bookResult.Data == null)
                return BadRequest(bookResult);

            var result = await _bookService.DeleteAsync(id);

            if (result.Success)
            {
                var (email, ip) = this.GetAuditContext();
                await _auditEventProducer.PublishAsync("Kitap Silindi", $"'{bookResult.Data.Title}' (ID: {id}) silindi.", email, ip);
            }

            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}