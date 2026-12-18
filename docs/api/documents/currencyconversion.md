# Documents - Currency Conversion

🔗 [Online documentation](https://online.armsoft.am/acc7/rest_api_currencyconversion.htm)

## Description

Creates, reads, updates and deletes currency conversions: an amount in one currency (the credit
side) converted into another currency (the debit side), for example AMD bought for USD on a bank
account. The difference between the two sides at the exchange rates of the day is booked to the
conversion gains or losses account.

## Endpoints

| Method | Route | Description |
|--------|-------|-------------|
| POST | `/v1/documents/currencyconversion` | Create a currency conversion |
| GET | `/v1/documents/currencyconversion/{isn}` | Get a currency conversion by ISN |
| PUT | `/v1/documents/currencyconversion/{isn}` | Update a currency conversion |
| DELETE | `/v1/documents/currencyconversion/{isn}` | Delete a currency conversion |

- **Base URL:** `https://api.armsoft.am/accountant/v1`
- **Request content type:** `application/json`
- **Authorization:** API key in header `apiKey` (`GET` is also reachable with a limited-access key)

### Path parameters

| Name | Type | Required | Description |
|------|------|----------|-------------|
| isn | uuid | Yes | Internal serial number of the document, returned when it was created |

## Required fields

The specification marks no property as required - anything you omit falls back to the value the
Accountant system would apply to a manually entered document. In practice a usable
currency conversion carries at least:

- `documentNumber`
- `debitCurrency` and `creditCurrency`
- `debitAccount` and `creditAccount`
- `debitAmount` or `creditAmount`

How the fields are filled:

- `date` defaults to today.
- `debitCurrency` and `creditCurrency` default to `AMD` on create; on update an omitted currency
  keeps its stored value.
- Send one of the two amounts and leave the other `0`: it is calculated from the first one at the
  exchange rates of both currencies. AMD amounts are rounded to `roundingDegree` decimal places.
- `debitExchangeRate`, `debitExchangeRateBase`, `creditExchangeRate` and `creditExchangeRateBase`
  are read-only. They are taken from the exchange rates directory for the document date, or for
  the day before it when `previousDayExchangeRate` is `true`; AMD always has rate `1` and base
  `1`. They are fetched again when the date, `previousDayExchangeRate` or the side's currency
  changes; otherwise an update keeps the stored rates.
- `transitAccount`, `incomeAccount` and `expenseAccount` default to the conversion transit,
  conversion gains and conversion losses accounts set in the Accountant settings; on update an
  omitted account keeps its stored value.
- `roundingDegree` defaults to `2` on create; on update it keeps its stored value when omitted.
- `amount` is read-only: the credit amount converted to AMD.
- The debit and credit accounts, partners and analytical dimensions are replaced on every
  `PUT`: send them again when you update the document.
- `analytic1` / `analytic2` fields are only stored when analytical accounting is enabled in the
  Accountant settings (the second one only with two dimensions).

## Create request example

Only the fields listed above have to be sent; everything else is optional. This example sells
1 000 USD from the USD bank account into the AMD bank account.

```json
{
  "date": "2026-01-15",
  "documentNumber": "0000001",
  "debitCurrency": "AMD",
  "debitAccount": "2520",
  "creditCurrency": "USD",
  "creditAccount": "2530",
  "creditAmount": 1000,
  "comment": "Created through the Public API"
}
```

## Usage example

```bash
curl -X POST "https://api.armsoft.am/accountant/v1/documents/currencyconversion" \
  -H "accept: application/json" \
  -H "Accept-Language: hy-AM" \
  -H "apiKey: YOUR_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{"date": "2026-01-15", "documentNumber": "0000001", "debitCurrency": "AMD", "debitAccount": "2520", "creditCurrency": "USD", "creditAccount": "2530", "creditAmount": 1000, "comment": "Created through the Public API"}'
```

## Response

| Operation | Status | Body |
|-----------|--------|------|
| Create | `201 Created` | The created `CurrencyConversion` object, including `isn` |
| Get | `200 OK` | The `CurrencyConversion` object |
| Update | `200 OK` | The updated `CurrencyConversion` object |
| Delete | `200 OK` | Empty |

### Example create response

```json
{
  "isn": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "date": "2026-01-15",
  "documentNumber": "0000001",
  "state": 1,
  "debitCurrency": "AMD",
  "debitAccount": "2520",
  "debitAmount": 390000,
  "debitExchangeRate": 1,
  "debitExchangeRateBase": 1,
  "creditCurrency": "USD",
  "creditAccount": "2530",
  "creditAmount": 1000,
  "creditExchangeRate": 390,
  "creditExchangeRateBase": 1,
  "transitAccount": "2590",
  "incomeAccount": "7151",
  "expenseAccount": "7251",
  "roundingDegree": 2,
  "previousDayExchangeRate": false,
  "comment": "Created through the Public API",
  "amount": 390000
}
```

## Field reference

### `CurrencyConversion` fields

| Field | Type | Description |
|-------|------|-------------|
| `isn` | uuid | — |
| `date` | date | Date |
| `documentNumber` | string | Document N |
| `state` | integer | State |
| `debitCurrency` | string | Debit curr. |
| `debitAccount` | string | Debit-account |
| `debitPartnerCode` | string | Debit-Partner |
| `debitAnalytic1` | string | Analytical dimension 1 |
| `debitAnalytic2` | string | Analytical dimension 2 |
| `debitAmount` | number | Amount |
| `debitExchangeRate` | number | Currency exchange rate |
| `debitExchangeRateBase` | number | Base |
| `creditCurrency` | string | Credit curr. |
| `creditAccount` | string | Credit-account |
| `creditPartnerCode` | string | Credit-partner |
| `creditAnalytic1` | string | Analytical dimension 1 |
| `creditAnalytic2` | string | Analytical dimension 2 |
| `creditAmount` | number | Amount |
| `creditExchangeRate` | number | Currency exchange rate |
| `creditExchangeRateBase` | number | Base |
| `transitAccount` | string | Conversion transit account |
| `transitPartnerCode` | string | Partner |
| `transitAnalytic1` | string | Analytical dimension 1 |
| `transitAnalytic2` | string | Analytical dimension 2 |
| `incomeAccount` | string | Gains from conversion |
| `incomePartnerCode` | string | Partner |
| `incomeAnalytic1` | string | Analytical dimension 1 |
| `incomeAnalytic2` | string | Analytical dimension 2 |
| `expenseAccount` | string | Losses from Conversion |
| `expensePartnerCode` | string | Partner |
| `expenseAnalytic1` | string | Analytical dimension 1 |
| `expenseAnalytic2` | string | Analytical dimension 2 |
| `roundingDegree` | integer | Rounding degree |
| `previousDayExchangeRate` | boolean | Previous day exchange rate |
| `comment` | string | Comment |
| `amount` | number | Amount in Dram |
