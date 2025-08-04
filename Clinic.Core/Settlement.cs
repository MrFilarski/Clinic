using System.ComponentModel.DataAnnotations;

namespace Clinic.Core.Models;

public class Settlement
{
    public int Id { get; set; }
    
    [Required]
    [Range(0, double.MaxValue, ErrorMessage = "Kwota musi być większa od zera")]
    public decimal Amount { get; set; }
    
    [Required]
    [StringLength(26, ErrorMessage = "Numer konta nie może być dłuższy niż 26 znaków")]
    public string BankAccount { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ProcessedAt { get; set; }
    public SettlementStatus Status { get; set; } = SettlementStatus.Pending;

    /// <summary>
    /// Oblicza należną kwotę z uwzględnieniem podatków i prowizji
    /// </summary>
    public virtual decimal CalculateNetAmount()
    {
        // Podstawowa logika - można rozszerzyć w klasach dziedziczących
        return Amount * 0.77m; // 23% VAT
    }
}

public class SettlementNFZ : Settlement
{
    [Required]
    [StringLength(50)]
    public string NFZContractNumber { get; set; } = string.Empty;
    
    public override decimal CalculateNetAmount()
    {
        // NFZ ma inne zasady rozliczania
        return Amount * 0.85m; // Mniejsza prowizja dla NFZ
    }
}

public enum SettlementStatus
{
    Pending,
    Processing,
    Completed,
    Failed,
    Cancelled
}
