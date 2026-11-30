
using DMS.Data;
using DMS.Models;
using DMS.Services.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace DMS.Services.Implementations
{
    public class DocumentService : IDocumentService
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        private const long MaxFileSize = 10 * 1024 * 1024;

        private readonly string[] _allowedExtensions =
        {
            ".pdf", ".doc", ".docx",
            ".xls", ".xlsx", ".jpg",
            ".jpeg", ".png", ".txt"
        };

        public DocumentService(
            ApplicationDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public async Task<List<Document>> GetUserDocumentsAsync(string userId)
        {
            return await _context.Documents
                .Include(d => d.Category)
                .Where(d => d.UserId == userId)
                .OrderByDescending(d => d.UploadedAt)
                .ToListAsync();
        }

        public async Task<List<Document>> SearchDocumentsAsync(
            string userId,
            string? searchTerm,
            int? categoryId)
        {
            var query = _context.Documents
                .Include(d => d.Category)
                .Where(d => d.UserId == userId);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(d =>
                    d.FileName.Contains(searchTerm));
            }

            if (categoryId.HasValue)
            {
                query = query.Where(d =>
                    d.CategoryId == categoryId.Value);
            }

            return await query
                .OrderByDescending(d => d.UploadedAt)
                .ToListAsync();
        }

        public async Task<Document?> GetDocumentByIdAsync(
            int id,
            string userId)
        {
            return await _context.Documents
                .Include(d => d.Category)
                .FirstOrDefaultAsync(d =>
                    d.DocumentId == id &&
                    d.UserId == userId);
        }

        public async Task<bool> UploadDocumentAsync(
            IFormFile file,
            int categoryId,
            string userId)
        {
            if (file == null || file.Length == 0)
                return false;

            if (file.Length > MaxFileSize)
                return false;

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!_allowedExtensions.Contains(extension))
                return false;

            // Verify category ownership
            var category = await _context.Categories
                .FirstOrDefaultAsync(c =>
                    c.CategoryId == categoryId &&
                    c.UserId == userId);

            if (category == null)
                return false;

            var uploadFolder = Path.Combine(
                _environment.ContentRootPath,
                "App_Data",
                "Uploads");

            Directory.CreateDirectory(uploadFolder);

            var storedFileName = $"{Guid.NewGuid()}{extension}";

            var filePath = Path.Combine(
                uploadFolder,
                storedFileName);

            try
            {
                using (var stream = new FileStream(filePath, FileMode.CreateNew))
                {
                    await file.CopyToAsync(stream);
                }

                var document = new Document
                {
                    FileName = Path.GetFileName(file.FileName),
                    FilePath = storedFileName,
                    ContentType = file.ContentType,
                    FileSize = file.Length,
                    UploadedAt = DateTime.UtcNow,
                    UserId = userId,
                    CategoryId = categoryId
                };

                _context.Documents.Add(document);

                await _context.SaveChangesAsync();

                return true;
            }
            catch
            {
                if (File.Exists(filePath))
                    File.Delete(filePath);

                throw;
            }
        }

        public async Task<(byte[] Content, string ContentType, string FileName)?>
            DownloadDocumentAsync(int id, string userId)
        {
            var document = await GetDocumentByIdAsync(id, userId);

            if (document == null)
                return null;

            var uploadFolder = Path.Combine(
                _environment.ContentRootPath,
                "App_Data",
                "Uploads");

            var filePath = Path.Combine(
                uploadFolder,
                document.FilePath);

            if (!File.Exists(filePath))
                return null;

            var content = await File.ReadAllBytesAsync(filePath);

            return (
                content,
                document.ContentType ?? "application/octet-stream",
                document.FileName
            );
        }

        public async Task<bool> DeleteDocumentAsync(
            int id,
            string userId)
        {
            var document = await GetDocumentByIdAsync(id, userId);

            if (document == null)
                return false;

            var uploadFolder = Path.Combine(
                _environment.ContentRootPath,
                "App_Data",
                "Uploads");

            var filePath = Path.Combine(
                uploadFolder,
                document.FilePath);

            _context.Documents.Remove(document);

            await _context.SaveChangesAsync();

            if (File.Exists(filePath))
                File.Delete(filePath);

            return true;
        }
    }
}
