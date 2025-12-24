using Microsoft.EntityFrameworkCore;
using WebApplication2.models;

namespace WebApplication2
{
    public class apidbcontext : DbContext
    {
        public apidbcontext(DbContextOptions<apidbcontext> options)
: base(options)
        {
        }

        public DbSet<studentmodel> studentmodel { get; set; }
    }

}

