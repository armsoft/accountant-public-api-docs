# Settlement Accounts - GetAll

🔗 [Online documentation](https://online.armsoft.am/acc7/rest_api_settlementaccounts.htm)

## Description

Returns every settlement account, closed ones included. Like Storages and Materials Groups this
call is a plain `GET` - it returns the full array in one response and does not paginate.

## Endpoint

- **Base URL:** `https://api.armsoft.am/accountant/v1`
- **Method:** `GET`
- **Route:** `/v1/directories/settlementaccounts`
- **Authorization:** API key in header `apiKey` (also reachable with a limited-access key)

### Query parameters

| Name | Type | Required | Default | Description |
|------|------|----------|---------|-------------|
| currency | string | No | — | Currency code (e.g. `AMD`, `USD`); returns only the accounts in that currency. Omit it to return every account |

## Successful response

- **Status:** `200 OK`
- **Content type:** `application/json`

Returns an array of `SettlementAccount` objects.

### Sample response

```json
[
  {
    "code": "1570000123450100",
    "name": "Main AMD account",
    "currency": "AMD",
    "account": "2520",
    "nextDocumentNumber": "000015",
    "default": true
  }
]
```

## Usage example

```bash
curl -X GET "https://api.armsoft.am/accountant/v1/directories/settlementaccounts?currency=USD" \
  -H "accept: application/json" \
  -H "Accept-Language: hy-AM" \
  -H "apiKey: YOUR_API_KEY"
```
