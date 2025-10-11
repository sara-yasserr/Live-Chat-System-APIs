using LiveChatSystem.API.Services;
using LiveChatSystem.API.Services.ChatServices;
using Microsoft.AspNetCore.Mvc;

namespace LiveChatSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    private readonly IChatService _chatService;

    public ChatController(IChatService chatService)
    {
        _chatService = chatService;
    }

    [HttpGet("active-users")]
    public async Task<IActionResult> GetActiveUsers()
    {
        var users = await _chatService.GetActiveUsersAsync();
        return Ok(users);
    }

    [HttpGet("chat-history/{userId1}/{userId2}")]
    public async Task<IActionResult> GetChatHistory(int userId1, int userId2)
    {
        var messages = await _chatService.GetChatHistoryAsync(userId1, userId2);
        return Ok(messages);
    }

    [HttpGet("users-with-unread/{adminId}")]
    public async Task<IActionResult> GetUsersWithUnreadCount(int adminId)
    {
        var users = await _chatService.GetUsersWithUnreadCountAsync(adminId);
        return Ok(users);
    }
}