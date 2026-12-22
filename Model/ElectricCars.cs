using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ElectricCars:Cars
    {

        private int batteryCapacity;
        private int range;
        private string chargingTime;

        public int BatteryCapacity
        {
            get { return batteryCapacity; }
            set { batteryCapacity = value; }
        }
        public int Range
        {
            get { return range; }
            set { range = value; }
        }
        public string ChargingTime
        {
            get { return chargingTime; }
            set { chargingTime = value; }
        }
    }
}
