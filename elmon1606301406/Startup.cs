using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(elmon1606301406.Startup))]
namespace elmon1606301406
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
