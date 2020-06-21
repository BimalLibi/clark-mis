using Service.Pattern.Service;
using Service.Pattern.Service.ProductionStatusBoard;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ManufacturingInformationSystem.UI.Controllers
{
    public class ProductionStatusBoardController : Controller
    {
        private readonly ITaktTimeService _taktTimeService;
        private readonly IProductionStatusBoardService _productionStatusBoardService;
        public ProductionStatusBoardController(
            ITaktTimeService taktTimeService,
            IProductionStatusBoardService productionStatusBoardService
            )
        {
            _taktTimeService = taktTimeService;
            _productionStatusBoardService = productionStatusBoardService;
        }

        [Route("PSB")]
        [Route("ProductionStatusBoard")]
        [Route("ProductionStatusBoard/index")]
        public ActionResult Index(string line, int pauseRefresh = 0, int showBack = 0)
        {
            if (line != "hvline" && line != "lvline")
            {
                ViewBag.Message = "Invalid Request.";
                return View();
            }
            else
            {
                ViewBag.Line = line;
                ViewBag.PauseRefresh = pauseRefresh;
                ViewBag.ShowBack = showBack;
                ViewBag.TodayDate = DateTime.Today.ToString("MMM dd");
                return View();
            }
        }
        public JsonResult GetTaktTimeMTHTarget()
        {
            var result = _productionStatusBoardService.TaktTimeMTHTarget();
            return Json(new
            {
                success = true,
                data = new
                {
                    hvline = result.HVLineData,
                    lvline = result.LVLineData
                },
                Message = ""
            }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetTaktTimeYesterday()
        {
            
            var result = _productionStatusBoardService.TaktTimeYesterday();
            return Json(new
            {
                success = true,
                data = new
                {
                    hvline = result.HVLineData,
                    lvline = result.LVLineData
                },
                Message = ""
            }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetTaktTimeAverageMtd()
        {
            var result = _productionStatusBoardService.TaktTimeAverageMtd();
            return Json(new
            {
                success = true,
                data = new
                {
                    hvline = result.HVLineData,
                    lvline = result.LVLineData
                },
                Message = ""
            }, JsonRequestBehavior.AllowGet);
        }


        public JsonResult GetThisMonthGoal()
        {
            var result = _productionStatusBoardService.ThisMonthGoal();
            return Json(new
            {
                success = true,
                data = new
                {
                    hvline = result.HVLineData,
                    lvline = result.LVLineData
                },
                Message = ""
            }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetThisMonthProductionRate()
        {
            var result = _productionStatusBoardService.GetThisMonthProductionRate();
            return Json(new
            {
                success = true,
                data = new
                {
                    hvline = result.HVLineData,
                    lvline = result.LVLineData
                },
                Message = ""
            }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetThisMonthRunRate()
        {
            var result = _productionStatusBoardService.ThisMonthRunRate();
            return Json(new
            {
                success = true,
                data = new
                {
                    hvline = result.HVLineData,
                    lvline = result.LVLineData
                },
                Message = ""
            }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetThisMonthMTDActual()
        {
            var result = _productionStatusBoardService.ThisMonthMTDActual();
            return Json(new
            {
                success = true,
                data = new
                {
                    hvline = result.HVLineData,
                    lvline = result.LVLineData
                },
                Message = ""
            }, JsonRequestBehavior.AllowGet);
        }



        public JsonResult GetLineStopDailyGoal()
        {
            var result = _productionStatusBoardService.LineStopDailyGoal();
            return Json(new
            {
                success = true,
                data = new
                {
                    hvline = result.HVLineData,
                    lvline = result.LVLineData
                },
                Message = ""
            }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetLineStopYesterday()
        {
            var result = _productionStatusBoardService.LineStopYesterday();
            return Json(new
            {
                success = true,
                data = new
                {
                    hvline = result.HVLineData,
                    lvline = result.LVLineData
                },
                Message = ""
            }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetLineStopAveMTD()
        {
            var result = _productionStatusBoardService.LineStopAveMTD();
            return Json(new
            {
                success = true,
                data = new
                {
                    hvline = result.HVLineData,
                    lvline = result.LVLineData
                },
                Message = ""
            }, JsonRequestBehavior.AllowGet);
        }
    }
}