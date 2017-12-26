using ManufacturingInformationSystem.Data;
using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.UI.App_Start;
using ManufacturingInformationSystem.UI.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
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
            var folderArray=folderNames.Split(',');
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
            BulbAction action = BulbAction.SingleBlink;
            ApplicationDBContext db = new ApplicationDBContext();
            var andOnStationbulbData = db.AndOnStationBulb.ToList();
            foreach (var stationData in andOnStationbulbData)
            {
                var currentIssueLevel = db.AndOnStationStatus.Where(x => x.AndOnStationId == stationData.AndOnStationId).FirstOrDefault().AndOnIssueLevelId;
                var issuelevel = db.AndOnIssueLevel.Where(x => x.Id == currentIssueLevel).FirstOrDefault();
                var data = new StaticAndOnBulbDTO()
                {
                    IP=stationData.IP,
                    UserName=stationData.UserName,
                    BulbId=stationData.BulbId,
                    sat=issuelevel.Saturation,
                    bri=issuelevel.Brightness,
                    hue=issuelevel.Hue,
                    Color=issuelevel.Color,
                    on=true,
                    alert="Iselect",
                    StationId=stationData.Id,
                    IssueLevelId=currentIssueLevel
                };
                StaticAndOnBulbList.Record(data);
            }
        }
    }
}
