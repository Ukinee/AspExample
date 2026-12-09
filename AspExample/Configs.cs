using AspExample.Examples;

namespace AspExample;

public class ClientConfig
{
    public string ServerBaseAddress { get; init; } = $"https://localhost:{ExampleConstants.Port}/{ExampleConstants.ApiBaseRoute}";
}

public class ServerConfig
{
    public required string ApiBaseRoute { get; init; }

    public required string DatabaseName { get; init; }
    public required string ConnectionStringPath { get; init; }
}
