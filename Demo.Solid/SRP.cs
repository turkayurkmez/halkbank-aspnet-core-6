using System;

namespace Demo.Solid;

public class AddNewProductScreenBefore
{
    public void AddNewProduct(string name, decimal price)
    {
        //db'ye bağlan
        //parametreleri sorguya ekle.
        //execute et
        //çıktıyı ver.
    }

    public void SendEmail(string mail)
    {
        //smtp aracılığıyla, yöneticiye e-posta bildirimi gönderir.
    }

    public void ChangeBackColor()
    {
        //ekranın arka planını değiştirir.
    }

}

public class DbOperations
{
    public void ExecuteCommand(){}
}

public class MailSender
{
    public void Send(){}
}

public class AddNewProductScreenAfter
{
    public void AddNewProduct(string name, decimal price)
    {
        DbOperations dbOperations = new DbOperations();
        dbOperations.ExecuteCommand();
    }

    public void SendEmail()
    {
        MailSender mailSender = new MailSender();
        mailSender.Send();
    }
}