# VPLAssist+ (Student Records Manager)

VPLAssist+ is a robust WinForms CRUD application for managing student academic records. Built with C# and .NET 6/7, it features a responsive UI, OOP architecture, and JSON file persistence.

## Features
- **CRUD Operations**: Add, Edit, Delete, and View student records.
- **Search & Filter**: Real-time searching by Name or ID.
- **Data Persistence**: Auto-saves to `students.json` (no database required).
- **Statistical Analysis**: Live calculation of Total students, Average marks, and Highest/Lowest performers.
- **Responsive UI**: Uses Multithreading (Task.Run) to load data without freezing the interface.
- **Validation**: Prevents duplicate IDs and invalid marks.

## Prerequisites
- Visual Studio 2022
- .NET 6.0 or .NET 7.0 Desktop Runtime

## Project Structure
- `Student.cs`: Data model.
- `JsonStorage.cs`: File handling service.
- `MainForm.cs`: UI logic and event handling.
- `MainForm.Designer.cs`: GUI layout code.

## How to Run
1. Open the solution in Visual Studio.
2. Build the project (Ctrl + Shift + B).
3. Press **F5** to run.
4. The requested `students.json` will be created automatically in the `/bin/Debug/net6.0-windows/` folder upon adding the first record.

## Screenshots
*(Add your screenshots here)*
