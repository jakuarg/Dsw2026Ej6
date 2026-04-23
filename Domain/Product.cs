using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Dynamic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace Dsw2026Ej6.Domain
{
    public class Product
    {
        private long code;
        private string description;
        private bool active;
        private double price;
        private float tax = 0.21f;
        private int stock;
        private DateTime date { get; }
        private bool internalUse { get; set; }

        public enum Presentation
        {
            I,
            S,
            K,
            E,
            P
        }
        public Presentation Pres { get; }

        //Getters
        public long GetCode() => this.code;
        public string GetDescription() => this.description;
        public bool GetActive() => this.active;
        public double GetPrice() => this.price;
        public float GetTax() => this.tax;
        public int GetStock() => this.stock;
        public Presentation GetPresentation() => this.Pres;
        public DateTime GetDate() => this.date;
        public bool GetInternal() => this.internalUse;

        //Setters
        public void SetTax(float valor) => this.tax = valor;
        public void SetInternal (bool valor) => this.internalUse = valor;

        //Constructor
        public Product(long codigo, string descripcion, double precio, char presentacion)
        {
            this.code = codigo;
            this.description = descripcion;
            this.price = precio;
            this.active = true;
            this.date = DateTime.Now;
            this.internalUse = false;
            char presentacionMayus = char.ToUpper(presentacion);
            switch (presentacionMayus)
            {
                case 'I':
                    Pres = Presentation.I;
                    break;
                case 'S':
                    Pres = Presentation.S;
                    break;
                case 'K':
                    Pres = Presentation.K;
                    break;
                case 'E':
                    Pres = Presentation.E;
                    break;
                case 'P':
                    Pres = Presentation.P;
                    break;
                default:
                    Pres = Presentation.I;
                    break;
            }
        }

        public void Deactivate() => this.active = false;

        public double GetFinalPrice() => price * (1 + tax);

        public string GetDetailedInfo()
        {
            string msgStock = "";
            if (active)
            {
                if (stock > 0)
                {
                    msgStock = "Disponible";
                }
                else
                {
                    msgStock = "Sin Stock";
                }
            }
            else
            {
                msgStock = "No disponible";
            }

            string texto = $"[{code}] {description}[{Pres}]: ${price} - {msgStock}";

            return texto;
        }

        public void IncreaseStock() => stock++;

        public void DecreaseStock()
        {
            if (stock > 0)
                stock--;
            if (stock < 0)
                stock = 0;
        }

        public void IncreaseStock(int aumentar)
        {
            if (aumentar >= 0) stock += aumentar;
        }

        public double GetPricePerFraction(int cantidadFracciones)
        {
            if (cantidadFracciones <= 0 || Pres != Presentation.K)
                return 0;

            return price / cantidadFracciones;
        }

        public string GetPackaging()
        {
            switch (Pres)
            {
                case Presentation.I:
                    return "Envase Individual";
                case Presentation.S:
                    return "Empaque Secundario";
                case Presentation.K:
                    return "Pack";
                case Presentation.E:
                    return "Eco-friendly";
                case Presentation.P:
                    return "Premium";
                default:
                    return "Unknown";
            }
        }
        public void Update(string description, double price = 0, float tax = 0.21f)
        {
            if (!string.IsNullOrWhiteSpace(description))
            {
                this.description = description;
            }
            if (price > 0)
            {
                this.price = price;
            }
            if (tax >= 0 || tax != tax)
            {
                this.tax = tax;
            }
        }
        /*Estos métodos van a tener ambiguedad si llamo a GetInfo(), ya que ambos tienen parametros opcionales,
        la solucion es usar argumentos con su nombre:
        public string GetInfo(bool includeTax = true)
        {
            if (includeTax)
            {
                return $"{description} ${GetFinalPrice()})";
            }
            return $"({description} ${price})";
        }
        public string GetInfo(string prefix = "Producto")
        {
            return $"{prefix}: {description})";
        }*/
        public string GetInfo(bool includeTax = true)
        {
            double finalPrice = includeTax ? GetFinalPrice() : price;
            return $"{description} {finalPrice:C}";
        }
        public string GetInfo(string prefix = "Producto")
        {
            return $"{prefix} {description}";
        }
        public string GetInfo(bool includeTax, bool includeStock = true)
        {
            string baseInfo = GetInfo(includeTax); // Reutilizamos la lógica del 1.a
            return includeStock ? $"{baseInfo} - Stock: {stock}" : baseInfo;
        }
    }
}
