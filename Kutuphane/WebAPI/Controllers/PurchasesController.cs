using Business.Abstract;
using Core.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

[Route("api/[controller]")]
[ApiController]
[EnableRateLimiting("RateLimiter")]
[Authorize(Roles = "Admin")] 
public class PurchasesController : ControllerBase
{
    private readonly IPurchaseService _purchaseService;

    public PurchasesController(IPurchaseService purchaseService)
    {
        _purchaseService = purchaseService;
    }

    [HttpGet("getall")]
    public IActionResult GetAll()
    {
        var result = _purchaseService.GetAll();
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpGet("getbyid/{id}")]
    public IActionResult GetById(int id)
    {
        var result = _purchaseService.GetById(id);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost("add")]
    public async Task<IActionResult> Add(PurchaseCreateDto purchaseDto)
    {
        var result = await _purchaseService.AddAsync(purchaseDto);

        if (result.Success)
            return Ok(result);

        return BadRequest(result);
    }
}