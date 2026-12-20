using PlantGreen.Domain.Enums;

namespace PlantGreen.Domain.Entities;

public class Order
{
    public int OrderId { get; set; }
    public int OwnerId { get; set; }
    public User Owner { get; set; } = null!;

    public decimal TotalAmount { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;
    public DeliveryStatus DeliveryStatus { get; set; } = DeliveryStatus.Processing;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Property
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
