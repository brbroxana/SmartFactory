using System;
using System.Collections.Generic;
using System.Text;

namespace Factory
{
    public enum Department
    {
        Production,
        Maintenance,
        Sales,
        Administration,
        Warehouse
    }
    public enum MachineStatus
    {
        Running,
        Stopped,
        Maintenance
    }
    public enum MachineCondition
    {
        Excellent,
        Good,
        Critical
    }
    public enum ProductCategory
    {
        Clothing,
        Accessories,
        Uniforms
    }
    public enum MaterialType
    {
        Cotton,
        Silk,
        Denim,
        Polyester,
        Wool
    }
    public enum Priority
    {
        Low,
        Medium,
        High
    }
    public enum ClothingSize
    {
        XXS,
        XS,
        S,
        M,
        L,
        XL,
        XXL,
        XXXL
    }
    public enum SleeveType
    {
        Short,
        Long,
        Sleeveless
    }

}
