# Deliverable 4 — Azure SQL and Azure App Service

## Database strategy
The project remains on SQL Server / EF Core. For local development, keep the LocalDB connection in `appsettings.json` or override it locally. For Azure, configure the App Service setting named `ConnectionStrings__DefaultConnection` with the Azure SQL connection string. App Service environment settings override JSON configuration, so no production password is committed to source control.

Example Azure SQL connection-string shape (replace values in Azure Portal):
`Server=tcp:<server-name>.database.windows.net,1433;Initial Catalog=<database-name>;Persist Security Info=False;User ID=<sql-user>;Password=<secret>;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;`

## Create Azure SQL
1. In Azure Portal, create an Azure SQL logical server and SQL database.
2. Configure the server firewall to allow your current client IP for setup.
3. Create/select a SQL authentication login or configure Microsoft Entra authentication.
4. In the database Query Editor or SQL Server Object Explorer, apply the EF Core migrations from this project. From Package Manager Console run `Update-Database` after selecting the project and supplying the Azure SQL connection string; alternatively use `dotnet ef database update --connection "<connection-string>"` if the EF CLI is installed.
5. Transfer existing local data separately if the assignment requires retaining existing student/book records. Migrations create/update schema; they do not automatically copy LocalDB data.

## Configure Azure App Service
1. Create an App Service using the .NET 8 runtime stack.
2. Open App Service → Settings → Environment variables / Configuration.
3. Add `ConnectionStrings__DefaultConnection` with the Azure SQL connection string and save.
4. Add any other secrets as App Service settings, never commit passwords to Git.
5. Deploy the Release publish output or connect the GitHub repository.
6. Browse the App Service URL and verify registration/login, roles, book CRUD, AJAX search, SignalR updates, session state, View Component and cache behavior.

## D4 implementation
- `Repositories/IRepository.cs` and `Repositories/Repository.cs`: open-generic EF Core repository.
- `ViewComponents/LatestBooksViewComponent.cs`: reusable latest-books UI component, using `IRepository<Book>`.
- `Views/Shared/Components/LatestBooks/Default.cshtml`: component view.
- `Program.cs`: generic repository, session, distributed-memory session store and IMemoryCache registrations.
- `BooksController`: session stores the previous Browse Books visit.
- `LatestBooksViewComponent`: caches the latest four books for two minutes.
- Existing `BookHub` and `BooksController` SignalR broadcasts are retained from D3.

## Important
Azure resources incur charges depending on service tier, region, usage and free-account eligibility. Review the pricing shown in Azure Portal before creating resources. LocalDB migrations do not transfer existing data; use a data export/import if records must be preserved.
