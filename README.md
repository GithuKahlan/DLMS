
# Driving License Management System (DLMS)

## Project Overview

The Driving License Management System (DLMS) is a desktop application designed to manage driving license services, applicants, drivers, tests, and administrative operations.

The system is developed using C#, Windows Forms, and Microsoft SQL Server, following a 3-tier architecture to ensure separation of responsibilities, maintainability, and code reusability.

## Features

### People Management
- Add, update, delete, and search for personal records.
- Manage personal information and profile images.

### User Management
- Create and manage system users.
- User authentication and account management.
- Change passwords and activate or deactivate accounts.

### Driving License Management
- Issue local driving licenses.
- Issue international driving licenses.
- Renew expired driving licenses.
- Replace lost or damaged licenses.
- Detain and release driving licenses.
- View driver license history.

### Application Management
- Create and manage driving license applications.
- Track application status.
- Manage application types and fees.
- Cancel eligible applications.

### Test Management
- Schedule vision, written, and practical driving tests.
- Record test results.
- Manage retake test applications.
- Track passed tests and applicant eligibility.

### Additional Features
- Search and filter records.
- Reusable Windows Forms user controls.
- Input validation and error handling.
- Application logging.
- Automated fee calculations.

## Technologies Used

| Technology | Purpose |
|---|---|
| C# | Application development |
| Windows Forms | Desktop user interface |
| .NET Framework 4.7.2 | Application framework |
| Microsoft SQL Server | Database management |
| ADO.NET | Database connectivity |
| Visual Studio 2022 | Development environment |
| Git & GitHub | Version control |

## System Architecture

The project follows a 3-tier architecture:

```text
Presentation Layer (UI)
          |
          v
Business Logic Layer (BLL)
          |
          v
Data Access Layer (DAL)
          |
          v
Microsoft SQL Server
```

### Presentation Layer
Handles user interfaces, user interactions, and data presentation.

### Business Logic Layer
Handles business rules, application workflows, validations, and communication between the presentation and data access layers.

### Data Access Layer
Handles database connections, SQL queries, and CRUD operations.

### Common Library
Provides shared functionality such as application logging.

## Project Structure

```text
DLMS/
|
|-- DLMS (Driving License Management System/
|   |-- Applications/
|   |-- Drivers/
|   |-- GlobalClasses/
|   |-- Licenses/
|   |-- Login/
|   |-- People/
|   |-- Tests/
|   |-- Users/
|   |-- Resources/
|   |-- Icons/
|   |-- Program.cs
|   |-- frmMain.cs
|
|-- DLMS_Business/
|-- DLMS_DataAccess/
|-- DLMS_Common/
|-- .gitignore
|-- README.md
```

## Software Engineering Concepts Applied

- Object-Oriented Programming (OOP)
- Encapsulation
- Inheritance
- Abstraction
- Polymorphism
- Delegates and Events
- Separation of Concerns
- 3-Tier Architecture
- Reusable Components
- Exception Handling
- Database Relationships
- CRUD Operations
- Parameterized SQL Queries
- Database Transactions
- Version Control

## Getting Started

### Prerequisites

- Windows Operating System
- Visual Studio 2022
- .NET Framework 4.7.2
- Microsoft SQL Server
- SQL Server Management Studio (SSMS)

### Installation

1. Clone the repository:

   ```bash
   git clone https://github.com/GithuKahlan/DLMS.git
   ```

2. Open the solution file (.sln) in Visual Studio.
3. Set up the SQL Server database.
4. Configure the connection string in:

   ```text
   DLMS_DataAccess/clsDataAccessSettings.cs
   ```

5. Set DLMS_Presentation as the startup project.
6. Build and run the application.

**Note:** The database setup script will be added to the repository separately.

## Screenshots

### Login
![Login](Screenshots/Log-In.png)

### Main Menu
![Main Menu](Screenshots/MainMenuee.png)

### People Management
![People Management](Screenshots/PeopleManagement.png)

### User Management
![User Management](Screenshots/UserManagement.png)

### Driver Management
![Driver Management](Screenshots/DriverManagement.png)

### Local Driving License Management
![Local Licenses](Screenshots/LocalDrivingLicenseManagement.png)

### Detain License
![Detain License](Screenshots/DetainLicesenManagement.png)

### Detained Licenses
![Detained Licenses](Screenshots/ListDetainLicenses.png)

### Application Types
![Application Types](Screenshots/ManageApplicationTypes.png)

### Test Types
![Test Types](Screenshots/ManageTestTypes.png)

### Account Settings
![Account Settings](Screenshots/AccountSettings.png)


## Learning Objectives

This project was developed to strengthen practical software engineering skills, including:

- Building multi-layer desktop applications.
- Translating business requirements into software functionality.
- Designing and implementing database-driven systems.
- Managing relationships between software components.
- Implementing real-world business rules and workflows.
- Developing maintainable and reusable code.

## Demo Login

After executing `Database.sql` and `SeedData.sql`,
use the following credentials to log in:

- **Username:** demo
- **Password:** Demo1234

These credentials are for demonstration purposes only.

## Author

**Kahlan Al-Awzari**

Software Engineering Student | Aspiring Software Engineer

GitHub: [GithuKahlan](https://github.com/GithuKahlan)



This project is intended for educational and portfolio purposes. It is not an official government driving license management system or a production-ready application.
