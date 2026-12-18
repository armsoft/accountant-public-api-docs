# Settlement Accounts - Update

🔗 [Online documentation](https://online.armsoft.am/acc7/rest_api_settlementaccounts.htm)

## Description

Updates an existing settlement account.

## Endpoint

- **Base URL:** `https://api.armsoft.am/accountant/v1`
- **Method:** `PUT`
- **Route:** `/v1/directories/settlementaccounts/{code}`
- **Request content type:** `application/json`
- **Authorization:** API key in header `apiKey`

### Path parameters

| Name | Type | Required | Description |
|------|------|----------|-------------|
| code | string | Yes | Settlement account number to update |

## Request body (example)

A `SettlementAccount` object. The account is identified by the route; `code` in the body is
ignored, so an account cannot be renamed. `name`, `currency`, `account` and
`nextDocumentNumber` keep their stored values when omitted. `default` is always applied:
omitting it sends `false`, which leaves a non-default account as it is and cannot clear the flag
on the current default account.

```json
{
  "name": "USD account (renamed)",
  "nextDocumentNumber": "000020",
  "default": false
}
```

## Successful response

- **Status:** `200 OK`
- **Content type:** `application/json`

Returns the updated `SettlementAccount` object.
