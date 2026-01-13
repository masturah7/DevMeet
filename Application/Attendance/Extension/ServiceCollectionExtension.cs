using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Attendance.Extension
{
    public static class ServiceCollectionExtension
    {
public static IServiceCollection AddAttendanceApplicationServices(this IServiceCollection services)
        {
            // Add application services related to attendance here
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(ServiceCollectionExtension).Assembly));
            return services;

        }
    }
}
