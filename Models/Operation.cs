namespace JM.Models
{
    public class Operation
    {
        int OperationId { get; set; } = 0;
        string? Name { get; set; }
        int OrderInWhichToPerform { get; set; }
        byte[]? ImageData { get; set; }
        Device? Device { get; set; }

        public Operation() { }

        public Operation(string? name, int orderInWhichToPerform, byte[]? imageData, Device? device)
        {
            OperationId = OperationId + 1; // Auto-increment OperationId
            Name = name;
            OrderInWhichToPerform = orderInWhichToPerform;
            ImageData = imageData;
            Device = device;
        }
        

        public override string? ToString()
        {
            return $"OperationId: {OperationId}, Name: {Name}, OrderInWhichToPerform: {OrderInWhichToPerform}, Device: {Device?.ToString() ?? "No Device"}";
        }


        // Getters

        public int GetOperationId()
        {
            return OperationId;
        }

        public string? GetName()
        {
            return Name;
        }

        public int GetOrderInWhichToPerform()
        {
            return OrderInWhichToPerform;
        }

        public Device? GetDevice()
        {
            return Device;
        }

        public void RemoveDevice()
        {
            if (Device != null)
            {
                Device = null;
            }
        }

        public byte[]? GetImageData()
        {
            return ImageData;
        }

        // Setters

        public void SetName(string? name)
        {
            Name = name;
        }

        public void SetOrderInWhichToPerform(int order)
        {
            OrderInWhichToPerform = order;
        }

        public void SetDevice(Device? device)
        {
            Device = device;
        }

        public void SetImageData(byte[]? imageData)
        {
            ImageData = imageData;
        }
    }
}
