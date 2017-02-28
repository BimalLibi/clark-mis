using System;
using System.Configuration;
using System.Web;
using System.Web.Optimization;

namespace ManufacturingInformationSystem.UI
{
    public class BundleConfig
    {
        // For more information on bundling, visit http://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                        "~/Scripts/jquery-{version}.js"));

            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                        "~/Scripts/jquery.validate*"));

            // Use the development version of Modernizr to develop with and learn from. Then, when you're
            // ready for production, use the build tool at http://modernizr.com to pick only the tests you need.
            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                        "~/assets/js/modernizr.min.js"));

            bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include(
                      "~/Scripts/bootstrap.js",
                      "~/Scripts/respond.js"));

            bundles.Add(new StyleBundle("~/Content/css").Include(
                      "~/Content/site.css"));

            //client-end css
            bundles.Add(new StyleBundle("~/clientCss").Include(
                      "~/Content/css/bootstrap.css",
                      "~/Scripts/smartmenu/jquery.smartmenus.bootstrap.css",
                      "~/assets/plugins/masterslider/style/masterslider.css",
                      "~/Content/css/mega-menu.css",
                      "~/Scripts/select-two/select2.min.css",
                      "~/Content/css/style.css",
                      "~/Content/css/animate.css",
                      "~/Content/css/dealer.css",
                      "~/Content/css/font-icon.css",
                      "~/Content/css/lightslider.css"

                      ));

            //client-end javascript plugins
            bundles.Add(new ScriptBundle("~/clientJs").Include(
                      "~/Scripts/jquery-{version}.js",
                      "~/Scripts/jquery.validate.min.js",
                      "~/Scripts/bootstrap.min.js",
                      "~/Scripts/smartmenu/jquery.smartmenus.min.js",
                      "~/Scripts/smartmenu/jquery.smartmenus.bootstrap.min.js",
                      "~/Scripts/to-top/main.js",
                      "~/Scripts/bootstrap-tabcollapse.js",
                      "~/Scripts/select-two/select2.min.js",
                      "~/Scripts/jquery.animateNumber.min.js",
                      "~/assets/plugins/masterslider/jquery.easing.min.js",
                       "~/assets/plugins/masterslider/masterslider.min.js",
                       "~/Scripts/js-cookie/js.cookie-2.1.3.min.js",
                       "~/Scripts/jquery.lazyload.min.js"
                      ));
 
            //javascript for client layout
            bundles.Add(new ScriptBundle("~/clientJsLayout").Include(
              "~/Scripts/AppUser/layout/select2Init.js",
              "~/Scripts/AppUser/layout/tableheaderslide.js",
              //"~/Scripts/AppUser/compareforklift/compareforklift.js",
              "~/Scripts/AppUser/layout/lazyload.js",
              "~/Scripts/AppUser/layout/fixheaderlayoutwithSearch.js",
              "~/Scripts/AppUser/layout/navigation.js"
              ));

            bundles.Add(new ScriptBundle("~/compareforklift").Include(
                "~/Scripts/AppUser/compareforklift/compareforklift.js"
                ));

            var map = String.Format("{0}{1}", "//maps.googleapis.com/maps/api/js?key=",System.Configuration.ConfigurationManager.AppSettings["GoogleMap"]);
            //for CDN
            bundles.UseCdn = true;
            bundles.Add(new ScriptBundle("~/map",map));
            BundleTable.EnableOptimizations= bool.Parse(ConfigurationManager.AppSettings["EnableBundle"].ToString());

        }
    }
}
