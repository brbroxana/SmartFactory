using System;
using System.Collections.Generic;
using System.Text;

namespace Factory
{
    public abstract class Employee
    {
        private static int _nextId = 1; // Static counter for unique IDs
        public int Id { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string Title { get; set; }
        public Department Department { get; set; }
       
        public Employee(string lastName, string firstName) 
        {
            Id = _nextId++;
            LastName = lastName;
            FirstName = firstName;
            Title = "";
        }
        public abstract void Work();
    }
    //Administrative and supervisory role, without the right to operate the machines in the factory. 
    public class Director:Employee
    {
        private double BudgetProposal;
        public Director(string lastName, string firstName):base(lastName, firstName)
        {
            Title = "Director";
            Department = Department.Administration;
        }
        public void SetBudgetProposal(double budget)
        {
            BudgetProposal = budget;
        }
        public override void Work()
        {
            Logger.Info($"The {Title} is overseeing operations.");
            ViewReports();
            if (BudgetProposal > 0)
            {
                ApproveBudget(BudgetProposal);
                BudgetProposal = 0; // Reset after processing
            }
        }
        public void ViewReports()
        {
            Logger.Info("Director is reviewing production statistics.");
        }
        //The director can approve budgets up to 50,000; anything above that requires external approval
        public bool ApproveBudget(double proposedBudget)
        {
            if (proposedBudget <= 0) return false;
            if (proposedBudget < 50000)
                return true;
            else
                return false;
        }

    }
    //Responsible for financial management, including validating the production costs and selling prices of products
    public class Accountant : Employee
    {
        private Product? ProductToValidate;
        public Accountant(string lastName, string firstName) : base(lastName, firstName)
        {
            Title = "Accountant";
            Department = Department.Administration;
        }
        
        public void SetProductToValidate(Product product)
        {
            ProductToValidate = product;
        }

        public override void Work()
        {
            Logger.Info($"The {Title} is managing factory finances.");
            if (ProductToValidate != null)
            {
                bool isValid = ValidateProductPrice(ProductToValidate.ProductionCost, ProductToValidate.SellingPrice);
                if (isValid)
                    Logger.Success($"Financial validation passed for product: {ProductToValidate.Name}.");
                else
                    Logger.Error($"Financial validation FAILED for product: {ProductToValidate.Name}.");

                ProductToValidate = null;
            }
        }
        //Validates that the selling price is not lower than the production cost and that both values are non-negative
        public bool ValidateProductPrice(double productionCost, double sellingPrice)
        { 
            if (productionCost < 0 && sellingPrice < 0)
                return false;

            if (sellingPrice >= productionCost)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
    //Responsible for planning and coordinating the production process,
    //including creating production orders based on product categories and quantities
    public class ProductionManager : Employee
    {
        private ProductCategory SelectedCategory;
        private int OrderQuantity;
        public ProductionManager(string lastName, string firstName) : base(lastName, firstName)
        {
            Title = "Production Manager";
            Department = Department.Production;
        }
        public void SetProductionOrder(ProductCategory category, int quantity)
        {
            SelectedCategory = category;
            OrderQuantity = quantity;
        }
        public override void Work()
        {
            Logger.Info($"The {Title} is planning the factory workflow.");
            if (OrderQuantity > 0)
            {
                CreateOrder(SelectedCategory, OrderQuantity);
                OrderQuantity = 0;// Reset after processing
            }
        }
        //Creates a production order for a specific product category and quantity
        public bool CreateOrder(ProductCategory category, int quantity)
        {
            if (quantity <= 0)
            {
                return false;
            }
            Console.WriteLine($"Production order created for {quantity} items of {category}");
            return true;
        }
    }
    //Responsible for inspecting the machines and approving maintenance requests
    public class Engineer : Employee
    {
        private Machine? MachineToInspect;
        public Engineer(string lastName, string firstName) : base(lastName, firstName)
        {
            Title = "Engineer";
            Department = Department.Production;
        }
        public void SetMachineToInspect(Machine machine)
        {
            MachineToInspect = machine;
        }
        public override void Work()
        {
            Logger.Info($"The {Title} is monitoring technological systems.");
            if (MachineToInspect != null) 
            {
                ApproveMaintenance(MachineToInspect);
                MachineToInspect = null;
            }
        }
        //Approves maintenance for a machine if it is currently in maintenance status,
        //changing its status to stopped
        public bool ApproveMaintenance(Machine machine)
        {
            if(machine.Status == MachineStatus.Maintenance)
            {
                machine.Status = MachineStatus.Stopped;
                return true;
            }
            return false;
        }
    }
    //He is the only employee authorized to start the technological machinery
    //(like the sewing machine or the cutting machine) to begin the execution of an order
    public class MachineOperator : Employee
    {
        private Machine? TargetMachine;
        public MachineOperator(string lastName, string firstName) : base(lastName, firstName)
        {
            Title = "Machine Operator";
            Department = Department.Production;
        }
        public void SetTargetMachine(Machine machine)
        {
            TargetMachine = machine;
        }
        public override void Work()
        {
            Logger.Info($"The {Title} is preparing the machines for work.");
            if(TargetMachine != null)
            {
                bool started = TargetMachine.Start();
                if (started)
                    Logger.Success($"[LOGIC] Operator {LastName} successfully started {TargetMachine.Name}.");
                TargetMachine = null;
            }
        }
    }
    //Carries out repair and scheduled maintenance work for equipment and replaces worn-out components (Machine Parts) 
    // the technician cannot perform repairs on a machine while it is running (Running)
    public class Technician : Employee
    {
        private Machine? MachineToRepair;
        public Technician(string lastName, string firstName) : base(lastName, firstName)
        {
            Title = "Technician";
            Department = Department.Maintenance;
        }
        public void SetMachineToRepair(Machine machine)
        {
            MachineToRepair = machine;
        }
        public override void Work()
        {
            Logger.Info($"The {Title} is on standby for maintenance.");
            if (MachineToRepair != null)
            {
                bool repaired = RepairMachine(MachineToRepair);
                if (repaired)
                    Logger.Success($"[LOGIC] Technician {LastName} completed physical repairs on {MachineToRepair.Name}.");
                MachineToRepair = null;
            }
        }
        //Repaires the machine if needed
        public bool RepairMachine(Machine machine)
        {
            //If the car is running it can't be repaired
            if (machine.Status == MachineStatus.Running)
            {
                Logger.Error($"[SECURITY] Technician {LastName} cannot repair {machine.Name} while it is running!");
                return false;
            }
            machine.Condition = MachineCondition.Excellent; 
            return true;
        }
    }
    //After a machine finishes making some clothing items, the warehouse operator picks up the products
    //and transfers them both physically and digitally into the factory's stock.
    public class WarehouseOperator: Employee
    {
        private Product? ProductToReceive;
        private int QuantityToReceive;
        public WarehouseOperator(string lastName, string firstName) : base(lastName, firstName)
        {
            Title = "Warehouse Operator";
            Department = Department.Warehouse;
        }
        public void SetProductToReceive(Product product, int quantity)
        {
            ProductToReceive = product;
            QuantityToReceive = quantity;
        }
        public override void Work()
        {
            Logger.Info($"The {Title} is managing the inventory.");
            if (ProductToReceive != null && QuantityToReceive > 0)
            {
                int previousInventory = ProductToReceive.Quantity;
                int updatedInventory = ReceiveProductsToInventory(previousInventory, QuantityToReceive);

                if (updatedInventory > previousInventory)
                {
                    // Updating the actual stock of the product
                    ProductToReceive.Quantity = updatedInventory;
                    Logger.Success($"[LOGIC] Warehouse Operator {LastName} physically and digitally transferred {QuantityToReceive} units of {ProductToReceive.Name} to storage. New stock level: {ProductToReceive.Quantity}");
                }
                else
                {
                    Logger.Warning($"[LOGIC] Warehouse Operator {LastName} rejected the transfer: manufactured quantity ({QuantityToReceive}) is invalid.");
                }

                //Reset after execution
                ProductToReceive = null;
                QuantityToReceive = 0;
            }
        }
        // Receives products into inventory by adding the manufactured quantity to the current inventory
        public int ReceiveProductsToInventory(int currentInventory, int manufacturedQuantity)
        {
            if (manufacturedQuantity > 0)
            {
                return currentInventory + manufacturedQuantity;
            }
            // If the manufactured quantity is zero or negative, we do not update the inventory
            return currentInventory;
        }
    }
    //Manages the relationship with customers and processes clothing delivery orders to buyers. 
    //Its business logic does not allow it to sell products that are not listed as available in inventory,
    //and successfully completing a transaction automatically decreases the quantity in the factory stock.
    public class SalesAgent : Employee
    {
        private Product? ProductToSell;
        private int SaleQuantity;
        public SalesAgent(string lastName, string firstName) : base(lastName, firstName)
        {
            Title = "Salesperson";
            Department = Department.Sales;
        }
        public void SetProductToSell(Product productToSell, int saleQuantity)
        {
            ProductToSell = productToSell;
            SaleQuantity = saleQuantity;
        }
        public override void Work()
        {
            Logger.Info($"The {Title} negotiates with the clients.");
            if (ProductToSell != null && SaleQuantity > 0)
            {
                int currentInventory = ProductToSell.Quantity;
                bool success = SellProduct(SaleQuantity, ref currentInventory);

                if (success)
                {
                    ProductToSell.Quantity = currentInventory;
                    Logger.Success($"[LOGIC] Sales Agent {LastName} successfully sold {SaleQuantity} units of {ProductToSell.Name}. New stock: {ProductToSell.Quantity}");
                }
                SaleQuantity = 0;
                ProductToSell = null;
            }
        }
        // Sells product by checking available inventory and modifying it via reference
        public bool SellProduct(int requestedQuantity, ref int inventoryQuantity)
        {
            // A Sales Agent cannot sell products that are not available in inventory
            // Product quantity can never become negative
            if (requestedQuantity <= 0 || inventoryQuantity < requestedQuantity)
            {
                return false;
            }

            // The inventory quantity must decrease after a successful sale
            inventoryQuantity -= requestedQuantity;
            return true;
        }

    }
}

