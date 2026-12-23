# BookStore-Management-System
## Project Overview
A console-based Bookstore Management System developed using C#. The project demonstrates Object-Oriented Programming (OOP) concepts through a simple application for managing books, customers, and orders.

## Features
- **Add Books:** Add physical books and eBooks to the bookstore catalog.
- **Remove Books:** Remove books from the catalog by title.
- **Search Books:** Search for books by title, author, or genre.
- **Place Orders:** Create customer orders and specify book quantities.
- **Apply Discounts:** Calculate order totals based on customer discount rates.
- **Cancel Orders:** Cancel existing orders and update the corresponding books' sold counts.
- **Bestseller List:** Display books sorted by the number of copies sold.

## Object-Oriented Programming Concepts
This project applies the following OOP principles:

- **Abstraction:** Using an abstract `Book` class and the abstract `GetBookType()` method.
- **Inheritance:** Creating `PhysicalBook` and `EBook` classes derived from the `Book` base class.
- **Polymorphism:** Overriding `GetBookType()` in derived classes and using a common `Book` reference to handle different book types.
- **Encapsulation:** Using properties with private setters and controlling access to object data through methods.
- **Constructors:** Initializing objects and assigning their initial values.

## Technologies Used
- C#
- .NET
- Visual Studio
- Console Application

## Project Structure
- `Program.cs`: Contains the main program logic and class implementations.
- `ConsoleApp17.csproj`: Contains the project configuration.

## How to Run
1. Clone or download this repository.
2. Open `ConsoleApp17.csproj` in Visual Studio.
3. Build and run the project.
4. Follow the console menu to use the available features.

## Note
The application currently uses arrays to store books and orders in memory. Data is not permanently saved after the application closes.

## Project Purpose
This project was developed to practice C# programming and apply fundamental Object-Oriented Programming concepts in a practical application.
