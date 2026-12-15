using Demo.Solid;

Console.WriteLine();



/*
    SOLID
    Single Responsibility: Her nesnenin yalnızca bir sorumluluğu olmalıdır. Yani bir sınıfta değişiklik yapmak için sadece
    bir sebebiniz olmalı. Eğer birden fazla sebebiniz varsa, prensibi ihlal ediyorsunuz demektir.

    Open Closed: Bir nesne gelişime AÇIK, değişime KAPALI olmalıdır.

    Liskov's Substution: Bir base class ile bir derived class birbirleriyle 
    (herhangi bir istisnai kod yazılmadan) yer değişebilir olmalıdır. 
    Mirasın tek kuralı budur. Alt sınıf, üst sınıfın davranışını değiştiremez.

    Interface Segregation: Bir sınıf, bir interface'i implemente ediyorsa; O interface'den
    aktarılan tüm üyeler de implemente edilmelidir. Eğer implementasyon zorunlu değilse bu 
    üyeler ayrılmalıdır.

    Dependency Inversion: Büyük bir sistem küçük sisteme bağımlı olmamalı. Bağımlılık dışarıdan aktarılmalı.
    Bunun örneğini direkt ECommerce'de yapıyoruz.
*/

 Customer customer = new Customer();
customer.CardBefore = CardTypeBefore.Silver;



OrderManagerBefore orderManagerBefore = new OrderManagerBefore{ Customer =customer};
var discounted = orderManagerBefore.GetDiscountedTotal(1000);
System.Console.WriteLine(discounted);

customer.Card = new Premium();
OrderManagerAfter orderManagerAfter = new OrderManagerAfter{ Customer = customer};
var discounted2 = orderManagerAfter.GetDiscountedTotal(1000);

System.Console.WriteLine(discounted2);

var rect = Geometry.GetRectangle(5);
rect.GetArea();

Console.WriteLine(rect.GetArea());