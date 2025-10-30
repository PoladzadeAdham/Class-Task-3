namespace Task.Entites;

public class Order
{
    public int Id { get; set; }
    public Dish[] Dishes { get; set; }
    public double TotalAmount { get; set; }

    public Order(int id)
    {
        Id = id;
    }


}
