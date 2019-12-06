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
using Service.Pattern.Utilities;

namespace ManufacturingInformationSystem.UI.Controllers
{
    [Authorize]
    public class TruckModelController : Controller
    {
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly ITruckModelService _truckModelService;
        private readonly ITruckModelCategoryService _truckMCService;
        private readonly ICommonService _commonService;

        public TruckModelController(IAuthenticationHelper authenticationHelper,
            ITruckModelService truckModelService,
            ITruckModelCategoryService truckMCService,
            ICommonService commonService)
        {
            _authenticationHelper = authenticationHelper;
            _truckModelService = truckModelService;
            _truckMCService = truckMCService;
            _commonService = commonService;
        }
        //
        // GET: /Truck Model/
        [CustomAuthorize(Module = "TruckModel")]
        public ActionResult Index()
        {
            var configurations = this._commonService.GetAllConfiguration();
            ViewBag.HVLineOfflineDays = configurations.FirstOrDefault(x => x.KeySystemName.ToLower().Equals(AppConstants.HVLineOfflineDays.ToLower())).KeyValue;
            ViewBag.LVLineOfflineDays = configurations.FirstOrDefault(x => x.KeySystemName.ToLower().Equals(AppConstants.LVLineOfflineDays.ToLower())).KeyValue;
            ViewBag.CL3LineOfflineDays = configurations.FirstOrDefault(x => x.KeySystemName.ToLower().Equals(AppConstants.CL3LineOfflineDays.ToLower())).KeyValue;
            ViewBag.HVLineSubScheduleDays = configurations.FirstOrDefault(x => x.KeySystemName.ToLower().Equals(AppConstants.HVLineSubScheduleDays.ToLower())).KeyValue;
            ViewBag.LVLineSubScheduleDays = configurations.FirstOrDefault(x => x.KeySystemName.ToLower().Equals(AppConstants.LVLineSubScheduleDays.ToLower())).KeyValue;
            ViewBag.CL3LineSubScheduleDays = configurations.FirstOrDefault(x => x.KeySystemName.ToLower().Equals(AppConstants.CL3LineSubScheduleDays.ToLower())).KeyValue;
            return View();
        }

        [HttpGet]
        [CustomAuthorize(Module = "TruckModel")]
        public JsonResult GetAllTruckModels(jQueryDataTableParamModel param)
        {
            var truckmodel = this._truckModelService.GetAllTruckModel();
            IQueryable<TruckModel> filteredTruckModelList;
            if (!string.IsNullOrEmpty(param.sSearch))
            {
                filteredTruckModelList = truckmodel.Where(c => c.Name.ToLower().Contains(param.sSearch.ToLower()) ||
                             c.Caption.ToLower().Contains(param.sSearch.ToLower()) || c.TruckModelCategory.Caption.ToLower().Contains(param.sSearch.ToLower())
                         );
            }
            else
            {
                filteredTruckModelList = truckmodel;
            }

            var sortColumnIndex = Convert.ToInt32(Request["iSortCol_0"]);

            Expression<Func<TruckModel, string>> orderingFunction = (c =>
                sortColumnIndex == 1 ? c.Name : c.Name
                );

            var sortDirection = Request["sSortDir_0"];

            if (sortDirection == "asc")
            {
                filteredTruckModelList = filteredTruckModelList.OrderBy(orderingFunction).AsQueryable();
            }
            else
            {
                filteredTruckModelList = filteredTruckModelList.OrderByDescending(orderingFunction).AsQueryable();
            }

            var displayedTruckModelList = filteredTruckModelList.Skip(param.iDisplayStart).Take(param.iDisplayLength == 0 ? 10 : param.iDisplayLength).ToList();

            var result = displayedTruckModelList.Select(c => new
            {
                Id = c.Id,
                Name = c.Name,
                Caption = c.Caption,
                IsActive = c.IsActive,
                Category=c.TruckModelCategory.Caption
            });
            return Json(new
            {
                param.sEcho,
                iTotalRecords = truckmodel.Count(),
                iTotalDisplayRecords = filteredTruckModelList.Count(),
                aaData = result,
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        [CustomAuthorize(Module = "TruckModel")]
        public ActionResult Create()
        {
            TruckModel obj = new TruckModel();
            ViewBag.TruckModelCategory =new SelectList( _truckMCService.GetAllCategory().OrderBy(x=>x.Name),"Id","Caption");
            return View("Form", obj);
        }

        [HttpGet]
        [CustomAuthorize(Module = "TruckModel")]
        public ActionResult Edit(Guid id)
        {
            var query = this._truckModelService.GetById(id);
            ViewBag.TruckModelCategory = new SelectList(_truckMCService.GetAllCategory().OrderBy(x => x.Name), "Id", "Caption");
            ViewBag.Title = "Edit Truck Model";
            return View("Form", query);
        }

        [HttpPost]
        [CustomAuthorize(Module = "TruckModel")]
        public JsonResult Save(TruckModel model)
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
                    result = _truckModelService.Create(model);
                }
                else
                {
                    result = _truckModelService.Edit(model);
                }
                return Json(new { success = result.Output, message = result.Message }, JsonRequestBehavior.AllowGet);
            }
            catch(Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [CustomAuthorize(Module = "TruckModel")]
        public JsonResult Delete(Guid Id)
        {
            try
            {
                var result = _truckModelService.Delete(Id);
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

        [HttpPost]
        [CustomAuthorize(Module = "NumberofDaysConfiguration")]
        public JsonResult UpdateConfigSubScheduleNumberOfDays(string keySystemName, int day)
        {
            if (ManufacturingInformationSystem.UI.CustomAttribute.CheckAuthorityUtility.CheckAuthority("NumberofDaysConfiguration"))
            {
                var data = _commonService.UpdateConfigSubScheduleDays(keySystemName, day);

                return Json(new { success = data.Output, message = data.Message }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { success = false, message = "You are not authorized to change the configuration days." }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}