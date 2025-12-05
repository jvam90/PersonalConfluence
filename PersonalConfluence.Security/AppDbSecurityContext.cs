using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PersonalConfluence.Security.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalConfluence.Security
{
    public class AppDbSecurityContext : IdentityDbContext<User>
    {
        public AppDbSecurityContext(DbContextOptions<AppDbSecurityContext> options) : base(options)
        {

        }
    }
}
