
using DMS.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

// Alias to avoid namespace and class name conflict
using DocumentModel = DMS.Models.Document;

namespace DMS.ViewModels.Document
{
    public class DocumentSearchViewModel
    {
        public string? SearchTerm { get; set; }

        public int? CategoryId { get; set; }

        public List<SelectListItem> Categories { get; set; }
            = new List<SelectListItem>();

        public List<DocumentModel> Documents { get; set; }
            = new List<DocumentModel>();

        public int TotalDocuments { get; set; }
    }
}
