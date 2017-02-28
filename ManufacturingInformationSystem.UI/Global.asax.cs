using ManufacturingInformationSystem.UI.App_Start;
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
            CreateFolders();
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
    }
}
