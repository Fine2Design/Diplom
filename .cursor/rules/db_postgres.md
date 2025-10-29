---
description: EF Core and PostgreSQL configuration
globs:
- "**/*"
alwaysApply: true
---
- Install and reference the `Npgsql.EntityFrameworkCore.PostgreSQL` package.  
- Create an `ApplicationDbContext` class (inherits from `DbContext`) with `DbSet<Car>` and `DbSet<User>`.  
- Configure the PostgreSQL connection string (Host, Database, Username, Password) in the constructor or configuration file.  
- On startup, call `dbContext.Database.Migrate()` to ensure migrations are applied automatically.  
- Use the Code-First approach: run `dotnet ef migrations add <name>` and `dotnet ef database update` after model changes.  
- Define relationships and constraints in `OnModelCreating` or via data annotations in model classes.
