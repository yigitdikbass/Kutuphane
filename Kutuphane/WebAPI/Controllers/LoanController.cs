using Business.Abstract;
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

    [Authorize] 
    [HttpPost("addLoan")]
    public async Task<IActionResult> Add(LoanCreateDto loanDto)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            return Unauthorized(new { message = "Kullanıcı kimliği doğrulanamadı." });

        var result = await _loanService.AddWithUserIdAsync(userId, loanDto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("getallLoans")]
    public IActionResult GetAll() => Ok(_loanService.GetAll());

    [Authorize(Roles = "Admin")]
    [HttpGet("getalldetailedLoans")]
    public IActionResult GetAllDetailed() => Ok(_loanService.GetAllDetailed());

    [Authorize]
    [HttpGet("getmyactiveloans")]
    public IActionResult GetMyActiveLoans()
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (int.TryParse(userIdString, out int studentId))
        {
            var result = _loanService.GetActiveLoansByStudentId(studentId);
            return Ok(result);
        }
        return BadRequest(new { Success = false, Message = "Kullanıcı kimliği doğrulanamadı" });
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("getoverdueLoans")]
    public IActionResult GetOverdueLoans() => Ok(_loanService.GetOverdueLoans());

    [Authorize]
    [HttpPost("return/Loan")]
    public async Task<IActionResult> ReturnBook(int loanId)
    {
       
        if (!User.IsInRole("Admin"))
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int studentId))
                return Unauthorized(new { message = "Kullanıcı kimliği doğrulanamadı." });

            var activeLoans = _loanService.GetActiveLoansByStudentId(studentId);
            bool ownsLoan = activeLoans.Data?.Any(l => l.Id == loanId) ?? false;
            if (!ownsLoan)
                return Forbid();
        }

        var result = await _loanService.ReturnBookAsync(loanId);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("delete/Loan")]
    public async Task<IActionResult> Delete(int loanId)
    {
        var result = await _loanService.DeleteAsync(loanId);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}