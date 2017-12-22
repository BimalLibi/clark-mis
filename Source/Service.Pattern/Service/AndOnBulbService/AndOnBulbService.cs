using ManufacturingInformationSystem.Entities.DTOModel;
using Newtonsoft.Json;
using Repository.Pattern.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Service.Pattern.Service.AndOnBulbService
{
    public class AndOnBulbService : IAndOnBulbService
    {
        private readonly IAndOnStationBulbRepository _andOnStationbulbRepository;
        private readonly IAndOnIssueLevelRepository _andOnColorRepository;
        private readonly IAndOnStationStatusRepository _andOnStationStatusRepository;
        public AndOnBulbService(
            IAndOnIssueLevelRepository andOnColorRepository,
            IAndOnStationBulbRepository andOnStationBulbRepository,
            IAndOnStationStatusRepository andOnStationStatusRepository
            )
        {
            this._andOnColorRepository = andOnColorRepository;
            this._andOnStationbulbRepository = andOnStationBulbRepository;
            this._andOnStationStatusRepository = andOnStationStatusRepository;
        }

        public bool ExecuteAction(Guid StationId, Guid IssueLevelId,BulbAction action)
        {
            var andOnStationbulbData = _andOnStationbulbRepository.TableAsNoTracking.Where(x => x.AndOnStationId == StationId).FirstOrDefault();
            var issuelevel = _andOnColorRepository.GetAllQueryable().Where(x => x.Id == IssueLevelId).FirstOrDefault();
            var data = new AndOnBulbDTO()
                {
                    BulbAction=action,
                    BulbInfo=new BulbInfo() { IP = andOnStationbulbData.IP, UserName = andOnStationbulbData.UserName, BulbId = andOnStationbulbData.BulbId},
                    ColorInfo = new ColorInfo() { Saturation = issuelevel.Saturation ,Brightness=issuelevel.Brightness,Hue=issuelevel.Hue}
                };
            bool response = TriggerAndOnBulb(data);
            return response;
        }
        public bool TurnOffOnAllBulb(BulbAction action)
        {
            var dataList = new List<AndOnBulbDTO>();
            var andOnStationbulbData = _andOnStationbulbRepository.TableAsNoTracking.ToList();
            foreach (var stationData in andOnStationbulbData)
            {
                var currentIssueLevel = _andOnStationStatusRepository.GetAllQueryable().Where(x => x.AndOnStationId == stationData.AndOnStationId).FirstOrDefault().AndOnIssueLevelId;
                var issuelevel = _andOnColorRepository.GetAllQueryable().Where(x => x.Id == currentIssueLevel).FirstOrDefault();
                var data = new AndOnBulbDTO()
                {
                    BulbAction = action,
                    BulbInfo = new BulbInfo() { IP = stationData.IP, UserName = stationData.UserName, BulbId = stationData.BulbId },
                    ColorInfo = new ColorInfo() { Saturation = issuelevel.Saturation, Brightness = issuelevel.Brightness, Hue = issuelevel.Hue }
                };
                dataList.Add(data);
            }
            bool response = TurnOffOnAllBulbFunction(dataList);
            return response;
        }
        private bool TriggerAndOnBulb(AndOnBulbDTO data)
        {
            try
            {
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
                //else if (data.BulbAction.ToString() == "SingleBlink")
                //{
                //    rawData += ",'on':true}";
                //}
                //else if (data.BulbAction.ToString() == "ContinuosBlink")
                //{
                //    rawData += ",'on':true}";
                //}
                //issueLevelDescription = isTurnOn == true ? issueLevelDescription.Replace("false", "true") : issueLevelDescription.Replace("true", "false");
                using (var client = new System.Net.WebClient())
                {
                    byte[] myData = System.Text.Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(param));
                    var response = client.UploadData("http://" + data.BulbInfo.IP + "/api/" + data.BulbInfo.UserName + "/lights/" + data.BulbInfo.BulbId.ToString() + "/state", "PUT", myData);
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }

        }
        //Also sync last issuelevel bulb
        private bool TurnOffOnAllBulbFunction(List<AndOnBulbDTO> dataList)
        {
            try
            {
                foreach (var data in dataList)
                {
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
                    //else if (data.BulbAction.ToString() == "SingleBlink")
                    //{
                    //    rawData += ",'on':true}";
                    //}
                    //else if (data.BulbAction.ToString() == "ContinuosBlink")
                    //{
                    //    rawData += ",'on':true}";
                    //}
                    using (var client = new System.Net.WebClient())
                    {
                        byte[] myData = System.Text.Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(param));
                        var response = client.UploadData("http://" + data.BulbInfo.IP + "/api/" + data.BulbInfo.UserName + "/lights/" + data.BulbInfo.BulbId.ToString() + "/state", "PUT", myData);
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
    }
}
