# 🎫 Support Ticket Management System - Backend API

A role-based Support Ticket Management System built using ASP.NET Core Web API and Entity Framework Core.

This system allows Users to create tickets, Support staff to handle assigned tickets, and Managers to oversee all operations.

---

## 🚀 Tech Stack

* ASP.NET Core Web API
* Entity Framework Core
* SQL Server
* JWT Authentication
* Role-Based Authorization

---

## 👥 Roles & Permissions

### 👤 USER

* Create tickets
* View own tickets
* Add comments to own tickets
* View comments on own tickets

### 🛠 SUPPORT

* View assigned tickets
* Update ticket status
* Add comments to assigned tickets
* View comments of assigned tickets

### 👨‍💼 MANAGER

* View all tickets
* Assign tickets to support
* Update any ticket
* Add/Edit/Delete any comment
* View all comments

---

## 📂 Project Structure

Controllers/

* AuthController.cs
* TicketsController.cs
* CommentsController.cs

Models/

* User.cs
* Role.cs
* Ticket.cs
* TicketComment.cs

DTOs/

* CreateTicketDto.cs
* UpdateTicketDto.cs
* CreateCommentDto.cs
* CommentResponseDto.cs

Data/

* TicketSystemContext.cs

---

## 🔐 Authentication

The API uses JWT (JSON Web Token) authentication.

After login, include token in header:

Authorization: Bearer {your_token}

---

## 📌 API Endpoints

### 🔑 Authentication

POST   /register   → Register new user
POST   /login      → Login & receive JWT

---

### 🎫 Tickets

POST    /tickets
GET     /tickets
GET     /tickets/{id}
PATCH   /tickets/{id}
DELETE  /tickets/{id}

Access depends on role (USER / SUPPORT / MANAGER).

---

### 💬 Comments

POST    /tickets/{id}/comments
GET     /tickets/{id}/comments
PATCH   /comments/{id}
DELETE  /comments/{id}

Access Rules:

* MANAGER → Full access
* SUPPORT → Only assigned tickets
* USER → Only own tickets
* Edit/Delete → Author or MANAGER

---

## 🗄 Database Tables

* Users
* Roles
* Tickets
* Ticket_Comments

---

## 🛠 How To Run Project

1. Clone repository
2. Update connection string in appsettings.json
3. Run migration:

dotnet ef database update

4. Run project:

dotnet run

API will run at:
https://localhost:3000


---

## 📌 Features

* JWT Authentication
* Role-Based Authorization
* Ticket Assignment System
* Comment System
* Ownership-Based Security
* Clean DTO Responses
* Entity Framework Relationships

---

## 📖 Future Improvements

* Ticket status history
* Email notifications
* Soft delete
* Pagination
* Logging system

---

## 👨‍💻 Developed By

Utsav Boghani
