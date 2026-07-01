namespace Factory
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Product[] products = {
                new Shirt(10, "Shirt A", DateTime.Now, ProductCategory.Clothing, MaterialType.Cotton, 50, 10.0, 20.0, ClothingSize.XL, SleeveType.Short, "Round"),
                new Hat(12, "Hat B", DateTime.Now, ProductCategory.Accessories, MaterialType.Wool, 30, 15.0, 30.0, "M", "Baseball"),
                new Uniform(13, "Uniform C", DateTime.Now, ProductCategory.Uniforms, MaterialType.Polyester, 20, 25.0, 50.0, ClothingSize.L, "Firefigther")
            };
            foreach (Product product in products)
            {
                product.DisplayInfo();
            }
        }
    }
}
