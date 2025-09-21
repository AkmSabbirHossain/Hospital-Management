using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace HospitalManagement_MVC_CodeFirstApproch.Controllers
{
    public class HomeController : Controller
    {
        //[Authorize(Roles = "admin,manager,user")]

        public ActionResult Index()
        {
            return View();
        }    
        public ActionResult About()
        {
            ViewBag.Message = "Hospital Management System Overview";

            return View();
        }

        public ActionResult Doctors()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}