# Sentinel Ops

A secure incident reporting and case management system, built with **ASP.NET Core MVC**, **Entity Framework Core** and **SQL Server**.

Users register as **Reporters**, and are assigned to their respective roles, by an administrator.

\---

## Demo Logins

Demo data is seeded automatically the first time the application starts.

|Role|Name|Email|Password|
|-|-|-|-|
|**Admin**|System Administrator|`admin@incident.local`|`Admin123!Strong`|
|**Manager**|||`P@ssword01`|
|**Analyst**|||`Password@123`|
|**Reporter**|||`Password@123`|



\---

## Running the Project

1. **Requirements:** .NET SDK, Visual Studio 2022 or the `dotnet` CLI.
2. **Run** the application (`F5` or `dotnet run`).



### Resetting the demo data

Then run the application again to re-seed.

\---

## Roles and Access

|Role|What they can do|
|-|-|
|**Reporter**|Report Incidents, add evidence, download evidence, view incident details, time line, and status. Receive notifications|
|**Manager**|Manager incidents, assign incidents to analyst, reject incidents, change severity, view incident details, time lines, and change status and view it. Close incidents. Reassign incidents. View all incidents. Receive notifications.|
|**Admin**|Manage users, disable and enable accounts, Assign roles. View audit logs.|
|**Analyst**|View assigned incidents, change status of incident, add investigative notes, add evidence, download evidence, resolve incidents and receive notifications.|



## Tech Stack

* ASP.NET Core MVC
* Entity Framework Core
* ASP.NET Core Identity
* SQL Server and Azure

