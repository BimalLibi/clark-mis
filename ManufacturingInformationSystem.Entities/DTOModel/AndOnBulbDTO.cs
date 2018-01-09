using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class AndOnBulbDTO
    {
        public BulbInfo BulbInfo { get; set; }
        public ColorInfo ColorInfo { get; set; }
        public BulbAction BulbAction { get; set; }
    }
    public class StaticAndOnBulbDTO
    {
        public string IP { get; set; }
        public string UserName { get; set; }
        public string BulbId { get; set; }
        public string Color { get; set; }
        public int sat { get; set; }
        public int bri { get; set; }
        public int hue { get; set; }
        public bool on { get; set; }
        public Guid StationId { get; set; }
        public Guid IssueLevelId { get; set; }
    }
    public static class StaticAndOnBulbList
    {
        static List<StaticAndOnBulbDTO> _list; // Static List instance

        static StaticAndOnBulbList()
        {
            //
            // Allocate the list.
            //
            _list = new List<StaticAndOnBulbDTO>();
        }
        public static List<StaticAndOnBulbDTO> GetStaticAndOnBulbList()
        {
            lock (_list)
            {
                return _list;
            }
        }
        public static void Add(StaticAndOnBulbDTO value)
        {
            //
            // Record this value in the list.
            //
            lock (_list)
            {
                if(_list.Where(q => q.StationId == value.StationId).Any())
                {
                    _list.Remove(value);
                }
                _list.Add(value);
            }
        }
        public static void AddList(List<StaticAndOnBulbDTO> value)
        {
            //
            // Record this value in the list.
            //
            lock (_list)
            {
                _list = value;
            }
        }
        public static void RemoveList()
        {
            //
            // Remove list.
            lock (_list)
            {
                var list = new List<StaticAndOnBulbDTO>();
                _list = list;
            }
        }
        public static void Edit(StaticAndOnBulbDTO value)
        {
            lock (_list)
            {
                StaticAndOnBulbDTO obj = null;

                foreach (var element in _list)
                {
                    if (element.StationId == value.StationId)
                    {
                        obj = element;
                        break;
                    }
                }
                _list.Remove(obj);
                _list.Add(value);
            }
        }
        public static void Remove(StaticAndOnBulbDTO value)
        {
            lock (_list)
            {
                StaticAndOnBulbDTO obj = null;

                foreach (var element in _list)
                {
                    if (element.StationId == value.StationId)
                    {
                        obj = element;
                        break;
                    }
                }
                _list.Remove(obj);
            }
        }
        public static void RemoveById(Guid StationId)
        {
            lock (_list)
            {
                StaticAndOnBulbDTO obj = null;

                foreach (var element in _list)
                {
                    if (element.StationId == StationId)
                    {
                        obj = element;
                        break;
                    }
                }
                _list.Remove(obj);
            }
        }
    }
    public class BulbInfo
    {
        public string IP { get; set; }
        public string UserName { get; set; }
        public string BulbId { get; set; }
    }
    public class ColorInfo
    {
        public int Saturation { get; set; }
        public int Brightness { get; set; }
        public int Hue { get; set; }
        public string Color { get; set; }
    }
    public enum BulbAction
    {
        SingleBlink,
        ContinuosBlink,
        TurnOn,
        TurnOff
    }
    public class ColorParam
    {
        public int sat { get; set; }
        public int bri { get; set; }
        public int hue { get; set; }
        public bool on { get; set; }
        public string alert { get; set; }
    }

    public class ColorParamForGreen
    {
        public int sat { get; set; }
        public int bri { get; set; }
        public int hue { get; set; }
        public bool on { get; set; }
    }

    public class ColorParamForOff
    {
        public bool on { get; set; }
    }

    public class AndOnResponse
    {
        public State State { get; set; }
    }
    public class State
    {
        public bool on { get; set; }
        public int bri { get; set; }
        public int hue { get; set; }
        public int sat { get; set; }
        public string effect { get; set; }
        public List<double> xy { get; set; }
        public int ct { get; set; }
        public string alert { get; set; }
        public string colormode { get; set; }
        public string mode { get; set; }
        public bool reachable { get; set; }
    }
}
