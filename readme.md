# 🎮 GameStore API

A simple **ASP.NET Core Web API** project that simulates a game store backend.  
It supports **JWT authentication**, **user management**, and **CRUD operations for games**, using **SQLite + Entity Framework Core**.

This project was built for learning and demonstrating real-world backend concepts such as authentication, authorization, DTOs, services, and database migrations.

---

## 🚀 Features

- ASP.NET Core Web API (.NET 8)
- SQLite database with Entity Framework Core
- JWT authentication (access tokens)
- Password hashing with BCrypt
- CRUD operations for games
- Genre-based game categorization (pre-seeded)
- User registration and login
- Authorization using JWT claims
- Creator-based ownership of games
- Admin logic (user with ID = 2 has full permissions)

---

## 🧱 Project Structure
GameStoreFull/
│
├── Controllers/ # API endpoints
├── Services/ # Business logic
├── Models/ # Database entities
├── Dtos/ # Data Transfer Objects
├── Mapping/ # DTO ↔ Entity mappings
├── Data/ # DbContext and migrations
├── Migrations/ # EF Core migrations
├── Program.cs # Application startup
└── appsettings.json # Configuration

## 🗄 Database

- **SQLite** is used as the database
- **EF Core Migrations** manage schema changes
- Genres are **seeded automatically** on first migration:
  - Fighting
  - Roleplaying
  - Sports
  - Racing
  - Kids and Family
  - FPS Shooter

---

## 🔐 Authentication & Authorization

- JWT tokens are issued on successful login
- Tokens are passed using:
Authorization: Bearer <token>

- JWT claims include:
- User ID
- Authorization rules:
- Anyone can **GET** games
- Only authenticated users can **POST / PUT / DELETE**
- Users can modify or delete **only their own games**
- User with **ID = 2** acts as admin and can manage everything

---

## 📡 API Overview

### Auth
- `POST /users/register` – Register a new user
- `POST /users/login` – Login and receive JWT token

### Games
- `GET /games` – Get all games (public)
- `GET /games/{id}` – Get game by ID (public)
- `POST /games` – Create a game (authenticated)
- `PUT /games` – Update a game (authenticated)
- `DELETE /games/{id}` – Delete a game (authenticated)

---

## 🧪 Testing

- The project includes `.http` files for easy testing using **VS Code REST Client**
- You can also test endpoints using Postman or curl

---

## ⚙️ Running the Project

1. Clone the repository
2. Restore dependencies:
3. Apply migrations:
4. Run the project:

## For JWT Usage Some Things Need To be Done In Your Own appsettings.json
"Jwt":{
    "Key": "YourKey",
    "Issuer": "Whatever",
    "Audience": "Whatever",
    "ExpireMinutes": <Minutes>
  }

## WARNING
the id for the admin is 2 not 1 because i messed up during development and was too lazy to fix it so change it to 1 if need be or use id 2 



