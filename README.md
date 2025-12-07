# CSCI 3110 Term Project – Movie Database Web Application

## Overview
This project is a full-stack ASP.NET Core MVC web application designed for CSCI 3110.  
The application allows users to browse movies, view details, search/filter titles, and submit reviews.  
Authorized users can create, edit, and delete movies, including assigning genres and actors through many-to-many relationships.

This project demonstrates the integration of MVC architecture, Entity Framework Core, REST APIs, AJAX interactivity, authentication, authorization, and responsive UI design.

---

## Features

### ✔ Movie Management (CRUD)
- Create, read, update, and delete movies  
- Assign multiple genres and actors using many-to-many relationships  
- Upload poster URLs, descriptions, and release years  

### ✔ Many-to-Many Relationships
- **Movies ↔ Genres**  
- **Movies ↔ Actors**  

### ✔ Review System
- Logged-in users can leave ratings and written reviews  
- Reviews display in reverse chronological order  
- Each review stores user ID, comment, rating, and timestamp  

### ✔ Search & Filter (AJAX)
- **Live search**: movies filter in real-time as the user types  
- **Genre filter**: dynamically fetches movies by selected genre  
- Powered through a custom REST API controller

### ✔ REST API Endpoints
- `/api/movies` – returns full movie data  
- `/api/movies/search?query=` – returns filtered search results  
- `/api/movies/byGenre/{id}` – returns movies belonging to a selected genre  

---

## Technologies Used

### Backend
- ASP.NET Core MVC 8
- Entity Framework Core
- ASP.NET Identity (authentication)
- SQL Server / EF Core Migrations

### Frontend
- Razor Views
- Bootstrap 5
- JavaScript
- AJAX (Fetch API)

---

## Accessibility (WCAG 2.1 AA Compliance)
This project follows core WCAG 2.1 AA accessibility guidelines:

- All poster images include `alt` text  
- Form fields use proper `<label>` associations  
- Color contrast follows Bootstrap defaults  
- Buttons include descriptive text  
- Keyboard navigation is fully supported through standard HTML controls  

---

## How to Run the Application

1. Clone the repository  
2. Open the folder in Visual Studio Code  
3. Ensure the database connection string in `appsettings.json` is correct  
4. Run migrations (if needed):  
5. Run the app
6. Access the site at: http://localhost:5225

## AI Disclosure
I used ChatGPT as a learning and support tool while completing this project.  
Specifically, I used AI to:
- Understand ASP.NET Core concepts more clearly  
- Troubleshoot errors during development  
- Get guidance on structuring controllers, models, and AJAX  
- Generate explanations and improve code organization  

All submitted code and design decisions were written, tested, and implemented by me based on what I learned from class materials, documentation, and the AI-assisted explanations. No direct AI-generated solutions or code blocks were copied without modification.

---

## License
This project is for academic use under ETSU CSCI 3110 Fall 2025.