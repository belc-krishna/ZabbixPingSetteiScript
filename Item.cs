class Item
{
    private readonly ZabbixClient _client;
    public Item(ZabbixClient client) => _client = client;

    public async Task CreatePingItem(string centralHostId, string terminalName, string ipAddress)
    {
        var parameters = new
        {
            name = $"Ping: {terminalName} ({ipAddress})",
            key_ = $"icmpping[{ipAddress}]",
            hostid = centralHostId,
            type = 3,
            value_type = 3,
            delay = "300"
        };
        await _client.SendRequest("item.create", parameters);
    }
}