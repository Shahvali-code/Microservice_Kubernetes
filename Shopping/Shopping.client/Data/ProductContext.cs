using Shopping.client.Models;

namespace Shopping.client.Data
{
    public static class ProductContext
    {
        public static readonly List<Product> Products = new List<Product>()
        {
            new Product()
            {
                ProductID = "P1",
                ProductName = "Iphone",
                Description = "Launched a dual screen smartphone.",
                Category = "SmartPhone",
                ImageFile = "Iphone.png",
                Price = 100
            },
            new Product()
            {
                ProductID = "P2",
                ProductName = "Samsung",
                Description = "Advanced technology for good display.",
                Category = "SmartPhone",
                ImageFile = "Samsung.png",
                Price = 95
            },
            new Product()
            {
                ProductID = "P3",
                ProductName = "OnePlus",
                Description = "Good Flagship Phone.",
                Category = "SmartPhone",
                ImageFile = "Oneplus.png",
                Price = 90
            },
            new Product()
            {
                ProductID = "P4",
                ProductName = "Oppo",
                Description = "Good Camera.",
                Category = "SmartPhone",
                ImageFile = "Oppo.png",
                Price = 85
            },
            new Product()
            {
                ProductID = "P5",
                ProductName = "Vivo",
                Description = "Dslr feel like camera, good for video and selfies.",
                Category = "SmartPhone",
                ImageFile = "Vivo.png",
                Price = 80
            },
            new Product()
            {
                ProductID = "P6",
                ProductName = "Realme",
                Description = "Overall good smartphone.",
                Category = "SmartPhone",
                ImageFile = "Realme.png",
                Price = 75
            }
        };
    }
}
