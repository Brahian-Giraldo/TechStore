# Domain Model Architecture in C# - Educational System

This project is a C# (.NET 10) console application demonstrating a complete Object-Oriented Programming (OOP) domain model for an educational management system. It illustrates key object-oriented design concepts including **Inheritance (`extends`)**, **Encapsulation**, **Composition**, and **Aggregation** with clean architecture and project structure.

---

## 📊 Class Diagram

```mermaid
classDiagram
    class Person {
        <<Abstract Base Class>>
        -int _id
        -string _firstName
        -string _lastName
        -string _email
        +Person(id, firstName, lastName, email)
        +Id int
        +FirstName string
        +LastName string
        +Email string
        +GetFullName() string
        +DisplayInfo() void
    }

    class Student {
        -string _studentCode
        -AcademicRecord _academicRecord  %% Composition
        +Student(id, firstName, lastName, email, studentCode, gpa)
        +StudentCode string
        +Record AcademicRecord
        +DisplayInfo() void
    }

    class Teacher {
        -string _employeeId
        -string _specialty
        -decimal _salary
        +Teacher(id, firstName, lastName, email, employeeId, specialty, salary)
        +EmployeeId string
        +Specialty string
        +Salary decimal
        +DisplayInfo() void
    }

    class AdminUser {
        -string _adminCode
        -string _department
        -int _accessLevel
        +AdminUser(id, firstName, lastName, email, adminCode, department, accessLevel)
        +AdminCode string
        +Department string
        +AccessLevel int
        +DisplayInfo() void
    }

    class Subject {
        -string _code
        -string _name
        -int _credits
        +Subject(code, name, credits)
        +Code string
        +Name string
        +Credits int
        +DisplayInfo() void
    }

    class AcademicRecord {
        <<Composition Component>>
        -string _recordNumber
        -double _gpa
        -int _totalCreditsEarned
        +AcademicRecord(recordNumber, gpa, totalCreditsEarned)
        +RecordNumber string
        +Gpa double
        +TotalCreditsEarned int
        +DisplayRecordDetails() void
    }

    class CareerRequirement {
        <<Composition Component>>
        -string _requirementId
        -string _description
        -bool _isMandatory
        +CareerRequirement(requirementId, description, isMandatory)
        +RequirementId string
        +Description string
        +IsMandatory bool
    }

    class Career {
        -string _code
        -string _name
        -int _durationSemesters
        -List~CareerRequirement~ _requirements  %% Composition
        -List~Subject~ _subjects                %% Aggregation
        +Career(code, name, durationSemesters)
        +AddRequirement(reqId, description, isMandatory) void
        +AddSubject(subject) void
        +DisplayCareerDetails() void
    }

    class Clases {
        -string _classId
        -string _classroomCode
        -string _schedule
        -Subject _subject                      %% Aggregation
        -Teacher _teacher                      %% Aggregation
        -List~Student~ _students                %% Aggregation
        +Clases(classId, classroomCode, schedule, subject, teacher)
        +EnrollStudent(student) void
        +DisplayClassDetails() void
    }

    Person <|-- Student : Extends (Inheritance)
    Person <|-- Teacher : Extends (Inheritance)
    Person <|-- AdminUser : Extends (Inheritance)

    Student *-- AcademicRecord : Composition (Lifecycle tied to Student)
    Career *-- CareerRequirement : Composition (Lifecycle tied to Career)

    Career o-- Subject : Aggregation (Subjects exist independently)
    Clases o-- Subject : Aggregation (Subject exists independently)
    Clases o-- Teacher : Aggregation (Teacher exists independently)
    Clases o-- Student : Aggregation (Students exist independently)
```

---

## 📁 Project Folder Structure

```
proyecto_consola_objetos_1/
├── Models/
│   ├── Base/
│   │   └── Person.cs           # Abstract base class (Inheritance)
│   ├── Users/
│   │   ├── Student.cs          # Subclass extending Person & Composing AcademicRecord
│   │   ├── Teacher.cs          # Subclass extending Person
│   │   └── AdminUser.cs        # Subclass extending Person
│   ├── Academic/
│   │   ├── Subject.cs          # Subject / Course entity
│   │   ├── Career.cs           # Degree program (Composition & Aggregation)
│   │   └── Clases.cs           # Class section (Aggregation with Subject, Teacher, & Students)
│   └── Details/
│       ├── AcademicRecord.cs   # Composition component owned by Student
│       └── CareerRequirement.cs# Composition component owned by Career
├── Program.cs                  # Console execution demonstrating OOP principles
├── README.md                   # Project documentation & Class Diagram
└── proyecto_consola_objetos_1.csproj
```

---

## 🚶 Walkthrough of Object-Oriented Principles

### 1. Constructors & Encapsulation
- **Private Attributes**: Attributes are protected using `private` backing fields (e.g., `private string _firstName`, `private decimal _salary`).
- **Constructors**: Each class defines parameterised constructors that initialize attributes and enforce domain validation.
- **Getters & Setters**: Access to private fields is controlled via C# properties with explicit `get` and `set` blocks featuring guard clauses (e.g., preventing empty names, invalid emails, or negative numbers).

### 2. Inheritance (`extends` / `:`)
- Base Class: [Person.cs](file:///Users/mauriciorivero/Documents/TrabajoActual/SENA_2026/3312822%20-%20NET/Proyectos/proyecto_consola_objetos_1/Models/Base/Person.cs) is an `abstract` class encapsulating general identity data (`Id`, `FirstName`, `LastName`, `Email`).
- Derived Classes:
  - [Student.cs](file:///Users/mauriciorivero/Documents/TrabajoActual/SENA_2026/3312822%20-%20NET/Proyectos/proyecto_consola_objetos_1/Models/Users/Student.cs) inherits from `Person`.
  - [Teacher.cs](file:///Users/mauriciorivero/Documents/TrabajoActual/SENA_2026/3312822%20-%20NET/Proyectos/proyecto_consola_objetos_1/Models/Users/Teacher.cs) inherits from `Person`.
  - [AdminUser.cs](file:///Users/mauriciorivero/Documents/TrabajoActual/SENA_2026/3312822%20-%20NET/Proyectos/proyecto_consola_objetos_1/Models/Users/AdminUser.cs) inherits from `Person`.

### 3. Composition (Strong "Has-A" / Dependent Lifecycle)
Composition represents a relationship where the lifetime of the component object is strictly tied to its parent container.
- **Student & AcademicRecord**: When a `Student` is instantiated, its `AcademicRecord` is created inside the constructor. The academic record cannot exist without the student.
- **Career & CareerRequirement**: Internal graduation requirements are created directly inside the `Career` instance via `AddRequirement()`.

### 4. Aggregation (Weak "Has-A" / Independent Lifecycle)
Aggregation represents a relationship where objects can exist independently outside the container object.
- **Career & Subject**: Independent `Subject` objects are added to a `Career` curriculum. If the career is removed, the subjects remain intact.
- **Clases & Entities**: A class section (`Clases`) aggregates a `Subject`, an assigned `Teacher`, and a list of enrolled `Student` objects. If the class session is cancelled or destroyed, the teacher, students, and subject persist independently.

---

## 🚀 How to Build and Run

### Prerequisites
- [.NET SDK 10.0](https://dotnet.microsoft.com/) (or .NET 8.0+)

### Commands

1. Clone or navigate to the project directory:
   ```bash
   cd "/Users/mauriciorivero/Documents/TrabajoActual/SENA_2026/3312822 - NET/Proyectos/proyecto_consola_objetos_1"
   ```

2. Build the project:
   ```bash
   dotnet build
   ```

3. Run the console application:
   ```bash
   dotnet run
   ```

---

## 🖥️ Execution Output Example

```text
=========================================================
     EDUCATIONAL SYSTEM DOMAIN MODEL DEMONSTRATION
=========================================================

>>> 1. CREATING USERS (INHERITANCE & ENCAPSULATION)
[STUDENT] Code: STU-2026-01 | Name: Carlos Mendoza | Email: carlos.mendoza@email.com
   Record #: REC-STU-2026-01 | GPA: 4,50 | Credits Earned: 0
[STUDENT] Code: STU-2026-02 | Name: Ana García | Email: ana.garcia@email.com
   Record #: REC-STU-2026-02 | GPA: 4,80 | Credits Earned: 0
[TEACHER] Employee ID: EMP-9901 | Name: Dr. Roberto Gómez | Specialty: Software Architecture | Salary: $4.500,00
[ADMIN USER] Code: ADM-001 | Name: Lucía Fernández | Dept: Academic Registrar | Access Level: 5

[Encapsulation Test] Updating student1 email via setter...
Updated Email: carlos.updated@email.com

>>> 2. CREATING SUBJECTS
   - Subject [MATH-101]: Calculus I (4 Credits)
   - Subject [CS-101]: Object Oriented Programming (.NET) (5 Credits)
   - Subject [CS-201]: Database Systems (4 Credits)

>>> 3. CAREER DEMONSTRATION (COMPOSITION & AGGREGATION)

==========================================
CAREER: [ENG-CS] Software Engineering (10 Semesters)
==========================================

-- Internal Career Requirements (COMPOSITION) --
   * [REQ-01] Complete 160 Total Credits (Mandatory)
   * [REQ-02] Professional Internship (SENA/Company) (Mandatory)
   * [REQ-03] B2 English Certification (Optional)

-- Aggregated Subjects Curriculum (AGGREGATION) --
   - Subject [MATH-101]: Calculus I (4 Credits)
   - Subject [CS-101]: Object Oriented Programming (.NET) (5 Credits)
   - Subject [CS-201]: Database Systems (4 Credits)

>>> 4. CLASES DEMONSTRATION (AGGREGATION)

==========================================
CLASS SESSION: [CLS-2026-A] | Room: Lab 302 | Schedule: Mon/Wed 08:00 - 10:00 AM
==========================================

-- Subject Information (AGGREGATION) --
   - Subject [CS-101]: Object Oriented Programming (.NET) (5 Credits)

-- Assigned Teacher (AGGREGATION) --
[TEACHER] Employee ID: EMP-9901 | Name: Dr. Roberto Gómez | Specialty: Software Architecture | Salary: $4.500,00

-- Enrolled Students (AGGREGATION) --
[STUDENT] Code: STU-2026-01 | Name: Carlos Mendoza | Email: carlos.updated@email.com
   Record #: REC-STU-2026-01 | GPA: 4,50 | Credits Earned: 0
[STUDENT] Code: STU-2026-02 | Name: Ana García | Email: ana.garcia@email.com
   Record #: REC-STU-2026-02 | GPA: 4,80 | Credits Earned: 0

=========================================================
    DEMONSTRATION COMPLETED SUCCESSFULLY
=========================================================
```
