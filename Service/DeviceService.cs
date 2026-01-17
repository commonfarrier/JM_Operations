using JM.Models;

namespace JM.Service
{
    public class DeviceService
    {
        /*
        int DeviceId { get; set; }
        string? Name { get; set; }
        DeviceType DeviceType { get; set; }
        */

        readonly List<Device> devices = []; 

        public Device AddDevice(string Name, DeviceType deviceType)
        {
            // Error handling Process
            DeviceErrorHandler(Name, deviceType);
            Device newDevice = new(Name, deviceType);
            devices.Add(newDevice);
            Console.WriteLine($"{newDevice.ToString()}");
            return newDevice; // return new device as I need it for AddDevice function in Home.razor
        }

        public Device RemoveDevice(int deviceId)
        {
            Device? deviceToRemove = devices.FirstOrDefault(dev => dev.GetDeviceId() == deviceId);
            if (deviceToRemove == null)
            {
                throw new InvalidOperationException($"Device with ID {deviceId} does not exist.");
            }
            devices.Remove(deviceToRemove);
            Console.WriteLine($"{deviceToRemove.ToString()}");
            return deviceToRemove;
        }

        public IReadOnlyList<Device> GetAllDevices()
        {
            return devices.AsReadOnly();
        }

        private static void DeviceErrorHandler(string Name, DeviceType deviceType)
        {
            // Validate inputs for adding a device
            if (string.IsNullOrWhiteSpace(Name))
            {
                throw new ArgumentNullException(nameof(Name), "Device name cannot be null.");
            }

            if (!Enum.IsDefined(typeof(DeviceType), deviceType))
            {
                throw new ArgumentException("Invalid device type.", nameof(deviceType));
            }
        }
    }
}
