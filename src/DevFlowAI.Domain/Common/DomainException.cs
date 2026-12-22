namespace DevFlowAI.Domain.Common;

/// <summary>
/// Erro de regra de negócio. O <see cref="Code"/> é estável e serve para a interface
/// o traduzir (EN / PT-PT) através dos ficheiros .resx.
/// </summary>
public sealed class DomainException : Exception
{
    public DomainException(string code, string message) : base(message)
    {
        Code = code;
    }

    public string Code { get; }
}
