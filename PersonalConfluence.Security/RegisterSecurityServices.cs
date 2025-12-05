using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PersonalConfluence.Security.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalConfluence.Security
{
    public static class RegisterSecurityServices
    {
        public static void AddSecurityServices(this IServiceCollection services)
        {
            services.AddAuthentication(IdentityConstants.BearerScheme).AddBearerToken(IdentityConstants.BearerScheme);

            services.AddAuthorization();

            services.AddDbContext<AppDbSecurityContext>(options =>
            {
                options.UseNpgsql("name=database");
            });

            services.AddIdentityCore<User>().AddEntityFrameworkStores<AppDbSecurityContext>().AddApiEndpoints();
        }
    }
}
