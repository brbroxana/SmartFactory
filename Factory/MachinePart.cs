using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Factory
{
    public abstract class MachinePart
    {
        public int Id { get; private set; }
        public double WearLevel { get; protected set; }
        public MachinePart(int id)
        {
            Id = id;
            WearLevel = 0;
        }
        public void IncreaseWearLevel(double amount)
        {
            WearLevel += amount;
            if (WearLevel > 100)
            {
                WearLevel = 100;
            }
        }
        public abstract void Inspect();
        public void RepairOrReplace()
        {
            WearLevel = 0;
            Logger.Info($"[The piece {Id}] has been replaced. The wear level is now 0%");
        }
    }
    public class Motor : MachinePart 
    {
        public string MotorType { get; private set; }
        private int MotorSpeed = 0;
        public Motor(string motorType, int id, int motorSpeed):base(id)
        {
            MotorType = motorType;
            MotorSpeed = motorSpeed;
        }
        public override void Inspect()
        {
            Logger.Info("Motor inspection: ");
            Logger.Info($"Tehnical details: Type: {MotorType}, Speed: {MotorSpeed} RPM, Wear Level: {WearLevel}%");

            if(WearLevel > Constants.MOTOR_WEAR_WARNING)
            {
                Logger.Warning($"WARNING: Motor wear level is above {Constants.MOTOR_WEAR_WARNING}%. Consider replacing or repairing the motor.");
            }
        }
    }
    public class Blade : MachinePart
    {
        public string BladeType { get; private set; }
        private int BladeSpeed = 0;
        public Blade(string bladeType, int bladeSpeed, int id) : base(id)
        {
            BladeType = bladeType;
            BladeSpeed = bladeSpeed;
        }
        public override void Inspect()
        {
            Logger.Info("Blade inspection: ");
            Logger.Info($"Tehnical details: Type: {BladeType}, Speed: {BladeSpeed} RPM, Wear Level: {WearLevel}%");

            if (WearLevel > Constants.BLADE_WEAR_WARNING)
            {
                Logger.Warning($"WARNING: Blade wear level is above {Constants.BLADE_WEAR_WARNING}%. Consider replacing the blade.");
            }
        }
    }
    public class Needle : MachinePart
    {
        public string NeedleType { get; private set; }
        private int NeedleSpeed = 0;
        public Needle(string needleType, int id, int needleSpeed) : base(id)
        {
            NeedleType = needleType;
            NeedleSpeed = needleSpeed;
        }
        public override void Inspect()
        {
            Logger.Info("Needle inspection: ");
            Logger.Info($"Tehnical details: Type: {NeedleType}, Speed: {NeedleSpeed} RPM, Wear Level: {WearLevel}%");

            if (WearLevel > Constants.NEEDLE_WEAR_WARNING)
            {
                Logger.Warning($"WARNING: Needle wear level is above {Constants.NEEDLE_WEAR_WARNING}% and the blade broke. Consider replacing the needle.");
            }

        }
    }
    public class Thread : MachinePart
    {
        public string ThreadType { get; private set; }
        private string ThreadColor = "";
        private string ThreadMaterial = "";
        private string ThreadSize = "";

        public Thread(int id, string threadType, string threadColor, string threadMaterial, string threadSize) : base(id)
        {
            ThreadType = threadType;
            ThreadColor = threadColor;
            ThreadMaterial = threadMaterial;
            ThreadSize = threadSize;
        }
        public override void Inspect()
        {
            Logger.Info("Thread inspection: ");
            Logger.Info($"Tehnical details: Type: {ThreadType}, Size: {ThreadSize} m, Wear Level: {WearLevel}%");

            if (WearLevel > Constants.THREAD_WEAR_WARNING)
            {
                Logger.Warning($"WARNING: Thread wear level is above {Constants.THREAD_WEAR_WARNING}% and the thread broke. Consider replacing the thread.");
            }
        }
    }
    public class ConveyorBelt : MachinePart
    {
        public string ConveyorType { get; private set; }
        private string ConveyorColor = "";
        private string ConveyorMaterial = "";
        private string ConveyorSize = "";

        public ConveyorBelt(int id, string conveyorType, string conveyorColor, string conveyorMaterial, string conveyorSize) : base(id)
        {
            ConveyorType = conveyorType;
            ConveyorColor = conveyorColor;
            ConveyorMaterial = conveyorMaterial;
            ConveyorSize = conveyorSize;
        }
        public override void Inspect()
        {
            Logger.Info("Conveyor inspection: ");
            Logger.Info($"Tehnical details: Type: {ConveyorType}, Size: {ConveyorSize}, Wear Level: {WearLevel}%");

            if (WearLevel > Constants.CONVEYOR_WEAR_WARNING)
            {
                Logger.Warning($"WARNING: Conveyor belt wear level is above {Constants.CONVEYOR_WEAR_WARNING}%. Consider replacing or repairing the belt.");
            }
        }
    }
    //gear, a machine part that is used to transmit motion and force between two rotating shafts
    public class Gear : MachinePart
    {
        public string GearType { get; set; }

        public Gear(int id, string gearType) : base(id)
        {
            GearType = gearType;
        }
        public override void Inspect()
        {
            Logger.Info("Gear inspection: ");
            Logger.Info($"Tehnical details: Type: {GearType}, Wear Level: {WearLevel}%");

            if (WearLevel > Constants.GEAR_WEAR_WARNING)
            {
                Logger.Warning($"WARNING: Gear wear level is above {Constants.GEAR_WEAR_WARNING}%. Consider replacing or repairing the gear.");
            }
        }
    }
    //sensor, a machine part that is used to detect changes in the environment and send signals to the machine
    public class Sensor : MachinePart
    {
        public string SensorType { get; set; }
        public bool IsActive = false;

        public Sensor(int id, string sensorType, bool isActive) : base(id)
        {
            SensorType = sensorType;
            IsActive = isActive;
        }
        public override void Inspect()
        {
            Logger.Info("Sensor inspection: ");
            Logger.Info($"Tehnical details: Type: {SensorType}, Wear Level: {WearLevel}%");

            if (WearLevel > Constants.SENSOR_WEAR_WARNING)
            {
                Logger.Warning($"WARNING: Sensor wear level is above {Constants.SENSOR_WEAR_WARNING}%. Consider replacing or repairing the sensor.");
            }
        }
    }
    //power supply, a machine part that is used to provide electrical power to the machine
    public class PowerSupply : MachinePart
    {
        public string PowerSupplyType { get; set; }
        public double Voltage { get; set; }

        public PowerSupply(int id, string powersupplyType, double voltage) : base(id)
        {
            PowerSupplyType = powersupplyType;
            Voltage = voltage;
        }
        public override void Inspect()
        {
            Logger.Info("Power Supply inspection: ");
            Logger.Info($"Tehnical details: Type: {PowerSupplyType}, Voltage: {Voltage} V, Wear Level: {WearLevel}%");

            if (WearLevel > Constants.POWER_SUPPLY_WEAR_WARNING)
            {
                Logger.Warning($"WARNING: Power Supply wear level is above {Constants.POWER_SUPPLY_WEAR_WARNING}%. Consider replacing or repairing the power supply.");
            }
        }
    }

}
