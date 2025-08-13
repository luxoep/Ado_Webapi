using Microsoft.Extensions.Configuration.Json;

namespace AppConfigurtaionServices_ADO
{
    public class AppConfigurtaionServices
    {
        public IConfiguration Configuration { get; set; }
        public AppConfigurtaionServices(IConfiguration configuration)
        {
            Configuration = configuration;
        }
    }
}