# ExpenseTracker
# Expense Management API Interview Task

## Overview

This project is a backend coding assessment for building an **Expense Management API** using **ASP.NET Core Web API** and **Entity Framework Core**.

The goal is to test practical understanding of RESTful API development, database CRUD operations, DTOs, validation, manual mapping, uniform API responses, and clean controller-based logic.

This task is designed for a **junior-to-mid-level .NET backend developer** and should be completed without using advanced patterns such as authentication, repository pattern, service layer, AutoMapper, or API versioning.

---

## Interview Scenario

You are joining a backend team building a finance tracking application.

Your first assignment is to build the **Expense Module API**.

The API should allow users to:

- Create expenses
- View all expenses
- View a single expense
- Update expenses
- Delete expenses
- Filter expenses by category
- Filter expenses by payment method
- View recurring expenses
- View the total expense amount
- View an expense summary
- View the highest expense

Authentication is not required for this task.

---

## Technologies Required

Use the following:

- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- C#
- DTOs — Data Transfer Objects
- Manual mapping
- Data Annotation validation
- Generic `ApiResponse<TData>`
- Static factory methods
- Async/await
- Proper HTTP status codes
- `ProducesResponseType` attributes

---

## Do Not Use

Do not use the following in this task:

- JWT authentication
- Authorization
- Repository pattern
- Service layer
- API versioning
- AutoMapper
- Custom validation attributes
- Scalar/Swagger customization
- MVC API consumption

---

## Required Files

Your solution should include the following files:

```text
Expense.cs
ExpenseDto.cs
ExpenseCreateDto.cs
ExpenseUpdateDto.cs
ExpenseSummaryDto.cs
ApiResponse.cs
ApplicationDbContext.cs
ExpensesAPIController.cs
