# Security rules

- Never put secrets (passwords, SMTP credentials, API keys) in committed files: `appsettings*.json`, `nlog.config` or code. Use .NET User Secrets in development and environment variables elsewhere.
- The API never returns `Password` or any entity type.
- Never log passwords or request bodies that contain credentials.
- Don't commit data files that contain user data.
- A login lookup matches on email, then checks the password, and handles "no such user" without throwing.
- Passwords are currently stored and compared as plain text. This is a known issue. Don't extend that pattern in new code; adding hashing belongs to the fix step.

## Known issue: committed SMTP password (not yet remediated)

`myapi/nlog.config` contains the password of the logger's SMTP mail account, and it is in Git history. `Repository/file.txt` and `myapi/file.txt` contain user data, including email addresses and passwords.

- Don't print, copy, quote or reuse these values.
- Don't change the credentials, remove the files or rewrite Git history unless the user explicitly starts the remediation.

Recommended remediation, as a separate step approved by the user:
1. Change the mail account's password, or revoke its app password. This is the step that actually makes the leaked value useless; removing it from the repo doesn't.
2. Remove the value from `nlog.config` and supply it at runtime. NLog can read it with `${configsetting:...}` (from User Secrets or `appsettings`) or `${environment:...}`.
3. Delete `Repository/file.txt` and `myapi/file.txt`.
4. Optionally, purge the values from Git history with `git filter-repo`. Do this only after step 1. It requires a force-push, and anyone with a clone must re-clone.
