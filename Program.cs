using EF_Lesson_1___Homework.Context;
using EF_Lesson_1___Homework.Entities;
using EF_Lesson_1___Homework.Services;

var dbContext = new EFL2HWDB();
var serviceProduct = new ProductService(dbContext);

//Add
var product1 = new Product("Computer", 500);
var product2 = new Product("Phone", 200);
var product3 = new Product("RC Car", 100);

var productList = new List<Product>() { product1, product2, product3 };
serviceProduct.AddAll(productList);

serviceProduct.Save();
Console.WriteLine("Saving...\n");
Thread.Sleep(1000);

//Update
var updatedProduct = serviceProduct.GetByID(product1.ID); //burada uniqueidentifier oldugu ucun istisna bele etdim
updatedProduct.Name = "Huawei MateBook D16";
serviceProduct.Update(updatedProduct);

serviceProduct.Save();
Console.WriteLine("Updating...\n");
Thread.Sleep(1000);

//Remove
var removedProduct = serviceProduct.GetByID(product2.ID);
serviceProduct.Delete(removedProduct);

serviceProduct.Save();
Console.WriteLine("Removing...\n");
Thread.Sleep(1000);

//Show all
Console.WriteLine("All Products >>>>>");
var list = serviceProduct.GetAll();
foreach (var item in list) Console.WriteLine(item.ToString());

//final
serviceProduct.TruncateTable();
serviceProduct.Save();