using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using ManufacturingInformationSystem.UI.CustomAttribute;
using ManufacturingInformationSystem.UI.Models;
using Repository.Pattern.Infrastructure.Core;
using Service.Pattern.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using System.Web.Mvc;

namespace ManufacturingInformationSystem.UI.Controllers
{
    [Authorize]
    public class AndOnController : Controller
    {
        private readonly IAuthenticationHelper _authenticationHelper;

        public AndOnController(IAuthenticationHelper authenticationHelper)
        {
            _authenticationHelper = authenticationHelper;
        }

        public ActionResult GetLocationMap()
        {
                return View("AndOnLocationMap");
           
        }
	}
}