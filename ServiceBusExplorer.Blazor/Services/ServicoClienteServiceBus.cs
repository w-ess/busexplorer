using Azure.Messaging.ServiceBus.Administration;

namespace ServiceBusExplorer.Blazor.Services;

public class ServicoClienteServiceBus
{
    private readonly object _controleAcesso = new();
    private ServiceBusAdministrationClient? _clienteAdministracao;

    public string? StringConexaoAtual { get; private set; }

    public bool ConexaoDefinida => !string.IsNullOrWhiteSpace(StringConexaoAtual);

    public event Action? ConexaoAlterada;

    public void DefinirStringConexao(string stringConexao)
    {
        if (string.IsNullOrWhiteSpace(stringConexao))
        {
            throw new ArgumentException("Informe uma string de conexão válida.", nameof(stringConexao));
        }

        lock (_controleAcesso)
        {
            StringConexaoAtual = stringConexao.Trim();
            _clienteAdministracao = new ServiceBusAdministrationClient(StringConexaoAtual);
        }

        ConexaoAlterada?.Invoke();
    }

    public async Task<IReadOnlyList<QueueProperties>> ListarFilasAsync(CancellationToken cancellationToken = default)
    {
        var cliente = ObterClienteAdministracao();
        var filas = new List<QueueProperties>();

        await foreach (var fila in cliente.GetQueuesAsync(cancellationToken))
        {
            filas.Add(fila);
        }

        return filas;
    }

    public async Task<IReadOnlyList<TopicProperties>> ListarTopicosAsync(CancellationToken cancellationToken = default)
    {
        var cliente = ObterClienteAdministracao();
        var topicos = new List<TopicProperties>();

        await foreach (var topico in cliente.GetTopicsAsync(cancellationToken))
        {
            topicos.Add(topico);
        }

        return topicos;
    }

    private ServiceBusAdministrationClient ObterClienteAdministracao()
    {
        lock (_controleAcesso)
        {
            if (_clienteAdministracao is null)
            {
                throw new InvalidOperationException("Defina a string de conexão do Service Bus antes de continuar.");
            }

            return _clienteAdministracao;
        }
    }
}
