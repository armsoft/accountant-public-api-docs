// Example: rebuild the transactions of documents - delete them, then generate them again

var client = new DocumentsClient("{your-api-key}");
string[] isns = ["3fa85f64-5717-4562-b3fc-2c963f66afa6", "7c9e6679-7425-40de-944b-e07fc1f90ae7"];

var deleted = await client.DeleteTransactionsAsync(isns);
Console.WriteLine($"deleted: {deleted.GetProperty("succeededCount").GetInt32()}");

var generated = await client.GenerateTransactionsAsync(isns);
Console.WriteLine($"generated: {generated.GetProperty("succeededCount").GetInt32()}");

// A document that failed does not stop the others - check errors even on 200 OK.
foreach (var error in generated.GetProperty("errors").EnumerateArray())
{
    Console.WriteLine($"{error.GetProperty("documentISN").GetString()}: {error.GetProperty("message").GetString()}");
}
