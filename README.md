# San Paolo Banking Web App

System developed for study purposes using ASP.NET Core MVC, focusing on backend development, user authentication, business rules implementation and software architecture concepts.

---

## 1. Description

The San Paolo Banking Web App simulates a banking environment where users can create accounts, authenticate into the system and perform basic banking operations.

The project was created to improve practical skills in ASP.NET Core, C#, MVC architecture and web development. Since the primary goal was learning application structure and business logic, JSON file persistence was adopted instead of a relational database.

---

## 2. Business Rules

BR01: A user must be registered before accessing the system.
BR02: Each user must have unique authentication credentials.
BR03: Account balances cannot become negative.
BR04: All transactions must be validated before being processed.
BR05: User and account information must remain available between application sessions.

---

## 3. Main Features

Feature	Description
* User Registration:	Allows new users to create accounts in the system.
* Authentication: Handles user login and access control.
* Account Management:	Supports creation and maintenance of bank accounts.
* Deposits:	In development.
* Withdrawals:	In development.
* Data Persistence:	Stores user and account information using JSON files.
* Transaction Validation:	Ensures business rules are respected before processing operations.

---

## 4. Application Architecture

Models (1:N): Represent the application's entities and business data.
Views (1:N): Handle the user interface and data presentation.
Controllers (1:N): Manage requests and application flow.
Services (1:N): Contain business rules and banking operations.
JSON Storage (1:N): Responsible for application data persistence.

---

## 5. AI-Assisted Development
The project was partially developed using Artificial Intelligence tools as a productivity accelerator and learning aid.

AI was used for:

Implementation suggestions;
Code refactoring;
Architecture discussions;
Troubleshooting and debugging;
Learning ASP.NET Core concepts.
All business logic, technical decisions and code ownership remained under the developer's responsibility.

---

## 6. Technologies and Tools Used

Backend: ASP.NET Core MVC
Programming Language: C#
Framework: .NET
Frontend: HTML5, CSS3 and JavaScript
Data Persistence: JSON Files
IDE: Visual Studio
Version Control: Git and GitHub
AI-Assisted Development: GitHub Copilot and Generative AI Tools

---

## 7. Future Improvements
SQL Server integration;
Entity Framework Core implementation;
Transaction history;
Account-to-account transfers;
REST API development;
Docker containerization;
Unit testing;
Role-based authorization;
Cloud deployment.
