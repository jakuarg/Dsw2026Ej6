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
        private long _code;
        private string _description;
        private bool _active;
        private double _price;
        private float _tax = 0.21f;
        private int _stock;
        private DateTime _date;
        private bool _internalUse;
        public enum Presentation
        {
            I,
            S,
            K,
            E,
            P
        }
        private Presentation _presentation;

        //Getters
        public long GetCode() => _code;
        public string GetDescription() => _description;
        public bool GetActive() => _active;
        public double GetPrice() => _price;
        public float GetTax() => _tax;
        public int GetStock() => _stock;
        public Presentation GetPresentation() => _presentation;
        public DateTime GetDate() => _date;
        public bool GetInternal() => _internalUse;

        //Setters
        public void SetTax(float valor) => _tax = valor;
        public void SetInternal (bool valor) => _internalUse = valor;

        //Constructor
        public Product(long codigo, string descripcion, double precio, char presentacion)
        {
            _code = codigo;
            _description = descripcion;
            _price = precio;
            _active = true;
            _date = DateTime.Now;
            _internalUse = false;
            char presentacionMayus = char.ToUpper(presentacion);
            switch (presentacionMayus)
            {
                case 'I':
                    _presentation = Presentation.I;
                    break;
                case 'S':
                    _presentation = Presentation.S;
                    break;
                case 'K':
                    _presentation = Presentation.K;
                    break;
                case 'E':
                    _presentation = Presentation.E;
                    break;
                case 'P':
                    _presentation = Presentation.P;
                    break;
                default:
                    _presentation = Presentation.I;
                    break;
            }
        }

        public void Deactivate() => _active = false;

        public double GetFinalPriceUnformatted() => _price * (1 + _tax);
        public string GetFinalPrice() => $"{GetFinalPriceUnformatted():C2}";

        public string GetDetailedInfo()
        {
            string msgStock = "";
            if (_active)
            {
                if (_stock > 0)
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

            string texto = $"[{_code}] {_description}[{_presentation}]: ${_price:C2} - {msgStock}";

            return texto;
        }

        public void IncreaseStock() => _stock++;

        public void DecreaseStock()
        {
            if (_stock > 0)
                _stock--;
            if (_stock < 0)
                _stock = 0;
        }

        public void IncreaseStock(int aumentar)
        {
            if (aumentar >= 0) _stock += aumentar;
        }

        public double GetPricePerFraction(int cantidadFracciones)
        {
            if (cantidadFracciones <= 0 || _presentation != Presentation.K)
                return 0;

            return _price / cantidadFracciones;
        }

        public string GetPackaging()
        {
            switch (_presentation)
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
                _description = description;
            }
            if (price > 0)
            {
                _price = price;
            }
            if (tax >= 0 || _tax != tax)
            {
                _tax = tax;
            }
        }
        /*Estos metOdos van a tener ambiguedad si llamo a GetInfo(), ya q ambos tienen parametros opcionales,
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
            double finalPrice = includeTax ? GetFinalPriceUnformatted() : _price;
            return $"{_description} {finalPrice:C2}";
        }
        public string GetInfo(string prefix = "Producto")
        {
            return $"{prefix} {_description}";
        }
        public string GetInfo(bool includeTax, bool includeStock = true)
        {
            string baseInfo = GetInfo(includeTax); // Reutilizamos la lógica del 1.a
            return includeStock ? $"{baseInfo} - Stock: {_stock}" : baseInfo;
        }
    }
}
