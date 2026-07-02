using System;
using System.Collections.Generic;
using System.Text;

namespace Factory
{
    public abstract class Employee
    {
        public int Id { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string Title { get; set; }
        public Department Department { get; set; }
       
        public Employee(int id, string lastName, string firstName) 
        {
            Id = id;
            LastName = lastName;
            FirstName = firstName;
            Title = "";
        }
        public abstract void Work();
    }
    //functie administrativă și de supervizare, neavând dreptul să opereze mașinile din fabrică.  
    public class Director:Employee
    {
        public double BudgetProposal { get; set; }
        public Director(int id, string lastName, string firstName):base(id, lastName, firstName)
        {
            Title = "Director";
            Department = Department.Administration;
        }
        public override void Work()
        {
            Logger.Info($"The {Title} is overseeing operations.");
            ViewReports();
            if (BudgetProposal > 0)
            {
                ApproveBudget(BudgetProposal);
                BudgetProposal = 0; // Resetare după procesare
            }
        }
        public void ViewReports()
        {
            Logger.Info("Director is reviewing production statistics.");
        }
        // directorul poate aproba in functie de bugetul alocat
        public bool ApproveBudget(double proposedBudget)
        {
            if (proposedBudget <= 0) return false;

            //bugetul peste 50000 cere aprobare externa
            if (proposedBudget < 50000)
                return true;
            else
                return false;
        }

    }
    //poate rula validări de prețuri pentru a se asigura că produsele nu au costuri de producție sau prețuri de vânzare negative
    public class Accountant : Employee
    {
        public Product ProductToValidate { get; set; }
        public Accountant(int id, string lastName, string firstName) : base(id, lastName, firstName)
        {
            Title = "Accountant";
            Department = Department.Administration;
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
        //valideaza ca produsul sa aiba un pret valid
        public bool ValidateProductPrice(double productionCost, double sellingPrice)
        {
            //costulde producere si sellingPrice nu pot fi negative 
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
    //are responsabilitatea exclusivă de a lansa comenzi de producție
    //decide ce articole textile (cămăși, pantaloni, jachete) au prioritate
    public class ProductionManager:Employee
    {
        public ProductCategory SelectedCategory { get; set; }
        public int OrderQuantity { get; set; }
        public ProductionManager(int id, string lastName, string firstName) : base(id, lastName, firstName)
        {
            Title = "Production Manager";
            Department = Department.Production;
        }
        public override void Work()
        {
            Logger.Info($"The {Title} is planning the factory workflow.");
            if (OrderQuantity > 0)
            {
                CreateOrder(SelectedCategory, OrderQuantity);
                OrderQuantity = 0; // Resetare sarcină
            }
        }
        //creaza o comanda doar daca cantitatea e valida
        public bool CreateOrder(ProductCategory category, int quantity)
        {
            if(quantity <= 0)
            {
                return false;
            }
            Console.WriteLine($"Production order created for {quantity} items of {category}");
            return true;
        }
    }
    //Monitorizează buna funcționare a sistemelor tehnologice și rulează programe de diagnosticare
    //un inginer trebuie să inspecteze obligatoriu o mașină înainte ca starea de mentenanță
    //a acesteia să poată fi finalizată de către tehnician
    public class Engineer : Employee
    {
        public Machine MachineToInspect { get; set; }
        public Engineer(int id, string lastName, string firstName) : base(id, lastName, firstName)
        {
            Title = "Engineer";
            Department = Department.Production;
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
        //inspecteaza masina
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
    //Este singurul angajat autorizat să pornească utilajele tehnologice
    //(cum ar fi mașina de cusut sau mașina de croit) pentru a începe execuția unei comenzi
    public class MachineOperator : Employee
    {
        public Machine TargetMachine { get; set; }
        public MachineOperator(int id, string lastName, string firstName) : base(id, lastName, firstName)
        {
            Title = "Machine Operator";
            Department = Department.Production;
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
    //Execută lucrările de reparație și întreținere programată pentru utilaje și înlocuiește componentele uzate (Machine Parts)
    //tehnicianul nu poate efectua reparații asupra unei mașini în timp ce aceasta este în stare de funcționare (Running)
    public class Technician : Employee
    {
        public Machine MachineToRepair { get; set; }
        public Technician(int id, string lastName, string firstName) : base(id, lastName, firstName)
        {
            Title = "Technician";
            Department = Department.Maintenance;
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
        //repara masina daca are nevoie
        public bool RepairMachine(Machine machine)
        {
            //daca masina e in functiune nu poate fi reparata
            if (machine.Status == MachineStatus.Running)
            {
                Logger.Error($"[SECURITY] Technician {LastName} cannot repair {machine.Name} while it is running!");
                return false;
            }
            machine.Condition = MachineCondition.Excellent; 
            return true;
        }
    }
    //După ce o mașină finalizează execuția unor articole vestimentare, operatorul de depozit
    //preia produsele și le transferă fizic și digital în stocul fabricii.
    public class WarehouseOperator: Employee
    {
        public Product ProductToReceive { get; set; }
        public int QuantityToReceive { get; set; }
        public WarehouseOperator(int id, string lastName, string firstName) : base(id, lastName, firstName)
        {
            Title = "Warehouse Operator";
            Department = Department.Warehouse;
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
                    // Actualizăm stocul real al produsului
                    ProductToReceive.Quantity = updatedInventory;
                    Logger.Success($"[LOGIC] Warehouse Operator {LastName} physically and digitally transferred {QuantityToReceive} units of {ProductToReceive.Name} to storage. New stock level: {ProductToReceive.Quantity}");
                }
                else
                {
                    Logger.Warning($"[LOGIC] Warehouse Operator {LastName} rejected the transfer: manufactured quantity ({QuantityToReceive}) is invalid.");
                }

                // Resetare sarcină după execuție
                ProductToReceive = null;
                QuantityToReceive = 0;
            }
        }
        //adauga cantitati la stocul curent
        public int ReceiveProductsToInventory(int currentInventory, int manufacturedQuantity)
        {
            if (manufacturedQuantity > 0)
            {
                return currentInventory + manufacturedQuantity;
            }

            // Dacă cantitatea nu e validă, returnează stocul nemodificat
            return currentInventory;
        }
    }
    //Gestionează relația cu clienții și procesează comenzile de livrare a hainelor către cumpărători.
    //Logica sa de business nu îi permite să vândă produse care nu figurează ca fiind disponibile în inventar ,
    //iar finalizarea cu succes a unei tranzacții scade automat cantitatea din stocul fabricii.
    public class SalesAgent : Employee
    {
        public Product ProductToSell { get; set; }
        public int SaleQuantity { get; set; }
        public SalesAgent(int id, string lastName, string firstName) : base(id, lastName, firstName)
        {
            Title = "Salesperson";
            Department = Department.Sales;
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
                }
                SaleQuantity = 0; // Resetare sarcină
                ProductToSell = null;
            }
        }
        // Logic: Sells product by checking available inventory and modifying it via reference.
        public bool SellProduct(int requestedQuantity, ref int inventoryQuantity)
        {
            // A Sales Agent cannot sell products that are not available in inventory
            // Product quantity can never become negative[cite: 1].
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

