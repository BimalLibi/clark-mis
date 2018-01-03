using ManufacturingInformationSystem.UI.CustomAttribute;
using ManufacturingInformationSystem.UI.Models;
using ManufacturingInformationSystem.Entities.DTOModel;
using Repository.Identity;
using Repository.Pattern.Infrastructure.Core;
using Service.Pattern.Service;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;
using System.Configuration;

namespace ManufacturingInformationSystem.UI.Controllers
{
    [Authorize]
    public class UserManagementController : Controller
    {
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IUserManagementService _userManagementService;
        private readonly ISendEmailService _sendEmailService;
        private readonly IRoleManagementService _roleManagementService;
        private readonly IBlacklistPasscodeService _blacklistPasscodeService;
        private readonly ICommonService _commonService;
        public UserManagementController(IAuthenticationHelper authenticationHelper,
            IUserManagementService userManagementService,
            ISendEmailService sendEmailService,
            IRoleManagementService roleManagementService,
            IBlacklistPasscodeService blacklistPasscodeService,
            ICommonService commonService)
        {
            _authenticationHelper = authenticationHelper;
            _userManagementService = userManagementService;
            _sendEmailService = sendEmailService;
            _roleManagementService = roleManagementService;
            _blacklistPasscodeService = blacklistPasscodeService;
            _commonService = commonService;
        }
        //
        // GET: /UserManagement/

        [CustomAuthorize(Module = "UserManagement")]
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [CustomAuthorize(Module = "UserManagement")]
        public JsonResult GetAllUsers(jQueryDataTableParamModel param)
        {
            var users = this._userManagementService.GetAllUser().Where(x => x.UserName != "admin").AsQueryable();
            IQueryable<UserManagementDTO> filteredUserList;
            if (!string.IsNullOrEmpty(param.sSearch))
            {
                filteredUserList = users.Where(c => c.UserName.ToLower().Contains(param.sSearch.ToLower()) ||
                             c.Roles.ToLower().Contains(param.sSearch.ToLower()) ||
                             c.FullName.ToLower().Contains(param.sSearch.ToLower())
                         );
            }
            else
            {
                filteredUserList = users;
            }

            var sortColumnIndex = Convert.ToInt32(Request["iSortCol_0"]);

            Expression<Func<UserManagementDTO, string>> orderingFunction = (c =>
                sortColumnIndex == 1 ? c.UserName :
                sortColumnIndex == 2 ? c.FullName : c.UserName.ToString()
                );

            var sortDirection = Request["sSortDir_0"];

            if (sortDirection == "asc")
            {
                filteredUserList = filteredUserList.OrderBy(orderingFunction).AsQueryable();
            }
            else
            {
                filteredUserList = filteredUserList.OrderByDescending(orderingFunction).AsQueryable();
            }

            var displayedUserList = filteredUserList.Skip(param.iDisplayStart).Take(param.iDisplayLength == 0 ? 10 : param.iDisplayLength).ToList();

            var result = displayedUserList.Select(c => new
            {
                Id = c.Id,
                UserName = c.UserName,
                FullName = c.FullName,
                Roles = c.Roles
            });
            return Json(new
            {
                param.sEcho,
                iTotalRecords = users.Count(),
                iTotalDisplayRecords = filteredUserList.Count(),
                aaData = result,
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        [CustomAuthorize(Module = "UserManagement")]
        public ActionResult CreateUser()
        {
            UserDTO objUserDTO = new UserDTO();
            //ViewBag.userType = new SelectList(this._userManagementService.GetUserTypes(), "Id", "Name");
            ViewBag.userRoles = new SelectList(this._userManagementService.GetApplicationRoles(), "Id", "Name");
            ViewBag.Category = new SelectList(this._commonService.GetAllAndOnCategories(), "Id", "Category");
            ViewBag.Color = new SelectList(this._commonService.GetAllAndOnColor(), "Id", "IssueLevelName");
            ViewBag.Location = new SelectList(this._commonService.GetAllAndOnLocation(), "Id", "AndOnLines");
            ViewBag.CellProvider = new SelectList(this._commonService.GetAllCellProvider(), "Id", "CellphoneProviderName");

            return View(objUserDTO);
        }

        [HttpGet]
        [CustomAuthorize(Module = "UserManagement")]
        public ActionResult EditUser(Guid id)
        {
            var query = this._userManagementService.GetUserInfoById(id);
            //ViewBag.userType = new SelectList(this._userManagementService.GetUserTypes(), "Id", "Name");
            ViewBag.userRoles = new SelectList(this._userManagementService.GetApplicationRoles(), "Id", "Name");
            ViewBag.Category = new SelectList(this._commonService.GetAllAndOnCategories(), "Id", "Category");
            ViewBag.Color = new SelectList(this._commonService.GetAllAndOnColor(), "Id", "IssueLevelName");
            ViewBag.Location = new SelectList(this._commonService.GetAllAndOnLocation(), "Id", "AndOnLines");
            ViewBag.CellProvider = new SelectList(this._commonService.GetAllCellProvider(), "Id", "CellphoneProviderName");
            return View(query);
        }

        [HttpPost]
        [CustomAuthorize(Module = "UserManagement")]
        public JsonResult SaveUser(UserDTO model)
        {
            var message = "";
            bool query;
            if (!ModelState.IsValid)
            {
                message = "Please enter all the required(*) fields.";
                return Json(new { success = false, message = message }, JsonRequestBehavior.AllowGet);
            }
            try
            {
                if (model.RoleIds.Count() == 0)
                {
                    return Json(new { success = false, message = "Select Atleast one role" }, JsonRequestBehavior.AllowGet);
                }
                if (model.UserName.Any(x => Char.IsWhiteSpace(x)))
                {
                    message = "spaces are not allowed in username";
                    return Json(new { success = false, message = message }, JsonRequestBehavior.AllowGet);
                }
                model.UserNotificationMatrixList = model.UserNotificationMatrixList.GroupBy(q => new { q.AndOnCategoryId, q.AndOnIssueLevelId, q.AndOnLocationId }).Select(o=>o.FirstOrDefault()).ToList();
                //if(model.UserNotificationMatrixList.Count() > model.UserNotificationMatrixList.Select(q => new { q.AndOnCategoryId, q.AndOnIssueLevelId, q.AndOnLocationId }).Distinct().Count())
                //{
                //    message = "duplicate entries for user notification matrix, please check the entries";
                //    return Json(new { success = false, message = message }, JsonRequestBehavior.AllowGet);
                //}

                if (model.Id == Guid.Empty)
                {

                    if (this._userManagementService.checkUserName(model.UserName,Guid.Empty))
                    {
                        message = "username already taken";
                        return Json(new { success = false, message = message }, JsonRequestBehavior.AllowGet);
                    }
                    if (!string.IsNullOrEmpty(model.Email))
                    {
                        var email = this._userManagementService.checkEmailExist(model.Email,Guid.Empty);
                        if (email)
                        {
                            message = "Entered email is already in use. Please select another email.";
                            return Json(new { success = false, message = message }, JsonRequestBehavior.AllowGet);
                        }
                    }

                    //Create Module
                    var password = System.Configuration.ConfigurationManager.AppSettings["UserInitialPassword"];
                    if (ConfigurationManager.AppSettings["IsProductionEnvironment"] == "1")
                    {
                        password = this.RandomPassword();
                    }
                    //var password = this.RandomPassword();

                    query = this._userManagementService.CreateUser(model, Crypto.HashPassword(password));

                    if (!query)
                    {
                        message = "Error occurred while saving data.";
                        return Json(new { success = false, message = message }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        //send email
                        var emailInfoDTO = new EmailTemplateDTO()
                        {
                            Password = password,
                            UserName = model.UserName,
                            FirstName = model.FirstName
                        };
                        var body = UserManagementController.RenderRazorViewToString(this, "EmailTemplate", emailInfoDTO);
                        _sendEmailService.SendEmailWhenUserCreated(model.Email, body);

                        message = "User Successfully Saved.";
                    }
                }
                else
                {
                    if (this._userManagementService.checkUserName(model.UserName,model.Id))
                    {
                        message = "username already taken";
                        return Json(new { success = false, message = message }, JsonRequestBehavior.AllowGet);
                    }
                    if (!string.IsNullOrEmpty(model.Email))
                    {
                        var email = this._userManagementService.checkEmailExist(model.Email,model.Id);
                        if (email)
                        {
                            message = "Entered email is already in use. Please select another email.";
                            return Json(new { success = false, message = message }, JsonRequestBehavior.AllowGet);
                        }
                    }
                    //Edit Module
                    query = this._userManagementService.EditUser(model);

                    if (!query)
                    {
                        message = "Error occurred while updating data.";
                        return Json(new { success = false, message = message }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        message = "User Successfully Updated.";
                    }
                }

                return Json(new { success = true, message = message }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        [CustomAuthorize(Module = "UserManagement")]
        public JsonResult GeneratePassCode(Guid id)
        {
            var message = "";
            bool query;
            try
            {
                var user = this._userManagementService.checkUserExist(id);
                if (user)
                {
                    var model = this._userManagementService.GetUserInfoById(id);
                    //Create Module
                    var passcode = "14245";
                    if (ConfigurationManager.AppSettings["IsProductionEnvironment"] == "1")
                    {
                        passcode = this.GeneratePassCode(id.ToString());
                    }

                    query = this._userManagementService.CreatePassCode(id, Crypto.HashPassword(passcode));

                    if (!query)
                    {
                        message = "Error occurred while saving data.";
                        return Json(new { success = false, message = message }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        //send email
                        var emailInfoDTO = new EmailTemplateDTO()
                        {
                            Password = passcode,
                            UserName = model.Email,
                            FirstName = model.FirstName
                        };
                        var body = UserManagementController.RenderRazorViewToString(this, "EmailPasscodeTemplate", emailInfoDTO);
                        _sendEmailService.SendEmailWhenUserCreated(model.Email, body);

                        message = "Passcode Successfully generated.";
                    }
                }
                else
                {
                    message = "Entered email is already in use. Please select another email.";
                    return Json(new { success = false, message = message }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { success = true, message = message }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public ActionResult SetPassCode(Guid id)
        {
            var query = this._userManagementService.GetAllUser().Where(q => q.Id == id).FirstOrDefault();
            ViewBag.PasscodeLength = ConfigurationManager.AppSettings["PasscodeLength"];
            return View(query);
        }

        [HttpPost]
        [CustomAuthorize(Module = "UserManagement")]
        public JsonResult SetUserPassCode(Guid id, string passcode)
        {
            var message = "";
            bool query;
            try
            {
                var user = this._userManagementService.checkUserExist(id);
                if (user)
                {
                    var model = this._userManagementService.GetUserInfoById(id);
                    //Create Module
                    var intPassCode = Int32.Parse(passcode);

                    //var isBlackListed = _blacklistPasscodeService.GetAllData().Where(q => q.Passcode == intPassCode).ToList();
                    //if (isBlackListed.Count > 0)
                    //{
                    //    this.GeneratePassCode(id);
                    //}

                    var passcodeExist = _userManagementService.GetAllUser().Where(q => q.Passcode == passcode && q.Id != id).ToList();
                    if (passcodeExist.Count > 0)
                    {
                        message = "Error occurred while saving data. Please try again with a new passcode.";
                        return Json(new { success = false, message = message }, JsonRequestBehavior.AllowGet);
                    }

                    query = this._userManagementService.CreatePassCode(id, passcode);

                    if (!query)
                    {
                        message = "Error occurred while saving data.";
                        return Json(new { success = false, message = message }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        message = "Passcode Successfully saved.";
                    }
                }
                else
                {
                    message = "Entered email is already in use. Please select another email.";
                    return Json(new { success = false, message = message }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { success = true, message = message }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "The query cannot be processed because of error." }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult RequestPassCode()
        {
            var message = "";
            var model = this._userManagementService.GetUserInfoById(_authenticationHelper.LoggedInUserID);
            //send email
            var emailInfoDTO = new EmailTemplateDTO()
            {
                UserName = model.Email,
                FirstName = model.FirstName + " " + model.LastName
            };
            var body = UserManagementController.RenderRazorViewToString(this, "EmailPasscodeRequestTemplate", emailInfoDTO);
            _sendEmailService.SendEmailWhenUserCreated(ConfigurationManager.AppSettings["EmailRecipient"], body);

            message = "Passcode generation request has been sent successfully.";

            return Json(new { success = true, message = message }, JsonRequestBehavior.AllowGet);
        }

        #region Helper

        public string RandomPassword()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, 8)
              .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        public string GeneratePassCode(string id)
        {
            const string chars = "0123456789";
            var random = new Random();

            var passCode = new string(Enumerable.Repeat(chars, 5)
              .Select(s => s[random.Next(s.Length)]).ToArray());

            var intPassCode = Int32.Parse(passCode);

            var isBlackListed = _blacklistPasscodeService.GetAllData().Where(q => q.Passcode == intPassCode).ToList();

            if (isBlackListed.Count > 0)
            {
                this.GeneratePassCode(id);
            }

            var passcodeExist = _userManagementService.GetAllUser().Where(q => Crypto.VerifyHashedPassword(q.Passcode, passCode) && q.Id != Guid.Parse(id)).ToList();

            if (passcodeExist.Count > 0)
            {
                this.GeneratePassCode(id);
            }

            return passCode;
        }

        public static string RenderRazorViewToString(Controller controller, string viewName, object model)
        {
            controller.ViewData.Model = model;

            using (var sw = new StringWriter())
            {
                var viewResult = ViewEngines.Engines.FindPartialView(controller.ControllerContext, viewName);
                var viewContext = new ViewContext(controller.ControllerContext, viewResult.View, controller.ViewData, controller.TempData, sw);

                viewResult.View.Render(viewContext, sw);
                viewResult.ViewEngine.ReleaseView(controller.ControllerContext, viewResult.View);

                return sw.ToString();
            }
        }

        #endregion
    }
}