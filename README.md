# CSharp.EFCore.Relationships

A clean C# console app built from scratch to understand Entity Framework Core,
real database connectivity, and entity relationships.
No in-memory storage — everything goes to a real SQL Server database.

---

## What is this?

This is a **focused EF Core reference app** — built clean from scratch
after learning the repository pattern. Every file is separated by responsibility.
All code typed manually to build real understanding.

---

## Concepts covered

- Entity Framework Core (`DbContext`, `DbSet<T>`)
- Real SQL Server connection
- Code-first migrations
- Generic repository (`EfRepository<T>`)
- Entity relationships (One-to-Many)
- Navigation properties (`ICollection<Order>`)
- Eager loading (`.Include()`)
- Foreign keys (`PersonId`, `BookId`)
- EF Core seeding (`HasData()` in `OnModelCreating`)
- Private constructors for EF Core compatibility
- `DbSet.Find()` vs `FirstOrDefault()`
- Fluent API configuration (`HasOne`, `WithMany`, `HasForeignKey`)

---

## Entities

```
Person  →  Id, Name, Age
           has many Orders

Book    →  Id, Title, Author, Year
           has many Orders

Order   →  Id, PersonId, BookId
           Quantity, OrderDate
           links Person and Book
```

## Relationships

```
Person  →  one Person has many Orders
Book    →  one Book has many Orders
Order   →  belongs to one Person
           belongs to one Book
```

---

## Project structure

```
CSharp.EFCore.Relationships/
│
├── AppDbContext.cs
├── EfRepository.cs
├── IRepository.cs
├── Person.cs
├── Book.cs
├── Order.cs
├── DbSeeder.cs
├── Migrations/
└── Program.cs
```

---

## Database setup

1. Update connection string in `AppDbContext.cs`:
```csharp
optionsBuilder.UseSqlServer("Server=YOUR_SERVER;Database=EfCoreDemo;Trusted_Connection=True;");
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
3. Update connection string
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
| List\<T\> in memory | DbSet\<T\> in SQL Server |
| JSON persistence | Real database |
| One file | Separate files |
| No relationships | Person → Orders → Book |
| Manual Id in seed | HasData() with EF Core |
| No navigation props | .Include() eager loading |

---

## What I learned

- How EF Core connects to a real SQL Server database
- How to configure relationships with Fluent API
- Why private constructors are needed for EF Core
- How HasData() seeding works in OnModelCreating
- Why DB generates Id — not the developer
- How .Include() loads related data (eager loading)
- How the same IRepository interface works for both List and DB
- How to separate files by responsibility

---

## Related projects

| Project | Description |
|---------|-------------|
| CSharp.GenericRepository | In-memory + JSON persistence |
| CSharp.GenericRepository.EFCore | Generic repo with EF Core plugged in |
| CSharp.EFCore.Relationships | This app — clean EF Core from scratch |

---

## Author notes

> Built from scratch after completing CSharp.GenericRepository.
> All code typed manually — not copy-pasted.
> Old app used as reference, not as source to copy from.
