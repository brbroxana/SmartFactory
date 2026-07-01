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
        }
        public abstract void Work();
    }
    //functie administrativă și de supervizare, neavând dreptul să opereze mașinile din fabrică.  
    public class Director:Employee
    {
        public Director(int id, string lastName, string firstName):base(id, lastName, firstName)
        {
            Title = "Director";
            Department = Department.Administration;
        }
        public override void Work()
        {
            Console.WriteLine($"The {Title} is overseeing operations.");
        }
        public void ViewReports()
        {
            Console.WriteLine("Director is reviewing production statistics.");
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
        public Accountant(int id, string lastName, string firstName) : base(id, lastName, firstName)
        {
            Title = "Accountant";
            Department = Department.Administration;
        }
        public override void Work()
        {
            Console.WriteLine($"The {Title} is managing factory finances.");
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
        public ProductionManager(int id, string lastName, string firstName) : base(id, lastName, firstName)
        {
            Title = "Production Manager";
            Department = Department.Production;
        }
        public override void Work()
        {
            Console.WriteLine($"The {Title} is planning the factory workflow.");
        }
        //creaza o comanda doar daca cantitatea e valida
        public bool CreateOrder(ProductCategory category, int quantity)
        {
            if(quantity < 0)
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
        public Engineer(int id, string lastName, string firstName) : base(id, lastName, firstName)
        {
            Title = "Engineer";
            Department = Department.Production;
        }
        public override void Work()
        {
            Console.WriteLine($"The {Title} is monitoring technological systems.");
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
        public MachineOperator(int id, string lastName, string firstName) : base(id, lastName, firstName)
        {
            Title = "Machine Operator";
            Department = Department.Production;
        }
        public override void Work()
        {
            Console.WriteLine($"The {Title} is preparing the machines for work.");
        }
        //masina porneste doar daca nu e stricata sau in mentenanta
        public bool StartMachine(Machine machine)
        {
            if (machine.Status == MachineStatus.Maintenance)
                return false;
            machine.Status = MachineStatus.Running;
            return true;
        }
    }
    //Execută lucrările de reparație și întreținere programată pentru utilaje și înlocuiește componentele uzate (Machine Parts)
    //tehnicianul nu poate efectua reparații asupra unei mașini în timp ce aceasta este în stare de funcționare (Running)
    public class Technician : Employee
    {
        public Technician(int id, string lastName, string firstName) : base(id, lastName, firstName)
        {
            Title = "Technician";
            Department = Department.Maintenance;
        }
        public override void Work()
        {
            Console.WriteLine($"The {Title} is on standby for maintenance.");
        }
        //repara masina daca are nevoie
        public bool RepairMachine(Machine machine)
        {
            //daca masina e in functiune nu poate fi reparata
            if(machine.Status == MachineStatus.Running)
                return false;
            machine.Condition = MachineCondition.Excellent; 
            return true;
        }
    }
    //După ce o mașină finalizează execuția unor articole vestimentare, operatorul de depozit
    //preia produsele și le transferă fizic și digital în stocul fabricii.
    public class WarehouseOperator: Employee
    {
        public WarehouseOperator(int id, string lastName, string firstName) : base(id, lastName, firstName)
        {
            Title = "Warehouse Operator";
            Department = Department.Warehouse;
        }
        public override void Work()
        {
            Console.WriteLine($"The {Title} is managing the inventory.");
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
        public SalesAgent(int id, string lastName, string firstName) : base(id, lastName, firstName)
        {
            Title = "Salesperson";
            Department = Department.Sales;
        }
        public override void Work()
        {
            Console.WriteLine($"The {Title} negotiates with the clients.");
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

