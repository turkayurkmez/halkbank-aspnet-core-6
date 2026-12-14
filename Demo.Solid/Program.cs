using Demo.Solid;

Console.WriteLine();



/*
    SOLID
    Single Responsibility: Her nesnenin yalnızca bir sorumluluğu olmalıdır. Yani bir sınıfta değişiklik yapmak için sadece
    bir sebebiniz olmalı. Eğer birden fazla sebebiniz varsa, prensibi ihlal ediyorsunuz demektir.

    Open Closed: Bir nesne gelişime AÇIK, değişime KAPALI olmalıdır.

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
