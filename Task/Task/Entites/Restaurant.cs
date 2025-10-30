namespace Task.Entites;

public class Restaurant
{
    public string Name { get; set; }
    public string Address { get; set; }
    public Dish[] Menu;
    public Order[] Orders;

    public Restaurant(string name)
    {
        Menu = new Dish[0];
        Orders = new Order[0];
        Name = name;
    }

    public void AddDishtoMenu(Dish dish)
    {
        Array.Resize(ref Menu, Menu.Length + 1);
        Menu[Menu.Length - 1] = dish;

    }

    public void AddOrder(Order order)
    {
        Array.Resize(ref Orders, Orders.Length + 1);
        Orders[Orders.Length - 1] = order;
    }

    public Order GetOrderByOrderId(int orderId)
    {
        foreach (Order order in Orders)
        {
            if (order is not null && order.Id == orderId)
            {
                return order;
            }
        }

        return default;
    }


}
