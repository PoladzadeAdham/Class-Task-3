namespace Task.Entites;

public class Dish
{
    public Dish[] Dishes {  get; set; }

    public Dish(int size)
    {
        Dishes = new Dish[size];
    }

    public int Id { get; set; }
    public string Name { get; set; }
    public double Price { get; set; }
    public Catagory Catagory { get; set; }

    public Dish(int id, string name, double price)
    {
        Id = id;
        Name = name;
        Price = price;
    }

    public Dish[] FindDishesByCategory(int categoryId)
    {
        Dish[] dishesByCatagory;
        int index = 0;

        for (int i = 0; i < Dishes.Length; i++)
        {
            if(Dishes[i].Id == categoryId)
            {
                index++;
            }
        }

        dishesByCatagory = new Dish[index];

        int temp = 0;
        for(int i = 0;i < Dishes.Length;i++)
        {
            if (Dishes[i].Id == categoryId)
            {
                dishesByCatagory[temp++] = Dishes[i];
            }
        }

        return dishesByCatagory;
        
    }

}
