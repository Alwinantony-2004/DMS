
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace DMS.ViewModels.Document
{
    public class UploadDocumentViewModel
    {
        [Required(ErrorMessage = "Please select a document")]
        [Display(Name = "Choose Document")]
        public IFormFile? File { get; set; }

        [Required(ErrorMessage = "Please select a category")]
        [Display(Name = "Document Category")]
        public int CategoryId { get; set; }

        public List<SelectListItem> Categories { get; set; }
            = new List<SelectListItem>();
    }
}
