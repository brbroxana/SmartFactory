using System;
using System.Collections.Generic;
using System.Text;

namespace Factory
{
    public class FactoryManagement
    {
        public string FactoryName { get; private set; }

        // Relațiile de compoziție definite în specificații: Factory -> Entity[] 
        private Employee[] _employees;
        private Machine[] _machines;
        private Product[] _inventory;

        // Contoare interne pentru a ține evidența numărului curent de elemente adăugate
        private int _employeeCount;
        private int _machineCount;
        private int _productCount;

        // Constructorul inițializează capacitatea maximă a fabricii 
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

        // --- MANAGEMENT ANGAJAȚI  ---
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
            // Returnăm doar elementele valide, nu tot tabloul cu spații null
            Employee[] activeEmployees = new Employee[_employeeCount];
            Array.Copy(_employees, activeEmployees, _employeeCount);
            return activeEmployees;
        }

        // Șterge un angajat pe baza ID-ului și rearanjează tabloul
        public bool RemoveEmployee(int id)
        {
            for (int i = 0; i < _employeeCount; i++)
            {
                if (_employees[i].Id == id)
                {
                    string removedName = $"{_employees[i].FirstName} {_employees[i].LastName}";

                    // Mutăm toate elementele următoare cu o poziție la stânga pentru a acoperi golul
                    for (int j = i; j < _employeeCount - 1; j++)
                    {
                        _employees[j] = _employees[j + 1];
                    }

                    // Ștergem ultima referință care a rămas duplicată și scădem contorul
                    _employees[_employeeCount - 1] = null;
                    _employeeCount--;

                    Logger.Success($"Employee {removedName} (ID: {id}) was successfully removed from the system.");
                    return true;
                }
            }

            Logger.Error($"Removal failed: Employee with ID {id} does not exist.");
            return false;
        }

        // Afișează lista completă a angajaților activi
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

        // --- MANAGEMENT UTILAJE---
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

        // --- MANAGEMENT INVENTAR  ---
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

        // Caută un produs în inventar după ID
        public Product SearchProduct(int id)
        {
            for (int i = 0; i < _productCount; i++)
            {
                if (_inventory[i].Id == id)
                {
                    Logger.Success($"Product found: {_inventory[i].Name} (Category: {_inventory[i].Category}). Stock: {_inventory[i].Quantity}");
                    return _inventory[i]; // Returnează referința către produsul găsit
                }
            }

            Logger.Warning($"Search failed: No product found with ID {id} in the warehouse.");
            return null;
        }

        // --- RAPORTARE (Funcționalități suplimentare)  ---
        public void DisplayFactoryOverview()
        {
            Console.WriteLine($"\n=== {FactoryName.ToUpper()} OVERVIEW ===");
            Console.WriteLine($"Total Employees: {_employeeCount} / {_employees.Length}");
            Console.WriteLine($"Total Machines: {_machineCount} / {_machines.Length}");
            Console.WriteLine($"Stored Product Lots: {_productCount} / {_inventory.Length}");
            Console.WriteLine("=====================================");
        }
        // --- LOGICĂ DE VÂNZARE ---
        public bool ProcessSale(int productId, int quantity, int agentId)
        {
            // 1. Căutăm produsul în inventar
            Product targetProduct = null;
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

            // 2. Căutăm agentul de vânzări
            SalesAgent agent = null;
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

            // 3. Delegăm acțiunea către agent setându-i proprietățile contextuale
            agent.ProductToSell = targetProduct;
            agent.SaleQuantity = quantity;

            // 4. Agentul execută munca (aplicând validările de stoc și scăzând cantitatea)
            agent.Work();

            return true;
        }
    }
}
