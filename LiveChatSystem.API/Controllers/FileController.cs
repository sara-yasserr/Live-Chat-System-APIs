using LiveChatSystem.API.Services;
using LiveChatSystem.API.Services.FileServices;
using Microsoft.AspNetCore.Mvc;

namespace LiveChatSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FileController : ControllerBase
{
    private readonly IFileService _fileService;

    public FileController(IFileService fileService)
    {
        _fileService = fileService;
    }

    [HttpPost("upload/{fileType}")]
    public async Task<IActionResult> UploadFile(IFormFile file, string fileType)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("No file uploaded");
        }

        if (!_fileService.ValidateFile(file, fileType))
        {
            return BadRequest("Invalid file type or size");
        }

        var result = await _fileService.SaveFileAsync(file, fileType);
        return Ok(result);
    }
}