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
    public class QAQuestionCategoryController : Controller
    {
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IQAQuestionCategoryService _qaQuestionCategoryService;
        private readonly ICommonService _commonService;

        public QAQuestionCategoryController(IAuthenticationHelper authenticationHelper,
            IQAQuestionCategoryService qaQuestionCategoryService,
            ICommonService commonService)
        {
            _authenticationHelper = authenticationHelper;
            _qaQuestionCategoryService = qaQuestionCategoryService;
            _commonService = commonService;
        }

        // GET: /Truck Model/
        [CustomAuthorize(Module = "QAQuestionCategoryManagement")]
        public ActionResult Index()
        {
            var configurations = this._commonService.GetAllConfiguration();
            return View();
        }

        [HttpGet]
        [CustomAuthorize(Module = "QAQuestionCategoryManagement")]
        public JsonResult GetAllQAQuestionCategory(jQueryDataTableParamModel param)
        {
            var qaQuestionCategory = this._qaQuestionCategoryService.GetAllQAQuestionCategory();
            IQueryable<QAQuestionCategory> filteredQAQuestionCategory;
            if (!string.IsNullOrEmpty(param.sSearch))
            {
                filteredQAQuestionCategory = qaQuestionCategory.Where(c => c.Name.ToLower().Contains(param.sSearch.ToLower()) );
            }
            else
            {
                filteredQAQuestionCategory = qaQuestionCategory;
            }

            var sortColumnIndex = Convert.ToInt32(Request["iSortCol_0"]);

            Expression<Func<QAQuestionCategory, DateTime>> orderingFunction = (c => sortColumnIndex == 1 ? c.CreatedDate : c.CreatedDate);

            var sortDirection = Request["sSortDir_0"];

            if (sortDirection == "asc")
            {
                filteredQAQuestionCategory = filteredQAQuestionCategory.OrderBy(orderingFunction).AsQueryable();
            }
            else
            {
                filteredQAQuestionCategory = filteredQAQuestionCategory.OrderByDescending(orderingFunction).AsQueryable();
            }

            var displayedQAQuestionCategory = filteredQAQuestionCategory.Skip(param.iDisplayStart).Take(param.iDisplayLength == 0 ? 10 : param.iDisplayLength).ToList();

            var result = displayedQAQuestionCategory.Select(c => new
            {
                Id = c.Id,
                Name = c.Name,
                displayOrder = c.DisplayOrder,
                IsActive = c.IsActive,
            });
            return Json(new
            {
                param.sEcho,
                iTotalRecords = qaQuestionCategory.Count(),
                iTotalDisplayRecords = filteredQAQuestionCategory.Count(),
                aaData = result,
            }, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        [CustomAuthorize(Module = "QAQuestionCategoryManagement")]
        public ActionResult Create()
        {
            QAQuestionCategory obj = new QAQuestionCategory();
            return View("Form", obj);
        }

        

        [HttpGet]
        [CustomAuthorize(Module = "QAQuestionCategoryManagement")]
        public ActionResult Edit(Guid id)
        {
            var query = this._qaQuestionCategoryService.GetById(id);
            ViewBag.Title = "Edit QA Picklist";
            return View("Form", query);
        }

       
        [HttpPost]
        [CustomAuthorize(Module = "QAQuestionCategoryManagement")]
        public JsonResult Save(QAQuestionCategory model)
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
                    result = _qaQuestionCategoryService.Create(model);
                }
                else
                {
                    result = _qaQuestionCategoryService.Edit(model);
                }
                return Json(new { success = result.Output, message = result.Message }, JsonRequestBehavior.AllowGet);
            }
            catch(Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

       
        [CustomAuthorize(Module = "QAQuestionCategoryManagement")]
        public JsonResult Delete(Guid Id)
        {
            try
            {
                var result = _qaQuestionCategoryService.Delete(Id);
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