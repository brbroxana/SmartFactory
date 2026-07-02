using System;

namespace Factory
{
    public class Menu
    {
        private FactoryManagement _factory;
        private bool _isRunning;

        // Meniul primește instanța fabricii prin constructor (Dependency Injection)
        public Menu(FactoryManagement factory)
        {
            _factory = factory;
            _isRunning = true;
        }

        // Metoda principală care ține aplicația deschisă
        public void Run()
        {
            while (_isRunning)
            {
                Console.WriteLine("\n========== SMART FACTORY MANAGEMENT SYSTEM ==========");
                Console.WriteLine("1. Employee Management");
                Console.WriteLine("2. Machine Management");
                Console.WriteLine("3. Product Management");
                Console.WriteLine("4. Production");
                Console.WriteLine("5. Reports & Factory Information");
                Console.WriteLine("0. Exit");
                Console.WriteLine("=====================================================");
                Console.Write("Select an option: ");

                string choice = Console.ReadLine()!;

                switch (choice)
                {
                    case "1":
                        EmployeeManagementMenu();
                        break;
                    case "2":
                        MachineManagementMenu();
                        break;
                    case "3":
                        ProductManagementMenu();
                        break;
                    case "4":
                        ProductionMenu();
                        break;
                    case "5":
                        _factory.DisplayFactoryOverview();
                        break;
                    case "0":
                        _isRunning = false;
                        Logger.Info("Exiting Smart Factory Management System. Goodbye!");
                        break;
                    default:
                        Logger.Error("Invalid selection. Please try again.");
                        break;
                }
            }
        }

        // --- 1. EMPLOYEE MANAGEMENT ---
        private void EmployeeManagementMenu()
        {
            bool stayInMenu = true;
            while (stayInMenu)
            {
                Console.WriteLine("\n--- Employee Management ---");
                Console.WriteLine("1. Display All Employees");
                Console.WriteLine("2. Remove Employee");
                Console.WriteLine("3. Add New Employee");
                Console.WriteLine("0. Back to Main Menu");
                Console.Write("Select an option: ");

                string choice = Console.ReadLine()!;
                switch (choice)
                {
                    case "1":
                        _factory.DisplayEmployees();
                        break;
                    case "2":
                        Console.Write("Enter Employee ID to remove: ");
                        if (int.TryParse(Console.ReadLine(), out int id))
                        {
                            _factory.RemoveEmployee(id);
                        }
                        else
                        {
                            Logger.Error("Invalid ID format.");
                        }
                        break;
                    case "3":
                        AddNewEmployeeInteractively();
                        break;
                    case "0":
                        return;
                    default:
                        Logger.Warning("Invalid choice.");
                        break;
                }
            }
        }

        // --- 2. MACHINE MANAGEMENT ---
        private void MachineManagementMenu()
        {
            bool stayInMenu = true;
            while (stayInMenu)
            {


                Console.WriteLine("\n--- Machine Management ---");
                Console.WriteLine("1. Display All Machines");
                Console.WriteLine("2. Start a Machine");
                Console.WriteLine("3. Stop a Machine");
                Console.WriteLine("4. Send Machine to Maintenance");
                Console.WriteLine("5. Inspect Machine Parts");
                Console.WriteLine("0. Back to Main Menu");
                Console.Write("Select an option: ");

                string choice = Console.ReadLine()!;
                Machine[] machines = _factory.GetMachines();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("\n=== FACTORY MACHINES ===");
                        foreach (var m in machines)
                        {
                            Console.WriteLine($"ID: {m.Id} | Name: {m.Name} | Status: {m.Status} | Condition: {m.Condition}");
                        }
                        Console.WriteLine("========================");
                        break;
                    case "2":
                        Console.Write("Enter Machine ID to start: ");
                        if (int.TryParse(Console.ReadLine(), out int startId))
                        {
                            Machine target = Array.Find(machines, m => m.Id == startId);
                            if (target != null) target.Start();
                            else Logger.Error("Machine not found.");
                        }
                        break;
                    case "3":
                        Console.Write("Enter Machine ID to stop: ");
                        if (int.TryParse(Console.ReadLine(), out int maintId))
                        {
                            Machine target = Array.Find(machines, m => m.Id == maintId);
                            if (target != null) target.Stop();
                            else Logger.Error("Machine not found.");
                        }
                        break;
                    case "4":
                        Console.Write("Enter Machine ID for maintenance: ");
                        if (int.TryParse(Console.ReadLine(), out maintId))
                        {
                            Machine target = Array.Find(machines, m => m.Id == maintId);
                            if (target != null) target.SetToMaintenance();
                            else Logger.Error("Machine not found.");
                        }
                        else
                        {
                            Logger.Error("Invalid ID format.");
                        }
                        break;
                    case "5":
                        Console.Write("Enter Machine ID to inspect parts: ");
                        if (int.TryParse(Console.ReadLine(), out int inspectId))
                        {
                            Machine target = Array.Find(machines, m => m.Id == inspectId);
                            if (target != null)
                            {
                                Console.WriteLine($"\n=== INSPECTING PARTS FOR: {target.Name.ToUpper()} ===");
                                if (target.Parts != null && target.Parts.Length > 0)
                                {
                                    foreach (var part in target.Parts)
                                    {
                                        // Apelăm metoda polimorfică pentru fiecare piesă în parte
                                        part.Inspect();
                                    }
                                }
                                else
                                {
                                    Logger.Warning("This machine has no component parts installed.");
                                }
                                Console.WriteLine("===========================================");
                            }
                            else
                            {
                                Logger.Error("Machine not found.");
                            }
                        }
                        else
                        {
                            Logger.Error("Invalid ID format.");
                        }
                        break;
                    case "0":
                        return;
                    default:
                        Logger.Warning("Invalid choice.");
                        break;
                }
            }
        }

        // --- 3. PRODUCT MANAGEMENT ---
        private void ProductManagementMenu()
        {
            bool stayInMenu = true;
            while (stayInMenu)
            {
                Console.WriteLine("\n--- Product Management ---");
                Console.WriteLine("1. Display Inventory");
                Console.WriteLine("2. Search Product by ID");
                Console.WriteLine("3. Sale a product");
                Console.WriteLine("0. Back to Main Menu");
                Console.Write("Select an option: ");

                string choice = Console.ReadLine()!;
                switch (choice)
                {
                    case "1":
                        Console.WriteLine("\n=== WAREHOUSE INVENTORY ===");
                        Product[] inventory = _factory.GetInventory();
                        foreach (var p in inventory)
                        {
                            p.DisplayInfo();
                        }
                        break;
                    case "2":
                        Console.Write("Enter Product ID to search: ");
                        if (int.TryParse(Console.ReadLine(), out int id))
                        {
                            _factory.SearchProduct(id);
                        }
                        else
                        {
                            Logger.Error("Invalid ID format.");
                        }
                        break;
                    case "3": 
                        Console.Write("Enter Product ID to sell: ");
                        if (int.TryParse(Console.ReadLine(), out int prodId))
                        {
                            Console.Write("Enter Quantity to sell: ");
                            if (int.TryParse(Console.ReadLine(), out int qty))
                            {
                                Console.Write("Enter Sales Agent ID (e.g., 5): ");
                                if (int.TryParse(Console.ReadLine(), out int agentId))
                                {
                                    _factory.ProcessSale(prodId, qty, agentId);
                                }
                                else
                                {
                                    Logger.Error("Invalid Agent ID format.");
                                }
                            }
                            else
                            {
                                Logger.Error("Invalid Quantity format.");
                            }
                        }
                        else
                        {
                            Logger.Error("Invalid Product ID format.");
                        }
                        break;
                    case "0":
                        stayInMenu = false;
                        return;
                    default:
                        Logger.Warning("Invalid choice.");
                        break;
                }
            }
        }

        // --- 4. PRODUCTION (WORKFLOW) ---
        private void ProductionMenu()
        {
            Console.WriteLine("\n--- Production Simulation ---");
            Logger.Info("Simulating a production cycle using available employees and machines...");

            Employee[] employees = _factory.GetEmployees();
            Machine[] machines = _factory.GetMachines();

            if (employees.Length == 0 || machines.Length == 0)
            {
                Logger.Error("Cannot start production. Factory needs at least one employee and one machine.");
                return;
            }

            // Exemplu de delegare a logicii: Căutăm primul operator și îi dăm comanda să pornească prima mașină
            MachineOperator operatorEmp = Array.Find(employees, e => e is MachineOperator) as MachineOperator;
            if (operatorEmp != null)
            {
                operatorEmp.TargetMachine = machines[0];
                operatorEmp.Work(); // Va apela polimorfic metoda din clasa MachineOperator
            }
            else
            {
                Logger.Warning("No Machine Operator found on shift!");
            }
        }
        private void AddNewEmployeeInteractively()
        {
            Console.WriteLine("\n=== ADD NEW EMPLOYEE ===");

            // 1. Citim ID-ul
            Console.Write("Enter a unique numeric ID: ");
            if (!int.TryParse(Console.ReadLine(), out int newId))
            {
                Logger.Error("Invalid ID format. Must be a number.");
                return;
            }

            // 2. Citim Numele
            Console.Write("Enter Last Name: ");
            string lastName = Console.ReadLine()!;

            Console.Write("Enter First Name: ");
            string firstName = Console.ReadLine()!;

            // 3. Selectăm Rolul (Acesta va determina Clasa și Departamentul)
            Console.WriteLine("\nSelect Employee Role:");
            Console.WriteLine("1. Director");
            Console.WriteLine("2. Production Manager");
            Console.WriteLine("3. Engineer");
            Console.WriteLine("4. Technician");
            Console.WriteLine("5. Machine Operator");
            Console.WriteLine("6. Warehouse Operator");
            Console.WriteLine("7. Sales Agent");
            Console.WriteLine("8. Accountant");
            Console.Write("Choice: ");

            string roleChoice = Console.ReadLine()!;
            Employee newEmployee = null;

            // Instanțiem polimorfic clasa corectă pe baza alegerii
            switch (roleChoice)
            {
                case "1": newEmployee = new Director(newId, lastName, firstName); break;
                case "2": newEmployee = new ProductionManager(newId, lastName, firstName); break;
                case "3": newEmployee = new Engineer(newId, lastName, firstName); break;
                case "4": newEmployee = new Technician(newId, lastName, firstName); break;
                case "5": newEmployee = new MachineOperator(newId, lastName, firstName); break;
                case "6": newEmployee = new WarehouseOperator(newId, lastName, firstName); break;
                case "7": newEmployee = new SalesAgent(newId, lastName, firstName); break;
                case "8": newEmployee = new Accountant(newId, lastName, firstName); break;
                default:
                    Logger.Error("Invalid role selected. Employee creation aborted.");
                    return;
            }

            // 4. Salvăm în sistem (metoda din FactoryManagement verifică dacă e loc)
            if (newEmployee != null)
            {
                _factory.AddEmployee(newEmployee);
            }
        }
    }
}