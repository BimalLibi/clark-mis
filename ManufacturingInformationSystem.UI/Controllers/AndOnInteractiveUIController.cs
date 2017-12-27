using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using ManufacturingInformationSystem.UI.CustomAttribute;
using ManufacturingInformationSystem.UI.HubCollection;
using ManufacturingInformationSystem.UI.Models;
using Repository.Pattern.Infrastructure.Core;
using Service.Pattern.Service;
using Service.Pattern.Service.AndOnBulbService;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using System.Web.Mvc;

namespace ManufacturingInformationSystem.UI.Controllers
{
    //[Authorize]
    public class AndOnInteractiveUIController : Controller
    {
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IAndOnService _andOnService;
        private readonly ICommonService _commonService;

        private AndOnNotification notificationService;
        private MessageNotification msgnotificationService;
        private IAndOnBulbService _andOnBulbService;
        public AndOnInteractiveUIController(IAuthenticationHelper authenticationHelper,
            IAndOnService andOnService, ICommonService commonService, IAndOnBulbService andOnBulbService)
        {
            _authenticationHelper = authenticationHelper;
            _andOnService = andOnService;
            _commonService = commonService;
            this.notificationService = AndOnNotification.Instance;
            this.msgnotificationService = MessageNotification.Instance;
            this._andOnBulbService = andOnBulbService;
        }

        public ActionResult Index()
        {
            //var issueLevel = _commonService.GetAllAndOnColor().Where(q => q.IssueLevelOrder != 1).OrderBy(q => q.IssueLevelName).ToList();
            //ViewBag.IssueLevel = new SelectList(issueLevel, "Id", "IssueLevelName");
            //var category = _commonService.GetAllAndOnCategories().Where(q => q.IsActive == true).ToList();
            //ViewBag.Category = new SelectList(category, "Id", "Category");
            return View("Index");
        }

    }
}