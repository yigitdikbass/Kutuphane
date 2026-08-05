using Microsoft.AspNetCore.Mvc;
using Business.Abstract;
using Core.DTOs;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatBotController : ControllerBase
    {
        private readonly IChatBotService _chatBotService;

        public ChatBotController(IChatBotService chatBotService)
        {
            _chatBotService = chatBotService;
        }

        [HttpPost("ask")]
        public async Task<IActionResult> AskBot([FromBody] ChatRequestDto request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Message))
            {
                return BadRequest(new { success = false, message = "Geçerli bir mesaj girmelisiniz." });
            }

            var result = await _chatBotService.AskAsync(request.Message);

            if (!result.Success)
            {
                return StatusCode(502, new { success = false, message = result.Message });
            }

            return Ok(new { success = true, reply = result.Data });
        }
    }
}