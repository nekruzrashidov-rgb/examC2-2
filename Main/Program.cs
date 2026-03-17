 
using Domain.Entities;
using Infrastructure.Services;

Product prod1 = new Product()
{
    Id = 1,
    Name = "Moloko",
    Quantity = 5,
    Price =  50
};

Product prod2 = new Product()
{
    Id = 2,
    Name = "Qand",
    Quantity = 10,
    Price =  100
};


Product prod3 = new Product()
{
    Id = 3,
    Name = "Kofe",
    Quantity = 5,
    Price =  50
};


Product prod4 = new Product()
{
    Id = 4,
    Name = "RC-Cola",
    Quantity = 10,
    Price =  100
};


Product prod5 = new Product()
{
    Id = 5,
    Name = "Fanta",
    Quantity = 7,
    Price =  45
};

Product prod6 = new Product()
{
    Id = 6,
    Name = "Pichin",
    Quantity = 12,
    Price =  185
};


ProductService  prservice = new ProductService();

prservice.Create(prod1);
prservice.Create(prod2);
prservice.Create(prod3);
prservice.Create(prod4);
prservice.Create(prod5);
prservice.Create(prod6);


var st = prservice.GetAll();


foreach (var item in st)
{
    System.Console.WriteLine($"\nId:{item.Id}\nNomi bor: {item.Name}\nNarx: {item.Price}\nMiqdor: {item.Quantity}");
}

System.Console.WriteLine();
System.Console.WriteLine();


Product prod7 = new Product()
{
    Id = 6,
    Name = "PC",
    Quantity = 2,
    Price = 10000
};

prservice.UpdateProduct(prod7);
prservice.DeleteProduct(3);



prservice.IncreaseStock(4, 5);
prservice.DecreaseStock(5, 5);



var st2 = prservice.GetAll();

foreach (var item in st2)
{
     System.Console.WriteLine($"\nId:{item.Id}\nNomi bor: {item.Name}\nNarx: {item.Price}\nMiqdor: {item.Quantity}");
}


System.Console.WriteLine();
System.Console.WriteLine();
System.Console.WriteLine();






Suplier sup1 = new Suplier()
{
    Id = 10,
    Name = "Usmon",
    Email = "Test@gmail.com",
    Phone =  "1551313483"
};

Suplier sup2 = new Suplier()
{
    Id = 11,
    Name = "Furqon",
    Email = "Furqon@gmail.com",
    Phone = "5435431354"
};


Suplier sup3 = new Suplier()
{
    Id = 12,
    Name = "Abbos",
    Email = "Abbos@gmail.com",
    Phone = "5436531354"
};

Suplier sup4 = new Suplier()
{
    Id = 13,
    Name = "Ahmad",
    Email = "Ahmad@gmail.com",
    Phone = "591531354"
};

Suplier sup5 = new Suplier()
{
    Id = 14,
    Name = "Umar",
    Email = "Umar@gmail.com",
    Phone = "93531354"
};


Suplier sup6 = new Suplier()
{
    Id = 15,
    Name = "Nekruz",
    Email = "Nekruz@gmail.com",
    Phone = "935375060"
};





SupplierService spservice = new SupplierService();

spservice.Create(sup1);
spservice.Create(sup2);
spservice.Create(sup3);
spservice.Create(sup4);
spservice.Create(sup5);
spservice.Create(sup6);


var sp = spservice.GetAll();


foreach (var item in sp)
{
    System.Console.WriteLine($"\nId:{item.Id}\nNomi Odam: {item.Name}\nEmail: {item.Email}\nPhone: {item.Phone}");
}

System.Console.WriteLine();
System.Console.WriteLine();


Suplier sup7 = new Suplier()
{
    Id = 13,
    Name = "Hadyatulo",
    Email = "Hadyatulo@gmail.com",
    Phone = "935313505"
};


spservice.UpdateSuplier(sup7);
spservice.DeleteSupplier(12);



var sp2 = spservice.GetAll();

foreach (var item in sp2)
{
     System.Console.WriteLine($"\nId:{item.Id}\nNomi Odam: {item.Name}\nEmail: {item.Email}\nPhone: {item.Phone}");
}