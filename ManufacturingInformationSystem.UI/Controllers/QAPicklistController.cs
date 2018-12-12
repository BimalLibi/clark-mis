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
    public class QAPicklistController : Controller
    {
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IQAPicklistService _qaPicklistService;
        private readonly IPickListTypeService _pickListTypeService;
        private readonly ICommonService _commonService;
        //private readonly string qaPicklist; 

        public QAPicklistController(IAuthenticationHelper authenticationHelper,
            IQAPicklistService qaPicklistService,
            IPickListTypeService pickListTypeService,
            ICommonService commonService)
        {
            _authenticationHelper = authenticationHelper;
            _qaPicklistService = qaPicklistService;
            _pickListTypeService = pickListTypeService;
            _commonService = commonService;
        }

        
        // GET: /Truck Model/
        [CustomAuthorize(Module = "QAPicklistManagement")]
        public ActionResult Index()
        {
            var configurations = this._commonService.GetAllConfiguration();
            ViewBag.pickListTypes = new SelectList(this._pickListTypeService.GetAllCategory().ToList(), "Id", "Name");
            return View();
        }

        [HttpGet]
        [CustomAuthorize(Module = "QAPicklistManagement")]
        public JsonResult GetAllQAPicklist(jQueryDataTableParamModel param)
        {
            var qaPicklist = this._qaPicklistService.GetAllQAPicklist();
            IQueryable<QAPicklist> filteredQAPicklist;
            if (!string.IsNullOrEmpty(param.sSearch))
            {
                filteredQAPicklist = qaPicklist.Where(c => c.Name.ToLower().Contains(param.sSearch.ToLower()));
            }
            else
            {
                filteredQAPicklist = qaPicklist;
            }

            var sortColumnIndex = Convert.ToInt32(Request["iSortCol_0"]);

            Expression<Func<QAPicklist, string>> orderingFunction = (c => sortColumnIndex == 1 ? c.Name : c.Name);

            var sortDirection = Request["sSortDir_0"];

            if (sortDirection == "asc")
            {
                filteredQAPicklist = filteredQAPicklist.OrderBy(orderingFunction).AsQueryable();
            }
            else
            {
                filteredQAPicklist = filteredQAPicklist.OrderByDescending(orderingFunction).AsQueryable();
            }

            var displayedQAPicklist = filteredQAPicklist.Skip(param.iDisplayStart).Take(param.iDisplayLength == 0 ? 10 : param.iDisplayLength).ToList();

            var result = displayedQAPicklist.Select(c => new
            {
                Id = c.Id,
                Name = c.Name,
                PickListType = c.PicklistType.Name,
                displayOrder = c.DisplayOrder,
                IsActive = c.IsActive,
            });
            return Json(new
            {
                param.sEcho,
                iTotalRecords = qaPicklist.Count(),
                iTotalDisplayRecords = filteredQAPicklist.Count(),
                aaData = result,
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        [CustomAuthorize(Module = "QAPicklistManagement")]
        public JsonResult DdlFilter(Guid? id)
        { 
            IQueryable<QAPicklist> filteredQAPicklist;
            IQueryable<QAPicklist> qaPicklist;
            if (id != null) { 
                 qaPicklist = _qaPicklistService.GetAllQAPicklist().Where(c => c.PicklistTypeId == id);
                filteredQAPicklist = qaPicklist;
            }
            else
            {
                qaPicklist = _qaPicklistService.GetAllQAPicklist();
                filteredQAPicklist = qaPicklist;
            }          

            var sortColumnIndex = Convert.ToInt32(Request["iSortCol_0"]);

            Expression<Func<QAPicklist, int>> orderingFunction = (c => sortColumnIndex == 1 ? c.DisplayOrder : c.DisplayOrder);

            var sortDirection = Request["sSortDir_0"];

            if (sortDirection == "asc")
            {
                filteredQAPicklist = filteredQAPicklist.OrderBy(orderingFunction).AsQueryable();
            }
            else
            {
                filteredQAPicklist = filteredQAPicklist.OrderByDescending(orderingFunction).AsQueryable();
            }

            //var displayedQAPicklist = filteredQAPicklist.Skip(param.iDisplayStart).Take(param.iDisplayLength == 0 ? 10 : param.iDisplayLength).ToList();

            var result = filteredQAPicklist.Select(c => new
            {
                Id = c.Id,
                Name = c.Name,
                PickListType = c.PicklistType.Name,
                displayOrder = c.DisplayOrder,
                IsActive = c.IsActive,
            });

            return Json(new
            {
                //param.sEcho,
                iTotalRecords = qaPicklist.Count(),
                iTotalDisplayRecords = filteredQAPicklist.Count(),
                aaData = result,
            }, JsonRequestBehavior.AllowGet);
        }
                
        [HttpGet]
        [CustomAuthorize(Module = "TruckModel")]
        public JsonResult AllReorderQAPicklist(jQueryDataTableParamModel param)
        {
            var qaPicklist = this._qaPicklistService.GetAllQAPicklist().Where(c => c.IsActive == true).AsQueryable();
            IQueryable<QAPicklist> filteredQAPicklist;
            if (!string.IsNullOrEmpty(param.sSearch))
            {
                filteredQAPicklist = qaPicklist.Where(c => c.Name.ToLower().Contains(param.sSearch.ToLower()));
            }
            else
            {
                filteredQAPicklist = qaPicklist; //.Where(c => c.IsActive = true).AsQueryable();
            }

            var sortColumnIndex = Convert.ToInt32(Request["iSortCol_0"]);

            Expression<Func<QAPicklist, int>> orderingFunction = (c => sortColumnIndex == 1 ? c.DisplayOrder : c.DisplayOrder);


            var sortDirection = Request["sSortDir_0"];

            if (sortDirection == "asc")
            {
                filteredQAPicklist = filteredQAPicklist.OrderBy(orderingFunction).AsQueryable();
            }
            else
            {
                filteredQAPicklist = filteredQAPicklist.OrderByDescending(orderingFunction).AsQueryable();
            }


            var result = filteredQAPicklist.Select(c => new
            {
                Id = c.Id,
                Name = c.Name,
                displayOrder = c.DisplayOrder,
                PickListType = c.PicklistType.Name,
                IsActive = c.IsActive,
            });
            return Json(new
            {
                param.sEcho,
                iTotalRecords = qaPicklist.Count(),
                iTotalDisplayRecords = filteredQAPicklist.Count(),
                aaData = result,
            }, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        [CustomAuthorize(Module = "QAPicklistManagement")]
        public ActionResult Create()
        {
            QAPicklist obj = new QAPicklist();
            ViewBag.pickListTypes = new SelectList(_pickListTypeService.GetAllCategory().OrderBy(x => x.Name), "Id", "Name");
            return View("Form", obj);
        }

        [HttpGet]
        [CustomAuthorize(Module = "QAPicklistManagement")]
        public ActionResult Reorder()
        {
            QAPicklist obj = new QAPicklist();
            ViewBag.pickListTypes = new SelectList(this._pickListTypeService.GetAllCategory().ToList(), "Id", "Name");
            return View("Reorder", obj);
        }

        [HttpGet]
        [CustomAuthorize(Module = "QAPicklistManagement")]
        public ActionResult Edit(Guid id)
        {
            var query = this._qaPicklistService.GetById(id);
            ViewBag.Title = "Edit QA Picklist";
            ViewBag.pickListTypes = new SelectList(_pickListTypeService.GetAllCategory().OrderBy(x => x.Name), "Id", "Name");
            return View("Form", query);
        }


        [HttpPost]
        [CustomAuthorize(Module = "QAPicklistManagement")]
        public JsonResult Save(QAPicklist model)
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
                    result = _qaPicklistService.Create(model);
                }
                else
                {
                    result = _qaPicklistService.Edit(model);
                }
                return Json(new { success = result.Output, message = result.Message }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }



        // [HttpPost]
        [AcceptVerbs(HttpVerbs.Post)]
        [CustomAuthorize(Module = "QAPicklistManagement")]
        public JsonResult UpdateReorder(PickListItemsDTO model)
        {
            var result = new ValidationDTO();

            result = _qaPicklistService.EditReorder(model);

            return Json(new { success = result.Output, message = result.Message }, JsonRequestBehavior.AllowGet);

        }


        [CustomAuthorize(Module = "QAPicklistManagement")]
        public JsonResult Delete(Guid Id)
        {
            try
            {
                var result = _qaPicklistService.Delete(Id);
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