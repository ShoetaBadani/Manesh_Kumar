# PROJEECT DOCUMENTATION: VPLAssist+ (Student Record System)

## 1. Project Overview
**VPLAssist+** is a desktop application developed using **C# (Windows Forms)** to manage student academic records. It provides a user-friendly interface for performing **CRUD (Create, Read, Update, Delete)** operations. The system is designed to be lightweight, portable (using JSON for data storage), and responsive (using Multithreading).

---

## 2. Tools & Technologies Used
The following tools and technologies were used to build this project:

### **Software & Environment**
*   **Language:** C# (C-Sharp)
*   **Framework:** .NET 6.0 (Desktop Runtime)
*   **IDE:** Visual Studio 2022 / VS Code
*   **GUI Framework:** Windows Forms (WinForms)

### **Libraries & Namespaces**
*   `System.Windows.Forms`: For building the user interface.
*   `System.Text.Json`: For reading and writing data to JSON files (Serialization/Deserialization).
*   `System.Threading.Tasks`: For implementing Multithreading (Background operations).
*   `System.Linq`: For searching and filtering data efficiently.
*   `System.IO`: For file creation and existence checks.

---

## 3. Key Concepts Implemented
This project demonstrates several core Computer Science and Software Engineering concepts:

*   **OOP (Object-Oriented Programming):**
    *   **Encapsulation:** The `Student` class bundles data (Id, Name, etc.) and validation logic (`IsValid` method) together.
    *   **Separation of Concerns:** UI logic (`MainForm`) is separate from Data logic (`JsonStorage`) and Model (`Student`).
*   **File Handling (Persistence):**
    *   Data is saved permanently in `students.json`.
    *   The app reads this file on startup and writes to it whenever a record is added/edited/deleted.
*   **Multithreading (Concurrency):**
    *   Implemented using `async/await` and `Task.Run()` to load data in the background without freezing the UI.
*   **LINQ (Language Integrated Query):**
    *   Used for the **Search** functionality (filtering lists) and **Analysis** (calculating Averages, Finding Min/Max values).

---

## 4. UI Controls & Components
The following Windows Forms controls were used to design the Graphical User Interface (GUI):

| Control Type | Purpose in Project |
| :--- | :--- |
| **Form** | The main window (`MainForm`) that hosts all other controls. |
| **Panel** | Used for layout management (`pnlLeft` for inputs, `pnlRight` for grid, `pnlTop` for search). |
| **GroupBox** | Groups related controls together ("Manage Student" inputs, "Analysis" summary). |
| **Label** | Displays text like headings ("Student ID:", "Total Students:") and validation errors. |
| **TextBox** | Accepts user input for **ID**, **Name**, **Marks**, and **Search**. |
| **ComboBox** | Provides a dropdown list for selecting **Program** and **Semester** (prevents invalid inputs). |
| **Button** | Triggers events: **Add**, **Update**, **Delete**, **Clear**, and **Search**. |
| **DataGridView** | Displays the list of students in a table format with row selection support. |

---

## 5. Functional Features
1.  **Add Record:** Validates input (no duplicates, valid marks) and saves to file.
2.  **View Records:** Loads data automatically into the Grid upon startup.
3.  **Update Record:** Allows modifying details of an existing student.
4.  **Delete Record:** Removes a student permanently after confirmation.
5.  **Search:** Filters the list by Name or ID in real-time.
6.  **Live Analytics:** Auto-calculates Total Students, Class Average, and Top/Bottom performers.

---

## 6. How It Works (Step-by-Step)
1.  **Startup:** The `MainForm` loads. A background thread reads `students.json`.
2.  **User Action:** The user fills in the boxes and clicks **Add**.
3.  **Validation:** The `Student` class checks if Marks are 0-100 and ID is unique.
4.  **Saving:** If valid, the list is updated, saved to disk via `JsonStorage`, and the Grid is refreshed.
5.  **Analysis:** The "Analysis" box immediately updates the stats (e.g., Average Marks).

---

## 7. File Structure
*   `Program.cs`: The entry point of the application.
*   `MainForm.cs`: Handles all button clicks and UI logic.
*   `MainForm.Designer.cs`: Contains the code that draws the buttons and inputs.
*   `Student.cs`: Defines the structure of a Student (Id, Name, Program, etc.).
*   `JsonStorage.cs`: Handles reading/writing the `.json` file.
