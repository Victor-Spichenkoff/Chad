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


    public Guid? CurrentLeafId { get; private set; }
    public virtual Message? CurrentLeaf { get; private set; } = null!;

    public Conversation(string label, Guid profileId, Guid currentModelId)
    {
        Label = label;
        ProfileId = profileId;
        Messages = null;
        CurrentModelId = currentModelId;
        CurrentLeafId = null;
        CurrentLeaf = null;
    }

    public void Update(string label, Guid currentModelId, Guid? currentLeafId)
    {
        Label = label;
        CurrentModelId = currentModelId;
        CurrentLeafId = currentLeafId;
    }
}
