# Offline-First Synchronization Strategy

## 1. Overview

The application follows an offline-first synchronization strategy. SQLite is the primary local data source, allowing users to view, create, and edit inspections without an internet connection.

The REST API (JSON Server) is used to synchronize local inspection data with the remote server whenever internet connectivity is available.

## 2. Synchronization Strategy

The synchronization process works as follows:

1. **Load local data:** The application loads inspections from SQLite immediately when the inspection list opens.
2. **Refresh from API:** If internet connectivity is available, the application fetches the latest inspections from the API in the background.
3. **Merge remote data:** API records are merged into SQLite using their remote `ApiId`. Existing local records with pending changes are not overwritten.
4. **Track local changes:** When an inspection is created or updated locally, its `PendingSync` property is set to `true`.
5. **Synchronize pending records:** The application retrieves records where `PendingSync` is `true`.
6. **Create or update remotely:**
   - If the inspection does not have an `ApiId`, a POST request creates it on the server.
   - If the inspection already has an `ApiId`, a PUT request updates the existing server record.
7. **Mark as synchronized:** After a successful API operation, the returned API ID is stored locally and `PendingSync` is changed to `false`.

Synchronization is triggered when the application starts with internet access and when internet connectivity returns.

A synchronization lock prevents multiple synchronization operations from running simultaneously.

## 3. Conflict Resolution Policy

The application uses a **local-wins conflict resolution policy**.

A conflict occurs when the same inspection is modified on the server while the user is editing that inspection offline.

For example:

- The server contains an inspection with the title `Fire Safety Inspection`.
- The user loses internet connectivity and changes its title locally to `Updated Fire Safety Inspection`.
- Meanwhile, another update changes the server version of the same inspection.

When connectivity returns:

1. The application fetches the latest server inspections.
2. The merge operation checks whether the corresponding local inspection has `PendingSync = true`.
3. If it does, the server version does not overwrite the local version.
4. The pending local inspection is synchronized using a PUT request.
5. The local version therefore becomes the final version on the server.
6. After successful synchronization, `PendingSync` becomes `false`.

**Reason for this policy:** The application preserves the user's offline changes instead of silently discarding them.

This implementation does not perform field-level merging or maintain version history. The most recent pending local version takes priority over the server version.

## 4. Handling Synchronization Failures

- GET requests can be retried for temporary failures such as timeouts, connection failures, and server errors.
- POST and PUT requests are not automatically retried because the server may have completed the operation even if the response was lost.
- Failed synchronization operations leave the inspection marked as pending.
- API errors are handled through friendly application messages rather than displaying raw exception details.
- Pending records can be synchronized again when connectivity returns or the application starts with internet access.

## 5. Offline Synchronization Test

### Test procedure

1. Start JSON Server.
2. Run the application in the Android emulator.
3. Enable Airplane mode to disconnect the emulator from the internet.
4. Create two new inspections:
   - `offline test 1`
   - `offline test 2`
5. Confirm that both inspections appear in the application while offline.
6. Restore internet connectivity by disabling Airplane mode.
7. Wait for automatic synchronization to complete.
8. Open the JSON Server endpoint: `http://localhost:3000/inspections`.
9. Verify that both inspections appear on the server.
10. Check the application debug output to verify that both records have an API ID and `PendingSync = False`.

### Expected results

| Check | Expected result |
|---|---|
| Offline creation | Both inspections are saved in SQLite |
| Pending status | Both records have `PendingSync = true` before synchronization |
| Reconnection | Automatic synchronization starts |
| API records | Both inspections appear in JSON Server |
| Remote ID | Each local inspection receives an `ApiId` |
| Final pending status | Both records have `PendingSync = false` |
| Duplicate prevention | Each inspection is uploaded only once |

## 6. Test Evidence

Attach the following screenshots or actual debug logs as evidence of the test.

| Evidence | What it demonstrates |
|---|---|
| Screenshot 1 – Offline inspection list | Both inspections are visible while the emulator is offline |
| Screenshot 2 – JSON Server response | Both inspections are present on the remote API after reconnection |
| Screenshot 3 – Visual Studio Output window | Successful synchronization, API IDs, and `PendingSync = False` |

### Debug log format

The application writes synchronization results to the Visual Studio Debug Output window.


```text
12-01 19:24:29.582 I/InspectionSync(16996): Synchronization started.
12-01 19:24:29.597 I/InspectionSync(16996): Pending inspections found: 1
12-01 19:24:29.836 I/InspectionSync(16996): [SYNC SUCCESS] Local ID: 22, API ID: 80tmeMizcDM, PendingSync: False
```

