# Settlement Accounts - Delete

🔗 [Online documentation](https://online.armsoft.am/acc7/rest_api_settlementaccounts.htm)

## Description

Deletes a settlement account by code.

## Endpoint

- **Base URL:** `https://api.armsoft.am/accountant/v1`
- **Method:** `DELETE`
- **Route:** `/v1/directories/settlementaccounts/{code}`
- **Authorization:** API key in header `apiKey`

### Path parameters

| Name | Type | Required | Description |
|------|------|----------|-------------|
| code | string | Yes | Settlement account number to remove |

## Successful response

- **Status:** `200 OK`
- **Content type:** `application/json` (empty body)
