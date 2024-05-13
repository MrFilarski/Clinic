namespace WebApplication.Models;

public class Settlement
{
    public int Id { get; set; }
    public int Amount { get; set; }
    public string BankAccount { get; set; }

    public void Count() => throw new NotImplementedException();
}

public class SettlementNFZ : Settlement
{
    public int Id { get; set; }
}