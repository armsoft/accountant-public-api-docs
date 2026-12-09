# Documents - Generate / Delete Transactions

🔗 [Online documentation](https://online.armsoft.am/acc7/rest_api_documents.htm)

## Description

Regenerates or removes the accounting transactions of existing documents, of any document type.
These are the **Generate transactions** and **Delete transactions** commands of the documents
journal. The documents themselves are not changed: only their transactions are written or
removed.

## Endpoints

| Method | Route | Description |
|--------|-------|-------------|
| POST | `/v1/documents/generatetransactions` | Generate the system transactions of the documents |
| POST | `/v1/documents/deletetransactions` | Delete the transactions of the documents |

- **Base URL:** `https://api.armsoft.am/accountant/v1`
- **Request content type:** `application/json`
- **Authorization:** API key in header `apiKey`

## Request body (example)

A `DocumentTransactionsRequest` object. Both calls take the same body.

```json
{
  "documentISNs": [
    "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "7c9e6679-7425-40de-944b-e07fc1f90ae7"
  ]
}
```

### Request body fields

| Field | Type | Required | Description |
|-------|------|----------|-------------|
| `documentISNs` | array of uuid | Yes | ISNs of the documents to process. Duplicates are ignored |

## Which documents are processed

Every listed document is checked first, and only the documents that qualify are processed. The
others are skipped silently: they are not counted in `succeededCount` and do not appear in
`errors`. Deleted documents are always skipped.

- **`generatetransactions`** processes a document only if its type generates system transactions
  and the document currently has **no** transactions. Documents that already have transactions
  are skipped, so delete them first to rebuild them.
- **`deletetransactions`** processes a document only if it currently has transactions (or its
  transactions are in system-draft state) and its type allows transactions at all. A memorial
  order that is not a draft is skipped, because its transactions are the document itself.

Generation goes through the documents in date order and deletion in reverse date order, so that
running balances stay consistent.

If **none** of the listed documents qualifies, the call fails with the error *No changes were
made, there is no need for recording the operation.* (see [Error handling](../../error-handling.md)).

## Successful response

- **Status:** `200 OK`
- **Content type:** `application/json`

Returns a `DocumentTransactionsResponse` object.

```json
{
  "succeededCount": 1,
  "errors": [
    {
      "documentISN": "7c9e6679-7425-40de-944b-e07fc1f90ae7",
      "message": "..."
    }
  ]
}
```

| Field | Type | Description |
|-------|------|-------------|
| `succeededCount` | integer | Number of documents whose transactions were generated or deleted |
| `errors` | array of `DocumentTransactionError` | One entry per document that qualified but failed; empty when every document succeeded |

### `DocumentTransactionError` fields

| Field | Type | Description |
|-------|------|-------------|
| `documentISN` | uuid | ISN of the document that failed |
| `message` | string | Error message, followed by the document type, number and date. Localized according to the `Accept-Language` header |

A failure on one document does not stop the others: check `errors` even when the status is
`200 OK`.

## Usage example

```bash
curl -X POST "https://api.armsoft.am/accountant/v1/documents/generatetransactions" \
  -H "accept: application/json" \
  -H "Accept-Language: hy-AM" \
  -H "apiKey: YOUR_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{"documentISNs": ["3fa85f64-5717-4562-b3fc-2c963f66afa6"]}'
```

```bash
curl -X POST "https://api.armsoft.am/accountant/v1/documents/deletetransactions" \
  -H "accept: application/json" \
  -H "Accept-Language: hy-AM" \
  -H "apiKey: YOUR_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{"documentISNs": ["3fa85f64-5717-4562-b3fc-2c963f66afa6"]}'
```
