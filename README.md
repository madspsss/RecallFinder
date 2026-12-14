# ANDtr Recall Finder

ASP.NET Core MVC web app (C#) that lets ANDtr employees search the FDA medical device
safety and recall notices, save relevant notices as findings for a risk review, and
view, edit and delete those findings.

## Run it

```
dotnet run
```

Then open http://localhost:5080

On first run the app creates `recallfinder.db` (SQLite) and loads every notice from
`Data/FDAdataset.xlsx`. To reload the data from scratch, stop the app, delete
`recallfinder.db` and run it again.

## Structure

| Part | Files |
|---|---|
| Models | `Models/Notice.cs`, `Models/Finding.cs`, `Models/NoticeSearchViewModel.cs` |
| Controllers | `Controllers/NoticesController.cs` (search, details), `Controllers/FindingsController.cs` (create, list, edit, delete) |
| Views | `Views/Notices/*`, `Views/Findings/*`, `Views/Shared/*` |
| Data | `Data/AppDbContext.cs` (EF Core), `Data/DataSeeder.cs` (loads the Excel file with ClosedXML) |
