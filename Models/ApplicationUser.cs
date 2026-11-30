using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;

namespace DMS.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;

        public ICollection<Category> Categories { get; set; }
            = new List<Category>();

        public ICollection<Document> Documents { get; set; }
            = new List<Document>();
    }
}