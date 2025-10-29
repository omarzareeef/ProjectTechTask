
namespace Domain.Entities;

public class RefreshToken
{
    public Guid Id { get; set; }
    public string? Token { get; set; }
    public DateTime ExpiresOn { get; set; }
    public DateTime CreatedOn { get; set; }
    public Guid UserId { get; set; }
    public string SessionId { get; set; }

    public virtual User User { get; set; }
}
