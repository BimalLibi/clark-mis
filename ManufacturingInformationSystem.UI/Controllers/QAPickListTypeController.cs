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
    public class QAPickListTypeController : Controller
    {
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IPickListTypeService _pickListTypeService;
        private readonly ICommonService _commonService;

        public QAPickListTypeController(IAuthenticationHelper authenticationHelper,
            IPickListTypeService pickListTypeService,
            ICommonService commonService)
        {
            _authenticationHelper = authenticationHelper;
            _pickListTypeService = pickListTypeService;
            _commonService = commonService;
        }

        // GET: /Truck Model/
        [CustomAuthorize(Module = "QAPickListTypeManagement")]
        public ActionResult Index()
        {
            var configurations = this._commonService.GetAllConfiguration();
            return View();
        }

        [HttpGet]
        [CustomAuthorize(Module = "QAPickListTypeManagement")]
        public JsonResult GetAllQAPickListType(jQueryDataTableParamModel param)
        {
            var qaQuestionCategory = this._pickListTypeService.GetAllPickListType().OrderBy(x => x.Name);
            IQueryable<PickListType> filteredQAQuestionCategory;
            if (!string.IsNullOrEmpty(param.sSearch))
            {
                filteredQAQuestionCategory = qaQuestionCategory.Where(c => c.Name.ToLower().Contains(param.sSearch.ToLower()) );
            }
            else
            {
                filteredQAQuestionCategory = qaQuestionCategory;
            }

            var sortColumnIndex = Convert.ToInt32(Request["iSortCol_0"]);

            Expression<Func<PickListType, string>> orderingFunction = (c => sortColumnIndex == 1 ? c.Name : c.Name);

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
                Name = c.Name 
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
        [CustomAuthorize(Module = "QAPickListTypeManagement")]
        public ActionResult Create()
        {
            PickListType obj = new PickListType();
            return View("Form", obj);
        } 

        [HttpGet]
        [CustomAuthorize(Module = "QAPickListTypeManagement")]
        public ActionResult Edit(Guid id)
        {
            var query = this._pickListTypeService.GetById(id);
            ViewBag.Title = "Edit QA Picklist Type";
            return View("Form", query);
        }

       
        [HttpPost]
        [CustomAuthorize(Module = "QAPickListTypeManagement")]
        public JsonResult Save(PickListType model)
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
                    result = _pickListTypeService.Create(model);
                }
                else
                {
                    result = _pickListTypeService.Edit(model);
                }
                return Json(new { success = result.Output, message = result.Message }, JsonRequestBehavior.AllowGet);
            }
            catch(Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

       
        [CustomAuthorize(Module = "QAPickListTypeManagement")]
        public JsonResult Delete(Guid Id)
        {
            try
            {
                var result = _pickListTypeService.Delete(Id);
                return Json(new { success = true, message = "Delete successful" }, JsonRequestBehavior.AllowGet);
            }
            catch(Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        } 
    }
}