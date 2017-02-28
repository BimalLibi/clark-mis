using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(ManufacturingInformationSystem.UI.Startup))]
namespace ManufacturingInformationSystem.UI
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
            ManufacturingInformationSystem.UI.HubCollection.Startup.Configuration(app);
        }
    }
}
