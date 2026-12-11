namespace EstudeiPassei.Api.Domain;

public class Resultado
{
    public bool Sucesso { get; }
    public string? MensagemErro { get; }
    public int CodigoStatus { get; }

    protected Resultado(bool sucesso, string? mensagemErro, int codigoStatus)
    {
        Sucesso = sucesso;
        MensagemErro = mensagemErro;
        CodigoStatus = codigoStatus;
    }

    public static Resultado Ok() => new(true, null, 200);
    public static Resultado Falha(string mensagemErro, int codigoStatus = 400) => new(false, mensagemErro, codigoStatus);
}

public class Resultado<T> : Resultado
{
    public T? Dados { get; }

    private Resultado(bool sucesso, T? dados, string? mensagemErro, int codigoStatus)
        : base(sucesso, mensagemErro, codigoStatus)
    {
        Dados = dados;
    }

    public static Resultado<T> Ok(T dados) => new(true, dados, null, 200);
    public new static Resultado<T> Falha(string mensagemErro, int codigoStatus = 400) => new(false, default, mensagemErro, codigoStatus);
}
