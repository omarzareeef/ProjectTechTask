
namespace Domain.Entities;

public class User : BaseEntity
{
    public string UserName { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string? Adress { get; set; }
    public string Password { get; set; }
    public int UserTypeId { get; set; }
    public bool IsActivated { get; set; }

    public virtual UserType UserType { get; set; }
    public virtual ICollection<RefreshToken> RefreshTokens { get; set; }
}
