// Example: get a settlement account by code

var client = new SettlementAccountsClient("{your-api-key}");
var account = await client.GetAsync("1570000123450100");

Console.WriteLine(account?.GetProperty("name").GetString() ?? "Not found");
