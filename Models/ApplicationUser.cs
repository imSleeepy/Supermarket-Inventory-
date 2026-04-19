using Microsoft.AspNetCore.Identity;
namespace SuperMarketInventory.Models
{
    public class ApplicationUser : IdentityUser
    {

        public string Fullname { get; set; } = null!;

    }
}
