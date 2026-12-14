using System;

namespace Demo.Solid;

public enum CardTypeBefore
{
    Standard,
    Silver,
    Gold,
    Premium

}

public abstract class CardType
{
  public abstract decimal GetDiscountedPrice(decimal price);
}

public class Standard : CardType
{
    public override decimal GetDiscountedPrice(decimal price) => price * .95m;
  
}

public class Silver : CardType
{
    public override decimal GetDiscountedPrice(decimal price) => price * .9m;
  
}

public class Gold : CardType
{
    public override decimal GetDiscountedPrice(decimal price) => price * .85m;
  
}

public class Premium : CardType
{
    public override decimal GetDiscountedPrice(decimal price)
    {
        return price *= 0.8m;
    }
}

public class Customer
{
    public CardTypeBefore CardBefore { get; set; }
    public CardType Card { get; set; }
}

public class OrderManagerBefore
{
    public Customer Customer { get; set; }
    public decimal GetDiscountedTotal(decimal totalPrice)
    {
        switch (Customer.CardBefore)
        {
            case CardTypeBefore.Standard:
                return totalPrice * .95m;                
            case CardTypeBefore.Silver:
                return totalPrice *.9m;                
            case CardTypeBefore.Gold:
                return totalPrice *.85m;
            case CardTypeBefore.Premium:
                return totalPrice *.8m;    
            default:
                return totalPrice;

        }
    }
}


public class OrderManagerAfter
{
    public Customer Customer { get; set; }
    public decimal GetDiscountedTotal(decimal totalPrice)
    {
       return Customer.Card.GetDiscountedPrice(totalPrice);
    }
}