# Library Management System – ASP.NET Core Web API

## Overview
This project is a Library Management System developed using ASP.NET Core Web API.
It demonstrates clean architecture, proper separation of concerns, and real-world
business logic. The system allows managing authors, books, members, and book lending
operations such as issuing and returning books.

---

## Technology Stack
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server (LocalDB)
- Swagger for API testing

---

## Project Structure

The solution follows a clean, layered architecture.

	LibraryManagement
	│
	├── LibraryManagement.Api
	│ ├── Controllers → API endpoints
	│ ├── Middlewares → Global exception handling
	│ ├── Program.cs → Application startup & DI
	│ └── appsettings.json
	│
	├── LibraryManagement.Application
	│ ├── Interfaces → Repository & service contracts
	│ ├── Services → Business logic
	│ └── DTOs → Request / response models
	│
	├── LibraryManagement.Domain
	│ ├── Entities → Core domain models
	│ └── Enums → Application enums
	│
	├── LibraryManagement.Infrastructure
	│ ├── Data → DbContext
	│ └── Repositories → Database access logic
	│
	└── README.md


Each layer has a single responsibility, making the application easy to maintain
and extend.

---

## Application Flow

	Client (Swagger / API)
		↓
	Controller
		↓
	Service (Business Logic)
		↓
	Repository
		↓
	Database
	

- Controllers handle only HTTP requests
- Services enforce all business rules
- Repositories handle database operations

---

## Main Features
- Author management
- Book management
- Member management
- Issue books to members
- Return issued books
- Automatic update of available book copies
- Centralized error handling

---

## How to Run the Project

1. Open the solution in Visual Studio 2022
2. Set `LibraryManagement.Api` as the startup project
3. Run the application
4. Open Swagger UI from the browser
5. Test APIs using Swagger

---

## How to Use the APIs (Recommended Order)

1. Create an Author  
2. Create a Book for that Author  
3. Create a Member  
4. Issue a Book to the Member  
5. Return the Book  

The system enforces correct order and data integrity automatically.

---

## Example Usage Flow

- A librarian adds an author
- A book is added for that author
- A member is registered
- The member borrows a book
- Available book count is reduced
- When the book is returned, the count is restored

This ensures proper tracking of books and loans.

---

## Error Handling
- A global exception middleware is implemented
- Clean and user-friendly error messages are returned
- Internal system details are not exposed

---

## Conclusion
This project demonstrates a practical and professional implementation of a
Library Management System using ASP.NET Core Web API with clean architecture
and real-world usage flow.
