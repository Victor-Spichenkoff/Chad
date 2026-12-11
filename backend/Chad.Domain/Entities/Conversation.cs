namespace Chad.Domain.Entities;

public class Conversation: BaseEntity
{
    public string Label { get; private set; }

    public Guid ProfileId { get; private set; }
    public virtual Profile Profile { get; private set; }

    public virtual IList<Message> Messages { get; private set; }

    public Guid CurrentModelId { get; private set; }
    public virtual Model CurrentModel { get; private set; }

    public Guid DefaultModelId { get; private set; }
    public virtual Model DefaultModel { get; private set; }


    public Guid CurrentLeafId { get; private set; }
    public virtual Message CurrentLeaf { get; private set; }
}
