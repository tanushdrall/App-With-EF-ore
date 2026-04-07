# CSharp.EFCore.Relationships

A clean C# console app built from scratch to understand Entity Framework Core,
real database connectivity, entity relationships, and async/await programming.
No in-memory storage — everything persists to a real SQL Server database.

---

## What is this?

This is a **focused EF Core reference app** — built clean from scratch
after mastering the generic repository pattern in `CSharp.GenericRepository`.
Every file is separated by responsibility.
All code typed manually to build real understanding.
Every concept understood before moving to the next.

---

## Concepts covered

### EF Core
- `DbContext` and `DbSet<T>`
- Real SQL Server connection
- Code-first migrations
- `EnsureCreated()`
- `DbSet.FindAsync()` vs `FirstOrDefaultAsync()`
- `SaveChangesAsync()` after every operation
- Fluent API (`HasOne`, `WithMany`, `HasForeignKey`)
- `.Include()` eager loading

### Async/Await
- `static async Task Main()` entry point
- Full async repository pattern
- `await` on every DB operation
- `ToListAsync()` instead of `ToList()`
- `FindAsync()` instead of `Find()`
- `SaveChangesAsync()` instead of `SaveChanges()`
- `AddAsync()` instead of `Add()`
- Why async beats Mutex for server efficiency
- Thread efficiency — no blocking while waiting
- Modern C# standard (introduced .NET 4.5)
- Legacy apps used Mutex/threads — async replaced them

### Configuration
- `appsettings.json` for connection string
- `ConfigurationBuilder` to read JSON config
- `Microsoft.Extensions.Configuration.Json` NuGet package
- Connection string never hardcoded in code

### Relationships
- One-to-Many (Person → Orders, Book → Orders)
- Navigation properties (`ICollection<Order>`)
- Foreign keys (`PersonId`, `BookId`)
- Eager loading (`.Include()`)
- Fluent API configuration

### Repository Pattern
- Generic `IRepository<T>` interface — fully async
- `EfRepository<T>` implementation — fully async
- `DbSet<T>` cached in constructor
- `Expression<Func<T, bool>>` for DB level filtering
- `FindAsync` with `Expression` not `Func`

### Entities & Validation
- Private constructors for EF Core compatibility
- `private set` properties
- Constructor validation
- Backing fields with property validation
- Nested `InvalidAgeException` inside `Person`
- `InvalidValue` property on custom exception

### Seeding
- `HasData()` in `OnModelCreating`
- Manual Id required for `HasData()`
- Seeds Person, Book, Order tables

### Safety & Clean Code
- Null conditional operator `?.` on navigation properties
- Exception handling commented as reference
- Separation of Concerns — loop handles menu only
- Single Responsibility per class
- `using var context` for proper disposal

---

## Async vs Sync — why async wins

| Sync | Async |
|------|-------|
| Thread blocks waiting for DB | Thread free while waiting |
| One request at a time | Multiple requests handled |
| Server struggles under load | Server scales efficiently |
| Mutex needed for safety | No Mutex needed |
| Legacy approach (pre .NET 4.5) | Modern standard ✅ |

---

## Why Mutex is not best practice

```
Mutex        →  OS kernel object (heavy resource)
             →  one thread at a time (blocking)
             →  deadlock risk if not released
             →  legacy apps had no choice
             →  async/await replaces it ✅

Async/Await  →  lightweight state machine
             →  thread free while waiting
             →  no deadlock risk
             →  modern C# standard
             →  server friendly ✅
```

---

## Entities

```
Person  →  Id, Name, Age (validated 0-89)
           ICollection<Order> Orders
           Nested InvalidAgeException

Book    →  Id, Title, Author, Year (validated)
           ICollection<Order> Orders

Order   →  Id, PersonId, BookId
           Quantity, OrderDate
           Person (navigation)
           Book (navigation)
```

---

## CRUD Menu

```
1. Show Orders   →  await ToListAsync() + Include()
2. Add Order     →  await SaveChangesAsync()
3. Update Order  →  await FindAsync() + SaveChangesAsync()
4. Delete Order  →  await FindAsync() + Remove() + SaveChangesAsync()
5. Exit          →  clean exit
```

---

## Project structure

```
CSharp.EFCore.Relationships/
│
├── AppDbContext.cs      →  DbContext, relationships, seeding
├── EfRepository.cs      →  Generic async EF Core repository
├── IRepository.cs       →  Async repository interface
├── Person.cs            →  Entity + InvalidAgeException
├── Book.cs              →  Entity + validation
├── Order.cs             →  Entity + foreign keys
├── DbSeeder.cs          →  HasData() seed
├── appsettings.json     →  connection string + logging
├── Migrations/          →  EF Core migrations
└── Program.cs           →  async Main + CRUD menu
```

---

## NuGet packages used

```
Microsoft.EntityFrameworkCore
Microsoft.EntityFrameworkCore.SqlServer
Microsoft.EntityFrameworkCore.Tools
Microsoft.Extensions.Configuration.Json
```

---

## Database setup

1. Update connection string in `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=EfCoreDemo;Trusted_Connection=True;"
  }
}
```

2. Run migrations:
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

---

## How to run

1. Clone the repo
2. Open in Visual Studio or VS Code
3. Update connection string in `appsettings.json`
4. Run migrations
5. Run:
```bash
dotnet run
```

> Data persists in SQL Server — survives app restart ✅

---

## Key improvements over App 1

| App 1 | App 3 |
|-------|-------|
| `List<T>` in memory | `DbSet<T>` in SQL Server |
| Synchronous | Fully async/await |
| JSON persistence | Real database |
| One file | Separate files per class |
| No relationships | Person → Orders → Book |
| Manual Id in seed | `HasData()` with EF Core |
| No navigation props | `.Include()` eager loading |
| Hardcoded connection | `appsettings.json` |
| `Func` predicate | `Expression<Func<T,bool>>` DB level |
| No nested exceptions | `InvalidAgeException` in `Person` |

---

## What I learned

- How EF Core connects to a real SQL Server database
- How to read connection string from `appsettings.json`
- Why NuGet packages are needed for every new feature
- How to configure relationships with Fluent API
- Why private constructors are needed for EF Core
- How `HasData()` seeding works in `OnModelCreating`
- Why DB generates Id — not the developer
- How `.Include()` loads related data eagerly
- How async/await works and why it beats Mutex
- Why Mutex is not best practice in modern C#
- Why servers need async for scalability
- How legacy apps used threads and Mutex
- Why async/await was a game changer in .NET 4.5
- How `Expression<Func<T,bool>>` filters at DB level
- Separation of Concerns — each class one responsibility
- Why exception demos belong outside the main loop
- Logic behind every concept before implementation

---

## Reference comments in code

```
Old sync code        →  commented, kept as reference
Exception demos      →  commented, kept as reference
Object initializer   →  commented vs constructor shown
These are intentional — not forgotten code
```

---

## Async interface

```csharp
public interface IRepository<T> where T : class
{
    Task<IEnumerable<T>> GetAllAsync();
    Task<T?> GetByIdAsync(int id);
    Task AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(T entity);
    Task<IEnumerable<T>> FindAsync(
        Expression<Func<T, bool>> predicate);
}
```

---

## Next steps planned

```
⬜  Full Person and Book CRUD menu
⬜  Dependency injection
⬜  Move to MVC (same entities, same EF Core)
```

---

## Related projects

| Project | Description |
|---------|-------------|
| CSharp.GenericRepository | In-memory + JSON — generics, patterns, LINQ |
| CSharp.GenericRepository.EFCore | Generic repo with EF Core plugged in |
| CSharp.EFCore.Relationships | This app — clean EF Core + async from scratch |

---

## Author notes

> Built from scratch after completing CSharp.GenericRepository.
> All code typed manually using IntelliSense as a tool — not copy-pasted.
> Old app used as reference only — not as source to copy from.
> Every concept understood before moving to next.
> Logic behind every concept explored before implementation.
> Generics is the soul of C# — everything connects back to it.