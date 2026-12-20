using PlantGreen.Domain.Enums;

namespace PlantGreen.Domain.Entities;

public class User
{
    public int UserId { get; private set; }
    public string FullName { get; private set; } = string.Empty;
    public AppTheme Theme { get; private set; } = AppTheme.Light;
    public AppLanguage Language { get; private set; } = AppLanguage.EN;
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    // Navigation Properties جوه الـ Domain نفسه
    public ICollection<Farm> OwnedFarms { get; private set; } = new List<Farm>();
    public ICollection<Farm> SupervisedFarms { get; private set; } = new List<Farm>();
    public ICollection<Order> Orders { get; private set; } = new List<Order>();

    // Constructor فاضي ومقفول عشان EF Core يعرف يبني الكائن وهو بيقرأ من SQL Server
    private User() { }

    // Static Factory Method لإنشاء مستخدم سليم
    public static User Create(string fullName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fullName);

        return new User
        {
            FullName = fullName.Trim(),
            Theme = AppTheme.Light,
            Language = AppLanguage.EN,
            CreatedAt = DateTime.UtcNow
        };
    }

    // Domain Behavior (FR-03: Change App Layout)
    public void ChangeTheme(AppTheme theme) => Theme = theme;
    public void SwitchLanguage(AppLanguage language) => Language = language;
}