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
        public EngineerProcessSheetSnapShotController(IAuthenticationHelper authenticationHelper,
            IEngineerProjectSheetDetailService engineerProjectSheetDetailService,
            IProjectSheetService projectSheetService)
        {
            _authenticationHelper = authenticationHelper;
            _engineerProjectSheetDetailService = engineerProjectSheetDetailService;
            _projectSheetService = projectSheetService;
        }
        //
        // GET: /EngineerProcessSheetSnapShot/
        public static List<DirectoryBrowsingModel> filesAndFoldersList = new List<DirectoryBrowsingModel>();
        public ActionResult Index()
        {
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