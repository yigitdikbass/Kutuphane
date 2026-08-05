using Business.Abstract;
using Core.DTOs;
using LibraryBackend.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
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
            var result = _messageService.GetMessageHistory(user1, user2);
            if (result.Success)
            {
                return Ok(result.Data); // Frontend'in direkt array beklediği durumlar için sadece Data dönüldü
            }
            return BadRequest(result);
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendMessage([FromBody] MessageCreateDto messageDto)
        {
            var result = await _messageService.SendMessageAsync(messageDto);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }
    }
}