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
            InstallationDate = installationDate;

            // Initialize the machine's parts
            Condition = MachineCondition.Excellent;
            Status = MachineStatus.Stopped;
        }
        public TimeSpan GetMachineAge()
        {
            return DateTime.Now - InstallationDate;
        }
        public bool Start()
        {
            if (Status == MachineStatus.Maintenance)
            {
                Logger.Error($"Machine {Name} is under maintenance and cannot be started.");
                return false;
            }
            Status = MachineStatus.Running;
            Logger.Success($"The machine {Name} has started.");
            return true;
        }
        public void Stop()
        {
            Status = MachineStatus.Stopped;
            Logger.Info($"The machine {Name} has stopped");
        }
        public void SetToMaintenance()
        {
            if(Status == MachineStatus.Running)
            {
                Logger.Warning($"The machine {Name} is currently running and will be stopped for maintenance.");
                Stop();
            }
            Status = MachineStatus.Maintenance;
            Logger.Warning($"The machine {Name} is in maintenance");
        }
        public void CompleteMaintenance()
        {
            Status = MachineStatus.Stopped;
            Condition = MachineCondition.Excellent;
            Logger.Success($"The machine {Name} has completed maintenance and is now in excellent condition.");
        }
        protected virtual void UpdateMachineCondition()
        {
            if (Parts == null || Parts.Length == 0) return;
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
                Logger.Error($"The machine {Name} is either stopped or under maintenance");
                return false;
            }
            if (Parts == null || Parts.Length == 0)
            {
                Logger.Error($"The machine {Name} has missing parts and cannot produce any products.");
                return false;
            }
            foreach (var part in Parts)
            {
                if (part.WearLevel >= 100)
                {
                    Logger.Error($"Critical WARNING: The machine {Name} has a part {part.GetType().Name} that is in poor condition and may cause production issues.");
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
        protected override void UpdateMachineCondition()
        {
            base.UpdateMachineCondition();
            foreach (var part in Parts)
            {
                if (part is Needle && part.WearLevel > Constants.NEEDLE_WEAR_WARNING)
                {
                    Condition = MachineCondition.Critical;
                    Logger.Warning($"Sewing Machine [{Name}]: Needle wear has exceeded safe limits ({part.WearLevel}%). Machine condition forced to Critical.");
                    break;
                }
            }

        }
        public override void Produce(Product product, int quantity)
        {
            if (!CanProduce()) return;
            Logger.Info($"The sewing machine {Name} is producing {quantity} units of {product.Name} on the machine {Name}.");
            foreach(var part in Parts)
            {
                part.IncreaseWearLevel(1.5 * quantity);
            }
            
            Logger.Info($"The machine {Name} has started producing {quantity} units of {product.Name}.");
            UpdateMachineCondition();
            product.IncreaseQuantity(quantity);
            Logger.Success($"Succes! The machine {Name} has produced {quantity} units of {product.Name}. The machine's condition is now {Condition}.");
        }
    }
    public class EmbroideryMachine : Machine
    {
        public EmbroideryMachine(int id, string name, MachinePart[] parts, DateTime installatonDate) : base(id, name, parts, installatonDate)
        {
        }
        protected override void UpdateMachineCondition()
        {
            base.UpdateMachineCondition();

            // Verificare specifică: Calitatea și uzura firului influențează direct broderia
            foreach (var part in Parts)
            {
                if (part is Thread && part.WearLevel > Constants.THREAD_WEAR_WARNING)
                {
                    if (Condition == MachineCondition.Excellent)
                    {
                        Condition = MachineCondition.Good;
                    }
                    Logger.Warning($"Embroidery Machine [{Name}]: Thread wear is high ({part.WearLevel}%). Risk of thread snapping during execution.");
                    break;
                }
            }
        }
        public override void Produce(Product product, int quantity)
        {
            Logger.Info($"The embrodery machine {Name} is producing {quantity} units of {product.Name} on the machine {Name}.");
            if (!CanProduce()) return;
            foreach (var part in Parts)
            {
                part.IncreaseWearLevel(0.8 * quantity);
            }
            Logger.Info($"The machine {Name} has started producing {quantity} units of {product.Name}.");
            UpdateMachineCondition();
            product.IncreaseQuantity(quantity);
            Logger.Success($"Succes! The machine {Name} has produced {quantity} units of {product.Name}. The machine's condition is now {Condition}.");
        }
    }
    public class CuttingMachine : Machine
    {
        public CuttingMachine(int id, string name, MachinePart[] parts, DateTime installatonDate) : base(id, name, parts, installatonDate)
        {
        }
        protected override void UpdateMachineCondition()
        {
            base.UpdateMachineCondition();

            // Verificare specifică: O lamă uzată reprezintă un risc de producție și siguranță
            foreach (var part in Parts)
            {
                if (part is Blade && part.WearLevel > Constants.BLADE_WEAR_WARNING)
                {
                    Condition = MachineCondition.Critical;
                    Logger.Error($"Cutting Machine [{Name}]: Blade wear is dangerous ({part.WearLevel}%). Fabric layers cannot be cut precisely. Condition set to Critical.");
                    break;
                }
            }
        }
        public override void Produce(Product product, int quantity)
        {
            Logger.Info($"The cutting machine {Name} is producing {quantity} units of {product.Name} on the machine {Name}.");
            if (!CanProduce()) return;
            foreach (var part in Parts)
            {
                part.IncreaseWearLevel(0.5 * quantity);
            }
            Logger.Info($"The machine {Name} has started producing {quantity} units of {product.Name}.");
            UpdateMachineCondition();
            product.IncreaseQuantity(quantity);
            Logger.Success($"Succes! The machine {Name} has produced {quantity} units of {product.Name}. The machine's condition is now {Condition}.");
        }
    }
    public class PackagingMachine : Machine
    {
        public PackagingMachine(int id, string name, MachinePart[] parts, DateTime installatonDate) : base(id, name, parts, installatonDate)
        {
        }
        protected override void UpdateMachineCondition()
        {
            base.UpdateMachineCondition();

            // Verificare specifică: Banda transportoare susține fluxul continuu de cutii
            foreach (var part in Parts)
            {
                if (part is ConveyorBelt && part.WearLevel > 65.0)
                {
                    if (Condition == MachineCondition.Excellent)
                    {
                        Condition = MachineCondition.Good;
                    }
                    Logger.Warning($"Packaging Machine [{Name}]: Conveyor belt structural wear detected ({part.WearLevel}%).");
                    break;
                }
            }
        }
        public override void Produce(Product product, int quantity)
        {
            Logger.Info($"The packing machine {Name} is producing {quantity} units of {product.Name} on the machine {Name}.");
            if (!CanProduce()) return;
            foreach (var part in Parts)
            {
                part.IncreaseWearLevel(1.5 * quantity);
            }
            Logger.Info($"The machine {Name} has started producing {quantity} units of {product.Name}.");
            UpdateMachineCondition();
            product.IncreaseQuantity(quantity);
            Logger.Success($"Succes! The machine {Name} has produced {quantity} units of {product.Name}. The machine's condition is now {Condition}.");
        }
    }
    public class IroningMachine : Machine
    {
        public IroningMachine(int id, string name, MachinePart[] parts, DateTime installatonDate) : base(id, name, parts, installatonDate)
        {
        }
        protected override void UpdateMachineCondition()
        {
            base.UpdateMachineCondition();

            // Verificare specifică: Sursa de alimentare dictează stabilitatea temperaturii fierului
            foreach (var part in Parts)
            {
                if (part is PowerSupply && part.WearLevel > 75.0)
                {
                    Condition = MachineCondition.Critical;
                    Logger.Error($"Ironing Machine [{Name}]: Power supply component overheating or wearing down ({part.WearLevel}%). Critical thermal hazard.");
                    break;
                }
            }
        }
        public override void Produce(Product product, int quantity)
        {
            Logger.Info($"The ironing machine {Name} is producing {quantity} units of {product.Name} on the machine {Name}.");
            if (!CanProduce()) return;
            foreach (var part in Parts)
            {
                part.IncreaseWearLevel(1.5 * quantity);
            }
            Logger.Info($"The machine {Name} has started producing {quantity} units of {product.Name}.");
            UpdateMachineCondition();
            product.IncreaseQuantity(quantity);
            Logger.Success($"Succes! The machine {Name} has produced {quantity} units of {product.Name}. The machine's condition is now {Condition}.");
        }
    }
    //computer numerical control machine, a machine that is controlled by a computer program
    public class CNCMachine : Machine
    {
        public CNCMachine(int id, string name, MachinePart[] parts, DateTime installatonDate) : base(id, name, parts, installatonDate)
        {
        }
        protected override void UpdateMachineCondition()
        {
            base.UpdateMachineCondition();
            if (Condition == MachineCondition.Critical)
            {
                Logger.Warning($"CNC Machine {Name} requires specialized recalibration due to critical wear.");
            }
        }
        public override void Produce(Product product, int quantity)
        {
            Logger.Info($"The CNC machine {Name} is producing {quantity} units of {product.Name} on the machine {Name}.");
            if (!CanProduce()) return;
            foreach (var part in Parts)
            {
                part.IncreaseWearLevel(1.5 * quantity);
            }
            Logger.Info($"The machine {Name} has started producing {quantity} units of {product.Name}.");
            UpdateMachineCondition();
            product.IncreaseQuantity(quantity);
            Logger.Success($"Succes! The machine {Name} has produced {quantity} units of {product.Name}. The machine's condition is now {Condition}.");
        }
    }
}
