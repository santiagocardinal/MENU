using System;
using System.Collections.Generic;

namespace Ucu.Poo.Restaurant
{
    //clase waiter
    public class Waiter
    {
        //lista de mesas asignadas a cada mozo
        private List<Table> assignedTables = new List<Table>();

      //nombre mozo
        public string Name { get; private set; }

       //devuelve las mesas de cada mozo
       public List<Table> GetAssignedTables() 
       {
           return new List<Table>(assignedTables);
       }

        //inicializa el nombre del mozo
        public Waiter(string name)
        {
            Name = name;
        }

        // le da una mesa al mozo
        public void AssignTable(Table table)
        {
            if (!assignedTables.Contains(table))
            {
                assignedTables.Add(table);
            }
        }

        //toma pedidos y lo agrega al mozo correspondiente
        public void TakeOrder(Table table, Dish dish)
        {
            if (assignedTables.Contains(table))
            {
                table.AddOrder(dish);
            }
            else
            {
                throw new Exception($"La mesa {table.Number} no está asignada al mozo {Name}.");
            }
        }
    }
}