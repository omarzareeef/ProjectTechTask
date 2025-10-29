
namespace Domain.Entities;

public class ProjectEntity : BaseEntity
{
    public string Name { get; set; }
    public string Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Status { get; set; }
    public decimal Budget { get; set; }

    public virtual User CreatedByUser { get; set; }
    public virtual User ModifiedByUser { get; set; }
}
