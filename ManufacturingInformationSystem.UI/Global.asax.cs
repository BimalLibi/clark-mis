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
            log4net.Config.XmlConfigurator.Configure();
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            Bootstrapper.Run();
           Bootstrapper1.Run();
            CreateFolders();
            CacheData();
            BulbTriggerJobScheduler.Start();
            SoundTriggerJobScheduler.Start();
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
                StaticAndOnBulbList.RemoveList();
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
                var greenIssueLevel = db.AndOnIssueLevel.Where(q => q.Color.ToLower() == "green").FirstOrDefault();
                var data = (from r in db.AndOnStationBulb 
                            join q in db.AndOnStationStatus on r.AndOnStationId equals q.AndOnStationId
                            //join i in db.AndOnIssueLevel on q.AndOnIssueLevelId equals i.Id
                            into a
                            from b in a.DefaultIfEmpty()
                            select new StaticAndOnBulbDTO()
                            {
                                IP = r.IP,
                                UserName = r.UserName,
                                BulbId = r.BulbId,
                                sat = b == null ? greenIssueLevel.Saturation : b.AndOnIssueLevel.Brightness ,
                                bri = b == null ? greenIssueLevel.Brightness : b.AndOnIssueLevel.Brightness,
                                hue = b == null ? greenIssueLevel.Hue : b.AndOnIssueLevel.Hue,
                                Color = b == null ? greenIssueLevel.Color : b.AndOnIssueLevel.Color,
                                StationId = r.AndOnStationId,
                                IssueLevelId = b == null ? greenIssueLevel.Id : b.Id
                            }).ToList();

                foreach(var item in data)
                {
                    item.on = isStartShift;
                    StaticAndOnBulbList.Add(item);
                }
            }
            catch (Exception e)
            {

            }
        }
    }
}
