# Database Migrations

## Creating Migrations

After making changes to your models, create a new migration:

### Using Package Manager Console (Visual Studio)
```powershell
Add-Migration MigrationName
Update-Database
```

### Using .NET CLI
```bash
dotnet ef migrations add MigrationName
dotnet ef database update
```

## Common Migration Commands

### Create Initial Migration
```powershell
Add-Migration InitialCreate
Update-Database
```

### Add New Migration
```powershell
Add-Migration AddNewField
Update-Database
```

### Remove Last Migration (if not applied)
```powershell
Remove-Migration
```

### Update Database to Specific Migration
```powershell
Update-Database -Migration MigrationName
```

### Generate SQL Script
```powershell
Script-Migration
```

## Troubleshooting

### Migration Already Exists
- Delete the migration folder if not applied
- Or use: `Add-Migration NewName -Force`

### Database Connection Issues
- Verify connection string in `appsettings.json`
- Ensure SQL Server is running
- Check database permissions

### Migration Conflicts
- Review migration files in `Migrations/` folder
- Resolve conflicts manually if needed
- Consider resetting database in development:
  ```powershell
  Remove-Migration
  Drop-Database
  Add-Migration InitialCreate
  Update-Database
  ```
