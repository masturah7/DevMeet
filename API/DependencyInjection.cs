using Infrastructure.Data;
using Application.Attendance.Extension;
namespace API
{
    public static class DependencyInjection
    {
        public static void AddApiServices(this IServiceCollection services)
        {
           services.AddDataInfrastructure();
            services.AddAttendanceApplicationServices();
        }
    }
}
