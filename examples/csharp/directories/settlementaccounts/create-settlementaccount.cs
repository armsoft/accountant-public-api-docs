// Example: create a settlement account

var client = new SettlementAccountsClient("{your-api-key}");
var created = await client.CreateAsync(new
{
    code = "1570000123450200",
    name = "USD account",
    currency = "USD",
    account = "2520",
    nextDocumentNumber = "000001"
});

Console.WriteLine(created);
