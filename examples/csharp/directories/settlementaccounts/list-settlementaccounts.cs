// Example: list settlement accounts

var client = new SettlementAccountsClient("{your-api-key}");
var doc = await client.ListAsync(currency: "USD");

foreach (var account in doc.RootElement.EnumerateArray())
{
    Console.WriteLine($"{account.GetProperty("code").GetString()} - {account.GetProperty("name").GetString()}");
}
