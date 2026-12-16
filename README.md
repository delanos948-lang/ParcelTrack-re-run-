# ParcelTrack

CWEB2302 Web Development II, Common Coursework (Individual).

## Run it
1. Open `ParcelTrack.csproj` in Visual Studio.
2. Package Manager Console: `Update-Database`.
3. F5 (the **http** profile, http://localhost:5420), then open `/parcels`. Five parcels show.

## Demo accounts (made when the app starts)
| Email | Password | Role |
|---|---|---|
| admin@parceltrack.test | Pass123! | Admin |
| staff@parceltrack.test | Pass123! | Staff |

## What the starter already does
- Parcels and Branches tables (a foreign key), seeded, one migration
- Pages: `/parcels`, `/parcels/{id}`, add, edit, delete, `/branches/{id}`
- Identity with Admin and Staff roles: Staff add and edit, only the Admin deletes
- A JSON API at `/api/parcels` (GET, POST, PUT, DELETE) with a DTO. Writes are now protected.

## My work
- A: JWT login with 60-minute tokens and role-based API authorization.
- B: Request ID header and console logging middleware.
- C: RequireClient filter on API writes.
- D: Delivery fee service used by both controllers and shown in the details page and API.
- E: Tracking code validation on the form and API models.
- F: Ten HTTP requests with expected status codes.
- G: Original .NET 8 target and migration retained.

The fee calculator uses Singleton because it has no changing state or database dependencies. One instance can safely serve all requests.

## Verification
The source was reviewed, but build and runtime tests have not been executed in a Windows SQL Server LocalDB environment. Run the ten requests on a fresh database, pasting the tokens after requests 3 and 9. The expected status codes are not recorded test results. The demo JWT key and password are for coursework only.

Create a public GitHub repository and push the project before submitting its URL.
