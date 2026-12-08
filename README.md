# Hajduk Split — C# Console Application

My first university programming project, developed in C# using Visual Studio 2022 and .NET 6.

This console application demonstrates fundamental programming concepts through a football club management system inspired by HNK Hajduk Split.

## Features

- Display players and their example salaries
- Display club employees
- View match results from the 2023 season
- Calculate ticket and sponsorship revenue
- Display monthly income and expenses
- Calculate average monthly financial results
- Add, remove, and update player information
- Manage employee records
- Read and write data using local TXT files

## Technologies

- C#
- .NET 6
- Visual Studio 2022
- File I/O (TXT files)
- Object-Oriented Programming (OOP)
- Console-based interface

## Screenshots

### Welcome Screen

![Welcome screen](docs/screenshots/main-menu1.PNG)

### Main Menu

![Main menu](docs/screenshots/main-menu2.PNG)

### Players

![Player list](docs/screenshots/players.PNG)

### Club Employees

![Employee list](docs/screenshots/staff.PNG)

### Match Results

![Match results](docs/screenshots/games.PNG)

## How to Run

**Requirements:**
- .NET SDK with support for building .NET 6 projects
- .NET 6 Runtime

Clone the repository and navigate to its root directory.

Run:

```powershell
dotnet run --project ".\src\Hajduk Split\Hajduk Split.csproj"
```

The application loads its example data from the `data/` directory.

## Project Structure

```text
Hajduk/
├── data/
│   ├── igraci.txt
│   ├── zaposlenici.txt
│   ├── rezultati.txt
│   ├── ulaznice.txt
│   ├── sponzori.txt
│   └── logo.txt
├── docs/
│   └── screenshots/
├── src/
│   ├── Hajduk Split.sln
│   └── Hajduk Split/
│       ├── Hajduk Split.csproj
│       └── Program.cs
├── .gitignore
└── README.md
```

## Limitations

- This is an introductory university project, not a production-ready application.
- Invalid numeric inputs may cause errors.
- Automated tests are not included.
- The project targets .NET 6, which is no longer supported by Microsoft.
- The application expects to be launched from the repository root directory.

## Disclaimer

**This is an independent educational project and is not affiliated with, endorsed by, or officially connected to HNK Hajduk Split.**

All salary figures, revenues, expenses, and other financial values included in this project are fictional or illustrative data created for educational purposes. They do not represent actual, verified, or official financial information about the club, players, or employees.

Names and football-related information are used solely to provide context for the programming assignment. This application should not be considered an authoritative source of sports or financial information.

## About

This was my first university programming project. Its purpose was to practice C# fundamentals, classes, methods, loops, conditional statements, file handling, and console application development.