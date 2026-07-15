# HolidayHub Harness

The Harness is the executable, black-box system proof defined by SDD-006. It builds and tests both stacks, starts the real API and Worker processes, calls the API over HTTP, uses a controlled local external-holiday payload, and reports `PASS` or `FAIL` independently for HC-001 through HC-019.

Run from the repository root on Windows PowerShell:

```powershell
powershell -ExecutionPolicy Bypass -File .\harness\run-harness.ps1
```

Prerequisites are the same as the project: .NET 8 SDK, Node.js/npm, and restored frontend dependencies. The command returns exit code `0` only when all 19 mandatory checks pass; otherwise it returns a non-zero code and prints the evidence or failure reason for every HC.

Each run uses a unique SQLite database and temporary logs under the operating-system temporary directory. The Harness polls the real `/health` endpoint for readiness and terminates only the API, Worker, and controlled fake-server processes that it started. Temporary runtime artifacts are removed in cleanup, so the command is reentrant and does not touch the development database.

The controlled fake external API makes Worker date resolution, idempotency, unresolved-record logging, and manual-edit precedence deterministic without requiring Internet access. It does not replace the real Worker or API: both product executables run out of process.
