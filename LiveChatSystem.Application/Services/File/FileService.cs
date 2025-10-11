using LiveChatSystem.API.DTOs;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace LiveChatSystem.API.Services.FileServices
{
    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _environment;
        private readonly long _maxImageSize = 5 * 1024 * 1024; // 5MB
        private readonly long _maxDocumentSize = 10 * 1024 * 1024; // 10MB
        private readonly long _maxVoiceSize = 5 * 1024 * 1024; // 5MB

        private readonly string[] _allowedImageExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        private readonly string[] _allowedDocumentExtensions = { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".txt" };
        private readonly string[] _allowedVoiceExtensions = { ".mp3", ".wav", ".ogg", ".webm", ".m4a" };

        public FileService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public bool ValidateFile(IFormFile file, string fileType)
        {
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            return fileType switch
            {
                "image" => _allowedImageExtensions.Contains(extension) && file.Length <= _maxImageSize,
                "document" => _allowedDocumentExtensions.Contains(extension) && file.Length <= _maxDocumentSize,
                "voice" => _allowedVoiceExtensions.Contains(extension) && file.Length <= _maxVoiceSize,
                _ => false
            };
        }

        public async Task<FileUploadDto> SaveFileAsync(IFormFile file, string fileType)
        {
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", fileType);
            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            return new FileUploadDto
            {
                FileName = file.FileName,
                FileUrl = $"/uploads/{fileType}/{uniqueFileName}",
                FileSize = file.Length
            };
        }
    }
}

