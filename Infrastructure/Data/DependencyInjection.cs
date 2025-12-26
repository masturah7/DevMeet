using Domain.Interface;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Data
{
    public static class DependencyInjection
    {
        public static void AddDataInfrastructure(this IServiceCollection services)
        {
            // Configure your data infrastructure services here
            var connectionString = "Server=DESKTOP-94DQ443\\SQLEXPRESS01;Database=DevMeetDb; TrustServerCertificate=True; Trusted_Connection=True ";
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));
            services.AddScoped<IAttendeeRepository, AttendeeRepository>();

        }
    }
}
