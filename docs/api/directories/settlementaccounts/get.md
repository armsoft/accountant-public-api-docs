# Settlement Accounts - Get

🔗 [Online documentation](https://online.armsoft.am/acc7/rest_api_settlementaccounts.htm)

## Description

Retrieves a single settlement account by its code.

## Endpoint

- **Base URL:** `https://api.armsoft.am/accountant/v1`
- **Method:** `GET`
- **Route:** `/v1/directories/settlementaccounts/{code}`
- **Authorization:** API key in header `apiKey` (also reachable with a limited-access key)

### Path parameters

| Name | Type | Required | Description |
|------|------|----------|-------------|
| code | string | Yes | Settlement account number |

## Successful response

- **Status:** `200 OK`
- **Content type:** `application/json`

Returns the `SettlementAccount` object. An unknown code returns `404 Not Found`.

```json
{
  "code": "1570000123450100",
  "name": "Main AMD account",
  "currency": "AMD",
  "account": "2520",
  "nextDocumentNumber": "000015",
  "default": true
}
```
