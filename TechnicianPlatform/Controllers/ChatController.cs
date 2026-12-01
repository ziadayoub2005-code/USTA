using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechnicianPlatform.BLL.Interfaces;
using TechnicianPlatform.Helpers;

namespace TechnicianPlatform.Controllers
{
    // In-request chat (BR-17). The page polls Messages every few seconds; no SignalR.
    [Authorize(Roles = "Customer,Technician")]
    public class ChatController : Controller
    {
        private readonly IChatService _chatService;

        public ChatController(IChatService chatService)
        {
            _chatService = chatService;
        }

        private int GetCurrentUserId() =>
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

        [HttpGet]
        public async Task<IActionResult> Messages(int serviceRequestId, int afterId = 0)
        {
            var userId = GetCurrentUserId();
            var result = await _chatService.GetMessagesAsync(serviceRequestId, userId, afterId);
            if (!result.Succeeded || result.Data == null)
                return Json(new { ok = false, error = this.Localize(result.ErrorMessage) });

            var messages = result.Data.Select(m => new
            {
                id = m.Id,
                body = m.Body,
                isMine = m.SenderId == userId,
                time = DateText.Time(m.CreatedAt)
            });
            return Json(new { ok = true, messages });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Send(int serviceRequestId, string body)
        {
            var result = await _chatService.SendAsync(serviceRequestId, GetCurrentUserId(), body);
            return Json(new { ok = result.Succeeded, error = this.Localize(result.ErrorMessage) });
        }
    }
}
