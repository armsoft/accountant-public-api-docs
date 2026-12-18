# Settlement Accounts - Create

🔗 [Online documentation](https://online.armsoft.am/acc7/rest_api_settlementaccounts.htm)

## Description

Creates a new settlement account.

## Endpoint

- **Base URL:** `https://api.armsoft.am/accountant/v1`
- **Method:** `POST`
- **Route:** `/v1/directories/settlementaccounts`
- **Request content type:** `application/json`
- **Authorization:** API key in header `apiKey`

## Request body (example)

A `SettlementAccount` object. `code` is the bank account number and becomes the key of the
record; a code that already exists is rejected. Send `default: true` to make the new account the
company's default one.

```json
{
  "code": "1570000123450200",
  "name": "USD account",
  "currency": "USD",
  "account": "2520",
  "nextDocumentNumber": "000001",
  "default": false
}
```

## Successful response

- **Status:** `201 Created`
- **Content type:** `application/json`

Returns the created `SettlementAccount` object.

## Usage example

```bash
curl -X POST "https://api.armsoft.am/accountant/v1/directories/settlementaccounts" \
  -H "accept: application/json" \
  -H "Accept-Language: hy-AM" \
  -H "apiKey: YOUR_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{"code": "1570000123450200", "name": "USD account", "currency": "USD", "account": "2520", "nextDocumentNumber": "000001", "default": false}'
```
