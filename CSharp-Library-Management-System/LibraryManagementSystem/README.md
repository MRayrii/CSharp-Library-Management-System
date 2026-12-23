# C# Library Management System

A console-based library management application built with C# and .NET 8.

## Features
- Add books with title, author, and ISBN
- List and search books by title, author, or ISBN
- Borrow and return books
- Track the borrower's name
- Delete books that are not borrowed
- Prevent duplicate ISBN records
- Persist records locally using JSON

## Technologies
- C#
- .NET 8
- Object-Oriented Programming
- LINQ
- System.Text.Json

## Run
Install the .NET 8 SDK, then run from the repository root:

```bash
dotnet run --project LibraryManagementSystem/LibraryManagementSystem.csproj
```

## Project structure
```text
CSharp-Library-Management-System/
├── README.md
└── LibraryManagementSystem/
    ├── LibraryManagementSystem.csproj
    ├── Program.cs
    ├── Book.cs
    └── LibraryManager.cs
```

This project practices class design, collections, LINQ, input validation, JSON serialization, and basic library business rules.
