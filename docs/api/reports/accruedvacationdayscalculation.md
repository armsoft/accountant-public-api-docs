# Reports - Accrued Vacation Days Calculation

🔗 [Online documentation](https://online.armsoft.am/acc7/rest_api_accruedvacationdayscalculation.htm)

## Description

Returns the wages **Accrued vacation days calculation** report (`Կուտակված արձակուրդի օրերի
հաշվարկ` / `Расчет накопленных дней отпуска`): for each employee, the vacation days accumulated at
the start of the period, the days accrued and used during it, the balance at the period end, and
the unused vacation reserve that balance represents.

## Endpoint

- **Base URL:** `https://api.armsoft.am/accountant/v1`
- **Method:** `POST`
- **Route:** `/v1/reports/accruedvacationdayscalculation`
- **Request content type:** `application/json`
- **Authorization:** API key in header `apiKey` (also reachable with a limited-access key)

## Request body (example)

An `AccruedVacationDaysCalculationParam` object.

```json
{
  "startDate": "2026-01-01",
  "endDate": "2026-12-31",
  "department": "01",
  "pageSize": 5000
}
```

### Request body fields

| Field | Type | Description |
|-------|------|-------------|
| `startDate` | date | Period begin. Defaults to the current date when omitted |
| `endDate` | date | Period end. Defaults to the current date when omitted |
| `employees` | array of string | Employee numbers (`employeeCode`). When empty, every employee is returned |
| `department` | string | Department code |
| `pageSize` | integer | Pagination; `0` or omitted returns every row in one response. See [Pagination](../../pagination.md) |

The period is widened to whole months: `startDate` is moved to the first day of its month and
`endDate` to the last day of its month. Each employee number and the department code are
checked against the directories; an unknown code returns an error.

### Which employees are returned

Employees on a civil contract are never included. When the database keeps HR records, the
employment period of each employee comes from the hiring and dismissal orders (after a re-hire,
accumulation starts again from the new hiring date). Otherwise only employees whose employment
start date is filled and who were employed for at least part of the period are returned.

Employees without an annual vacation norm are still returned, but every calculated field is `0`.

## Successful response

- **Status:** `200 OK`
- **Content type:** `application/json`

Returns an `AccruedVacationDaysCalculationDataRowApiResponse` object with paging metadata and an
array of `AccruedVacationDaysCalculationDataRow` rows, ordered by department and employee number.

### Sample response

```json
{
  "id": "550e8400-e29b-41d4-a716-446655440000",
  "hasMore": false,
  "data": [
    {
      "employeeId": 100001,
      "employeeCode": "0001",
      "employeeName": "Sample employee",
      "departmentCode": "01",
      "departmentName": "Administration",
      "employmentStartDate": "2024-03-01",
      "dateOfDismissal": null,
      "annualNorm": 20,
      "adjustmentDate": null,
      "adjustment": null,
      "accumulatedDaysAtPeriodStart": 8.5,
      "accumulatedDays": 20,
      "usedDays": 14,
      "accumulatedDaysAtPeriodEnd": 14.5,
      "averageNumberOfDaysOfMonth": 21,
      "averageSalary": 450000,
      "unusedVacationReserve": 310714.29
    }
  ]
}
```

## Usage example

```bash
curl -X POST "https://api.armsoft.am/accountant/v1/reports/accruedvacationdayscalculation" \
  -H "accept: application/json" \
  -H "Accept-Language: hy-AM" \
  -H "apiKey: YOUR_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{"startDate": "2026-01-01", "endDate": "2026-12-31", "department": "01", "pageSize": 5000}'
```

## `AccruedVacationDaysCalculationDataRow` fields

| Field | Type | Description |
|-------|------|-------------|
| `employeeId` | integer | Internal employee identifier |
| `employeeCode` | string | Employee number |
| `employeeName` | string | Employee |
| `departmentCode` | string | Department code |
| `departmentName` | string | Department name |
| `employmentStartDate` | date | Employment start date |
| `dateOfDismissal` | date | Date of dismissal; `null` while the employee is still employed |
| `annualNorm` | number | Annual vacation norm (days), from the employee directory |
| `adjustmentDate` | date | Date of the employee's last processed **Accrued vacation days adjustment** document - filled only when it falls within the period |
| `adjustment` | number | Balance (days) fixed by that adjustment - filled only when it falls within the period |
| `accumulatedDaysAtPeriodStart` | number | Days accumulated at the period start: accrued from the employment start date (or from the day after the last adjustment) less the days used before the period |
| `accumulatedDays` | number | Days accrued during the period |
| `usedDays` | number | Days used during the period |
| `accumulatedDaysAtPeriodEnd` | number | Balance at the period end: `accumulatedDaysAtPeriodStart` + `accumulatedDays` - `usedDays` |
| `averageNumberOfDaysOfMonth` | number | Average daily coefficient for vacation, by the work week of the employee's main schedule |
| `averageSalary` | number | Average salary as of the last day of the period |
| `unusedVacationReserve` | number | Unused vacation reserve: `accumulatedDaysAtPeriodEnd` × `averageSalary` / `averageNumberOfDaysOfMonth` |

### How the days are counted

- **Accrual.** Days accrue at the annual norm for the days the employee was employed. Parental
  leave and excused or unexcused absences do not accrue vacation days.
- **Adjustment.** An **Accrued vacation days adjustment** document fixes the balance as of its
  date; accrual and usage are then counted from the next day. An adjustment made before the
  period is already included in `accumulatedDaysAtPeriodStart`.
- **Used days.** Annual and additional leave taken, read from the calculated wages data
  (accrual/deductions `941` and `943`), plus the unused days compensated at the final settlement
  (`945`). Calculated data is kept per month, so the first and last months of the period are
  counted in full. A final settlement made on or before the employment start date belongs to an
  earlier employment and is ignored.
- **Reserve.** `averageNumberOfDaysOfMonth` is the legislative coefficient for a 5-day or 6-day
  work week as of the period end. When the employee has no main schedule, or the schedule has no
  work calendar, the coefficient and `unusedVacationReserve` are `0`.

## Pagination

When the response contains `hasMore: true`, fetch the following pages from
[`/v1/reports/accruedvacationdayscalculation/nextpage`](accruedvacationdayscalculation-nextpage.md).
See [Pagination](../../pagination.md).
