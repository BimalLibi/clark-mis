using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using ManufacturingInformationSystem.UI.CustomAttribute;
using ManufacturingInformationSystem.UI.Models;
using Repository.Pattern.Infrastructure.Core;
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
    public class AndOnController : Controller
    {
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IAndOnService _andOnService;

        public AndOnController(IAuthenticationHelper authenticationHelper,
            IAndOnService andOnService)
        {
            _authenticationHelper = authenticationHelper;
            _andOnService = andOnService;
        }




        public JsonResult GetLocationMap(jQueryDataTableParamModel param)
        {
            var station = this._andOnService.GetAllAndOnStation().ToList();
            //IQueryable<Station> filteredStation;
           
            //var sortColumnIndex = Convert.ToInt32(Request["iSortCol_0"]);

            //Expression<Func<Station, string>> orderingFunction = (c =>
            //    sortColumnIndex == 1 ? c.Name : c.Name
            //    );

            //var sortDirection = Request["sSortDir_0"];

            //if (sortDirection == "asc")
            //{
            //    filteredStation = filteredStation.OrderBy(orderingFunction).AsQueryable();
            //}
            //else
            //{
            //    filteredStation = filteredStation.OrderByDescending(orderingFunction).AsQueryable();
            //}

            //var displayedTruckModelList = filteredStation.Skip(param.iDisplayStart).Take(param.iDisplayLength == 0 ? 10 : param.iDisplayLength).ToList();

            //var result = displayedTruckModelList.Select(c => new
            //{
            //    Id = c.Id,
            //    Name = c.Name,
            //    Caption = c.Caption,
            //    IsActive = c.IsActive,
            //    Barcode = c.BarCode,
            //    MainStation = c.ProcessingStage.Caption
            //});
            return Json(new
            {
                param.sEcho,
                iTotalRecords = station.Count(),
                iTotalDisplayRecords = station.Count(),
                aaData = station.ToList(),
            }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetCategoryAndColor()
        {
            return View("AndOnIssueLevelChangeView");
        }

        public ActionResult AndOnLocationMap()
        {
            return View("");
        }
    }
}