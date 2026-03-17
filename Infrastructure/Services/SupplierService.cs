using Domain.Entities;

namespace Infrastructure.Services;

public class SupplierService
{
    List<Suplier> supliers = new List<Suplier>();

    
    public void Create(Suplier suplier)
    {
        if(suplier.Name == "")
        {
            System.Console.WriteLine("Nom boyad xoli naboshad!");
            return;
        }

        if(suplier.Email == "")
        {
            System.Console.WriteLine("Email naboyad xoli boshad!");
            return;
        }
        supliers.Add(suplier);
    }

    
    
    public List<Suplier> GetAll()
    {
        return supliers;
    }

    public void UpdateSuplier(Suplier suplier)
    {
        foreach (var item in supliers)
        {
            if(item.Id == suplier.Id)
            {
                item.Name = suplier.Name;
                item.Phone = suplier.Phone;
                item.Id = suplier.Id;
                item.Email = suplier.Email;
                break;
            }
        }
    }

     public void DeleteSupplier(int Id)
    {
        foreach (var item in supliers)
        {
            if(item.Id == Id)
            {
                supliers.Remove(item);
                break;
            }
        }
    }
}
