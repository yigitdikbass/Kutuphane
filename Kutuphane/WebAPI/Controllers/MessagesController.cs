using Business.Abstract;
using Core.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] 
    public class MessagesController : ControllerBase
    {
        private readonly IMessageService _messageService;

        public MessagesController(IMessageService messageService)
        {
            _messageService = messageService;
        }

        [HttpGet("history")]
        public IActionResult GetMessageHistory([FromQuery] string user1, [FromQuery] string user2)
        {
           
            var callerEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            if (string.IsNullOrEmpty(callerEmail) || (callerEmail != user1 && callerEmail != user2))
            {
                return Forbid();
            }

            var result = _messageService.GetMessageHistory(user1, user2);
            if (result.Success)
            {
                return Ok(result.Data); 
            }
            return BadRequest(result);
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendMessage([FromBody] MessageCreateDto messageDto)
        {
          
            var callerEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            if (string.IsNullOrEmpty(callerEmail))
            {
                return Unauthorized(new { success = false, message = "Kullanıcı kimliği doğrulanamadı." });
            }
            messageDto.SenderEmail = callerEmail;

            var result = await _messageService.SendMessageAsync(messageDto);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }
    }
}