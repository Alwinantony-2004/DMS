
using DMS.Models;

namespace DMS.ViewModels.User
{
    public class UserListViewModel
    {
        public List<ApplicationUser> Users { get; set; }
            = new List<ApplicationUser>();

        public string? Search { get; set; }

        public int TotalUsers { get; set; }

        public int ActiveUsers { get; set; }

        public int InactiveUsers { get; set; }
    }
}
