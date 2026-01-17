# PP.ServiceManager

> **Windows Service Manager** – a lightweight .NET 9.0 service that exposes a REST API for controlling other Windows services.

---

## What It Does

* **Expose a REST API** (`/api/v1/windows/service`) to **start, stop, and restart any Windows service** on the host machine.
* Implements **proper error handling** – throws `ServiceNotFoundException` if the requested service does not exist, returns HTTP 404.
* Uses **Windows service host** (`Microsoft.Extensions.Hosting.WindowsServices`) so it can run as a Windows Service itself.
* Supports a **simple API key** authentication via the `X-Api-Key` header.
* Returns a **`ServiceOperationResult`** payload that tells you the service name, action performed, final status, and an optional message.

---

## Installation & Build

> **Prerequisites:** .NET 9 SDK installed, Windows OS (service APIs only work on Windows).

```bash
# 1. Clone
git clone https://github.com/pocinho/PP.ServiceManager.git
cd PP.ServiceManager

# 2. Restore packages
dotnet restore

# 3. Build
dotnet build -c Release
```

---

## Configuration

Check `appsettings.json` in the `PP.ServiceManager` project root for configuration options.

```json
{
  "ApiKey": "SuperSecretApiKey"
}
```

* **ApiKey** – value sent in `X-Api-Key` header.

---

## Running the Service

In a console:

```bash
dotnet run --project PP.ServiceManager/PP.ServiceManager.csproj
```

You’ll see NLog output and the Web API listening on `https://localhost:5001` (or the URL shown in the console).

### As a Windows Service

```bash
dotnet publish -c Release -o ./publish
sc create PPServiceManager binPath= "C:\path\to\publish\PP.ServiceManager.exe" start= auto
sc start PPServiceManager
```

The service will auto‑start on boot.

---

## API Endpoints

| Method | Route | Body | Success | Failure |
|--------|-------|------|---------|---------|
| `POST` | `/api/v1/windows/service/start` | `{ "ServiceName":"MyService", "OperationTimeoutSeconds":10 }` | **200 OK** – `ServiceOperationResult` | **404** – Service not found; **500** – Operation failed |
| `POST` | `/api/v1/windows/service/stop` | Same payload | **200 OK** – `ServiceOperationResult` | **404** – Service not found; **500** – Operation failed |
| `POST` | `/api/v1/windows/service/restart` | Same payload | **200 OK** – `ServiceOperationResult` | **404** – Service not found; **500** – Operation failed |

> **Header Required** – `X-Api-Key: SuperSecretApiKey`

### Example with `curl`

```bash
curl -X POST https://localhost:5001/api/v1/windows/service/start \
     -H "X-Api-Key: SuperSecretApiKey" \
     -H "Content-Type: application/json" \
     -d '{"ServiceName":"MyService","OperationTimeoutSeconds":10}'
```

Expected JSON response:

```json
{
  "ServiceName": "MyService",
  "Action": "start",
  "Status": "Running",
  "Message": "Service started."
}
```

---

## Testing

Run unit tests in the test project:

```bash
dotnet test PP.ServiceManager.Tests/PP.ServiceManager.Tests.csproj
```

The tests cover:

* Service existence checks (ServiceNotFoundException).
* Start/Stop/Restart flow with mocked ServiceController.
* API controller error handling.

## License

MIT – see `LICENSE.txt` in the doc folder.

## Future Enhancements

* Support querying service status via an additional endpoint.

---

For questions or issues, open an issue on the repo or contact the maintainer.
