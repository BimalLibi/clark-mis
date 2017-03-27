using ManufacturingInformationSystem.UI.Helper;
using ManufacturingInformationSystem.UI.Models;
using ManufacturingInformationSystem.Entities.Model;
using Repository.Pattern.Infrastructure.Core;
using Service.Pattern.Service;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Web;
using System.Web.Mvc;

using Microsoft.AspNet.Identity.Owin;
using System.Threading.Tasks;
using System.Configuration;

namespace ManufacturingInformationSystem.UI.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {

        #region Initialization

        private readonly IAuthenticationHelper _authenticationHelper;
        private ApplicationUserManager _userManager;

        public HomeController(IAuthenticationHelper authenthicationHelper)
        {
            this._authenticationHelper = authenthicationHelper;
        }

        public HomeController(
            ApplicationUserManager userManager
            )
        {
            UserManager = userManager;
        }

        public ApplicationUserManager UserManager
        {
            get
            {
                return _userManager ?? HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>();
            }
            private set
            {
                _userManager = value;
            }
        }

        #endregion

        #region Action
        public ActionResult Index()
        {
            return View();
        }

        //public ActionResult About()
        //{
        //    ViewBag.Message = "Your application description page.";

        //    return View();
        //}

        //public ActionResult Contact()
        //{
        //    ViewBag.Message = "Your contact page.";

        //    return View();
        //}       

        #endregion
    }
}