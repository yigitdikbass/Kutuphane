using Business.Abstract;
using Core.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class WishlistsController : ControllerBase
{
    private readonly IWishlistService _wishlistService;

    public WishlistsController(IWishlistService wishlistService)
    {
        _wishlistService = wishlistService;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var result = _wishlistService.GetAll();
        if (result.Success)
            return Ok(result);
        return BadRequest(result);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Add([FromBody] WishlistCreateDto wishlistDto)
    {
        // Token içerisinden (Claim'lerden) kullanıcının ID'sini (NameIdentifier veya sub) güvenle çekiyoruz
        string userIdClaim = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                          ?? User?.FindFirst("sub")?.Value
                          ?? User?.FindFirst("UserId")?.Value
                          ?? string.Empty;

        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int studentId))
        {
            return BadRequest(new { success = false, message = "Kullanıcı kimliği (ID) token içerisinde bulunamadı." });
        }

        // Bulduğumuz ID'yi DTO'ya atıyoruz
        wishlistDto.StudentId = studentId;

        var result = await _wishlistService.AddAsync(wishlistDto);
        if (result.Success)
            return Ok(result);
        return BadRequest(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _wishlistService.DeleteAsync(id);
        if (result.Success)
            return Ok(result);
        return BadRequest(result);
    }
}