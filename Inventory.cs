using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagementApp
{
    public static class Inventory
    {
        public static BindingList<Product> Products { get; set; } = new BindingList<Product>();
        public static BindingList<Part> AllParts { get; set; } = new BindingList<Part>();

        public static void AddProduct(Product product)
        {
            Products.Add(product);
        }

        public static bool RemoveProduct(int productID)
        {
            var product = Products.FirstOrDefault(p => p.ProductID == productID);
            if (product != null)
            {
                Products.Remove(product);
                return true;
            }
            return false;
        }

        public static Product LookupProduct(int productID)
        {
            return Products.FirstOrDefault(p => p.ProductID == productID);
        }

        public static void UpdateProduct(int productID, Product updatedProduct)
        {
            var product = Products.FirstOrDefault(p => p.ProductID == productID);
            if (product != null)
            {
                int index = Products.IndexOf(product);
                Products[index] = updatedProduct;
            }
        }

        public static void AddPart(Part part)
        {
            AllParts.Add(part);
        }

        public static bool DeletePart(Part part)
        {
            return AllParts.Remove(part);
        }

        public static Part LookupPart(int partID)
        {
            return AllParts.FirstOrDefault(p => p.PartID == partID);
        }

        public static void UpdatePart(Part updatedPart)
        {
            for (int i = 0; i < AllParts.Count; i++)
            {
                if (AllParts[i].PartID == updatedPart.PartID)
                {
                    AllParts[i] = updatedPart;
                    break;
                }
            }
        }

        public static void UpdatePart(int partID, Part updatedPart)
        {
            var part = AllParts.FirstOrDefault(p => p.PartID == partID);
            if (part != null)
            {
                int index = AllParts.IndexOf(part);
                AllParts[index] = updatedPart;
            }
        }
    }
}
