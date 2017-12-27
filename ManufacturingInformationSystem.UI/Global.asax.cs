using ManufacturingInformationSystem.Data;
using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.UI.App_Start;
using ManufacturingInformationSystem.UI.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity.Core.Objects;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace ManufacturingInformationSystem.UI
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            Bootstrapper.Run();
            Bootstrapper1.Run();
            CreateFolders();
            CacheData();
            BulbTriggerJobScheduler.Start();
        }

        private void CreateFolders()
        {
            var folderNames = ConfigurationManager.AppSettings["FolderName"].ToString();
            var folderArray = folderNames.Split(',');
            var resource = Server.MapPath("~/resources");
            bool isExists = Directory.Exists(resource);
            if (!isExists)
            {
                Directory.CreateDirectory(resource);
            }

            foreach (var item in folderArray)
            {
                var path = Server.MapPath("~/resources/" + item);
                isExists = Directory.Exists(path);
                if (!isExists)
                {
                    Directory.CreateDirectory(path);
                }
            }
        }
        private void CacheData()
        {
            try
            {
                ApplicationDBContext db = new ApplicationDBContext();
                bool isStartShift = true;
                var eventShift = db.MISShiftEvent.Where(q => EntityFunctions.TruncateTime(q.Date) == EntityFunctions.TruncateTime(DateTime.Now)).FirstOrDefault();
                if (eventShift == null)
                {
                    var previousDaysEvent = db.MISShiftEvent.Where(q => EntityFunctions.TruncateTime(q.Date) < EntityFunctions.TruncateTime(DateTime.Now)).OrderByDescending(q => q.StartDate).FirstOrDefault();
                    if (previousDaysEvent != null)
                    {
                        isStartShift = false;
                    }
                    else
                    {
                        isStartShift = true;
                    }
                }
                else
                {
                    if (eventShift.EndDate != null)
                    {
                        isStartShift = false;
                    }
                    else
                    {
                        isStartShift = true;
                    }
                }

                var data = (from q in db.AndOnStationStatus
                            join r in db.AndOnStationBulb on q.AndOnStationId equals r.AndOnStationId
                            join i in db.AndOnIssueLevel on q.AndOnIssueLevelId equals i.Id
                            select new StaticAndOnBulbDTO()
                            {
                                IP = r.IP,
                                UserName = r.UserName,
                                BulbId = r.BulbId,
                                sat = i.Saturation,
                                bri = i.Brightness,
                                hue = i.Hue,
                                Color = i.Color,
                                StationId = q.AndOnStationId,
                                IssueLevelId = q.AndOnIssueLevelId
                            }).ToList();

                foreach(var item in data)
                {
                    item.on = isStartShift;
                    StaticAndOnBulbList.Add(item);
                }
                //foreach (var stationData in andOnStationbulbData)
                //{
                //    var currentIssueLevel = db.AndOnStationStatus.Where(x => x.AndOnStationId == stationData.AndOnStationId).FirstOrDefault();
                //    if (currentIssueLevel != null)
                //    {
                //        var currentIssueLevelId = currentIssueLevel.AndOnIssueLevelId;
                //        var issuelevel = db.AndOnIssueLevel.Where(x => x.Id == currentIssueLevelId).FirstOrDefault();
                //        var data = new StaticAndOnBulbDTO()
                //        {
                //            IP = stationData.IP,
                //            UserName = stationData.UserName,
                //            BulbId = stationData.BulbId,
                //            sat = issuelevel.Saturation,
                //            bri = issuelevel.Brightness,
                //            hue = issuelevel.Hue,
                //            Color = issuelevel.Color,
                //            on = isStartShift,
                //            StationId = stationData.Id,
                //            IssueLevelId = currentIssueLevelId
                //        };

                //    }
                //}
            }
            catch (Exception e)
            {

            }
        }
    }
}
