using Task.Entites;

namespace Task
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");


            Catagory catagory1 = new Catagory(1, "Sulu yemek"); 
            Catagory catagory2 = new Catagory(2, "Quru yemek");

            Dish dish1 = new Dish(1, "Pizza", 12);
            Dish dish2 = new Dish(2, "Sulu", 9);

            Order order = new Order(1);

            Restaurant restaurant = new Restaurant("Usta Elsadin qirgin doneri");

            restaurant.AddDishtoMenu(dish1);
            restaurant.AddDishtoMenu(dish2);

            restaurant.AddOrder(order);


            Dish[] dishes = restaurant.Menu;

            foreach (var dish in dishes)
            {
                Console.WriteLine(dish.Name);
            }

            Order[] orders = restaurant.Orders;

            foreach(var item in orders)
            {
                Console.WriteLine(item.Id);
            }
            dish1.Catagory = new Catagory(1, "nese");

            dish2.Catagory = new Catagory(2, "sjo");

            Dish[] dishess = new Dish[2] ;
            dishess[0] = dish1;
            dishess[1] = dish2;

            dish1.Dishes = dishess;

            Dish[] dishByCatagory = dish1.FindDishesByCategory(1);

            foreach(var dish in dishByCatagory)
            {
                Console.WriteLine(dish.Name);
            }

        }
    }
}
