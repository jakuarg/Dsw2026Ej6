using Dsw2026Ej6.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dsw2026Ej6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Product product = new Product(1001, "Auriculares", 15000, 'X');
            Console.WriteLine("=== DATOS INICIALES DEL PRODUCTO ===");
            Console.WriteLine($"Code: {product.GetCode()}");
            Console.WriteLine($"Description: {product.GetDescription()}");
            Console.WriteLine($"Active: {product.GetActive()}");
            Console.WriteLine($"Price: {product.GetPrice()}");
            Console.WriteLine($"Tax: {product.GetTax()}");
            Console.WriteLine($"Stock: {product.GetStock()}");
            Console.WriteLine($"Presentation:{product.GetPresentation()}");
            Console.WriteLine($"Date: {product.GetDate()}");
            Console.WriteLine($"Internal: {product.GetInternal()}");
            Console.WriteLine();
            Console.WriteLine("=== CAMBIO DE IMPUESTO ===");
            product.SetTax(0.105F);
            Console.WriteLine($"Nuevo Impuesto: {product.GetTax()}");
            Console.WriteLine();
            Console.WriteLine("=== PRECIO FINAL ===");
            Console.WriteLine(product.GetFinalPrice());
            //Console.WriteLine(product.GetFinalPriceFormatted());//aca ver
            Console.WriteLine();
            Console.WriteLine("=== TEXTO FORMATEADO DEL PRODUCTO ===");
            Console.WriteLine(product.GetDetailedInfo());
            Console.WriteLine();
            Console.WriteLine("=== STOCK ===");
            product.IncreaseStock();
            Console.WriteLine(product.GetDetailedInfo());
            Console.WriteLine();
            product.DecreaseStock();
            Console.WriteLine(product.GetDetailedInfo());
            Console.WriteLine();
            product.DecreaseStock();
            Console.WriteLine(product.GetDetailedInfo());
            Console.WriteLine();
            product.Deactivate();
            Console.WriteLine(product.GetDetailedInfo());
            Console.WriteLine();
            product.IncreaseStock(5);
            //Añado esto para ver bien q es lo q se actualiza 
            Console.WriteLine($"{product.GetDescription()}");

            Console.WriteLine($"Stock Actual: {product.GetStock()}");
            Console.WriteLine();
            Console.WriteLine("=== PRECIO POR FRACCIÓN ===");
            product = new Product(1002, "Hamburguesa", 7000, 'K');
            Console.WriteLine($"Precio por fracción:{ product.GetPricePerFraction(4)}");
            Console.WriteLine($"Precio por fracción:{ product.GetPricePerFraction(0)}");
            Console.WriteLine();
            Console.WriteLine("=== PRESENTACIÓN (EMPAQUE) ===");
            product = new Product(1002, "Hamburguesa", 7000, 'K');
            Console.WriteLine($"Presentación: {product.GetPackaging()}");
            Console.WriteLine();
            product = new Product(1003, "Gaseosa", 5000, 'I');
            Console.WriteLine($"Presentación: {product.GetPackaging()}");
            Console.WriteLine();
            product = new Product(1004, "Galleta", 3000, 'S');
            Console.WriteLine($"Presentación: {product.GetPackaging()}");
            Console.WriteLine();
            product = new Product(1005, "Mermelada", 2500, 'E');
            Console.WriteLine($"Presentación: {product.GetPackaging()}");
            Console.WriteLine();
            product = new Product(1006, "Dulce de Leche", 8800, 'P');
            Console.WriteLine($"Presentación: {product.GetPackaging()}");
            Console.WriteLine();
            Console.WriteLine("=== ACTUALIZACIÓN ===");
            product = new Product(1002, "Hamburguesa", 7000, 'K');
            product.Update("Hamburguesa x 4");
            Console.WriteLine(product.GetDetailedInfo());
            Console.WriteLine();
            product.Update("Hamburguesa x 4", 10000);
            Console.WriteLine(product.GetDetailedInfo());
            Console.WriteLine();
            product.Update("Hamburguesa x 4", 10000, 0.105F);
            Console.WriteLine(product.GetDetailedInfo());
            Console.WriteLine();
            product.Update("Hamburguesa x 4", tax: 0.05F);
            Console.WriteLine(product.GetDetailedInfo());
            Console.WriteLine();
            Console.WriteLine("=== FIN DE PRUEBAS ===");
        }
    }
}
