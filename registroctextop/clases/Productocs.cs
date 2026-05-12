using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace registroctextop.clases
{
    /// <summary>
    ///  GUTIERREZ RUIZ EVELYN PAMELA 12/05/2026
    ///  Esta clase representa un producto con sus propiedades Id, Nombre y Precio.
    /// </summary>
    public class Productocs
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public double Precio { get; set; }

        public Productocs(int id, string nombre, double precio) 
        {
            Id = id;
            Nombre = nombre;
            Precio = precio;
        }
    }
}
