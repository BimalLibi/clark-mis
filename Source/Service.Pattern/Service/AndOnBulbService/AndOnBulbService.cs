using ManufacturingInformationSystem.Entities.DTOModel;
using Newtonsoft.Json;
using Repository.Pattern.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Service.Pattern.Service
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
            var response = false;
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

                response = TriggerAndOnBulb(data);
            }

            return response;
        }
        public bool TurnOffOnAllBulb(BulbAction action)
        {
            var dataList = new List<AndOnBulbDTO>();
            var andOnStationbulbData = _andOnStationbulbRepository.TableAsNoTracking.ToList();
            foreach (var stationData in andOnStationbulbData)
            {
                var currentIssueLevel = Guid.Empty;
                var stationStatus = _andOnStationStatusRepository.GetAllQueryable().Where(x => x.AndOnStationId == stationData.AndOnStationId).FirstOrDefault();
                if (stationStatus != null)
                {
                    var issuelevel = _andOnColorRepository.GetAllQueryable().Where(x => x.Id == stationStatus.AndOnIssueLevelId).FirstOrDefault();
                    var data = new AndOnBulbDTO()
                    {
                        BulbAction = action,
                        BulbInfo = new BulbInfo() { IP = stationData.IP, UserName = stationData.UserName, BulbId = stationData.BulbId },
                        ColorInfo = new ColorInfo() { Saturation = issuelevel.Saturation, Brightness = issuelevel.Brightness, Hue = issuelevel.Hue, Color = issuelevel.Color }
                    };
                    dataList.Add(data);
                }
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

                if(data.ColorInfo.Color.ToLower() != "green")
                {
                    param.alert = "lselect";
                }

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

                    if(data.ColorInfo.Color.ToLower() != "green")
                    {
                        param.alert = "lselect";
                    }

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
