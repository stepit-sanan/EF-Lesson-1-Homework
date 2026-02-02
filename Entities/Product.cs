namespace EF_Lesson_1___Homework.Entities;

internal class Product : BaseEntity
{
    public string Name { get; set; }
    public float Price { get; set; }

    public Product(string name, float price) : base()
    {
        Name = name;
        Price = price;
    }

    public override string ToString() => $"{Name} / {Price}";
}
