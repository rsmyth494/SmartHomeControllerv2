using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace SmartHomeController
{
    public class SmartDevice
    {
        // Private fields
        private int deviceId;
        private string deviceName;
        private bool deviceStatus;

        // Public properties
        public int DeviceID
        {
            get { return deviceId; }
            set { deviceId = value; }
        }

        public string DeviceName
        {
            get { return deviceName; }
            set { deviceName = value; }
        }

        public bool Status
        {
            get { return deviceStatus; }
            set { deviceStatus = value; }
        }

        public SmartDevice(int deviceID, string deviceName, bool deviceStatus)
        {
            this.DeviceID = deviceID;
            this.DeviceName = deviceName;
            this.Status = deviceStatus; // default status for a new smart item

        }
        public void TurnON()
        {
            Status = true;
            Console.WriteLine($"{DeviceName} with device ID {DeviceID} is now on.");
        }
        public void TurnOFF()
        {
            Status = false;
            Console.WriteLine($"{DeviceName} with device ID {DeviceID} is now off.");
        }
        public virtual void GetStatus()
        {
            Console.WriteLine($"Device ID: {DeviceID}, Name: {DeviceName}, Status (On or Off): {(Status ? "ON" : "OFF")}");
        }

    }
}
