using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using ManufacturingInformationSystem.UI.Models;
using Repository.Pattern.Infrastructure.Core;
using Service.Pattern.Service.AndonStationBulb;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using System.Web.Mvc;

namespace ManufacturingInformationSystem.UI.Controllers
{
    [Authorize]
    public class AndOnStationBulbController : Controller
    {
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IAndOnStationBulbService _andOnStationBulbService;
        public AndOnStationBulbController(IAuthenticationHelper authenticationHelper,
                IAndOnStationBulbService andOnStationBulbService
            )
        {
            this._authenticationHelper = authenticationHelper;
            this._andOnStationBulbService = andOnStationBulbService;
        }
        //
        // GET: /AndOnStationBulb/
        public ActionResult Index()
        {
            return View();
        }
        public JsonResult GetAll(jQueryDataTableParamModel param)
        {
            var StationBulbData = _andOnStationBulbService.GetAll();
            IQueryable<AndOnStationBulbDTO> filteredStation;
            if (!string.IsNullOrEmpty(param.sSearch))
            {
                filteredStation = StationBulbData.Where(c => c.IP.ToLower().Contains(param.sSearch.ToLower()) ||
                             c.AndOnStationName.ToLower().Contains(param.sSearch.ToLower()) ||
                             c.BulbId.ToLower().Contains(param.sSearch.ToLower())
                         );
            }
            else
            {
                filteredStation = StationBulbData;
            }

            var sortColumnIndex = Convert.ToInt32(Request["iSortCol_0"]);

            Expression<Func<AndOnStationBulbDTO, string>> orderingFunction = (c =>
                sortColumnIndex == 1 ? c.IP : c.IP
                );

            var sortDirection = Request["sSortDir_0"];

            if (sortDirection == "asc")
            {
                filteredStation = filteredStation.OrderBy(orderingFunction).AsQueryable();
            }
            else
            {
                filteredStation = filteredStation.OrderByDescending(orderingFunction).AsQueryable();
            }

            var displayedTruckModelList = filteredStation.Skip(param.iDisplayStart).Take(param.iDisplayLength == 0 ? 10 : param.iDisplayLength).ToList();

            var result = displayedTruckModelList.Select(c => new
            {
                Id = c.Id,
                AndOnStationId = c.AndOnStationId,
                AndOnStationName=c.AndOnStationName,
                IP = c.IP,
                UserName = c.UserName,
                BulbId = c.BulbId,
                CreateDate = c.CreatedDate
            });
            
            return Json(new
            {
                param.sEcho,
                iTotalRecords = StationBulbData.Count(),
                iTotalDisplayRecords = filteredStation.Count(),
                aaData = result.ToList(),
            }, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult Create()
        {
            AndOnStationBulb obj = new AndOnStationBulb();
            var stationIds = _andOnStationBulbService.GetAllAndOnStationId();
            ViewBag.StaionIds = new SelectList(stationIds.OrderBy(x => x.Code), "Id", "Code");
            return View("Create", obj);
        }

        [HttpPost]
        public JsonResult Create(AndOnStationBulb model)
        {
            var result = new ValidationDTO();
            if (!ModelState.IsValid)
            {
                foreach (ModelState modelState in ViewData.ModelState.Values)
                {
                    foreach (ModelError error in modelState.Errors)
                    {
                        var err = error.ErrorMessage;
                    }
                }
                result.Message = "Please enter all the required(*) fields.";
                return Json(new { success = false, message = result.Message }, JsonRequestBehavior.AllowGet);
            }
            try
            {
                if (model.Id == Guid.Empty)
                {
                    result = _andOnStationBulbService.CreateAndOnStationBulb(model);
                }
                else
                {
                    result = this._andOnStationBulbService.UpdateAndOnStationBulb(model);
                }
                return Json(new { success = result.Output, message = result.Message }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult Delete(Guid id)
        {
            try
            {
                var result = _andOnStationBulbService.DeleteAndOnStationBulb(id);
                return Json(new { success = result.Output, message = result.Message }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpGet]
        public ActionResult Edit(Guid id)
        {
            var query = this._andOnStationBulbService.GetById(id);
            var stationIds = _andOnStationBulbService.GetAllAndOnStationId();
            ViewBag.StaionIds = new SelectList(stationIds.OrderBy(x => x.Code), "Id", "Code");
            return View("Create", query);
        }
        [HttpGet]
        public ActionResult LatestStatusOfBulb()
        {
            var query = this._andOnStationBulbService.GetBulbLatestStatus();
            //var stationIds = _andOnStationBulbService.GetAllAndOnStationId();
            //ViewBag.StaionIds = new SelectList(stationIds.OrderBy(x => x.Code), "Id", "Code");
            return View();
        }

    }
}