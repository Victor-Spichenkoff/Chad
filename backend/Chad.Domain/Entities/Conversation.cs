namespace Chad.Domain.Entities;

public class Conversation: BaseEntity
{
    public Conversation() { }

    public string Label { get; private set; } = null!;

    public Guid ProfileId { get; private set; }
    public virtual Profile Profile { get; private set; } = null!;

    public virtual IList<Message> Messages { get; private set; } = null!;

    public Guid CurrentModelId { get; private set; }
    public virtual Model CurrentModel { get; private set; } = null!;

    public Guid DefaultModelId { get; private set; }
    public virtual Model DefaultModel { get; private set; } = null!;


    public Guid CurrentLeafId { get; private set; }
    public virtual Message CurrentLeaf { get; private set; } = null!;
}
