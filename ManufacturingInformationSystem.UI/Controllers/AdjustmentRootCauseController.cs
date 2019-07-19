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
    public class AdjustmentRootCauseController : Controller
    {
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IAdjustmentRootCauseService _adjustmentRootCauseService;
        private readonly ICommonService _commonService;

        public AdjustmentRootCauseController(IAuthenticationHelper authenticationHelper,
            IAdjustmentRootCauseService adjustmentRootCauseService,
            ICommonService commonService)
        {
            _authenticationHelper = authenticationHelper;
            _adjustmentRootCauseService = adjustmentRootCauseService;
            _commonService = commonService;
        }

        // GET: /Truck Model/
        [CustomAuthorize(Module = "AdjustmentRootCauseManagement")]
        public ActionResult Index()
        {
            var configurations = this._commonService.GetAllConfiguration();
            return View();
        }

        [HttpGet]
        [AllowAnonymous]
        public JsonResult GetAdjustmentRootCauses()
        {
            var result = this._adjustmentRootCauseService.GetAllAdjustmentRootCause().OrderBy(c=>c.DisplayOrder).ToList();

            return Json(new
            {
                data = result,
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        [CustomAuthorize(Module = "AdjustmentRootCauseManagement")]
        public JsonResult GetAllAdjustmentRootCause(jQueryDataTableParamModel param)
        {
            var adjustmentRootCause = this._adjustmentRootCauseService.GetAllAdjustmentRootCause();
            IQueryable<AdjustmentRootCause> filteredAdjustmentRootCauseList;
            if (!string.IsNullOrEmpty(param.sSearch))
            {
                filteredAdjustmentRootCauseList = adjustmentRootCause.Where(c => c.Name.ToLower().Contains(param.sSearch.ToLower()) 
                         );
            }
            else
            {
                filteredAdjustmentRootCauseList = adjustmentRootCause;
            }

            var sortColumnIndex = Convert.ToInt32(Request["iSortCol_0"]);

            Expression<Func<AdjustmentRootCause, int>> orderingFunction = (c =>
                sortColumnIndex == 1 ?  c.DisplayOrder : c.DisplayOrder
                );

            var sortDirection = Request["sSortDir_0"];

            if (sortDirection == "asc")
            {
                filteredAdjustmentRootCauseList = filteredAdjustmentRootCauseList.OrderBy(orderingFunction).AsQueryable();
            }
            else
            {
                filteredAdjustmentRootCauseList = filteredAdjustmentRootCauseList.OrderByDescending(orderingFunction).AsQueryable();
            }

            var displayedAdjustmentRootCauseList = filteredAdjustmentRootCauseList; //.Skip(param.iDisplayStart).Take(param.iDisplayLength == 0 ? 10 : param.iDisplayLength).ToList();

            var result = displayedAdjustmentRootCauseList.Select(c => new
            {
                Id = c.Id,
                Name = c.Name,
                displayOrder = c.DisplayOrder,
                IsActive = c.IsActive,
            });
            return Json(new
            {
                param.sEcho,
                iTotalRecords = adjustmentRootCause.Count(),
                iTotalDisplayRecords = filteredAdjustmentRootCauseList.Count(),
                aaData = result,
            }, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        [CustomAuthorize(Module = "AdjustmentRootCauseManagement")]
        public JsonResult AllReorderAdjustmentRootCause(jQueryDataTableParamModel param)
        {
            var adjustmentRootCause = this._adjustmentRootCauseService.GetAllAdjustmentRootCause().Where(c => c.IsActive == true).AsQueryable();
            IQueryable<AdjustmentRootCause> filteredAdjustmentRootCauseList;
            if (!string.IsNullOrEmpty(param.sSearch))
            {
                filteredAdjustmentRootCauseList = adjustmentRootCause.Where(c => c.Name.ToLower().Contains(param.sSearch.ToLower())
                         );
            }
            else
            {
                filteredAdjustmentRootCauseList = adjustmentRootCause;//.Where(c => c.IsActive = true).AsQueryable();
            }

            var sortColumnIndex = Convert.ToInt32(Request["iSortCol_0"]);

            Expression<Func<AdjustmentRootCause, int>> orderingFunction = (c =>
                sortColumnIndex ==  1? c.DisplayOrder : c.DisplayOrder
                );

            var sortDirection = Request["sSortDir_0"];

            if (sortDirection == "asc")
            {
                filteredAdjustmentRootCauseList = filteredAdjustmentRootCauseList.OrderBy(orderingFunction).AsQueryable();
            }
            else
            {
                filteredAdjustmentRootCauseList = filteredAdjustmentRootCauseList.OrderByDescending(orderingFunction).AsQueryable();
            }


            var result = filteredAdjustmentRootCauseList.Select(c => new
            {
                Id = c.Id,
                Name = c.Name,
                displayOrder = c.DisplayOrder,
                IsActive = c.IsActive,
            });
            return Json(new
            {
                param.sEcho,
                iTotalRecords = adjustmentRootCause.Count(),
                iTotalDisplayRecords = filteredAdjustmentRootCauseList.Count(),
                aaData = result,
            }, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        [CustomAuthorize(Module = "AdjustmentRootCauseManagement")]
        public ActionResult Create()
        {
            AdjustmentRootCause obj = new AdjustmentRootCause();
            return View("Form", obj);
        }

        //[HttpGet]
        //[CustomAuthorize(Module = "TruckModel")]
        //public ActionResult Reorder()
        //{
        //    AdjustmentRootCause obj = new AdjustmentRootCause();
        //    return View("Reorder", obj);
        //}

        [HttpGet]
        [CustomAuthorize(Module = "AdjustmentRootCauseManagement")]
        public ActionResult Edit(Guid id)
        {
            var query = this._adjustmentRootCauseService.GetById(id);
            ViewBag.Title = "Edit Adjustment Root Cause";
            return View("Form", query);
        }

       
        [HttpPost]
        [CustomAuthorize(Module = "AdjustmentRootCauseManagement")]
        public JsonResult Save(AdjustmentRootCause model)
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
                    result = _adjustmentRootCauseService.Create(model);
                }
                else
                {
                    result = _adjustmentRootCauseService.Edit(model);
                }
                return Json(new { success = result.Output, message = result.Message }, JsonRequestBehavior.AllowGet);
            }
            catch(Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        [CustomAuthorize(Module = "AdjustmentRootCauseManagement")]
        public JsonResult UpdateReorder(string[] model)
        {
            var result = new ValidationDTO();
            try
            {
                result = _adjustmentRootCauseService.EditReorder(model);

                return Json(new { success = result.Output, message = result.Message }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }


        [CustomAuthorize(Module = "AdjustmentRootCauseManagement")]
        public JsonResult Delete(Guid Id)
        {
            try
            {
                var result = _adjustmentRootCauseService.Delete(Id);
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