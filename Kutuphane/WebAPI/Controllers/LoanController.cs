using Business.Abstract;
using Business.Concrete;
using Core.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

[Route("api/[controller]")]
[ApiController]
[EnableRateLimiting("RateLimiter")]
public class LoansController : ControllerBase
{
    private readonly ILoanService _loanService;

    public LoansController(ILoanService loanService)
    {
        _loanService = loanService;
    }

    [Authorize] // Sadece giri� yapm�� kullan�c�lar �d�n� alabilir
    [HttpPost("addLoan")]
    public async Task<IActionResult> Add(LoanCreateDto loanDto)
    {
        // JWT Token i�erisinden giri� yapan kullan�c�n�n ID'sini g�venli bir �ekilde al�yoruz
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userIdClaim == null)
            return Unauthorized(new { message = "Kullanıcı kimliği doğrulanamadı." });

        int userId = int.Parse(userIdClaim);

        // Asenkron metodu await ile �a��r�yoruz
        var result = await _loanService.AddWithUserIdAsync(userId, loanDto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpGet("getallLoans")]
    public IActionResult GetAll() => Ok(_loanService.GetAll());

    [HttpGet("getalldetailedLoans")]
    public IActionResult GetAllDetailed() => Ok(_loanService.GetAllDetailed());

    [Authorize]
    [HttpGet("getmyactiveloans")]
    public IActionResult GetMyActiveLoans()
    {
        // Token i�inden giri� yapan kullan�c�n�n ID'sini (nameid) g�venli bir �ekilde al�yoruz
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (int.TryParse(userIdString, out int studentId))
        {
            var result = _loanService.GetActiveLoansByStudentId(studentId);
            return Ok(result);
        }
        return BadRequest(new { Success = false, Message = "Kullanıcı kimliği doğrulanamadı" });
    }
    [HttpGet("getoverdueLoans")]
    public IActionResult GetOverdueLoans() => Ok(_loanService.GetOverdueLoans());

    [HttpPost("return/Loan")]
    public async Task<IActionResult> ReturnBook(int loanId)
    {
        var result = await _loanService.ReturnBookAsync(loanId);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("delete/Loan")]
    public async Task<IActionResult> Delete(int loanId)
    {
        var result = await _loanService.DeleteAsync(loanId);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}