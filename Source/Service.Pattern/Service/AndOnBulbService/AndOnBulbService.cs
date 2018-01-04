using ManufacturingInformationSystem.Entities.DTOModel;
using Newtonsoft.Json;
using Repository.Pattern.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;

namespace Service.Pattern.Service
{
    public class AndOnBulbService : IAndOnBulbService
    {
        private readonly IAndOnStationBulbRepository _andOnStationbulbRepository;
        private readonly IAndOnIssueLevelRepository _andOnColorRepository;
        private readonly IAndOnStationStatusRepository _andOnStationStatusRepository;
        private readonly ISendEmailService _sendEmailService;
        public AndOnBulbService(
            IAndOnIssueLevelRepository andOnColorRepository,
            IAndOnStationBulbRepository andOnStationBulbRepository,
            IAndOnStationStatusRepository andOnStationStatusRepository,
            ISendEmailService sendEmailService
            )
        {
            this._andOnColorRepository = andOnColorRepository;
            this._andOnStationbulbRepository = andOnStationBulbRepository;
            this._andOnStationStatusRepository = andOnStationStatusRepository;
            this._sendEmailService = sendEmailService;
        }

        public bool ExecuteAction(Guid StationId, Guid IssueLevelId, BulbAction action)
        {
            try
            {
                bool response = false;
                var andOnStationbulbData = _andOnStationbulbRepository.TableAsNoTracking.Where(x => x.AndOnStationId == StationId).FirstOrDefault();
                var issuelevel = _andOnColorRepository.GetAllQueryable().Where(x => x.Id == IssueLevelId).FirstOrDefault();
                if (andOnStationbulbData != null)
                {
                    var data = new AndOnBulbDTO()
                        {
                            BulbAction = action,
                            BulbInfo = new BulbInfo() { IP = andOnStationbulbData.IP, UserName = andOnStationbulbData.UserName, BulbId = andOnStationbulbData.BulbId },
                            ColorInfo = new ColorInfo() { Saturation = issuelevel.Saturation, Brightness = issuelevel.Brightness, Hue = issuelevel.Hue, Color = issuelevel.Color }
                        };
                    var staticData = new StaticAndOnBulbDTO()
                    {
                        IP = andOnStationbulbData.IP,
                        UserName = andOnStationbulbData.UserName,
                        BulbId = andOnStationbulbData.BulbId,
                        sat = issuelevel.Saturation,
                        bri = issuelevel.Brightness,
                        hue = issuelevel.Hue,
                        Color = issuelevel.Color,
                        on = action == BulbAction.TurnOn ? true : false,
                        StationId = StationId,
                        IssueLevelId = IssueLevelId
                    };
                    StaticAndOnBulbList.Edit(staticData);
                    response = TriggerAndOnBulb(data);
                }
                return response;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool TurnOffOnAllBulb(BulbAction action)
        {
            try
            {
                bool response = TurnOffOnAllBulbFunction(action);
                return response;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        private bool TriggerAndOnBulb(AndOnBulbDTO data)
        {
            try
            {
                var paramforGreen = new ColorParamForGreen();
                var param = new ColorParam();
                param.bri = data.ColorInfo.Brightness;
                param.hue = data.ColorInfo.Hue;
                param.sat = data.ColorInfo.Saturation;
                param.on = true;
                if (data.BulbAction.ToString() == "TurnOff")
                {
                    param.on = false;
                }
                else
                {
                    param.on = true;
                }

                if (data.ColorInfo.Color.ToLower() == "green")
                {

                    paramforGreen.bri = param.bri;
                    paramforGreen.hue = param.hue;
                    paramforGreen.sat = param.sat;
                    paramforGreen.on = param.on;
                }

                if (data.ColorInfo.Color.ToLower() != "green" && param.on)
                {
                    param.alert = "lselect";
                }

                byte[] myData;
                if (data.ColorInfo.Color.ToLower() != "green")
                {
                    myData = System.Text.Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(param));
                }
                else
                {
                    myData = System.Text.Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(paramforGreen));
                }

                SwitchOnOffLight(myData, data.BulbInfo.IP, data.BulbInfo.UserName, data.BulbInfo.BulbId);

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }

        }
        public class WebClientWithTimeout : System.Net.WebClient
        {
            protected override System.Net.WebRequest GetWebRequest(Uri address)
            {
                System.Net.WebRequest wr = base.GetWebRequest(address);
                var timeout = System.Configuration.ConfigurationManager.AppSettings["WebClientTimeOut"];
                wr.Timeout = timeout != "" ? Convert.ToInt32(timeout) : 6000; // timeout in milliseconds (ms)
                return wr;
            }
        }
        private void SwitchOnOffLight(byte[] myData, string ip, string username, string bulbid)
        {
            try
            {
                using (var client = new WebClientWithTimeout())
                {
                    var response = client.UploadData("http://" + ip + "/api/" + username + "/lights/" + bulbid + "/state", "PUT", myData);
                    var responseMessage = Encoding.UTF8.GetString(response, 0, response.Length);
                    if (responseMessage.ToString().ToLower().Contains("error"))
                    {
                        var responseGet=client.DownloadData("http://" + ip + "/api/" + username + "/lights/" + bulbid + "/state");
                        var responseGetMessage = Encoding.UTF8.GetString(responseGet, 0, responseGet.Length);
                        response = client.UploadData("http://" + ip + "/api/" + username + "/lights/" + bulbid + "/state", "PUT", myData);
                    }
                }
            }
            catch (System.Net.WebException ex)
            {
                string emailRecipient = System.Configuration.ConfigurationManager.AppSettings["EmailRecipient"];
                string message = "Error occur when turn on/off a bulb id " + bulbid + ", IP " + ip + ", and User name " + username;
                _sendEmailService.SendEmail(emailRecipient, "Bulb turn on/off Issue", message);
            }
        }
        //Also sync last issuelevel bulb
        private bool TurnOffOnAllBulbFunction(BulbAction action)
        {
            try
            {
                var isBulbOn = action == BulbAction.TurnOn ? true : false;
                var list = StaticAndOnBulbList.GetStaticAndOnBulbList();
                StaticAndOnBulbList.RemoveList();
                foreach (var item in list)
                {
                    item.on = isBulbOn;
                    StaticAndOnBulbList.Add(item);
                }
                foreach (var data in StaticAndOnBulbList.GetStaticAndOnBulbList())
                {
                    try
                    {
                        var param = new ColorParam();
                        param.bri = data.bri;
                        param.hue = data.hue;
                        param.sat = data.sat;
                        param.on = data.on;

                        if (data.Color.ToLower() != "green" && param.on)
                        {
                            param.alert = "lselect";
                        }

                        byte[] myData = System.Text.Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(param));
                        SwitchOnOffLight(myData, data.IP, data.UserName, data.BulbId);
                    }
                    catch (Exception ex)
                    {
                        continue;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }

        }

        public List<AndOnBulbDTO> GetStateOfAllLight()
        {
            throw new NotImplementedException();
        }

        public AndOnBulbDTO GetState(AndOnBulbDTO entity)
        {
            throw new NotImplementedException();
        }
        public void BulbBlink()
        {
            try
            {
                bool response = TurnOffOnAllBulbJob();
            }
            catch (Exception ex)
            {
            }
        }
        private bool TurnOffOnAllBulbJob()
        {
            try
            {
                foreach (var data in StaticAndOnBulbList.GetStaticAndOnBulbList())
                {
                    var paramforGreen = new ColorParamForGreen();
                    var param = new ColorParam();
                    param.bri = data.bri;
                    param.hue = data.hue;
                    param.sat = data.sat;
                    param.on = data.on;
                    var offBulb = new ColorParam();
                    offBulb.on = false;

                    if (data.Color.ToLower() != "green" && param.on)
                    {
                        param.alert = "lselect";
                    }

                    if (data.Color.ToLower() == "green")
                    {
                        paramforGreen.bri = param.bri;
                        paramforGreen.hue = param.hue;
                        paramforGreen.sat = param.sat;
                        paramforGreen.on = param.on;
                    }

                    byte[] myData;
                    if (data.Color.ToLower() != "green")
                    {
                        myData = System.Text.Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(param));
                    }
                    else
                    {
                        myData = System.Text.Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(paramforGreen));
                    }

                    SwitchOnOffLight(myData, data.IP, data.UserName, data.BulbId);

                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        public void RestoreStaticData()
        {
            StaticAndOnBulbList.RemoveList();
            var greenIssueLevel = _andOnColorRepository.TableAsNoTracking.Where(q => q.Color.ToLower() == "green").FirstOrDefault();
            var data = (from r in _andOnStationbulbRepository.TableAsNoTracking
                        join q in _andOnStationStatusRepository.TableAsNoTracking on r.AndOnStationId equals q.AndOnStationId
                        //join i in db.AndOnIssueLevel on q.AndOnIssueLevelId equals i.Id
                        into a
                        from b in a.DefaultIfEmpty()
                        select new StaticAndOnBulbDTO()
                        {
                            IP = r.IP,
                            UserName = r.UserName,
                            BulbId = r.BulbId,
                            sat = b == null ? greenIssueLevel.Saturation : b.AndOnIssueLevel.Brightness,
                            bri = b == null ? greenIssueLevel.Brightness : b.AndOnIssueLevel.Brightness,
                            hue = b == null ? greenIssueLevel.Hue : b.AndOnIssueLevel.Hue,
                            Color = b == null ? greenIssueLevel.Color : b.AndOnIssueLevel.Color,
                            StationId = r.AndOnStationId,
                            IssueLevelId = b == null ? greenIssueLevel.Id : b.Id
                        }).ToList();

            foreach (var item in data)
            {
                StaticAndOnBulbList.Add(item);
            }
        }
    }
}
