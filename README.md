# 🎓 Smart University System (C# Console Application)

This project is a simple **Object-Oriented Programming (OOP)** based console application built in C#. It demonstrates the use of:

- Classes & Objects
- Inheritance
- Encapsulation (Properties)
- Constructors
- Conditional Logic
- User Input Handling

---

## 📌 Project Overview

The Smart University System manages student data, calculates grades, and checks scholarship eligibility based on marks.

It includes three main classes:

### 1. `person` (Base Class)
- Stores basic student information:
  - Name
  - Age (with validation: 18–60)
- Uses property `Studentage` for controlled access

---

### 2. `student` (Derived Class)
- Inherits from `person`
- Stores:
  - Course name
  - Marks (0–100 validation)
- Provides:
  - Grade calculation method (`grades()`)

---

### 3. `scholarshipstudent` (Derived from `student`)
- Adds:
  - Scholarship amount
- Checks eligibility using `Select()` method:
  - Marks ≥ 80 → Eligible
  - Otherwise → Not eligible

---

## 🚀 Features

- ✅ Input student details from user
- ✅ Age validation (18–60)
- ✅ Marks validation (0–100)
- ✅ Automatic grade calculation (A, B, C, Fail)
- ✅ Scholarship eligibility check
- ✅ Object-Oriented design using inheritance

---

## 🧠 Grade System

| Marks Range | Grade |
|-------------|-------|
| 80 – 100    | A     |
| 60 – 79     | B     |
| 40 – 59     | C     |
| Below 40    | Fail  |

---

## 💻 How to Run

1. Install .NET SDK
2. Save the file as `Program.cs`
3. Open terminal in project folder
4. Run the following commands:

```bash
dotnet new console
dotnet run
