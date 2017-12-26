using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using ManufacturingInformationSystem.UI.CustomAttribute;
using ManufacturingInformationSystem.UI.Models;
using Repository.Pattern.Infrastructure.Core;
using Service.Pattern.Service;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ManufacturingInformationSystem.UI.Controllers
{
    [Authorize]
    public class MasterController : Controller
    {
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IAndonReportService _andOnReportService;
        private readonly ICommonService _commonService;

        public MasterController(IAuthenticationHelper authenticationHelper,
            IAndonReportService andOnReportService, ICommonService commonService)
        {
            _authenticationHelper = authenticationHelper;
            _andOnReportService = andOnReportService;
            _commonService = commonService;
        }

        public ActionResult Index()
        {
            
            return View();
        }
      
        
    }
}