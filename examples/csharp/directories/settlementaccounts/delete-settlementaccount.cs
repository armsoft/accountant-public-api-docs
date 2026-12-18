// Example: delete a settlement account

var client = new SettlementAccountsClient("{your-api-key}");
var deleted = await client.DeleteAsync("1570000123450200");

Console.WriteLine(deleted ? "Deleted" : "Not found");
