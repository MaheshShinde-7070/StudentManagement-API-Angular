# 🎓 Student Management System - ASP.NET Core Web API

## 📌 Project Description

This is a Student Management System developed using **ASP.NET Core Web API**. It performs CRUD operations and follows a clean layered architecture. The project also includes JWT Authentication, Global Exception Handling, Serilog Logging, AutoMapper, DTOs, Repository Pattern, and Swagger API documentation.

---

## 🚀 Features

- Get All Students
- Get Student By Id
- Add Student
- Update Student
- Delete Student
- JWT Authentication
- Role-Based Authorization
- Global Exception Handling Middleware
- Serilog Logging
- Swagger API Documentation
- DTO
- AutoMapper
- Repository Pattern
- Service Layer
- Dependency Injection

---

## 🛠 Technologies Used

- ASP.NET Core 8 Web API
- C#
- Entity Framework Core
- SQL Server
- JWT Authentication
- AutoMapper
- Serilog
- Swagger (OpenAPI)
- Git & GitHub

---

## 📂 Project Structure

```
StudentAPI
│
├── Controllers
├── Models
├── DTOs
├── Repository
├── Services
├── Mapping
├── Middleware
├── Migrations
├── Properties
├── Program.cs
├── appsettings.json
└── README.md
```

---

## 🗄 Database

Database Name:

```
StudentDB
```

Student Table:

| Column | Data Type |
|---------|-----------|
| Id | int |
| Name | nvarchar |
| Email | nvarchar |
| Age | int |
| Course | nvarchar |
| CreatedDate | datetime |

---

## ⚙️ How to Run

### 1. Clone the Repository

```bash
git clone https://github.com/MaheshShinde-7070/StudentAPI.git
```

### 2. Open the Project

Open the solution in **Visual Studio 2022**.

### 3. Restore Packages

```
Build → Restore NuGet Packages
```

or

```bash
dotnet restore
```

### 4. Configure Database

Update the SQL Server connection string inside

```
appsettings.json
```

Example:

```json
"ConnectionStrings": {
  "dbcs": "Server=YOUR_SERVER;Database=StudentDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

### 5. Apply Migration

```bash
dotnet ef database update
```

### 6. Run the Project

Press

```
F5
```

or

```bash
dotnet run
```

Swagger will open automatically.

---

## 🔐 Authentication

Login using the Login API.

Copy the generated JWT Token.

Click

```
Authorize
```

in Swagger.

Enter

```
Bearer YOUR_TOKEN
```

Now access the secured APIs.

---

## 📖 API Endpoints

| Method | Endpoint | Description |
|---------|----------|-------------|
| GET | /api/StudentAPI | Get All Students |
| GET | /api/StudentAPI/{id} | Get Student By Id |
| POST | /api/StudentAPI | Add Student |
| PUT | /api/StudentAPI/{id} | Update Student |
| DELETE | /api/StudentAPI/{id} | Delete Student |
| POST | /api/Auth/login | User Login |

---

## 📷 Swagger

Swagger is enabled for testing all APIs.

After login, use the JWT token to authorize protected endpoints.

---

## 👨‍💻 Author

**Mahesh Shinde**

GitHub:
https://github.com/MaheshShinde-7070

---

## ⭐ Thank You

Thank you for reviewing this project.