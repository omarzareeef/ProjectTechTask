
namespace Domain.Entities;

public class TaskEntity : BaseEntity
{
    public Guid ProjectId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public Guid AssignedToId { get; set; }
    public int PriorityId { get; set; }
    public DateTime DueDate { get; set; }
    public string Status { get; set; }

    public virtual ProjectEntity Project { get; set; }
    public virtual User AssignedToUser { get; set; }
    public virtual User CreatedByUser { get; set; }
    public virtual User ModifiedByUser { get; set; }
}
