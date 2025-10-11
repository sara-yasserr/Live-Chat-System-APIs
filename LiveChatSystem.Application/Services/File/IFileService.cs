using LiveChatSystem.API.DTOs;
using Microsoft.AspNetCore.Http;

namespace LiveChatSystem.API.Services.FileServices
{
    public interface IFileService
    {
        Task<FileUploadDto> SaveFileAsync(IFormFile file, string fileType);
        bool ValidateFile(IFormFile file, string fileType);
    }
}
