BY Sukaran S/AI&DS
# Module 6 – ASP.NET Core Web API

## Project Title
Student Directory API

## Objective
Build a RESTful Student Directory API using ASP.NET Core Web API to manage student records.

## Technologies Used
- C#
- ASP.NET Core Web API
- .NET 10
- Visual Studio Insiders
- Postman

## Student Model
The Student model contains:
- Id – Student ID
- Name – Student name
- Department – Student department

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | /api/students | Get all students |
| GET | /api/students/{id} | Get student by ID |
| POST | /api/students | Add a new student |
| DELETE | /api/students/{id} | Delete student by ID |

## Sample Student Data
- Arun – Computer Science
- Priya – Information Technology
- Karthik – Mechanical

## Testing
All four API endpoints were tested using Postman.

- GET all students – 200 OK
- GET student by ID – 200 OK
- POST student – 201 Created
- DELETE student – 200 OK
- Non-existing student ID – 404 Not Found

## Storage
Student records are stored in a static in-memory List. Data remains available while the application is running and resets when the application restarts.

## Conclusion
The Student Directory API was successfully developed and tested using ASP.NET Core Web API.