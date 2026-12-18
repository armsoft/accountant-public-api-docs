// Example: update a settlement account

var client = new SettlementAccountsClient("{your-api-key}");
var updated = await client.UpdateAsync("1570000123450200", new
{
    name = "USD account (renamed)",
    nextDocumentNumber = "000020",
    @default = false
});

Console.WriteLine(updated);
