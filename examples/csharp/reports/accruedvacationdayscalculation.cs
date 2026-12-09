// Example: read the Accrued Vacation Days Calculation report

var client = new ReportsClient("{your-api-key}");
var page = await client.QueryAsync("accruedvacationdayscalculation", new { startDate = "2026-01-01", endDate = "2026-12-31", department = "01", pageSize = 5000 });

Console.WriteLine($"hasMore: {page.RootElement.GetProperty("hasMore").GetBoolean()}");
foreach (var row in page.RootElement.GetProperty("data").EnumerateArray())
{
    Console.WriteLine(row);
}
