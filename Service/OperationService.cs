using JM.Models;


namespace JM.Service
{

    /*
     int OperationId { get; set; } = 0;
     string? Name { get; set; }
     int OrderInWhichToPerform { get; set; }
     byte[]? ImageData { get; set; }
     Device? Device { get; set; }
    */

    public class OperationService
    {
        readonly List<Operation> operations = [];

        public void AddOperation(string Name, int Order, byte[] ImageData, Device device)
        {
            // Error handling Process

            OperationErrorHandler(Name, Order, ImageData, device);

            if (operations.Any(op => op.GetOrderInWhichToPerform() == Order))
                throw new ArgumentException($"Order {Order} is already in use.", nameof(Order));

            Operation newOperation = new (Name, Order, ImageData, null); // device will be null but user will add

            operations.Add(newOperation);
        }

        public void RemoveDevice(Operation op)
        {
            if (op.GetDevice() != null)
            {
                op.RemoveDevice();
            }
        }

        public void RemoveOperation(Operation op)
        {
            if (op == null)
            {
                throw new InvalidOperationException($"Operation does not exist.");
            }

            operations.Remove(op);
        }

        public IReadOnlyList<Operation> GetAllOperations()
        {
            return operations.OrderBy(o=>o.GetOrderInWhichToPerform()).ToList().AsReadOnly();
        }


        private static void OperationErrorHandler(string Name, int Order, byte[] ImageData, Device device)
        {
            // Validate inputs for adding an operation

            if (string.IsNullOrWhiteSpace(Name))
                throw new ArgumentException("Operation name cannot be empty.", nameof(Name));


            if (Order < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(Order), "Order must be a non-negative integer.");
            }

            /*
            if (device == null)
            {
                throw new ArgumentNullException(nameof(device), "Device cannot be null.");
            }*/

            /*
            if (ImageData == null || ImageData.Length == 0)
            {
                throw new ArgumentNullException(nameof(ImageData), "Image data cannot be null or empty.");
            }*/
        }
    }
}