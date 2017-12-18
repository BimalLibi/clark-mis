using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using ManufacturingInformationSystem.UI.CustomAttribute;
using ManufacturingInformationSystem.UI.Models;
using Repository.Pattern.Infrastructure.Core;
using Service.Pattern.Service;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using System.Web.Mvc;

namespace ManufacturingInformationSystem.UI.Controllers
{
    [Authorize]
    public class AndonReportController : Controller
    {
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IAndonReportService _andOnReportService;
        private readonly ICommonService _commonService;

        public AndonReportController(IAuthenticationHelper authenticationHelper,
            IAndonReportService andOnReportService, ICommonService commonService)
        {
            _authenticationHelper = authenticationHelper;
            _andOnReportService = andOnReportService;
            _commonService = commonService;
        }
        
        public ActionResult Index()
        {
            var issueLevel = _commonService.GetAllAndOnColor().Where(q => q.IssueLevelOrder != 1).OrderBy(q => q.IssueLevelName).ToList();
            ViewBag.IssueLevel = new SelectList(issueLevel, "Id", "IssueLevelName");
            return View(issueLevel);
        }

        [HttpGet]
        public ActionResult GetAllReportData(DateTime startDate, DateTime endDate, Guid? issueLevelId)
        {
            var result = _andOnReportService.GetAllAndOnStationReport(startDate, endDate, issueLevelId);
            result.CategoryList = _commonService.GetAllAndOnCategories().ToList();

            return View("ReportData",result);
        }

        //[HttpGet]
        //public ActionResult ExportToPdf(string ECONumber, string ECRNumber, string DateType, string FromDate,
        //    string ToDate, string Keyword, string Models, string Requestor, string ECRType, string Engineer, string ECRStatus)
        //{


        //    ECRReportSearchDTO data = new ECRReportSearchDTO();
        //    if (ECONumber != null && ECONumber != "")
        //    {
        //        data.ECONumber = Int32.Parse(ECONumber);
        //    }
        //    if (ECRNumber != null && ECRNumber != "")
        //    {
        //        data.ECRNumber = Int32.Parse(ECRNumber);
        //    }
        //    data.DateType = DateType;
        //    if (FromDate != null && FromDate != "")
        //    {
        //        data.FromDate = DateTime.Parse(FromDate);
        //    }
        //    if (ToDate != null && ToDate != "")
        //    {
        //        data.ToDate = DateTime.Parse(ToDate);
        //    }
        //    data.Keyword = Keyword;
        //    data.Models = new List<string>();
        //    if (Models != "null")
        //    {

        //        var result = Models.Split(',').ToList();
        //        if (result.Count > 0)
        //        {
        //            foreach (var item in result)
        //            {
        //                var modelData = Regex.Replace(item, @"[^\w\.@-]", "",
        //                                    RegexOptions.None, TimeSpan.FromSeconds(1.5)).ToString();
        //                data.Models.Add(modelData);
        //            }
        //        }
        //    }
        //    data.RequestorList = new List<string>();
        //    if (Requestor != "null" && Requestor != null)
        //    {
        //        var result = Requestor.Split(',').ToList();
        //        if (result.Count > 0)
        //        {
        //            foreach (var item in result)
        //            {
        //                var requestorData = Regex.Replace(item, @"[^\w\.@-]", "",
        //                                     RegexOptions.None, TimeSpan.FromSeconds(1.5)).ToString();
        //                data.RequestorList.Add(requestorData);
        //            }
        //        }
        //    }
        //    data.ECRTypeList = new List<string>();
        //    if (ECRType != "null")
        //    {
        //        var result = ECRType.Split(',').ToList();
        //        if (result.Count > 0)
        //        {
        //            foreach (var item in result)
        //            {
        //                var ecrData = Regex.Replace(item, @"[^\w\.@-]", "",
        //                                    RegexOptions.None, TimeSpan.FromSeconds(1.5)).ToString();
        //                data.ECRTypeList.Add(ecrData);
        //            }
        //        }
        //    }
        //    data.ECRStatusList = new List<string>();
        //    if (ECRStatus != "null")
        //    {
        //        var result = ECRStatus.Split(',').ToList();
        //        if (result.Count > 0)
        //        {
        //            foreach (var item in result)
        //            {
        //                var ecrData = Regex.Replace(item, @"[^\w\.@-]", "",
        //                                    RegexOptions.None, TimeSpan.FromSeconds(1.5)).ToString();
        //                data.ECRStatusList.Add(ecrData);
        //            }
        //        }
        //    }

        //    data.Engineer = new List<string>();
        //    if (Engineer != "null")
        //    {
        //        var result = Engineer.Split(',').ToList();
        //        if (result.Count > 0)
        //        {
        //            foreach (var item in result)
        //            {
        //                var engineerData = Regex.Replace(item, @"[^\w\.@-]", "",
        //                                    RegexOptions.None, TimeSpan.FromSeconds(1.5)).ToString();
        //                data.Engineer.Add(engineerData);
        //            }
        //        }
        //    }
        //    List<ECRReportByModelDTO> objECRReportList = new List<ECRReportByModelDTO>();
        //    var jsondata = new JavaScriptSerializer().Serialize(data);
        //    var rotativaOptions = new Rotativa.Core.DriverOptions() { PageOrientation = Orientation.Landscape };
        //    return new Rotativa.MVC.ActionAsPdf("ECRReportExportToPdf", new { jsondata = jsondata })
        //    {
        //        FileName = "ECRReportbyModels.pdf",
        //        RotativaOptions = rotativaOptions
        //    };

        //}

        //[AllowAnonymous]
        //public ActionResult ECRReportExportToPdf(string jsondata)
        //{
        //    ECRReportSearchDTO model = new ECRReportSearchDTO();
        //    if (!string.IsNullOrEmpty(jsondata))
        //    {
        //        model = new JavaScriptSerializer().Deserialize<ECRReportSearchDTO>(jsondata);
        //    }
        //    var ecrReportModel = this._ECRReportService.GetAllECRByModel(model).ToList();
        //    var result = ecrReportModel.Select(c => new ECRReportByModelDTO
        //    {
        //        Requestor = c.Requestor == null ? "" : c.Requestor,
        //        SubmittedDate = c.SubmittedDate,//.ToString() == "1/1/1900 12:00:00 AM" ? DateTime.Now : c.SubmittedDate,
        //        ECRNumber = c.ECRNumber == null ? 0 : c.ECRNumber,
        //        ECRType = c.ECRType == null ? "" : c.ECRType,
        //        Status = c.Status == null ? "" : c.Status,
        //        Model = c.Model == null ? "" : c.Model,
        //        Description = c.Description == null ? "" : c.Description,
        //        DateAcceptedOrRejected = c.DateAcceptedOrRejected,//.ToString() == "1/1/1900 12:00:00 AM" ? "" : c.DateAcceptedOrRejected.ToString(),
        //        EngineeringManager = c.EngineeringManager == null ? "" : c.EngineeringManager,
        //        AssignedEngineer = c.AssignedEngineer == null ? "" : c.AssignedEngineer,
        //        DateAssigned = c.DateAssigned,
        //        ECO = c.ECO == null ? 0 : c.ECO,
        //        EngineerComments = c.EngineerComments == null ? "" : c.EngineerComments
        //    }).ToList();
        //    return View(result);
        //}

        //#region excel export
        //public JsonResult ExportECRReport(ECRReportSearchDTO data)
        //{
        //    try
        //    {
        //        var userId = this._authenticationHelper.LoggedInUserID;
        //        var uniqueFileName = "ECRReport_ByModel_" + DateTime.Now.ToString("yyyyMMdd");
        //        var fileName = uniqueFileName + ".xlsx";
        //        var folderName = ConfigurationManager.AppSettings["ECRReport"] + "/" + userId;

        //        var obj = this._ECRReportService.GetAllECRByModel(data).ToList();
        //        var allData = obj.Select(c => new ECRReportByModelDTO
        //        {
        //            Requestor = c.Requestor,
        //            SubmittedDate = c.SubmittedDate,
        //            ECRNumber = c.ECRNumber,
        //            ECRType = c.ECRType,
        //            Status = c.Status,
        //            Model = c.Model,
        //            Description = c.Description,
        //            DateAcceptedOrRejected = c.DateAcceptedOrRejected,
        //            EngineeringManager = c.EngineeringManager,
        //            AssignedEngineer = c.AssignedEngineer,
        //            DateAssigned = c.DateAssigned,
        //            ECO = c.ECO,
        //            EngineerComments = c.EngineerComments
        //        }).OrderByDescending(x => x.ECRNumber).ToList();
        //        if (allData.Any())
        //        {
        //            var file = Export(allData, folderName, fileName);
        //            return Json(new { success = true, folderName = folderName, savedFileName = file }, JsonRequestBehavior.AllowGet);
        //        }
        //        return Json(new { success = false, status = "503" }, JsonRequestBehavior.AllowGet);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, status = "500" }, JsonRequestBehavior.AllowGet);
        //    }
        //}

        //private string Export(List<ECRReportByModelDTO> allData, string folderName, string fileName)
        //{
        //    var file = "";
        //    var path = Server.MapPath("~/Resource/" + folderName);
        //    string fileSource = Path.Combine(Server.MapPath("~/Resource/" + folderName), fileName);
        //    bool isExists = Directory.Exists(path);
        //    if (!isExists)
        //    {
        //        Directory.CreateDirectory(path);
        //    }

        //    if (System.IO.File.Exists(fileSource))
        //    {
        //        //var directory = new DirectoryInfo(Server.MapPath("~/Resource/" + folderName));
        //        //var myFile = (from f in directory.GetFiles()
        //        //              orderby f.LastWriteTime descending
        //        //              select f).First();

        //        //var arrFileCount = myFile.ToString().Split('_');
        //        //int count = 1;

        //        //var arrFile = myFile.ToString().Split('.');
        //        //file = arrFile[0];

        //        //if (arrFileCount.Count() > 2)
        //        //{
        //        //    file = arrFileCount[0] + "_" + arrFileCount[1];
        //        //    var countNumber = arrFileCount[2].Split('.');
        //        //    count = Int32.Parse(countNumber[0]);
        //        //    count += 1;
        //        //}
        //        //file = file + "_" + count;
        //        //fileSource = Path.Combine(Server.MapPath("~/Resource/" + folderName), file + "." + arrFile[1]);
        //        //System.IO.File.Delete(fileSource);
        //        var fileNameonly = fileName.Split('.')[0];
        //        file = String.Format("{0}_{1}", fileNameonly, DateTime.Now.Ticks);
        //        fileSource = Path.Combine(Server.MapPath("~/Resource/" + folderName), file + ".xlsx");
        //        //System.IO.File.Delete(fileSource);
        //    }
        //    else
        //    {
        //        file = String.Format("{0}_{1}", fileName.Split('.')[0], DateTime.Now.Ticks);
        //        fileSource = Path.Combine(Server.MapPath("~/Resource/" + folderName), file + ".xlsx");
        //        // file = fileName.Split('.')[0];
        //    }

        //    using (
        //        SpreadsheetDocument document = SpreadsheetDocument.Create(fileSource,
        //            SpreadsheetDocumentType.Workbook))
        //    {
        //        WorkbookPart workbookPart = document.AddWorkbookPart();
        //        workbookPart.Workbook = new Workbook();

        //        WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
        //        worksheetPart.Worksheet = new Worksheet();

        //        Sheets sheets = workbookPart.Workbook.AppendChild(new Sheets());

        //        Sheet sheet = new Sheet()
        //        {
        //            Id = workbookPart.GetIdOfPart(worksheetPart),
        //            SheetId = 1,
        //            Name = "Sheet1"
        //        };

        //        sheets.Append(sheet);
        //        workbookPart.Workbook.Save();
        //        SheetData sheetData = worksheetPart.Worksheet.AppendChild(new SheetData());

        //        // Constructing header
        //        var header = GetHeader();
        //        sheetData.AppendChild(header);
        //        InsertDataToExcel(allData, sheetData, worksheetPart);

        //    }         //  return File(fileSource, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        //    return file;
        //}
        //public FileResult DownLoadExcel(string savedFileName, string folderName)
        //{
        //    var _fileName = savedFileName + ".xlsx";
        //    //var folderName = ConfigurationManager.AppSettings["FilterReport"];
        //    string fileSource = Path.Combine(Server.MapPath("~/Resource/" + folderName), _fileName);
        //    return File(fileSource, "application/vnd.ms-excel", savedFileName.Split('_')[0] + ".xlsx");
        //}

        //private Cell ConstructCell(string value, CellValues dataType)
        //{
        //    return new Cell()
        //    {
        //        CellValue = new CellValue(value),
        //        DataType = new EnumValue<CellValues>(dataType)
        //    };
        //}
        //private Row GetHeader()
        //{
        //    //var _list = new ArrayList();
        //    // Constructing header
        //    Row row = new Row();

        //    row.Append(
        //    ConstructCell("Requestor", CellValues.String),
        //    ConstructCell("Submitted Date", CellValues.String),
        //    ConstructCell("ECR #", CellValues.String),
        //    ConstructCell("ECR Type", CellValues.String),
        //    ConstructCell("Status", CellValues.String),
        //    ConstructCell("Model", CellValues.String),
        //    ConstructCell("Description", CellValues.String),
        //    ConstructCell("Date Accepted/Rejected", CellValues.String),
        //    ConstructCell("Engineering Manager", CellValues.String),
        //    ConstructCell("Assigned Engineer", CellValues.String),
        //    ConstructCell("Date Assigned", CellValues.String),
        //    ConstructCell("ECO", CellValues.String),
        //    ConstructCell("Engineer Comments", CellValues.String));

        //    return row;
        //}

        //private void InsertDataToExcel(List<ECRReportByModelDTO> allData, SheetData sheetData, WorksheetPart worksheetPart)
        //{
        //    var row = new Row();
        //    // Inserting
        //    foreach (var x in allData)
        //    {
        //        if (x != null)
        //        {
        //            row = new Row();
        //            row.Append(
        //                ConstructCell(x.Requestor == null ? String.Empty : x.Requestor.ToString(), CellValues.String),
        //                ConstructCell(!x.SubmittedDate.HasValue ? String.Empty : x.SubmittedDate.Value.ToApplicationDateString(), CellValues.String),
        //                ConstructCell(x.ECRNumber.ToString(), CellValues.String),
        //                ConstructCell(x.ECRType == null ? String.Empty : x.ECRType.ToString(), CellValues.String),
        //                ConstructCell(x.Status == null ? String.Empty : x.Status.ToString(), CellValues.String),
        //                ConstructCell(x.Model == null ? String.Empty : x.Model.ToString(), CellValues.String),
        //                ConstructCell(x.Description == null ? String.Empty : x.Description.ToString(), CellValues.String),
        //                ConstructCell(!x.DateAcceptedOrRejected.HasValue ? "" : x.DateAcceptedOrRejected.Value.ToApplicationDateString(), CellValues.String),
        //                ConstructCell(x.EngineeringManager == null ? String.Empty : x.EngineeringManager.ToString(), CellValues.String),
        //                ConstructCell(x.AssignedEngineer == null ? String.Empty : x.AssignedEngineer.ToString(), CellValues.String),
        //                ConstructCell(!x.DateAssigned.HasValue ? "" : x.DateAssigned.Value.ToApplicationDateString(), CellValues.String),
        //                ConstructCell(x.ECO == null ? String.Empty : x.ECO.ToString(), CellValues.String),
        //                ConstructCell(x.EngineerComments == null ? String.Empty : x.EngineerComments.ToString(), CellValues.String));


        //            sheetData.AppendChild(row);
        //        }
        //    }
        //    worksheetPart.Worksheet.Save();
        //}

        //#endregion
        
    }
}