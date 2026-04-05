# Enterprise Inventory Management System (C# / WinForms)

A robust desktop application engineered to handle comprehensive CRUD (Create, Read, Update, Delete) operations for a centralized inventory tracking system. Built with C# and Windows Forms (WinForms), this project focuses heavily on data integrity, utilizing strict front-end validation logic and advanced Object-Oriented Programming principles to ensure all business rules are strictly met before data is processed.

## 🚀 Key Features

* **Comprehensive Data Management:** Full lifecycle tracking of inventory items, allowing users to seamlessly add, modify, view, and delete records through an intuitive user interface.
* **Strict Business Logic Validation:** Implements rigorous front-end validation to prevent malformed data entry, ensuring that inventory counts, pricing, and categorical dependencies adhere to predefined business rules.
* **Advanced Object-Oriented Architecture:** The underlying data models are heavily abstracted, utilizing class inheritance and composition to cleanly separate distinct types of inventory items and their associated components.

## 🧠 Architecture & Technical Design

This system was designed to mimic the strict data handling requirements of enterprise-level applications:

1. **Inheritance & Polymorphism:** Inventory items share a base class, with specialized subclasses handling unique data attributes. This allows the system to scale easily if new types of products need to be tracked.
2. **Composition:** Parts and components are linked to overarching products using composition, ensuring a parent-child relationship that accurately reflects real-world manufacturing and assembly logic.
3. **Event-Driven UI:** The WinForms interface is tightly coupled with data binding and event handlers to provide real-time feedback to the user during data entry.

## 🛠️ Technologies Used

* **Language:** C#
* **Framework:** .NET, Windows Forms (WinForms)
* **Design Principles:** Object-Oriented Programming (OOP), Data Validation, Event-Driven Architecture

## 📖 How to Run

1. Clone the repository to your local machine.
2. Open the solution file (`.sln`) in Visual Studio.
3. Build the solution to restore any necessary packages.
4. Run the project (F5). 

---
*Developed by [Arthur Couser](https://github.com/artcouser)*
