// Example: create a currency conversion (sell 1 000 USD for AMD)

var client = new DocumentsClient("{your-api-key}");
var created = await client.CreateAsync("currencyconversion", new
{
    date = "2026-01-15",
    documentNumber = "0000001",
    debitCurrency = "AMD",
    debitAccount = "2520",
    creditCurrency = "USD",
    creditAccount = "2530",
    creditAmount = 1000.0
});

var isn = created.GetProperty("isn").GetString();
Console.WriteLine($"Created currency conversion {isn}, AMD amount {created.GetProperty("amount").GetDecimal()}");
