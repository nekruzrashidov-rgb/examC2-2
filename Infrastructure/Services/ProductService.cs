using Domain.Entities;
namespace Infrastructure.Services;

public class ProductService
{
    List<Product> products = new List<Product>();
    public void Create(Product product)
    {
        if(product.Name == " ")
        {
            System.Console.WriteLine("Nom boyad xoli naboshad!");
            return;
        }
        if(product.Price < 0)
        {
            System.Console.WriteLine("Mablagh manfi ast!");
            return;
        }
        if(product.Quantity <= 0)
        {
            System.Console.WriteLine("Miqdor kifoya nest");
            return;
        }
        products.Add(product);
    }

    public List<Product> GetAll()
    {
        return products;
    }

    public void UpdateProduct(Product product)
    {
        foreach (var item in products)
        {
            if(item.Id == product.Id)
            {
                item.Name = product.Name;
                item.Price = product.Price;
                item.Quantity = product.Quantity;
                item.Id = product.Id;
                break;
            }
        }
    }


    public void DeleteProduct(int Id)
    {
        foreach (var item in products)
        {
            if(item.Id == Id)
            {
                products.Remove(item);
                break;
            }
        }
    }


    public void IncreaseStock(int Id, int amount)
    {
        foreach (var item in products)
        {
            if(item.Id == Id)
            {
                item.Quantity += amount;
            }
        }
    }


    public void DecreaseStock(int Id, int amount)
    {
        
        foreach (var item in products)
        {
            if(amount > item.Quantity)
            {
                System.Console.WriteLine("Boyad az miqdor kalon naboshad");
            }
          
            if(item.Id == Id)
            {
                item.Quantity -= amount;
            }
        }
    }

}
