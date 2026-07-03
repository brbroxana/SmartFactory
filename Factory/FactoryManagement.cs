using System;
using System.Collections.Generic;
using System.Text;

namespace Factory
{
    public class FactoryManagement
    {
        public string FactoryName { get; private set; }

        // Composition relationships
        private Employee[] _employees;
        private Machine[] _machines;
        private Product[] _inventory;

        // Internal counters to keep track of the current number of added items
        private int _employeeCount;
        private int _machineCount;
        private int _productCount;
        public FactoryManagement(string name, int maxEmployees = 100, int maxMachines = 50, int maxProducts = 1000)
        {
            FactoryName = name;

            _employees = new Employee[maxEmployees];
            _machines = new Machine[maxMachines];
            _inventory = new Product[maxProducts];

            _employeeCount = 0;
            _machineCount = 0;
            _productCount = 0;
        }

        // --- Employee management  ---
        public bool AddEmployee(Employee employee)
        {
            if (_employeeCount < _employees.Length)
            {
                _employees[_employeeCount] = employee;
                _employeeCount++;
                Logger.Success($"Employee {employee.FirstName} {employee.LastName} ({employee.Title}) hired at {FactoryName}.");
                return true;
            }
            Logger.Error("Factory is at maximum employee capacity!");
            return false;
        }


        public Employee[] GetEmployees()
        {
            // We only return the valid elements, not the whole array with null spaces
            Employee[] activeEmployees = new Employee[_employeeCount];
            Array.Copy(_employees, activeEmployees, _employeeCount);
            return activeEmployees;
        }

        public bool RemoveEmployee(int id)
        {
            for (int i = 0; i < _employeeCount; i++)
            {
                if (_employees[i].Id == id)
                {
                    string removedName = $"{_employees[i].FirstName} {_employees[i].LastName}";

                    // We move all the following elements one position to the left to fill the gap
                    for (int j = i; j < _employeeCount - 1; j++)
                    {
                        _employees[j] = _employees[j + 1];
                    }

                    // We delete the last reference that remained duplicated and decrease the counter
                    _employees[_employeeCount - 1] = null!;
                    _employeeCount--;

                    Logger.Success($"Employee {removedName} (ID: {id}) was successfully removed from the system.");
                    return true;
                }
            }

            Logger.Error($"Removal failed: Employee with ID {id} does not exist.");
            return false;
        }

        public void DisplayEmployees()
        {
            Console.WriteLine("\n=== FACTORY EMPLOYEES ===");
            if (_employeeCount == 0)
            {
                Logger.Warning("No employees are currently registered.");
                return;
            }

            for (int i = 0; i < _employeeCount; i++)
            {
                var emp = _employees[i];
                Console.WriteLine($"ID: {emp.Id} | Name: {emp.FirstName} {emp.LastName} | Role: {emp.Title} | Dept: {emp.Department}");
            }
            Console.WriteLine("=========================\n");
        }

        // --- Machine management ---
        public bool AddMachine(Machine machine)
        {
            if (_machineCount < _machines.Length)
            {
                _machines[_machineCount] = machine;
                _machineCount++;
                Logger.Success($"Machine {machine.Name} registered in the factory system.");
                return true;
            }
            Logger.Error("Factory is at maximum machine capacity!");
            return false;
        }

        public Machine[] GetMachines()
        {
            Machine[] activeMachines = new Machine[_machineCount];
            Array.Copy(_machines, activeMachines, _machineCount);
            return activeMachines;
        }

        // --- Inventory management  ---
        public bool AddProductToInventory(Product product)
        {
            if (_productCount < _inventory.Length)
            {
                _inventory[_productCount] = product;
                _productCount++;
                Logger.Success($"Product lot {product.Name} (Qty: {product.Quantity}) added to warehouse inventory.");
                return true;
            }
            Logger.Error("Warehouse is full! Cannot store more products.");
            return false;
        }

        public Product[] GetInventory()
        {
            Product[] currentInventory = new Product[_productCount];
            Array.Copy(_inventory, currentInventory, _productCount);
            return currentInventory;
        }

        public Product? SearchProduct(int id)
        {
            for (int i = 0; i < _productCount; i++)
            {
                if (_inventory[i].Id == id)
                {
                    Logger.Success($"Product found: {_inventory[i].Name} (Category: {_inventory[i].Category}). Stock: {_inventory[i].Quantity}");
                    return _inventory[i]; // Return the reference to the found product
                }
            }

            Logger.Warning($"Search failed: No product found with ID {id} in the warehouse.");
            return null;
        }

        public void DisplayFactoryOverview()
        {
            Console.WriteLine($"\n=== {FactoryName.ToUpper()} OVERVIEW ===");
            Console.WriteLine($"Total Employees: {_employeeCount} / {_employees.Length}");
            Console.WriteLine($"Total Machines: {_machineCount} / {_machines.Length}");
            Console.WriteLine($"Stored Product Lots: {_productCount} / {_inventory.Length}");
            Console.WriteLine("=====================================");
        }

        public bool ProcessSale(int productId, int quantity, int agentId)
        {
            Product? targetProduct = null;
            for (int i = 0; i < _productCount; i++)
            {
                if (_inventory[i].Id == productId)
                {
                    targetProduct = _inventory[i];
                    break;
                }
            }

            if (targetProduct == null)
            {
                Logger.Error($"Sale failed: Product with ID {productId} not found in inventory.");
                return false;
            }

            SalesAgent? agent = null;
            for (int i = 0; i < _employeeCount; i++)
            {
                if (_employees[i].Id == agentId && _employees[i] is SalesAgent)
                {
                    agent = (SalesAgent)_employees[i];
                    break;
                }
            }

            if (agent == null)
            {
                Logger.Error($"Sale failed: No Sales Agent found with ID {agentId}.");
                return false;
            }
            agent.SetProductToSell(targetProduct, quantity);
            agent.Work();

            return true;
        }
    }
}
