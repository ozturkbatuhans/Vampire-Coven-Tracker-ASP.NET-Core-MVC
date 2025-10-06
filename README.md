# Vampire-Coven-Tracker-ASP.NET-Core-MVC

## Vampire Coven Tracker
This is a school project developed using ASP.NET Core MVC and Entity Framework Core. The application allows users to manage a database of vampire covens and their members. It demonstrates fundamental concepts of web development, including CRUD (Create, Read, Update, Delete) operations, data modeling, and database management with an in-memory database.

## Features
### Coven Management:

View a list of all vampire covens.

Create new covens with details like name, city, and founding date.

Edit the information of existing covens.

Delete covens from the database.

### Vampire Management:

View the list of vampires belonging to a specific coven.

Add new vampires to a coven, including their name, birth year, date turned, and blood type preference.

Edit the details of existing vampires.

Remove vampires from a coven.

## Dashboard:

The main page provides a summary of all covens, including the total number of vampires in each.

## Data Validation:

The application includes logical validation rules, such as:

A coven's founding date cannot be in the future.

A vampire's turning date cannot be earlier than their birth year.

## Database Seeding:

The application starts with pre-populated data for covens and vampires, making it easy to test and demonstrate functionality immediately.

## Technologies Used
Backend: C#, ASP.NET Core MVC

Database: Entity Framework Core with an In-Memory Database provider

Frontend: HTML, CSS (Bootstrap is typically included in the default project template)

Development Environment: Visual Studio or any .NET compatible code editor
