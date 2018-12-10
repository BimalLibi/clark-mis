using ManufacturingInformationSystem.Data;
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
        private readonly IUserManagementService _userManagementService;
        private readonly IBlacklistPasscodeService _blacklistPasscodeService;

        public EngineerProcessSheetSnapShotController(IAuthenticationHelper authenticationHelper,
            IEngineerProjectSheetDetailService engineerProjectSheetDetailService,
            IProjectSheetService projectSheetService,
            ITruckModelService truckModelService,
            IStationService stationService,
            ICommonService commonService,
            IProjectSheetStationScanLogService projectSheetStationScanLogService,
            IProjectSheetScheduleService projectSheetScheduleService,
            IProcessingStageService processStageService,
            ITruckModelCategoryService truckModelCategoryService,
            IUserManagementService userManagementService,
            IBlacklistPasscodeService blacklistPasscodeService)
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
            _userManagementService = userManagementService;
            _blacklistPasscodeService = blacklistPasscodeService;
        }
        //
        // GET: /EngineerProcessSheetSnapShot/
        public static List<DirectoryBrowsingModel> filesAndFoldersList = new List<DirectoryBrowsingModel>();

        [Route("EPS")]
        [Route("EngineerProcessSheetSnapShot")]
        [Route("EngineerProcessSheetSnapShot/index")]
        public ActionResult Index(string pageName)
        {
            var isScanPageButtonAvailable = false;
            if (!string.IsNullOrEmpty(pageName) && pageName.ToLower().Trim() == "scan")
            {
                isScanPageButtonAvailable = true;
            }
            ViewBag.ScanButtonAvailable = isScanPageButtonAvailable;
            ViewBag.PasscodeLength = ConfigurationManager.AppSettings["PasscodeLength"];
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


            var _projectSheet = _projectSheetService.GetAllProjectSheet().FirstOrDefault(x => x.ProjectNumber == projectNumber);

            //var id = _projectSheetService.GetAllProjectSheet().Where(q => q.ProjectNumber == projectNumber).Select(x => x.Id).FirstOrDefault();

            ViewBag.IsPlannedDateEditable = _projectSheetStationScanLogService.GetAllProjectSheetStationScanLog().Where(x => x.ProjectSheetId == _projectSheet.Id).Any() ? false : true;
            //ViewBag.ScanLogsAndComment = projectSheetStationScanLog;
            //var _projectSheet = _projectSheetService.GetById(id);
            var scheduledDate = _projectSheetScheduleService.GetAllProjectSheetSchedule().Where(q => q.ProjectSheetId == _projectSheet.Id).Select(x => x.ScheduledDate == null ? "" : x.ScheduledDate.ToString()).FirstOrDefault();
            ViewBag.ScheduleDate = scheduledDate == null ? string.Empty : DateTime.Parse(scheduledDate).ToString("MM/dd/yyyy");
            return View("_Detail", _projectSheet);
        }

        [HttpGet]
        public string GetTruckImage(string projectNumber)
        {
            var projectSheet = _projectSheetService.GetAllProjectSheet().Where(q => q.ProjectNumber == projectNumber).FirstOrDefault();
            return "http://clarkmhc.com/clarkservice/Configurator/images/Product_Shots/" + this.GetImageFileName(projectSheet.TruckModel.TruckFamilyName);
        }

        public ActionResult ScanLogsAndComment(Guid projectSheetId)
        {
            var projectSheetStationScanLog = this._projectSheetStationScanLogService.GetByProjectId(projectSheetId);

            ViewBag.CommentReasonList = new SelectList(this._commonService.GetAllReason().ToList(), "Id", "Caption");
            ViewBag.ScanLogsAndComment = projectSheetStationScanLog;

            return View("_ScanLogsAndComment");
        }

        public ActionResult GetSupportListByProjectSheet(string projectSheetId, string folderPath)
        {
            var filesAndFoldersList = new List<DirectoryBrowsingModel>();
            var truckFamilyName = _projectSheetService.GetAllProjectSheet().Where(q => q.ProjectNumber == projectSheetId).Select(x => x.TruckModel.TruckFamilyName).FirstOrDefault().Trim();
            var ecrdirectoryFilesList = new List<DirectoryBrowsingModel>();
            if (string.IsNullOrEmpty(folderPath))
            {
                ecrdirectoryFilesList = GetDirectoryInfo(truckFamilyName, ConfigurationManager.AppSettings["ProjectSheetTruckFileLocation"], null);
            }
            else
            {
                ecrdirectoryFilesList = GetDirectoryInfo(truckFamilyName, ConfigurationManager.AppSettings["ProjectSheetTruckFileLocation"], folderPath);
            }
            //var ecrdirectoryFilesList = GetDirectoryInfo(truckFamilyName, ConfigurationManager.AppSettings["ProjectSheetTruckFileLocation"]);
            var data = new List<DirectoryBrowsingModel>();
            foreach (var item in ecrdirectoryFilesList.Select(q => q.FileName).Distinct().ToList())
            {
                //if (item.ToLower().IndexOf("pdf") != -1)
                //{
                data.Add(ecrdirectoryFilesList.Where(q => q.FileName == item).FirstOrDefault());
                //}
            }
            ViewBag.TruckFamilyName = truckFamilyName;
            return View("_SupportList", data);
        }

        private List<DirectoryBrowsingModel> GetDirectoryInfo(string truckFamilyName, string location, string folderPath)
        {
            filesAndFoldersList = new List<DirectoryBrowsingModel>();
            string folderNameforDirectorySearch;
            string path;
            if (string.IsNullOrEmpty(folderPath))
            {
                folderNameforDirectorySearch = location + '/' + truckFamilyName.ToString();
                path = System.Web.HttpContext.Current.Server.MapPath(folderNameforDirectorySearch);
            }
            else
            {
                //folderNameforDirectorySearch = folderPath.Substring(folderPath.IndexOf("/Resources"));
                folderNameforDirectorySearch = location + folderPath;
                truckFamilyName = folderPath.Substring(folderPath.IndexOf(truckFamilyName));
                path = System.Web.HttpContext.Current.Server.MapPath(folderNameforDirectorySearch);
            }
            //var folderNameforDirectorySearch = location + '/' + truckFamilyName.ToString();

            //var path = System.Web.HttpContext.Current.Server.MapPath(folderNameforDirectorySearch);

            bool isExists = System.IO.Directory.Exists(path);

            System.IO.DirectoryInfo di = new DirectoryInfo(path);
            if (isExists)
            {
                if (di.GetDirectories().Count() > 0)
                {
                    //string[] folders = System.IO.Directory.GetDirectories(path);
                    var directories = Directory.GetDirectories(path, "*", SearchOption.TopDirectoryOnly);

                    foreach (var folderInfo in directories)
                    {
                        ProcessDirectory(folderInfo, folderNameforDirectorySearch, truckFamilyName, location);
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

                            
                            if (IsFilePdf(fileName))
                            {
                                filesAndFoldersList.Add(new DirectoryBrowsingModel
                                {
                                    FileUrl = folderNameforDirectorySearch + "/" + file.Name,
                                    FileName = file.Name
                                });
                            }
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
                            ProcessDirectory(folderInfo, folderNameforDirectorySearch, truckFamilyName, location);
                        }
                    }

                    foreach (FileInfo file in di.GetFiles().Where(f => !f.Attributes.HasFlag(FileAttributes.Hidden)))
                    {
                        var fileName = file.Name;

                        if (IsFilePdf(fileName))
                        {
                            filesAndFoldersList.Add(new DirectoryBrowsingModel
                            {
                                FileUrl = folderNameforDirectorySearch + "/" + file.Name,
                                FileName = file.Name
                            });
                        }
                    }
                }
                //else
                //{
                //    filesAndFoldersList.Add(new DirectoryBrowsingModel
                //    {
                //        FileUrl = "",
                //        FileName = ""
                //    });
                //}
            }

            return filesAndFoldersList;
        }

        public static List<DirectoryBrowsingModel> ProcessDirectory(string targetDirectory, string folderNameforDirectorySearch, string truckFamilyName, string truckLocation)
        {
            //List<DirectoryBrowsingModel> filesAndFoldersList = new List<DirectoryBrowsingModel>();

            // Recurse into subdirectories of this directory.

            System.IO.DirectoryInfo direc = new DirectoryInfo(@"" + targetDirectory + "");
            var value = targetDirectory.Replace('\\', '/');
            var folders = value.Substring(value.IndexOf(truckFamilyName));
            var folderNameList = Regex.Split(value, truckFamilyName.Trim().ToString());
            var count = folderNameList.Count() - 1;
            var folderName = "";

            for (var i = 1; i <= count; i++)
            {
                folderName += folderNameList[i];
            }

            if (!string.IsNullOrEmpty(folderName))
            {
                filesAndFoldersList.Add(new DirectoryBrowsingModel
                {
                    directoryUrl = "/" + folders,
                    //directoryUrl = value.Substring(value.IndexOf(truckLocation)),
                    FileName = folderName.Substring(1)
                });
            }

            #region Get the files in subdirectories 
            //if (direc.GetFiles().Count() > 0)
            //{
            //    //string[] folders = System.IO.Directory.GetDirectories(path);
            //    foreach (FileInfo file in direc.GetFiles().Where(f => !f.Attributes.HasFlag(FileAttributes.Hidden)))
            //    {
            //        var fileName = file.Name;

            //        if (file.Name.Contains("&"))
            //        {
            //            //fileName = file.Name.Replace("&", "and");
            //            //File.Move(file.DirectoryName + "\\" + file.Name, file.DirectoryName + "\\" + fileName);
            //        }

            //        filesAndFoldersList.Add(new DirectoryBrowsingModel
            //        {
            //            FileUrl = folderNameforDirectorySearch + folderName + "/" + file.Name,
            //            FileName = folderName.Substring(1, folderName.Count() - 1) + "/" + file.Name
            //        });

            //        //if (folderName.Length > 1)
            //        //{


            //        //}
            //        //else
            //        //{

            //        //    filesAndFoldersList.Add(new DirectoryBrowsingModel
            //        //    {
            //        //        FileUrl = folderNameforDirectorySearch + folderName + "/" + file.Name,
            //        //        FileName = file.Name
            //        //    });
            //        //}
            //    }
            //}
            //var directories = Directory.GetDirectories(targetDirectory, "*", SearchOption.AllDirectories);
            //if (directories.Count() > 0)
            //{
            //    foreach (var folderInfo in directories)
            //    {
            //        ProcessDirectory(folderInfo, folderNameforDirectorySearch, truckFamilyName);
            //    }
            //}
            #endregion Get the files in subdirectories
            return filesAndFoldersList;
        }

        private bool IsFilePdf(string fileName)
        {
            if (fileName.IndexOf("pdf") != -1)
                return true;
            return false;
        }

        [HttpPost]
        public JsonResult ValidatePasscode(string passCode)
        {
            var user = _userManagementService.GetAllUser().Where(q => q.Passcode == passCode).FirstOrDefault();

            //var role = _userManagementService.GetApplicationUserRole(user.Id);
            //var urole = _userManagementService.GetUserInfoById(user.Id);
           

            

            //var userCanComment = false;
            //if (user != null && user.Id != Guid.Empty)
            //{
            //    using (ApplicationDBContext ctx = new ApplicationDBContext())
            //    {
            //        var query = ((from applicationRoleModule in ctx.ApplicationRoleModule.AsNoTracking()
            //                      join applicationUserRole in ctx.ApplicationUserRole.AsNoTracking()
            //                      on applicationRoleModule.ApplicationRoleId equals applicationUserRole.RoleId
            //                      where applicationUserRole.UserId == user.Id
            //                      select applicationRoleModule.ApplicationModule.Name).ToList())
            //              .Union(
            //            ctx.ApplicationUserModule.Where(x => x.ApplicationUserId == user.Id).Select(y => y.ApplicationModule.Name).ToList()).Distinct().ToList();

            //        userCanComment = query.Where(x => x == "AddComment").Any();
            //    }
            //}

            //if (!userCanComment)
            //{
            //    return Json(new { success = false, message = "You are not authorized to comment at stations." }, JsonRequestBehavior.AllowGet);
            //}

            if (user == null || user.Id == Guid.Empty)
            {
                return Json(new { success = false, message = "Invalid Passcode!!!" }, JsonRequestBehavior.AllowGet);
            }
            passCode = passCode.Trim();
            var intPassCode = Int32.Parse(passCode);
            var isBlackListed = _blacklistPasscodeService.GetAllData().Where(q => q.Passcode == intPassCode).Any();
            if (isBlackListed)
            {
                return Json(new { success = false, message = "Invalid Passcode!!" }, JsonRequestBehavior.AllowGet);
            }
            return Json(new {
                success = true,
                name = user.FullName,
                userId = user.Id,
                username = user.UserName,

            }, JsonRequestBehavior.AllowGet);
            
        }




        public ActionResult GetReasonsForComment(Guid projectSheetId)
        {
            var projectSheetStationScanLog = this._projectSheetStationScanLogService.GetByProjectId(projectSheetId);
            //var projectSheetStationScanLog = this._projectSheetStationScanLogService.GetByProjectId(projectSheetId).OrderByDescending(x => x.ScannedDate).FirstOrDefault();

            ViewBag.CommentReasonList = this._commonService.GetAllReason().ToList();
            ViewBag.ScanLogsAndComment = projectSheetStationScanLog;

            return View("AddCommentView");
        }


        public JsonResult AddComment(Guid projectScanLogId, string comment, Guid? reasonId, string passcode)
        {
            if (string.IsNullOrEmpty(comment))
            {
                return Json(new { success = false, message = "The Comment section is required." }, JsonRequestBehavior.AllowGet);
            }
            if (projectScanLogId != Guid.Empty)
            {
                //var user = _userManagementService.GetAllUser().Where(q => q.Passcode == passCode).FirstOrDefault();
                var user = _userManagementService.GetAllUser().FirstOrDefault(q => q.Passcode == passcode);
                if (user != null && user.Id != Guid.Empty)
                {
                    var data = _projectSheetStationScanLogService.AddCommentFromEPS(projectScanLogId, comment, reasonId, user.Id);
                    if (!data)
                    {
                        return Json(new { success = false, message = "Error occurred." }, JsonRequestBehavior.AllowGet);
                    }
                }
            }
            return Json(new { success = true, message = "Comment has been added." }, JsonRequestBehavior.AllowGet);
        }


        public ActionResult GetDataByProjectNumber(string projectNumber)
        {
            var data = _projectSheetService.GetAllProjectSheet().Where(q => q.ProjectNumber == projectNumber).ToList();

            return View("_SearchData", data);
        }

        private string GetImageFileName(string TruckFamily)
        {
            string filename = "";

            switch (TruckFamily)
            {
                case "C15/18/20s":
                    { filename = "C15.jpg"; }
                    break;

                case "C15C/18C/20sC":
                    { filename = "C15_C.jpg"; }
                    break;

                case "C20/25/30/35":
                    { filename = "C25.jpg"; }
                    break;

                case "C20/25/30/32C":
                    { filename = "C25C.jpg"; }
                    break;

                case "C40/55S":
                    { filename = "C40.jpg"; }
                    break;

                case "C60/70/75/80":
                    { filename = "C60.jpg"; }
                    break;

                case "CGC 40/50/55":
                    { filename = "CGC4050.jpg"; }
                    break;

                case "CGC 60/70":
                    { filename = "CGC6070.jpg"; }
                    break;

                case "CMP 40/45/50S":
                    { filename = "CMP4050"; }
                    break;

                case "CMP 50/75s":
                    { filename = "CMP5070.jpg"; }
                    break;

                case "CQ 20/25/30":
                    { filename = "CQ2030.jpg"; }
                    break;

                case "CS 15/20":
                    { filename = "CS1520.jpg"; }
                    break;

                case "CSM 7/10/15":
                    { filename = "CSM715.jpg"; }
                    break;

                case "CSP15":
                    { filename = "CSP15.jpg"; }
                    break;

                case "CST 10/15/20":
                    { filename = "CST1020.jpg"; }
                    break;

                /* needs image
        case  "CTX40/70": {filename="CST1020.jpg";}
        break;
                 */

                case "ECX":
                    { filename = "ECX30.jpg"; }
                    break;

                case "ESX":
                    { filename = "ESX.jpg"; }
                    break;

                case "EWP 30":
                    { filename = "EWP30.jpg"; }
                    break;

                case "EWP 45":
                    { filename = "EWP45.jpg"; }
                    break;

                case "GEX 20/25/30S/30/32":
                    { filename = "GEX.jpg"; }
                    break;
                /* needs image
        
                       case  "GEX16/18/20s": {filename="GEX.jpg";}
                       break;
                 * 
                 * case  "GTX16/18/20S": {filename="GEX.jpg";}
                       break;
                 * case  "HWX 30/40": {filename="GEX.jpg";}
                       break;
                 * 
                       case  "PWX 30/40": {filename="OSX.jpg";}
                       break;
               */

                case "NPR 17/20/22/15D":
                    { filename = "NPR.jpg"; }
                    break;

                case "NSR 22/25":
                    { filename = "NSR.jpg"; }
                    break;

                case "OSX15":
                    { filename = "OSX.jpg"; }
                    break;

                case "TMX":
                    { filename = "TMX.jpg"; }
                    break;


                default:
                    filename = "NotAvailable.jpg";
                    break;
            }//end switch

            return filename;

        }//end string getImageFileName(string TruckCategory)

    }
}