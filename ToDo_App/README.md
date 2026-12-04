# To Do App

A simple console-based task management application built with C# and .NET. It allows users to add tasks, assign priorities, mark tasks as completed, and save their tasks locally using JSON.

## Features

- Add tasks with a title and an optional priority (default: 1).
- Mark tasks as completed using their task number.
- Display all tasks with their completion status and priority.
- Automatically save tasks after adding or completing a task.
- Load saved tasks when the application starts.
- Validate task names, priorities, and task numbers.
- Handle file reading and writing errors using `try/catch`.

## Technologies Used

- C#
- .NET Console Application
- System.Text.Json
- JSON File Storage

## Project Structure

```text
ToDo_App/
├── Program.cs       # Console menu and user interaction
├── TodoItem.cs      # Task model and completion status
├── TodoList.cs      # Task management and file handling
├── Tasks.json       # Generated when tasks are saved
└── README.md        # Project documentation
```

## How to Run

1. Install the .NET SDK compatible with the project.
2. Download or clone the repository.
3. Open a terminal in the folder containing the `.csproj` file.
4. Run the following command:

```bash
dotnet run
```

## Application Menu

```text
---------- To Do App ----------
1- Add Task
2- Complete Task
3- Show All Tasks
4- Quit
```

### Example Output

```text
----- All Tasks -----
1. [x] Study C# Priority : 1
2. [ ] Study API Priority : 3
3. [ ] Learn JSON Priority : 2
```

- `[x]` indicates a completed task.
- `[ ]` indicates a pending task.

## Data Storage

Tasks are stored locally in `Tasks.json` in the application's current working directory. The file is created automatically on the first successful save.

Example JSON content:

```json
[
  {
    "Title": "Study C#",
    "IsDone": true,
    "Priority": 1
  },
  {
    "Title": "Study API",
    "IsDone": false,
    "Priority": 3
  }
]
```

The application loads saved tasks on startup and stops if a loading exception occurs, helping prevent accidental overwriting of existing data.

## C# Concepts Practiced

- Classes, objects, properties, and constructors
- Encapsulation and static members
- Collections (`List<T>`)
- Optional parameters
- Loops and switch statements
- Input validation using `TryParse`
- JSON serialization and deserialization
- File handling
- Exception handling
- Null-coalescing and ternary operators

## Project Purpose

This project was created to practice C# fundamentals and build a complete console application with persistent local data storage.
