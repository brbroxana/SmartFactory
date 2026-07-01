using System;
using System.Collections.Generic;
using System.Text;

namespace Factory
{
    public abstract class Machine
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public MachineCondition Condition { get; set; }
        public MachineStatus Status { get; set;}
        public MachinePart[] Parts { get; private set; }
        public DateTime InstallationDate { get; private set; }
        public Machine(int id, string name, MachinePart[] parts, DateTime installationDate)
        {
            Id = id;
            Name = name;
            Parts = parts;
            installationDate = InstallationDate;

            // Initialize the machine's parts
            Condition = MachineCondition.Excellent;
            Status = MachineStatus.Stopped;
        }
        public TimeSpan GetMachineAge()
        {
            return DateTime.Now - InstallationDate;
        }
        public void Start()
        {
            if (Status == MachineStatus.Maintenance)
            {
                Console.WriteLine($"Machine {Name} is under maintenance and cannot be started.");
                return;
            }
            Status = MachineStatus.Running;
            Console.WriteLine($"The machine {Name} has started.");
        }
        public void Stop()
        {
            Status = MachineStatus.Stopped;
            Console.WriteLine($"The machine {Name} has stopped");
        }
        public void SetToMaintenance()
        {
            Status = MachineStatus.Maintenance;
            Console.WriteLine($"The machine {Name} is in maintenance");
        }
        public void CompleteMaintenance()
        {
            Status = MachineStatus.Stopped;
            Condition = MachineCondition.Excellent;
            Console.WriteLine($"The machine {Name} has completed maintenance and is now in excellent condition.");
        }
        protected void UpdateMachineCondition()
        {
            double totalWearLevel = 0;
            foreach (var part in Parts)
            {
                totalWearLevel += part.WearLevel;
            }
            double averageWearLevel = totalWearLevel / Parts.Length;
            if (averageWearLevel < 30)
            {
                Condition = MachineCondition.Excellent;
            }
            else if (averageWearLevel < 70)
            {
                Condition = MachineCondition.Good;
            }
            else
            {
                Condition = MachineCondition.Critical;
            }
        }
        protected bool CanProduce()
        {
            if (Status != MachineStatus.Running)
            {
                Console.WriteLine($"The machine {Name} is either stopped or under maintenance");
                return false;
            }
            if (Parts == null || Parts.Length == 0)
            {
                Console.WriteLine($"The machine {Name} has missing parts and cannot produce any products.");
                return false;
            }
            foreach (var part in Parts)
            {
                if (part.WearLevel >= 100)
                {
                    Console.WriteLine($"Critical WARNING: The machine {Name} has a part {part.GetType().Name} that is in poor condition and may cause production issues.");
                    return false;
                }
            }
            return true;
        }
        public abstract void Produce(Product product, int quantity);

    }
    public class SewingMachine : Machine
    {
        public SewingMachine(int id, string name, MachinePart[] parts, DateTime installatonDate) : base(id, name, parts, installatonDate)
        {
        }
        public override void Produce(Product product, int quantity)
        {
            if (!CanProduce()) return;
            Console.WriteLine($"The sewing machine {Name} is producing {quantity} units of {product.Name} on the machine {Name}.");
            foreach(var part in Parts)
            {
                part.IncreaseWearLevel(1.5 * quantity);
            }
            
            Console.WriteLine($"The machine {Name} has started producing {quantity} units of {product.Name}.");
            UpdateMachineCondition();
            product.IncreaseQuantity(quantity);
            Console.WriteLine($"Succes! The machine {Name} has produced {quantity} units of {product.Name}. The machine's condition is now {Condition}.");
        }
    }
    public class EmbroideryMachine : Machine
    {
        public EmbroideryMachine(int id, string name, MachinePart[] parts, DateTime installatonDate) : base(id, name, parts, installatonDate)
        {
        }
        public override void Produce(Product product, int quantity)
        {
            Console.WriteLine($"The embrodery machine {Name} is producing {quantity} units of {product.Name} on the machine {Name}.");
            if (!CanProduce()) return;
            foreach (var part in Parts)
            {
                part.IncreaseWearLevel(0.8 * quantity);
            }
            Console.WriteLine($"The machine {Name} has started producing {quantity} units of {product.Name}.");
            UpdateMachineCondition();
            product.IncreaseQuantity(quantity);
            Console.WriteLine($"Succes! The machine {Name} has produced {quantity} units of {product.Name}. The machine's condition is now {Condition}.");
        }
    }
    public class CuttingMachine : Machine
    {
        public CuttingMachine(int id, string name, MachinePart[] parts, DateTime installatonDate) : base(id, name, parts, installatonDate)
        {
        }
        public override void Produce(Product product, int quantity)
        {
            Console.WriteLine($"The cutting machine {Name} is producing {quantity} units of {product.Name} on the machine {Name}.");
            if (!CanProduce()) return;
            foreach (var part in Parts)
            {
                part.IncreaseWearLevel(0.5 * quantity);
            }
            Console.WriteLine($"The machine {Name} has started producing {quantity} units of {product.Name}.");
            UpdateMachineCondition();
            product.IncreaseQuantity(quantity);
            Console.WriteLine($"Succes! The machine {Name} has produced {quantity} units of {product.Name}. The machine's condition is now {Condition}.");
        }
    }
    public class PackagingMachine : Machine
    {
        public PackagingMachine(int id, string name, MachinePart[] parts, DateTime installatonDate) : base(id, name, parts, installatonDate)
        {
        }
        public override void Produce(Product product, int quantity)
        {
            Console.WriteLine($"The packing machine {Name} is producing {quantity} units of {product.Name} on the machine {Name}.");
            if (!CanProduce()) return;
            foreach (var part in Parts)
            {
                part.IncreaseWearLevel(1.5 * quantity);
            }
            Console.WriteLine($"The machine {Name} has started producing {quantity} units of {product.Name}.");
            UpdateMachineCondition();
            product.IncreaseQuantity(quantity);
            Console.WriteLine($"Succes! The machine {Name} has produced {quantity} units of {product.Name}. The machine's condition is now {Condition}.");
        }
    }
    public class IroningMachine : Machine
    {
        public IroningMachine(int id, string name, MachinePart[] parts, DateTime installatonDate) : base(id, name, parts, installatonDate)
        {
        }
        public override void Produce(Product product, int quantity)
        {
            Console.WriteLine($"The ironing machine {Name} is producing {quantity} units of {product.Name} on the machine {Name}.");
            if (!CanProduce()) return;
            foreach (var part in Parts)
            {
                part.IncreaseWearLevel(1.5 * quantity);
            }
            Console.WriteLine($"The machine {Name} has started producing {quantity} units of {product.Name}.");
            UpdateMachineCondition();
            product.IncreaseQuantity(quantity);
            Console.WriteLine($"Succes! The machine {Name} has produced {quantity} units of {product.Name}. The machine's condition is now {Condition}.");
        }
    }
    //computer numerical control machine, a machine that is controlled by a computer program
    public class CNCMachine : Machine
    {
        public CNCMachine(int id, string name, MachinePart[] parts, DateTime installatonDate) : base(id, name, parts, installatonDate)
        {
        }
        public override void Produce(Product product, int quantity)
        {
            Console.WriteLine($"The CNC machine {Name} is producing {quantity} units of {product.Name} on the machine {Name}.");
            if (!CanProduce()) return;
            foreach (var part in Parts)
            {
                part.IncreaseWearLevel(1.5 * quantity);
            }
            Console.WriteLine($"The machine {Name} has started producing {quantity} units of {product.Name}.");
            UpdateMachineCondition();
            product.IncreaseQuantity(quantity);
            Console.WriteLine($"Succes! The machine {Name} has produced {quantity} units of {product.Name}. The machine's condition is now {Condition}.");
        }
    }
}
