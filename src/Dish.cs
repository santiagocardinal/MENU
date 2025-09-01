using System.Text;

namespace Ucu.Poo.Restaurant
{
    /// <summary>
    /// Representa un platillo individual en el menú del restaurante.
    /// </summary>
    ///
    /// CONOCER NOMBRE
    /// CONOCER PRECIO
    /// CONOCER SI ES VEGETARIANO O NO
    /// 
    public class Dish
    {
        public StringBuilder Name { get; set; }
        public double Price { get; set; }
        public bool IsVegetarian { get; set; }

        public Dish(StringBuilder name, double price, bool isVegetarian)
        {
            this.Name = name;
            this.Price = price;
            this.IsVegetarian = isVegetarian;
        }

    }
}

