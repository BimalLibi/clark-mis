using ManufacturingInformationSystem.UI.Models;
using Repository.Pattern.Infrastructure.Core;
using Service.Pattern.Service;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;

namespace ManufacturingInformationSystem.UI.Controllers
{
    public class EngineerProcessSheetSnapShotController : Controller
    {
        private readonly IAuthenticationHelper _authenticationHelper;
        private readonly IEngineerProjectSheetDetailService _engineerProjectSheetDetailService;
        private readonly IProjectSheetService _projectSheetService;
        private readonly ITruckModelService _truckModelService;
        private readonly IStationService _stationService;
        private readonly ICommonService _commonService;
        private readonly IProjectSheetStationScanLogService _projectSheetStationScanLogService;
        private readonly IProjectSheetScheduleService _projectSheetScheduleService;
        private readonly IProcessingStageService _processStageService;
        private readonly ITruckModelCategoryService _truckModelCategoryService;
        public EngineerProcessSheetSnapShotController(IAuthenticationHelper authenticationHelper,
            IEngineerProjectSheetDetailService engineerProjectSheetDetailService,
            IProjectSheetService projectSheetService,
            ITruckModelService truckModelService,
            IStationService stationService,
            ICommonService commonService,
            IProjectSheetStationScanLogService projectSheetStationScanLogService,
            IProjectSheetScheduleService projectSheetScheduleService,
            IProcessingStageService processStageService,
            ITruckModelCategoryService truckModelCategoryService)
        {
            _authenticationHelper = authenticationHelper;
            _engineerProjectSheetDetailService = engineerProjectSheetDetailService;
            _projectSheetService = projectSheetService;
            _truckModelService = truckModelService;
            _stationService = stationService;
            _commonService = commonService;
            _projectSheetStationScanLogService = projectSheetStationScanLogService;
            _projectSheetScheduleService = projectSheetScheduleService;
            _processStageService = processStageService;
            _truckModelCategoryService = truckModelCategoryService;
        }
        //
        // GET: /EngineerProcessSheetSnapShot/
        public static List<DirectoryBrowsingModel> filesAndFoldersList = new List<DirectoryBrowsingModel>();
        public ActionResult Index(string pageName)
        {
            var isScanPageButtonAvailable = false;
            if (!string.IsNullOrEmpty(pageName) && pageName.ToLower().Trim() == "scan")
            {
                isScanPageButtonAvailable = true;
            }
            ViewBag.ScanButtonAvailable = isScanPageButtonAvailable;
            return View();
        }
        public ActionResult GetVariantOptionsByProjectSheet(string projectSheetId)
        {
            var data = _engineerProjectSheetDetailService.GetRelevantVariantOptionByProjectSheet(projectSheetId);
            return View("_VariantOptions", data);
        }
        public ActionResult GetCBOMByProjectSheet(string projectSheetId)
        {
            var data = _engineerProjectSheetDetailService.GetRelevantCBOMByProjectSheet(projectSheetId);
            return View("_CBOM", data);
        }
        public ActionResult GetPickListByProjectSheet(string projectSheetId)
        {
            var data = _engineerProjectSheetDetailService.GetRelevantPickListByProjectSheet(projectSheetId);
            return View("_PickList", data);
        }
        public JsonResult GetTruckFamilyName(string projectSheetId)
        {
            var truckFamilyName = _projectSheetService.GetAllProjectSheet().Where(q => q.ProjectNumber == projectSheetId).Select(x => x.TruckModel.Caption).FirstOrDefault().Trim();
            return Json(new { data = truckFamilyName }, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public ActionResult Detail(string projectNumber)
        {
            //var projectSheetStationScanLog = this._projectSheetStationScanLogService.GetByProjectId(id);
            List<dynamic> SoldFs = new List<dynamic>();
            SoldFs.Add(new
            {
                Text = "SOLD",
                Value = "SOLD"
            });
            SoldFs.Add(new
            {
                Text = "FS",
                Value = "FS"
            });

            ViewBag.SoldFs = new SelectList(SoldFs, "Text", "Value");
            ViewBag.TruckModelList = new SelectList(this._truckModelService.GetAllTruckModel().ToList(), "Id", "Caption");
            ViewBag.StationList = new SelectList(this._stationService.GetAllStation().ToList(), "Id", "Caption");
            ViewBag.ProductionOrdersStation = new SelectList(this._commonService.GetAllProductionOrderStatus().ToList(), "Id", "Caption");
            ViewBag.JobCard = new SelectList(this._commonService.GetAllJobCard().ToList(), "Id", "Caption");
            //ViewBag.CommentReasonList = new SelectList(this._commonService.GetAllReason().ToList(), "Id", "Caption");

            var id = _projectSheetService.GetAllProjectSheet().Where(q => q.ProjectNumber == projectNumber).Select(x => x.Id).FirstOrDefault();

            ViewBag.IsPlannedDateEditable = _projectSheetStationScanLogService.GetAllProjectSheetStationScanLog().Where(x => x.ProjectSheetId == id).Any() ? false : true;
            //ViewBag.ScanLogsAndComment = projectSheetStationScanLog;
            var _projectSheet = _projectSheetService.GetById(id);
            var scheduledDate = _projectSheetScheduleService.GetAllProjectSheetSchedule().Where(q => q.ProjectSheetId == _projectSheet.Id).Select(x => x.ScheduledDate == null ? "" : x.ScheduledDate.ToString()).FirstOrDefault();
            ViewBag.ScheduleDate = scheduledDate == null ? string.Empty : DateTime.Parse(scheduledDate).ToString("MM/dd/yyyy");
            return View("_Detail", _projectSheet);
        }

        public ActionResult ScanLogsAndComment(Guid projectSheetId)
        {
            var projectSheetStationScanLog = this._projectSheetStationScanLogService.GetByProjectId(projectSheetId);

            ViewBag.CommentReasonList = new SelectList(this._commonService.GetAllReason().ToList(), "Id", "Caption");
            ViewBag.ScanLogsAndComment = projectSheetStationScanLog;

            return View("_ScanLogsAndComment");
        }

        public ActionResult GetSupportListByProjectSheet(string projectSheetId)
        {
            var filesAndFoldersList = new List<DirectoryBrowsingModel>();
            var truckFamilyName = _projectSheetService.GetAllProjectSheet().Where(q => q.ProjectNumber == projectSheetId).Select(x => x.TruckModel.TruckFamilyName).FirstOrDefault().Trim();
            var ecrdirectoryFilesList = GetDirectoryInfo(truckFamilyName, ConfigurationManager.AppSettings["ProjectSheetTruckFileLocation"]);
            var data = new List<DirectoryBrowsingModel>();
            foreach (var item in ecrdirectoryFilesList.Select(q => q.FileName).Distinct().ToList())
            {
                if (item.ToLower().IndexOf("pdf") != -1)
                {
                    data.Add(ecrdirectoryFilesList.Where(q => q.FileName == item).FirstOrDefault());
                }
            }
            return View("_SupportList", data);
        }

        private List<DirectoryBrowsingModel> GetDirectoryInfo(string truckFamilyName, string location)
        {
            filesAndFoldersList = new List<DirectoryBrowsingModel>();
            var folderNameforDirectorySearch = location + '/' + truckFamilyName.ToString();

            var path = System.Web.HttpContext.Current.Server.MapPath(folderNameforDirectorySearch);

            bool isExists = System.IO.Directory.Exists(path);

            System.IO.DirectoryInfo di = new DirectoryInfo(path);
            if (isExists)
            {
                if (di.GetDirectories().Count() > 0)
                {
                    //string[] folders = System.IO.Directory.GetDirectories(path);
                    var directories = Directory.GetDirectories(path, "*", SearchOption.AllDirectories);
                    foreach (var folderInfo in directories)
                    {
                        ProcessDirectory(folderInfo, folderNameforDirectorySearch, truckFamilyName);
                    }

                    if (di.GetFiles().Count() > 0)
                    {
                        //string[] folders = System.IO.Directory.GetDirectories(path);
                        foreach (FileInfo file in di.GetFiles().Where(f => !f.Attributes.HasFlag(FileAttributes.Hidden)))
                        {
                            var fileName = file.Name;

                            if (file.Name.Contains("&"))
                            {
                                //fileName = file.Name.Replace("&", "and");
                                //File.Move(file.DirectoryName + "\\" + file.Name, file.DirectoryName + "\\" + fileName);
                            }

                            filesAndFoldersList.Add(new DirectoryBrowsingModel
                            {
                                FileUrl = folderNameforDirectorySearch + "/" + file.Name,
                                FileName = file.Name
                            });
                        }
                    }
                }
                else if (di.GetFiles().Count() > 0)
                {

                    if (di.GetDirectories().Count() > 0)
                    {
                        //string[] folders = System.IO.Directory.GetDirectories(path);
                        var directories = Directory.GetDirectories(@"" + path + "");
                        foreach (var folderInfo in directories)
                        {
                            ProcessDirectory(folderInfo, folderNameforDirectorySearch, truckFamilyName);
                        }
                    }

                    foreach (FileInfo file in di.GetFiles().Where(f => !f.Attributes.HasFlag(FileAttributes.Hidden)))
                    {
                        var fileName = file.Name;

                        filesAndFoldersList.Add(new DirectoryBrowsingModel
                        {
                            FileUrl = folderNameforDirectorySearch + "/" + file.Name,
                            FileName = file.Name
                        });
                    }
                }
                else
                {
                    filesAndFoldersList.Add(new DirectoryBrowsingModel
                    {
                        FileUrl = folderNameforDirectorySearch,
                        FileName = ""
                    });
                }
            }

            return filesAndFoldersList;
        }

        public static List<DirectoryBrowsingModel> ProcessDirectory(string targetDirectory, string folderNameforDirectorySearch, string truckFamilyName)
        {
            //List<DirectoryBrowsingModel> filesAndFoldersList = new List<DirectoryBrowsingModel>();

            // Recurse into subdirectories of this directory.

            System.IO.DirectoryInfo direc = new DirectoryInfo(@"" + targetDirectory + "");
            var value = targetDirectory.Replace('\\', '/');
            var folderNameList = Regex.Split(value, truckFamilyName.Trim().ToString());
            var count = folderNameList.Count() - 1;
            var folderName = "";

            for (var i = 1; i <= count; i++)
            {
                folderName += folderNameList[i];
            }


            if (direc.GetFiles().Count() > 0)
            {
                //string[] folders = System.IO.Directory.GetDirectories(path);
                foreach (FileInfo file in direc.GetFiles().Where(f => !f.Attributes.HasFlag(FileAttributes.Hidden)))
                {
                    var fileName = file.Name;

                    if (file.Name.Contains("&"))
                    {
                        //fileName = file.Name.Replace("&", "and");
                        //File.Move(file.DirectoryName + "\\" + file.Name, file.DirectoryName + "\\" + fileName);
                    }

                    filesAndFoldersList.Add(new DirectoryBrowsingModel
                    {
                        FileUrl = folderNameforDirectorySearch + folderName + "/" + file.Name,
                        FileName = folderName.Substring(1, folderName.Count() - 1) + "/" + file.Name
                    });

                    //if (folderName.Length > 1)
                    //{


                    //}
                    //else
                    //{

                    //    filesAndFoldersList.Add(new DirectoryBrowsingModel
                    //    {
                    //        FileUrl = folderNameforDirectorySearch + folderName + "/" + file.Name,
                    //        FileName = file.Name
                    //    });
                    //}
                }
            }
            var directories = Directory.GetDirectories(targetDirectory, "*", SearchOption.AllDirectories);
            if (directories.Count() > 0)
            {
                foreach (var folderInfo in directories)
                {
                    ProcessDirectory(folderInfo, folderNameforDirectorySearch, truckFamilyName);
                }
            }
            return filesAndFoldersList;
        }

        public ActionResult GetDataByProjectNumber(string projectNumber)
        {
            var data = _projectSheetService.GetAllProjectSheet().Where(q => q.ProjectNumber == projectNumber).ToList();

            return View("_SearchData", data);
        }
	}
}