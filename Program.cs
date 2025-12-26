using System;
using System.IO;
using DotNetEnv;

class Program
{
    static async Task Main()
    {
        try
        {

            string ZABBIX_URL = Env.GetString("ZABBIX_URL");
            string USERNAME = Env.GetString("ZABBIX_USER");
            string PASSWORD = Env.GetString("ZABBIX_PASS");
            string centralHostId = Env.GetString("CENTRAL_HOST_ID");
            string csvPath = "terminals.csv";

            //Initialize Connection
            var client = new ZabbixClient(ZABBIX_URL);
            if (!await client.Login(USERNAME, PASSWORD))
            {
                Console.WriteLine("Login Failed");
                return;
            }

            //Initialize Every Object
            var itemMgr = new Item(client);
            var triggerMgr = new Trigger(client);

            // Process Terminals (csv having Name,IP)
            if (!File.Exists(csvPath))
            {
                Console.WriteLine("CSV file not found!");
                return;
            }
            string[] lines = File.ReadAllLines("terminals.csv");

            foreach (var line in lines)
            {
                try
                {
                    var parts = line.Split(',');
                    string name = parts[0].Trim();
                    string ip = parts[1].Trim();

                    await itemMgr.CreatePingItem(centralHostId, name, ip);

                    await triggerMgr.CreatePingTrigger(centralHostId, name, ip);

                    Console.WriteLine($"Added {name} successfully.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($" Error processing line '{line}': {ex.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error:{ex}");
        }
    }
}