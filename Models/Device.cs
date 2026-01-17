namespace JM.Models
{
    public class Device
    {
        int DeviceId { get; } = 0;
        string? Name { get; set; }
        DeviceType DeviceType { get; set; }

        public Device() { }

        public Device(string? name, DeviceType deviceType)
        {
            DeviceId += 1;
            Name = name;
            DeviceType = deviceType;
        }

        public override string? ToString()
        {
            return $"{Name} - {DeviceType}";
        }

        // Getters

        public int GetDeviceId()
        {
            return DeviceId;
        }
        public string? GetName()
        {
            return Name;
        }
        public DeviceType GetDeviceType()
        {
            return DeviceType;
        }

        // Setters
        public void SetName(string? name)
        {
            Name = name;
        }
        public void SetDeviceType(DeviceType deviceType)
        {
            DeviceType = deviceType;
        }

    }
}
