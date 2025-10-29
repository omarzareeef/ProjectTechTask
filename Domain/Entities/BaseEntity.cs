
namespace Domain.Entities;

public class BaseEntity
{
    public Guid Id { get; set; }
    public bool IsActive { get; set; } = false;
    public bool IsDeleted { get; set; } = false;
    public Guid CreatedByUserId { get; set; }
    public DateTime Created_At { get; set; } = DateTime.Now;
    public Guid? ModifiedByUserId { get; set; }
    public DateTime? Modified_At { get; set; }
}
