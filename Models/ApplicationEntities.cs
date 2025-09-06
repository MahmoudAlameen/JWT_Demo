using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace JWT_Demo.Models
{
    public class ApplicationEntities : IdentityDbContext<ApplicationUser>
    {
        public ApplicationEntities() { }
        public ApplicationEntities(DbContextOptions options): base(options) {}
    }
}
