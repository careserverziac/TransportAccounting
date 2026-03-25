using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace TransportAccounting.Controllers
{
    public class HomeController : Controller
    {
       

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        public ActionResult TransportAccounting()
        {
          
            return View();
        }
        public ActionResult Features()
        {
          
            return View();
        }

    }
}