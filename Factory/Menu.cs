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
        private bool CheckAuthorization(string requiredRoles)
        {
            Console.Write($"\nAre you the {requiredRoles}? (yes/no): ");
            string response = Console.ReadLine()?.Trim().ToLower()!;

            if (response == "yes")
            {
                return true;
            }
            else
            {
                Logger.Error($"Access denied. Only the {requiredRoles} can access this menu.");
                return false;
            }
        }

        // Metoda principală care ține aplicația deschisă
        public void Run()
        {
            while (_isRunning)
            {
                Console.WriteLine("\n========== SMART FACTORY MANAGEMENT SYSTEM ==========");
                Console.WriteLine("1. Employee Management"); //doar director
                Console.WriteLine("2. Machine Management"); //cu roluri sa fie doar tehnician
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
                        if(CheckAuthorization("Director"))
                            EmployeeManagementMenu();
                        break;
                    case "2":
                        if (CheckAuthorization("Technician, Machine Operator or Engineer"))
                            MachineManagementMenu();
                        break;
                    case "3":
                        if (CheckAuthorization("Production Manager or Warehouse Operator"))
                            ProductManagementMenu();
                        break;
                    case "4":
                        if (CheckAuthorization("Director or Production Manager"))
                        {
                            SimulateFullWorkflow();
                        }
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
                            Machine target = Array.Find(machines, m => m.Id == startId)!;
                            if (target != null) target.Start();
                            else Logger.Error("Machine not found.");
                        }
                        break;
                    case "3":
                        Console.Write("Enter Machine ID to stop: ");
                        if (int.TryParse(Console.ReadLine(), out int maintId))
                        {
                            Machine target = Array.Find(machines, m => m.Id == maintId)!;
                            if (target != null) target.Stop();
                            else Logger.Error("Machine not found.");
                        }
                        break;
                    case "4":
                        Console.Write("Enter Machine ID for maintenance: ");
                        if (int.TryParse(Console.ReadLine(), out maintId))
                        {
                            Machine target = Array.Find(machines, m => m.Id == maintId)!;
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
                            Machine target = Array.Find(machines, m => m.Id == inspectId)!;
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
        private void SimulateFullWorkflow()
        {
            Console.WriteLine("\n--- Simulating Full Factory Workflow ---");

            // Preluăm datele curente din fabrică
            Employee[] employees = _factory.GetEmployees();
            Machine[] machines = _factory.GetMachines();
            Product[] inventory = _factory.GetInventory();

            if (employees.Length == 0 || machines.Length == 0 || inventory.Length == 0)
            {
                Logger.Error("Simulation failed: Need at least one employee, machine, and product in the factory.");
                return;
            }

            // Luăm o mașină și un produs de test pentru simulare
            Machine targetMachine = machines[0];
            Product targetProduct = inventory[0];

            // 1. DIRECTORUL (Aprobă bugetul)
            Director director = Array.Find(employees, e => e is Director) as Director;
            if (director != null)
            {
                director.SetBudgetProposal(45000); // Sub limita de 50000 setată de tine
                director.Work();
            }

            // 2. CONTABILUL (Validează un preț)
            Accountant accountant = Array.Find(employees, e => e is Accountant) as Accountant;
            if (accountant != null)
            {
                accountant.SetProductToValidate(targetProduct);
                accountant.Work();
            }

            // 3. MANAGERUL DE PRODUCȚIE (Lansează comanda)
            ProductionManager pm = Array.Find(employees, e => e is ProductionManager) as ProductionManager;
            if (pm != null)
            {
                pm.SetProductionOrder(ProductCategory.Clothing, 100);
                pm.Work();
            }
            targetMachine.SetToMaintenance();
            // 4. TEHNICIANUL (Repară mașina)
            Technician technician = Array.Find(employees, e => e is Technician) as Technician;
            if (technician != null)
            {
                technician.SetMachineToRepair(targetMachine);
                technician.Work();
            }

            // 5. INGINERUL (Inspectează o mașină aflată în mentenanță)
            Engineer engineer = Array.Find(employees, static e => e is Engineer) as Engineer;
            if (engineer != null)
            {
                engineer.SetMachineToInspect(targetMachine);
                engineer.Work();
            }


            // 6. OPERATORUL DE MAȘINĂ (Pornește mașina)
            MachineOperator operatorEmp = Array.Find(employees, e => e is MachineOperator) as MachineOperator;
            if (operatorEmp != null)
            {
                operatorEmp.SetTargetMachine(targetMachine);
                operatorEmp.Work();
            }

            // 7. OPERATORUL DE DEPOZIT (Preia marfa nouă)
            WarehouseOperator warehouseOp = Array.Find(employees, e => e is WarehouseOperator) as WarehouseOperator;
            if (warehouseOp != null)
            {
                // Simulăm că s-au produs 50 de bucăți
                warehouseOp.SetProductToReceive(targetProduct, 50);
                warehouseOp.Work();
            }

            // 8. AGENTUL DE VÂNZĂRI (Vinde o parte din marfă)
            SalesAgent salesAgent = Array.Find(employees, e => e is SalesAgent) as SalesAgent;
            if (salesAgent != null)
            {
                // Încearcă să vândă 10 bucăți
                salesAgent.SetProductToSell(targetProduct, 10);
                salesAgent.Work();
            }

            Console.WriteLine("--- End of Workflow Simulation ---\n");
        }
        private void AddNewEmployeeInteractively()
        {
            Console.WriteLine("\n=== ADD NEW EMPLOYEE ===");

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
                case "1": newEmployee = new Director(lastName, firstName); break;
                case "2": newEmployee = new ProductionManager(lastName, firstName); break;
                case "3": newEmployee = new Engineer(lastName, firstName); break;
                case "4": newEmployee = new Technician(lastName, firstName); break;
                case "5": newEmployee = new MachineOperator(lastName, firstName); break;
                case "6": newEmployee = new WarehouseOperator(lastName, firstName); break;
                case "7": newEmployee = new SalesAgent(lastName, firstName); break;
                case "8": newEmployee = new Accountant(lastName, firstName); break;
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