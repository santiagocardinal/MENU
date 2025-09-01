using System.Collections.Generic;

namespace Ucu.Poo.Restaurant
{
    public class Menu
    {
        private List<Dish> dishes = new List<Dish>();

        public List<Dish> Dishes
        {
            get { return dishes; }
        }

        public void AddDish(Dish dish) //Con esto lo que hacemos es agregar un Dish al MENU
            // Usamos void pq no retorna nada
        {
            if (dish != null && !dishes.Contains(dish)) //El !dishes.Contains evita dishes duplicados
            {
                dishes.Add(dish);//Lo agrega
            }
        }

        public void RemoveDish(Dish dish) //Es para eliminar un Dish del MENU
            // Usamos void pq no retorna nada
        {
            if (dish != null && dishes.Contains(dish)) //Solo elimina el dish si está en el MENU
            {
                dishes.Remove(dish); //Lo elimina
            }
        }

        public Dish GetDishByName(string name) //Buscamos un dish por su nombre
        {
            foreach (Dish dish in dishes) //Recorre la lista de dishes con el foreach
            {
                if (dish.Name == name) //Compara nombres
                {
                    return dish; //Si está lo devuelve
                }
            }
            return null; //Si no está devuelve null
        }
    }
    