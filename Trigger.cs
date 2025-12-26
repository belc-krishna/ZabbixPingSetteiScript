class Trigger
{
    private readonly ZabbixClient _client;
    public Trigger(ZabbixClient client) => _client = client;

    public async Task CreatePingTrigger(string centralHostId, string terminalName, string ipAddress)
    {
        var parameters = new
        {
            description = $"Terminal {terminalName} ({ipAddress}) is down",

            expression = $"{{[{centralHostId}]:icmpping[{ipAddress}].last()}}=0",
            priority = 4,
            status = 0
        };
        await _client.SendRequest("trigger.create", parameters);
    }
}