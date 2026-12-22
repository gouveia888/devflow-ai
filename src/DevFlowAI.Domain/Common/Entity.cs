namespace DevFlowAI.Domain.Common;

public abstract class Entity
{
    // Guid v7: único e ordenável por data de criação (bom para índices na base de dados).
    public Guid Id { get; protected set; } = Guid.CreateVersion7();
}
