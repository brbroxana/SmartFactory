using System;
using System.Collections.Generic;
using System.Text;

namespace Factory
{
    public abstract class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime ProductionDate { get; set; }
        public ProductCategory Category { get; set; }
        public MaterialType Material { get; set; }

        private int _quantity;
        public int Quantity
        {
            get { return _quantity; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Quantity cannot be negative.");
                }
                _quantity = value;
            }
        }
        private double _productionCost;
        public double ProductionCost
        {
            get { return _productionCost; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Production cost cannot be negative.");
                }
                _productionCost = value;
            }
        }

        private double _sellingPrice;
        public double SellingPrice
        {
            get { return _sellingPrice; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Selling price cannot be negative.");
                }
                _sellingPrice = value;
            }
        }

        public Product(int id, string name, DateTime productionDate, MaterialType material, int quantity, double produtionCost, double sellingPrice) 
        {
            Id = id;
            Name = name;
            ProductionDate = productionDate;
            Material = material;
            Quantity = quantity;
            ProductionCost = produtionCost;
            SellingPrice = sellingPrice;
        }

        public double CalculateProfit()
        {
            return SellingPrice - ProductionCost;
        }
        public double CalculateTotalProfit()
        {
            return CalculateProfit() * Quantity;
        }
        public void IncreaseQuantity(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentException("Amount to increase cannot be negative.");
            }
            Quantity += amount;
        }
        public void DecreaseQuantity(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentException("Amount to decrease cannot be negative.");
            }
            if (Quantity - amount < 0)
            {
                throw new InvalidOperationException("Cannot decrease quantity below zero.");
            }
            Quantity -= amount;
        }
        public virtual void DisplayInfo()
        {
            Logger.Info($"Product ID: {Id}");
            Logger.Info($"Name: {Name}");
            Logger.Info($"Production Date: {ProductionDate.ToShortDateString()}");
            Logger.Info($"Category: {Category}");
            Logger.Info($"Quantity: {Quantity}");
            Logger.Info($"Production Cost: {ProductionCost:C}");
            Logger.Info($"Selling Price: {SellingPrice:C}");
            Logger.Info($"Profit per Unit: {CalculateProfit():C}");
            Logger.Info($"Total Profit: {CalculateTotalProfit():C}");
        }
    }
    public class Shirt : Product
    {
        public ClothingSize Size { get; set; }
        public SleeveType Sleeve { get; set; }
        public string CollarType { get; set; }
        public Shirt(int id, string name, DateTime productionDate, ProductCategory category, MaterialType material, int quantity, double productionCost, double sellingPrice, ClothingSize size, SleeveType sleeve, string collarType)
            : base(id, name, productionDate, material, quantity, productionCost, sellingPrice)
        {
            Category = ProductCategory.Clothing;
            Size = size;
            Sleeve = sleeve;
            CollarType = collarType;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Logger.Info($"Size: {Size}");
            Logger.Info($"Sleeve Type: {Sleeve}");
            Logger.Info($"Collar Type: {CollarType}");
            Logger.Info("-----------------------------");
        }
    }

    public class Pants : Product
    {
        public ClothingSize Size { get; set; }
        public string FitType { get; set; }
        public bool HasPockets { get; set; }
        public Pants(int id, string name, DateTime productionDate, ProductCategory category, MaterialType material, int quantity, double productionCost, double sellingPrice, ClothingSize size, string fitType, bool hasPockets)
            : base(id, name, productionDate, material, quantity, productionCost, sellingPrice)
        {
            Category = ProductCategory.Clothing;
            Size = size;
            FitType = fitType;
            HasPockets = hasPockets;
        }
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Logger.Info($"Size: {Size}");
            Logger.Info($"Fit Type: {FitType}");
            Logger.Info($"Has Pockets: {HasPockets}");
            Logger.Info("-----------------------------");
        }
    }

    public class Jacket : Product
    {
        public ClothingSize Size { get; set; }
        public bool IsWaterproof { get; set; }
        public bool HasHood { get; set; }

        public Jacket(int id, string name, DateTime productionDate, ProductCategory category, MaterialType material, int quantity, double productionCost, double sellingPrice, ClothingSize size, bool isWaterproof, bool hasHood)
            : base(id, name, productionDate, material, quantity, productionCost, sellingPrice)
        {
            Category = ProductCategory.Clothing;
            Size = size;
            IsWaterproof = isWaterproof;
            HasHood = hasHood;
        }
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Logger.Info($"Size: {Size}");
            Logger.Info($"Is Waterproof: {IsWaterproof}");
            Logger.Info($"Has Hood: {HasHood}");
            Logger.Info("-----------------------------");
        }
    }
    public class Hat : Product
    {
        public string Size { get; set; }
        public string HatType { get; set; }
       
        public Hat(int id, string name, DateTime productionDate, ProductCategory category, MaterialType material, int quantity, double productionCost, double sellingPrice,string size, string hatType)
            : base(id, name, productionDate, material, quantity, productionCost, sellingPrice)
        {
            Category = ProductCategory.Accessories;
            Size = size;
            HatType = hatType;
        }
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Logger.Info($"Size: {Size}");
            Logger.Info($"Hat Type: {HatType}");
            Logger.Info("-----------------------------");
        }
    }

    public class Scarf : Product
    {
        
        public Scarf(int id, string name, DateTime productionDate, ProductCategory category, MaterialType material, int quantity, double productionCost, double sellingPrice)
            : base(id, name, productionDate, material, quantity, productionCost, sellingPrice)
        {
            Category = ProductCategory.Accessories;
        }
    }

    public class Gloves : Product
    {
        public Gloves(int id, string name, DateTime productionDate, ProductCategory category, MaterialType material, int quantity, double productionCost, double sellingPrice)
            : base(id, name, productionDate, material, quantity, productionCost, sellingPrice)
        {
            Category = ProductCategory.Accessories;
        }
    }

    public class Uniform : Product
    {
        public ClothingSize Size { get; set; }
        public string TargetProfession { get; set; }
        public Uniform(int id, string name, DateTime productionDate, ProductCategory category, MaterialType material, int quantity, double productionCost, double sellingPrice, ClothingSize size, string targetProfession)
            : base(id, name, productionDate, material, quantity, productionCost, sellingPrice)
        {
            Category = ProductCategory.Uniforms;
            Size = size;
            TargetProfession = targetProfession;
        }
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Logger.Info($"Size: {Size}");
            Logger.Info($"Target Profession: {TargetProfession}");
            Logger.Info("-----------------------------");
        }
    }

    public class Apron : Product
    {
        public Apron(int id, string name, DateTime productionDate, ProductCategory category, MaterialType material, int quantity, double productionCost, double sellingPrice)
            : base(id, name, productionDate, material, quantity, productionCost, sellingPrice)
        {
            Category = ProductCategory.Uniforms;
        }
    }

    public class LabCoat : Product
    {
        public ClothingSize Size { get; set; }  
        public LabCoat(int id, string name, DateTime productionDate, ProductCategory category, MaterialType material, int quantity, double productionCost, double sellingPrice, ClothingSize size)
            : base(id, name, productionDate, material, quantity, productionCost, sellingPrice)
        {
            Category = ProductCategory.Uniforms;
            Size = size;
        }
    }

}
