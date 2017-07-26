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
using ManufacturingInformationSystem.Entities.DTOModel;

namespace ManufacturingInformationSystem.UI.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {

        #region Initialization

        private readonly IAuthenticationHelper _authenticationHelper;
        private ApplicationUserManager _userManager;
        private readonly IUserManagementService _userManagementService;
        private readonly ISendEmailService _sendEmailService;
        private readonly IProjectSheetService _projectSheetService;

        public HomeController(IAuthenticationHelper authenthicationHelper,
            IUserManagementService userManagementService,
            ISendEmailService sendEmailService,
            IProjectSheetService projectSheetService)
        {
            this._authenticationHelper = authenthicationHelper;
            this._userManagementService = userManagementService;
            this._sendEmailService = sendEmailService;
            this._projectSheetService = projectSheetService;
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
        public ActionResult MailAllUsers()
        {
            var activeUsers = _userManagementService.GetAllUser().Where(x => x.IsActive == true && x.UserName != "admin").ToList();

            foreach (var item in activeUsers)
            {
                try
                {
                    //send email
                    var emailInfoDTO = new EmailTemplateDTO()
                    {
                        UserName = item.Email,
                        FullName = item.FullName,
                        Password = ConfigurationManager.AppSettings["UserInitialPassword"]
                    };
                    var body = UserManagementController.RenderRazorViewToString(this, "EmailUserPasswordToAllTemplate", emailInfoDTO);
                    _sendEmailService.SendEmailWhenUserCreated(item.Email, body);
                }
                catch (Exception ex)
                {

                }
            }
            return RedirectToAction("Index");
        }

        #endregion

        #region ImportTimestampAndDate

        public ActionResult ImportTimesStampAndDate()
        {
            return View();
        }

        public JsonResult UpdateTimesStampAndDate()
        {
            var result = _projectSheetService.ImportTimeStampAndDateFromLogs();
            return Json(new { success = result.Output,message=result.Message }, JsonRequestBehavior.AllowGet);
        }

        #endregion
    }
}