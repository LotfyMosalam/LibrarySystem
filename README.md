# 📚 Library Management System (LMS) — Clean Architecture (.NET 9)

## 🧾 Overview

This **Library Management System (LMS)** is built using the **latest .NET stack** following **Clean Architecture** principles.
It provides a complete backend API for managing books, authors, publishers, categories, members, and system users — with full **role-based access control**, **activity logging**, and **borrowing transactions**.

The system is designed for scalability, maintainability, and clean separation of concerns between layers.

---

## 🏗️ Architecture Overview

```
LibraryManagementSystem
│
├── Library.Api                 → Presentation Layer (Controllers, Swagger, Middlewares)
│
├── Library.Application         → Application Layer (DTOs, Interfaces, Validation)
│
├── Library.Core                → Core Layer (Entities, Enums, Base Classes)
│
├── Library.Infrastructure      → Infrastructure Layer (EF Core, Services, Repositories)
│
└── Tests                       → Unit & Integration Tests (xUnit)
```

### 🧩 Clean Architecture Principles

* **Core**: Contains domain entities, enums, and business logic abstractions.
* **Application**: Contains DTOs, interfaces, validation, and business contracts.
* **Infrastructure**: Contains EF Core context, repositories, services, and external integrations.
* **API**: Handles controllers, routes, DI, authentication, and exception handling.

---

## ⚙️ Technologies Used

| Area              | Technology                             |
| ----------------- | -------------------------------------- |
| Backend Framework | **.NET 9 Web API**                     |
| Database          | **SQL Server (EF Core Code-First)**    |
| ORM               | **Entity Framework Core 9**            |
| Authentication    | **JWT Bearer Tokens**                  |
| Authorization     | **Role-Based Access Control (RBAC)**   |
| Validation        | **FluentValidation**                   |
| Logging           | **Activity Logging (per user action)** |
| Testing           | **xUnit (Unit & Integration Tests)**   |
| Documentation     | **Swagger / OpenAPI**                  |
| Rate Limiting     | **ASP.NET Rate Limiting Middleware**   |

---

## 🧠 Core Features

### 📘 Book Management

* CRUD for Books.
* Extended metadata (Title, Authors, Publisher, Categories, Language, ISBN, Edition, Summary, Status).
* Supports multiple authors per book.
* Supports hierarchical categories.
* Supports multiple cover images.

### 👤 Member Management

* CRUD for Members.
* Borrowing history tracking per member.
* Membership status (Active / Suspended).

### 🧑‍💼 System Users (RBAC)

* Three roles: **Administrator**, **Librarian**, **Staff**.
* Secure password hashing.
* Role-based access control (RBAC) for API endpoints.
* Activity logging for all user actions (Create, Update, Delete).

### 🔄 Borrowing Management

* Borrow / Return books.
* Track due dates, fines, and transaction history.
* Update book copy status automatically (In/Out).

### 🧩 Categories (Hierarchical)

* Parent-child category structure.
* CRUD operations for categories.

### ✍️ Authors & Publishers

* CRUD operations.
* Link multiple authors and one publisher per book.

### 🔍 Advanced Search

* Search books by:

  * Name (Title)
  * Author
  * Category
  * Status (In/Out)

### 🔒 Authentication & Authorization

* JWT-based login and secure API access.
* Role-based route protection (`[Authorize(Roles="...")]`).

### 🧾 Activity Logging

* Logs every system action (who did what, when, and from which IP).

### ⚠️ Global Exception Handling

* Centralized error handling middleware.
* Unified error responses.

### ✅ Validation

* Strong request validation using **FluentValidation**.

### 🧱 Rate Limiting

* API-level rate limiting to prevent abuse or excessive requests.

---

## 🧰 API Modules

| Module        | Controller             | Description                     | Access           |
| ------------- | ---------------------- | ------------------------------- | ---------------- |
| 📘 Books      | `BooksController`      | Manage books and metadata       | Admin, Librarian |
| 👤 Members    | `MembersController`    | Manage library members          | Admin, Librarian |
| 🧑‍💼 Users   | `UsersController`      | Manage system users and roles   | Administrator    |
| 🔄 Borrowings | `BorrowingsController` | Borrow/Return book transactions | Librarian, Staff |
| 🧩 Categories | `CategoriesController` | Manage hierarchical categories  | Admin, Librarian |
| ✍️ Authors    | `AuthorsController`    | Manage authors                  | Admin, Librarian |
| 🏢 Publishers | `PublishersController` | Manage publishers               | Admin, Librarian |
| 🔍 Search     | `SearchController`     | Advanced book search            | AllowAnonymous   |

---

## 🗂️ Database Design (ERD)

The database schema is generated via **Code-First Migrations** using EF Core.
It includes tables and relationships for:

* `Books`, `Authors`, `Publishers`, `Categories`, `Languages`, `BookCovers`, `BookCopies`
* `Members`
* `BorrowTransactions`
* `AspNetUsers`, `AspNetRoles` (for RBAC)
* `ActivityLogs`

📎 **ERD**: [See `Docs/Library_ERD.png`](Docs/Library_ERD.png)
<img width="1383" height="737" alt="image" src="https://github.com/user-attachments/assets/3d5f68e1-f1e3-4946-ba11-37a408a865bd" />

---

## 🧪 Testing

### ✅ Unit Tests

* Services and repositories tested using **xUnit + Moq**.

### 🧩 Integration Tests

* API endpoints tested against **InMemory Database**.

---

## 🚀 How to Run

### 🧱 1. Clone the Repository

```bash
git clone https://github.com/LotfyMosalam/LibrarySystem.git
cd LibraryManagementSystem
```

### 🧰 2. Set Up Database

Update your SQL Server connection string in:

```
Library.Api/appsettings.json
```

Example:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=LibraryDb;Trusted_Connection=True;MultipleActiveResultSets=true;Encrypt=False"
}
```

### 📦 3. Apply Migrations

```bash
cd Library.Api
dotnet ef database update
```

### ▶️ 4. Run the API

```bash
dotnet run
```

### 🌐 5. Access Swagger UI

```
https://localhost:7192/swagger
```

---

## 🧰 Sample Data

A SQL script with **seed data** is included in:

```
/Database/SampleData.sql
```

It populates:

* Books, Authors, Categories, Publishers
* Members, System Users (with Roles)
* Example Borrow Transactions

---

## 🧰 Postman Collection

A ready-to-import **Postman Collection** for all endpoints is available at:

```
/Docs/LibraryManagementSystem.postman_collection.json
```

---

## 🧩 Bonus Implementations

✅ Advanced Search API
✅ Hierarchical Categories
✅ FluentValidation
✅ Global Exception Handling
✅ Rate Limiting
✅ Activity Logging
✅ Unit & Integration Tests
✅ README, ERD, Postman Collection

---

## 👨‍💻 Author

**Lotfy Abdalla Mosalam**
.NET Full Stack Developer
📧 [lotfyabdallamosalam@gmail.com](mailto:lotfyabdallamosalam@gmail.com)
📍 Cairo, Egypt
