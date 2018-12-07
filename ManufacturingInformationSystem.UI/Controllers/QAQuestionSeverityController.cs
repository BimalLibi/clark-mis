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
using ManufacturingInformationSystem.Entities.Model;

namespace ManufacturingInformationSystem.UI.Controllers
{
    [Authorize]
    public class QAQuestionSeverityController : Controller
    {
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IQAQuestionSeverityService _qaQuestionSeverityService;
        private readonly ICommonService _commonService;

        public QAQuestionSeverityController(IAuthenticationHelper authenticationHelper,
            IQAQuestionSeverityService qaQuestionSeverityService,
            ICommonService commonService)
        {
            _authenticationHelper = authenticationHelper;
            _qaQuestionSeverityService = qaQuestionSeverityService;
            _commonService = commonService;
        }

        // GET: /Truck Model/
        [CustomAuthorize(Module = "QAQuestionSeverityManagement")]
        public ActionResult Index()
        {
            var configurations = this._commonService.GetAllConfiguration();
            return View();
        }

        [HttpGet]
        [CustomAuthorize(Module = "QAQuestionSeverityManagement")]
        public JsonResult GetAllQAQuestionSeverity(jQueryDataTableParamModel param)
        {
            var qaQuestionSeverity = this._qaQuestionSeverityService.GetAllQAQuestionSeverity();
            IQueryable<QAQuestionSeverity> filteredQAQuestionSeverity;
            if (!string.IsNullOrEmpty(param.sSearch))
            {
                filteredQAQuestionSeverity = qaQuestionSeverity.Where(c => c.Name.ToLower().Contains(param.sSearch.ToLower()) );
            }
            else
            {
                filteredQAQuestionSeverity = qaQuestionSeverity;
            }

            var sortColumnIndex = Convert.ToInt32(Request["iSortCol_0"]);

            Expression<Func<QAQuestionSeverity, DateTime>> orderingFunction = (c => sortColumnIndex == 1 ? c.CreatedDate : c.CreatedDate);

            var sortDirection = Request["sSortDir_0"];

            if (sortDirection == "asc")
            {
                filteredQAQuestionSeverity = filteredQAQuestionSeverity.OrderBy(orderingFunction).AsQueryable();
            }
            else
            {
                filteredQAQuestionSeverity = filteredQAQuestionSeverity.OrderByDescending(orderingFunction).AsQueryable();
            }

            var displayedQAQuestionSeverity = filteredQAQuestionSeverity.Skip(param.iDisplayStart).Take(param.iDisplayLength == 0 ? 10 : param.iDisplayLength).ToList();

            var result = displayedQAQuestionSeverity.Select(c => new
            {
                Id = c.Id,
                Name = c.Name,
                displayOrder = c.DisplayOrder,
                IsActive = c.IsActive,
            });
            return Json(new
            {
                param.sEcho,
                iTotalRecords = qaQuestionSeverity.Count(),
                iTotalDisplayRecords = filteredQAQuestionSeverity.Count(),
                aaData = result,
            }, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        [CustomAuthorize(Module = "QAQuestionSeverityManagement")]
        public ActionResult Create()
        {
            QAQuestionSeverity obj = new QAQuestionSeverity();
            return View("Form", obj);
        }

        

        [HttpGet]
        [CustomAuthorize(Module = "QAQuestionSeverityManagement")]
        public ActionResult Edit(Guid id)
        {
            var query = this._qaQuestionSeverityService.GetById(id);
            ViewBag.Title = "Edit QA Picklist";
            return View("Form", query);
        }

       
        [HttpPost]
        [CustomAuthorize(Module = "QAQuestionSeverityManagement")]
        public JsonResult Save(QAQuestionSeverity model)
        {
            var result = new ValidationDTO();
            if (!ModelState.IsValid)
            {
                result.Message = "Please enter all the required(*) fields.";
                return Json(new { success = false, message = result.Message }, JsonRequestBehavior.AllowGet);
            }
            try
            {
                if (model.Id == Guid.Empty)
                {
                    result = _qaQuestionSeverityService.Create(model);
                }
                else
                {
                    result = _qaQuestionSeverityService.Edit(model);
                }
                return Json(new { success = result.Output, message = result.Message }, JsonRequestBehavior.AllowGet);
            }
            catch(Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

       
        [CustomAuthorize(Module = "QAQuestionSeverityManagement")]
        public JsonResult Delete(Guid Id)
        {
            try
            {
                var result = _qaQuestionSeverityService.Delete(Id);
                return Json(new { success = true, message = "Delete successful" }, JsonRequestBehavior.AllowGet);
            }
            catch(Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        [CustomAuthorize(Module = "NumberofDaysConfiguration")]
        public JsonResult UpdateConfigOfflineNumberOfDays(string keySystemName, int day)
        {
            if (ManufacturingInformationSystem.UI.CustomAttribute.CheckAuthorityUtility.CheckAuthority("NumberofDaysConfiguration"))
            {
                var data = _commonService.UpdateConfigOfflineNumberOfDays(keySystemName, day);

                return Json(new { success = data.Output, message = data.Message }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { success = false, message = "You are not authorized to change the configuration days." }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}