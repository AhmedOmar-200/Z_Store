using Microsoft.AspNetCore.Identity;

namespace Z_Store.Infrastructure.Authentication.UserModels
{
    public class AppUser : IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}

