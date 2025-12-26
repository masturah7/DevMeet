using Infrastructure.Data;
namespace API
{
    public static class DependencyInjection
    {
        public static void AddApiServices(this IServiceCollection services)
        {
           services.AddDataInfrastructure();
      
        }
    }
}
