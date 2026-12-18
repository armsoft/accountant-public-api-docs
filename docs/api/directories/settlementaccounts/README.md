# Settlement Accounts API

🔗 [Online documentation](https://online.armsoft.am/acc7/rest_api_settlementaccounts.htm)

Settlement Accounts endpoints map to `SettlementAccountsController` in API version `v1`. The
directory holds the company's own bank (settlement) accounts.

## Endpoints

- [List Settlement Accounts](list.md)
- [Create Settlement Account](create.md)
- [Get Settlement Account](get.md)
- [Update Settlement Account](update.md)
- [Delete Settlement Account](delete.md)

## Base Path

`/accountant/v1/directories/settlementaccounts`

## `SettlementAccount` fields

| Field | Type | Description |
|-------|------|-------------|
| `code` | string | Settlement account - the bank account number, which is the key of the record |
| `name` | string | Name |
| `currency` | string | Currency of the account |
| `account` | string | Account - the chart-of-accounts account the bank account is kept on |
| `nextDocumentNumber` | string | Next number of document - the number the next payment order on this account gets |
| `default` | boolean | Default - the company's main settlement account |

Only one settlement account is the default. Saving an account with `default: true` clears the
flag on the previous default account, and the first account created always becomes the default.
The default flag cannot be cleared by sending `false`: make another account the default instead.
