using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PhoneShop.Controllers
{
    public class CartController : Controller
    {
        public IActionResult Index()
        {
            return (IActionResult)View();
        }

        public IActionResult Checkout() => (IActionResult)NewMethod();

        private ViewResult NewMethod()
        {
            return View();
        }
    }
}
