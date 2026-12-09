// Example: read every page of the Accrued Vacation Days Calculation report

var client = new ReportsClient("{your-api-key}");
var rows = await client.QueryAllAsync("accruedvacationdayscalculation", new { startDate = "2026-01-01", endDate = "2026-12-31", pageSize = 5000 });

Console.WriteLine($"{rows.Count} rows");
