# GuestBook with Library

A C# console application demonstrating the separation of concerns through a custom library architecture. This project showcases how to structure a simple guest book application using a reusable class library.

## 📋 Project Overview

This project consists of two main components:
- **GuestBookWithLibrary**: The main console application
- **GuestBookLibrary**: A custom class library containing models, services, and utilities

The application allows users to collect guest information (first name, last name, and message) and display all collected entries in a formatted manner.

## 🏗️ Architecture

### Project Structure
```
GuestBookWithLibrary/
├── GuestBookWithLibrary/          # Main console application
│   ├── Program.cs                 # Entry point
│   └── GuestBookWithLibrary.csproj
├── GuestBookLibrary/              # Custom class library
│   ├── Models/
│   │   └── GuestModel.cs          # Guest data model
│   ├── Services/
│   │   └── GuestInfo.cs           # Guest management services
│   ├── Utilities/
│   │   └── RequestInfo.cs         # Console input utilities
│   └── GuestBookLibrary.csproj
└── README.md
```

### Library Components

#### 🏷️ Models
- **`GuestModel`**: Represents a guest with properties for `FirstName`, `LastName`, and `MessageToHost`
  - Includes a computed property `GuestInfo` for formatted display

#### 🔧 Services  
- **`GuestInfo`**: Static service class providing:
  - `GetGuestInfo()`: Collects guest information from console input
  - `ReturnGuestInfo()`: Displays all collected guest entries

#### 🛠️ Utilities
- **`RequestInfo`**: Console input utility with:
  - `GetInfoFromConsole()`: Generic method for prompting and collecting user input

## ⚙️ Technical Specifications

- **Framework**: .NET 9.0
- **Language**: C#
- **Project Type**: Console Application with Class Library
- **Features**: 
  - Implicit usings enabled
  - Nullable reference types enabled

## 🚀 Getting Started

### Prerequisites
- .NET 9.0 SDK installed
- Compatible IDE (Visual Studio, VS Code, or JetBrains Rider)

### Installation & Running

1. **Clone or download the project**
   ```bash
   cd /path/to/GuestBookWithLibrary
   ```

2. **Build the solution**
   ```bash
   dotnet build
   ```

3. **Run the application**
   ```bash
   dotnet run --project GuestBookWithLibrary/GuestBookWithLibrary.csproj
   ```

### Usage

1. The application will prompt you for guest information:
   - First name
   - Last name  
   - Message to the host

2. After entering guest details, you'll be asked if more guests are coming
   - Enter "yes" or "y" to add another guest
   - Enter anything else to finish collecting guests

3. The application will display all collected guest information in the format:
   ```
   [FirstName] [LastName]: [MessageToHost]
   ```

## 🎯 Learning Objectives

This project demonstrates several important software development concepts:

### Separation of Concerns
- **Main Application**: Handles only the program flow and library coordination
- **Library**: Contains all business logic, data models, and utilities

### Library Design Patterns
- **Models**: Data representation and encapsulation
- **Services**: Business logic and operations
- **Utilities**: Reusable helper functions

### Code Organization
- Namespace organization following project structure
- Static methods for utility functions
- Property encapsulation with computed properties

## 🔍 Code Highlights

### Main Program Flow
The main program is remarkably simple, delegating all functionality to the library:
```csharp
List<GuestModel> guests = new List<GuestModel>();
GuestInfo.GetGuestInfo(guests);
GuestInfo.ReturnGuestInfo(guests);
```

### Library Integration
The main application references the library through a project reference, demonstrating:
- How to structure multi-project solutions
- Proper namespace usage across projects
- Dependency management between projects

## 🛠️ Development Notes

### Build Configuration
- Both projects target .NET 9.0
- Library project configured as a standard class library
- Main project configured as an executable console application

### Project References
The main application includes a project reference to the library:
```xml
<ProjectReference Include="../GuestBookLibrary/GuestBookLibrary.csproj" />
```

## 🚧 Potential Enhancements

Consider these improvements for learning or production use:
- Add data persistence (file I/O, database)
- Implement input validation
- Add unit tests for library components
- Create an interface-based architecture for better testability
- Add logging functionality
- Implement async/await patterns for I/O operations

## 📝 License

This is an educational project demonstrating library architecture in C#/.NET development.
