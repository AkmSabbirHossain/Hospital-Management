using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(HospitalManagement_MVC_CodeFirstApproch.Startup))]
namespace HospitalManagement_MVC_CodeFirstApproch
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
