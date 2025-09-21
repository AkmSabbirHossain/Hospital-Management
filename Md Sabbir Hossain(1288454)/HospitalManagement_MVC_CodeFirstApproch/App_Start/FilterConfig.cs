using System.Web;
using System.Web.Mvc;

namespace HospitalManagement_MVC_CodeFirstApproch
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
