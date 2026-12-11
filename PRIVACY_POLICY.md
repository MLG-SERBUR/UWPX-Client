# Privacy Policy:

## General:
UWPX is an XMPP client, that connects to XMPP servers.
It does not collect any personal data and all ways data is collected can be disabled.

## Crash reporting:
None. Crash reports are not collected or uploaded.

## Analytics:
None. Usage analytics are not collected.

## Accounts:
XMPP accounts you add, get stored in a local [SQLite-net database](https://github.com/praeclarum/sqlite-net). This database is located in the apps [ApplicationData](https://docs.microsoft.com/en-us/uwp/api/windows.storage.applicationdata) folder, where by design no other applications have access to.<br>
The password for each account gets stored in a [PasswordVault](https://docs.microsoft.com/en-us/uwp/api/windows.security.credentials.passwordvault) ([implementation](https://github.com/UWPX/UWPX-Client/blob/master/Data_Manager2/Classes/Vault.cs)).<br>
Passwords for [MUC](https://xmpp.org/extensions/xep-0045.html)s and all [OMEMO](https://xmpp.org/extensions/xep-0384.html) keys get stored in plain text in the above mentioned database.

## Picture library:
The App accesses your picture library to store downloaded images.<br>
This can be disabled via `Settings` -> `Chat` -> `Store images in library`.<br>
If disabled, the app will store all newly downloaded images in the local app directory.

## Webcam
Since version [`0.20.0.0`](https://github.com/UWPX/UWPX-Client/releases/tag/v.0.20.0.0) UWPX can use your webcam to scan XMPP realted Qr-Codes. This is used for scanning/validating OMEMO fingerprints and .
