
using DMS.Models;
using Microsoft.AspNetCore.Http;

namespace DMS.Services.Interfaces
{
    public interface IDocumentService
    {
        Task<List<Document>> GetUserDocumentsAsync(string userId);

        Task<List<Document>> SearchDocumentsAsync(
            string userId,
            string? searchTerm,
            int? categoryId);

        Task<Document?> GetDocumentByIdAsync(
            int id,
            string userId);

        Task<bool> UploadDocumentAsync(
            IFormFile file,
            int categoryId,
            string userId);

        Task<(byte[] Content, string ContentType, string FileName)?>
            DownloadDocumentAsync(int id, string userId);

        Task<bool> DeleteDocumentAsync(int id, string userId);
    }
}
