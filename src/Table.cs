using System.Collections.Generic;
using System.Runtime.InteropServices.JavaScript;

namespace Ucu.Poo.Restaurant
{
    /// <summary>
    /// Representa una mesa en el restaurante.
    /// </summary>
    public class Table
    {
        private int number;
        private bool isOccupied;
        private List<Dish> order = new List<Dish>();


        public int Number
        {
            get { return number; }
            set { number = value; }
        }
        
        public bool IsOccupied
        {
            get { return isOccupied; }
            set { isOccupied = value; }
        }
        
        public List<Dish> Order
        {
            get { return order; }
            set { order = value; }
        }

        public Table(int number, bool isOccupied, List<Dish> order)
        {
            this.Number = number;
            this.IsOccupied = isOccupied;
            this.Order = order;
        }
        public void Occupy()
        {
            this.IsOccupied = true;
        }
        
        public void Free()
        {
            this.IsOccupied = false;
            this.Order.Clear();
        }
        
        public void AddToOrder(Dish dish)
        {
            this.Order.Add(dish);
        }

        public bool HasOrders()
        {
            return this.Order.Count > 0;
        }
    }
}