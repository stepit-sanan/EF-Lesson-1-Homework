using EF_Lesson_1___Homework.Context;
using EF_Lesson_1___Homework.Entities;

namespace EF_Lesson_1___Homework.Services;

internal class ProductService : IService<Product>
{
    private readonly EFL2HWDB _context;
    public ProductService(EFL2HWDB context) => _context = context;

    public void Add(Product item) => _context.Products.Add(item);
    public void AddAll(List<Product> items) => _context.AddRange(items);
    public void Delete(Product item) => _context.Remove(item);
    public void Update(Product item) => _context.Update(item);
    public ICollection<Product> GetAll() => _context.Products.ToList();
    public Product? GetByID(Guid id) => _context.Products.FirstOrDefault(p => p.ID == id);
    public void TruncateTable() => _context.Products.RemoveRange(GetAll());

    public void Save() => _context.SaveChanges();
}
