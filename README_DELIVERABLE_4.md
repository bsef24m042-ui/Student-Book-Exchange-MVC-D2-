# Student Book Exchange — Deliverable 4

D4 extends the existing D3 application. D3 features (Identity, Dapper repositories, jQuery AJAX, SignalR live book updates and role-based pages) are retained.

## D4 features
1. Generic Repository: `IRepository<T>` and `Repository<T>` using EF Core.
2. View Component: `LatestBooksViewComponent`, displayed on the Home page.
3. Sessions: Browse Books stores the previous visit timestamp in session.
4. SignalR: Existing `/bookHub` live notifications are retained; book create/update/delete broadcasts `BookChanged`.
5. In-Memory Cache: Latest-books component caches its result for two minutes.
6. Azure: See `DELIVERABLE_4_AZURE_SQL.md` for Azure SQL and App Service configuration.

## Run locally
- Open the existing solution in Visual Studio 2022.
- Keep your existing local connection string for local development.
- Run `Update-Database` if there are new migrations (D4 adds no database tables).
- Build and run the project.

## Azure configuration
Set the App Service application setting `ConnectionStrings__DefaultConnection` to the Azure SQL connection string. Do not commit production credentials.
