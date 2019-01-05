using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using ManufacturingInformationSystem.UI.CustomAttribute;
using ManufacturingInformationSystem.UI.Models;
using Repository.Pattern.Infrastructure.Core;
using ManufacturingInformationSystem.Data;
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
    public class TruckFamilyQuestionSetManagementController : Controller
    {
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly ITruckFamilyQuestionSetManagementService _truckFamilyQuestionSetManagementService;
        private readonly IProcessingStageService _processingStageService;
        private readonly ITruckFamilyService _truckFamilyService;

        public TruckFamilyQuestionSetManagementController(IAuthenticationHelper authenticationHelper,
            ITruckFamilyQuestionSetManagementService truckFamilyQuestionSetManagementService,
            IProcessingStageService processingStageService,
            ITruckFamilyService truckFamilyService)
        {
            _authenticationHelper = authenticationHelper;
            _truckFamilyQuestionSetManagementService = truckFamilyQuestionSetManagementService;
            _processingStageService = processingStageService;
            this._truckFamilyService = truckFamilyService;
        }
        //
        // GET: /Station/
        [CustomAuthorize(Module = "QAQuestionManagement")]
        public ActionResult Index()
        {
            ViewBag.Title = "Truck Family Question Set Management";
            return View();
        }

        [HttpGet]
        [CustomAuthorize(Module = "QAQuestionManagement")]
        public JsonResult GetAllTruckFamily(jQueryDataTableParamModel param)
        {
            //var truckFamily = this._truckFamilyQuestionSetManagementService.GetAllTruckFamily().ToList();
            var truckFamily = this._truckFamilyQuestionSetManagementService.GetAllTruckFamily();

             IQueryable<TruckFamilyQuestionSetDTO> filteredFamily;
            if (!string.IsNullOrEmpty(param.sSearch))
            { 
                filteredFamily = truckFamily.Where(c => c.TruckFamily.ToLower().Contains(param.sSearch.ToLower())).AsQueryable();
            }
            else
            {
                filteredFamily= truckFamily.AsQueryable();
            }

            var sortColumnIndex = Convert.ToInt32(Request["iSortCol_0"]);

            Expression<Func<TruckFamilyQuestionSetDTO, string>> orderingFunction = (c =>
                sortColumnIndex == 1 ? c.TruckFamily : c.TruckFamily);

            var sortDirection = Request["sSortDir_0"];

            if (sortDirection == "asc")
            {
               filteredFamily = filteredFamily.OrderBy(orderingFunction).AsQueryable();
            }
            else
            {
               filteredFamily = filteredFamily.OrderByDescending(orderingFunction).AsQueryable();
            }

            var displayedTruckModelList = filteredFamily; //.Skip(param.iDisplayStart).Take(param.iDisplayLength == 0 ? 10 : param.iDisplayLength).ToList();

            var result = displayedTruckModelList.Select(c => new
            {
                TruckFamily=  c.TruckFamily,
                Quality1=c.Quality1,
                Quality2=c.Quality2
                
            });
            return Json(new
            {
                param.sEcho,
                //iTotalRecords = truckFamily.Count(),
                iTotalDisplayRecords = filteredFamily.Count(),
                aaData = result.ToList(),
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        [CustomAuthorize(Module = "QAQuestionManagement")]
        public ActionResult Create()
        {
            TruckFamilyQuestionSetDTO obj = new TruckFamilyQuestionSetDTO();
            ViewBag.TruckFamiliesSelectList = new SelectList(this._truckFamilyService.GetTruckFamily().Select(c=> new {
                Name = c
            }), "Name", "Name");
            return View("Form", obj);
        }

        [HttpGet]
        [CustomAuthorize(Module = "QAQuestionManagement")]
        public ActionResult Edit(Guid Quality1Id, Guid Quality2Id)
        {
            var query = this._truckFamilyQuestionSetManagementService.GetById(Quality1Id, Quality2Id);
            ViewBag.TruckFamiliesSelectList = new SelectList(this._truckFamilyService.GetTruckFamily().Select(c => new {
                Name = c
            }), "Name", "Name");
            return View("Form", query);
        }

        [HttpPost]
        [CustomAuthorize(Module = "QAQuestionManagement")]
        public JsonResult Save(TruckFamilyQuestionSetDTO model)
        {
            var result = new ValidationDTO();
            if (!ModelState.IsValid)
            {
               
                result.Message = "Please enter all the required(*) fields.";
                return Json(new { success = false, message = result.Message }, JsonRequestBehavior.AllowGet);
            }
            try
            {
                if (model.Quality1 == Guid.Empty)
                {
                    result = _truckFamilyQuestionSetManagementService.Create(model);
                }
                else
                {
                    result = _truckFamilyQuestionSetManagementService.Edit(model);
                }
                return Json(new { success = result.Output, message = result.Message }, JsonRequestBehavior.AllowGet);
            }
            catch(Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [CustomAuthorize(Module = "QAQuestionManagement")]
        public JsonResult Delete(Guid Id)
        {
            try
            {
                var result = _truckFamilyQuestionSetManagementService.Delete(Id);
                return Json(new { success = result.Output, message = result.Message }, JsonRequestBehavior.AllowGet);
            }
            catch(Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
	}
}