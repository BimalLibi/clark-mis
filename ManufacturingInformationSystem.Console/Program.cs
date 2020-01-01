using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.UI.HubCollection;
using Service.Pattern.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Console
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Bootstrapper.Run();

            System.Console.WriteLine("Initiate Migration");
            System.Console.WriteLine("Complete Migration");

            try
            {
                using (var container = Bootstrapper.container.BeginLifetimeScope())
                {
                    if (System.Configuration.ConfigurationManager.AppSettings["AppSetting"] == "StartShift")
                    {
                        var url = System.Configuration.ConfigurationManager.AppSettings["HostedURL"] + "/AndOn/StartEndShiftSchedular?isStartShift=true";
                        WebRequest request = WebRequest.Create(url);
                        WebResponse response = request.GetResponse();
                    }
                    else if (System.Configuration.ConfigurationManager.AppSettings["AppSetting"] == "EndShift")
                    {
                        var url = System.Configuration.ConfigurationManager.AppSettings["HostedURL"] + "/AndOn/StartEndShiftSchedular?isStartShift=false";
                        WebRequest request = WebRequest.Create(url);
                        WebResponse response = request.GetResponse();
                    }
                    else if (System.Configuration.ConfigurationManager.AppSettings["AppSetting"] == "SyncSubSchedules")
                    {
                        var url = System.Configuration.ConfigurationManager.AppSettings["HostedURL"] + "/ProcessSheetSubSchedule/QueueSubScheduleData?fromConsole=true";
                        WebRequest request = WebRequest.Create(url);
                        WebResponse response = request.GetResponse();
                    }
                    else if (System.Configuration.ConfigurationManager.AppSettings["AppSetting"] == "SyncCTWTSchedules")
                    {
                        var url = System.Configuration.ConfigurationManager.AppSettings["HostedURL"] + "/ProcessSheetCTWTSchedule/QueueCTWTScheduleData";
                        WebRequest request = WebRequest.Create(url);
                        WebResponse response = request.GetResponse();
                    }
                    else if (System.Configuration.ConfigurationManager.AppSettings["AppSetting"] == "SyncMaterials")
                    {
                        var url = System.Configuration.ConfigurationManager.AppSettings["HostedURL"] + "/ProcessSheetMaterials/QueueMaterialsData";
                        WebRequest request = WebRequest.Create(url);
                        WebResponse response = request.GetResponse();
                    }
                    else if (System.Configuration.ConfigurationManager.AppSettings["AppSetting"] == "RefreshMaterials")
                    {
                        var url = System.Configuration.ConfigurationManager.AppSettings["HostedURL"] + "/ProcessSheetMaterials/RemoveCompletedProjectNumberFromMaterials";
                        WebRequest request = WebRequest.Create(url);
                        WebResponse response = request.GetResponse();
                    }
                    else
                    {
                        var _projectSheetService = Bootstrapper.Resolve<IProjectSheetService>();
                        var importProject = _projectSheetService.ImportProjectFromBAAN();
                        if (importProject.Output)
                        {
                            System.Console.WriteLine("Complete Migration");
                        }
                        else
                        {
                            var emailTemplate = new EmailTemplate();
                            //send mail logic
                            var _emailService = Bootstrapper.Resolve<ISendEmailService>();
                            string mailBody = "";

                            mailBody += "<p>Hi,</p>";
                            mailBody += "<p>" + importProject.Message + "</p><br>";

                            mailBody += "<p>Thank you,</p>";
                            mailBody += "<p>Webmaster</p>";

                            var subject = "Project Import Failures";
                            _emailService.SenEmailWhenImportFails(mailBody, subject);
                            System.Console.WriteLine("Complete Migration");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Console.WriteLine("Error running scheduler." + ex.ToString());
            }
        }
    }
}
