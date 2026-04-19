using System.ComponentModel.DataAnnotations;

namespace SuperMarketInventory.Models.ViewModels
{
    public class EditUserViewModel
    {
        public string Id { get; set; } = null!;

        [Required]
        public string FullName { get; set; } = null!;

        [Required]
        public string Email { get; set; } = null!;

        public string Role { get; set; } = null!;
    }
}
