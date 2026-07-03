namespace Factory
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Logger.Info("Booting up Factory Systems...");

            // 1. Create an instance of FactoryManagement
            FactoryManagement myFactory = new FactoryManagement("Apex Garment Factory", maxEmployees: 50, maxMachines: 20, maxProducts: 500);

            // 2. Add Employees, Machines, and Products to the FactoryManagement instance
            
            myFactory.AddEmployee(new Director("Popescu", "Ioana"));
            myFactory.AddEmployee(new ProductionManager("Ionescu", "Andreea"));
            myFactory.AddEmployee(new MachineOperator("Condrea", "Mariana"));
            myFactory.AddEmployee(new Technician("Stan", "Mirela"));
            myFactory.AddEmployee(new SalesAgent("Ciobanu", "Cristina"));
            myFactory.AddEmployee(new Engineer("Dumitrescu", "Paula"));
            myFactory.AddEmployee(new WarehouseOperator("Popa", "Ionela"));

            MachinePart[] sewingParts = { new Motor("Electric", 1, 1500), new Needle("Steel", 2, 800) };
            myFactory.AddMachine(new SewingMachine(101, "Brother S7000", sewingParts, DateTime.Now));

            MachinePart[] cuttingParts = { new Sensor(3, "Optical", true), new Blade("Carbide", 3000, 4) };
            myFactory.AddMachine(new CuttingMachine(102, "AutoCutter Pro", cuttingParts, DateTime.Now));

            MachinePart[] embroideryParts = { new Thread(5, "Standard", "Red", "Silk", "500"), new Needle("Titanium", 6, 1200)};
            myFactory.AddMachine(new EmbroideryMachine(103, "EmbroMaster 2000", embroideryParts, DateTime.Now));

            MachinePart[] packagingParts = {new ConveyorBelt(7, "Roller", "Black", "Rubber", "10"), new Sensor(8, "Weight", true),new Motor("Stepper", 9, 300) };
            myFactory.AddMachine(new PackagingMachine(104, "PackBot X", packagingParts, DateTime.Now));

            MachinePart[] ironingParts = { new PowerSupply(10, "Industrial AC", 380.0), new Sensor(11, "Temperature", true)};
            myFactory.AddMachine(new IroningMachine(105, "SteamPress 5000", ironingParts, DateTime.Now));

            MachinePart[] cncParts = { new Gear(12, "Helical"), new PowerSupply(13, "DC Inverter", 220.0), new Blade("Diamond", 5000, 14)};
            myFactory.AddMachine(new CNCMachine(106, "AutoCutter Pro", cncParts, DateTime.Now));

            
            myFactory.AddProductToInventory(new Shirt(10, "Classic Cotton Shirt", DateTime.Now, ProductCategory.Clothing, MaterialType.Cotton, 50, 10.0, 20.0, ClothingSize.L, SleeveType.Short, "Round"));
            myFactory.AddProductToInventory(new Shirt(11, "Elegant Silk Shirt", DateTime.Now, ProductCategory.Clothing, MaterialType.Silk, 30, 25.0, 60.0, ClothingSize.M, SleeveType.Long, "Pointed"));

            myFactory.AddProductToInventory(new Pants(12, "Casual Denim Jeans", DateTime.Now, ProductCategory.Clothing, MaterialType.Denim, 100, 15.0, 45.0, ClothingSize.L, "Slim Fit", true));

            myFactory.AddProductToInventory(new Jacket(13, "Heavy Winter Coat", DateTime.Now, ProductCategory.Clothing, MaterialType.Wool, 25, 40.0, 120.0, ClothingSize.XL, true, true));

            // 4. Accesorii (Accessories)
            myFactory.AddProductToInventory(new Hat(14, "Summer Cap", DateTime.Now, ProductCategory.Accessories, MaterialType.Cotton, 80, 5.0, 15.0, "M", "Baseball"));
            myFactory.AddProductToInventory(new Scarf(15, "Warm Winter Scarf", DateTime.Now, ProductCategory.Accessories, MaterialType.Wool, 60, 8.0, 25.0));

            // 5. Uniforme (Uniforms)
            myFactory.AddProductToInventory(new Uniform(16, "Security Uniform", DateTime.Now, ProductCategory.Uniforms, MaterialType.Polyester, 40, 30.0, 80.0, ClothingSize.L, "Security Guard"));
            myFactory.AddProductToInventory(new LabCoat(17, "Medical Lab Coat", DateTime.Now, ProductCategory.Uniforms, MaterialType.Cotton, 50, 12.0, 35.0, ClothingSize.M));


            // 3. Lansarea Meniului
            Menu appMenu = new Menu(myFactory);
            appMenu.Run();
        }
    }
}

