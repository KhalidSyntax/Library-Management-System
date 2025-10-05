# 📚 Library Management System

A **Console-Based Library Management System** in C# that allows users to manage books efficiently with functionalities like adding, searching, listing, borrowing, and returning books.

---

## ✨ Features

- **➕ Add a New Book**  
  Add a book with **Title, Author, and ISBN**. Duplicate ISBNs are prevented.

- **🔍 Find a Book**  
  Search for a book using its ISBN. Displays full details if found.

- **📖 List All Books**  
  View all books in the library, including their status: **Available / Borrowed / Reserved**.

- **📌 Borrow a Book**  
  Borrow a book by ISBN. Tracks the **borrower name** and **borrow date**.

- **↩️ Return a Book**  
  Return a previously borrowed book, updating its status to **Available**.

- **🖥 User-Friendly Interface**  
  Console-based menu with **pause and clear screen** after each operation for smooth navigation.

---

## 🛠 Technologies Used

- **Language:** C#  
- **Platform:** .NET Console Application  
- **Data Structures:** `List<T>` for storing books  
- **Date/Time Handling:** `DateTime` for borrow dates

---

## 📝 How to Use

1. **Run the program**  
   The main menu appears:

```

===============================
Library Management System
=========================

1- Add a new book
2- Find a book
3- List all books
4- Borrow a book
5- Return a book
6- Exit

```

2. **Choose an option** by entering a number (1-6).

3. **Follow the prompts** for each operation:
- **Adding a book** → Enter Title, Author, and ISBN  
- **Finding a book** → Enter ISBN to view details  
- **Borrowing/Returning a book** → Enter ISBN (and name if borrowing)

4. **After each operation**, the system pauses until a key is pressed, then clears the screen and returns to the main menu.

5. **Exit** by choosing option 6.

---

## 🏗 Code Structure

- **Book Class**  
Represents a book with properties:  
`Title, Author, ISBN, Status, BorrowDate, Borrower`  
Includes `DisplayInfo()` for printing details.

- **Library Class**  
Manages a collection of `Book` objects.  
Methods:  
`AddBook()`, `FindBook()`, `ListBooks()`, `BorrowBook()`, `ReturnBook()`

- **Program Class**  
Handles user interface and program flow:  
- `Start()` → Main menu loop  
- `PauseAndClear()` → Pauses console and clears screen after each action

---

## ⚠️ Notes

- ISBNs must be **unique**.  
- Borrowed books cannot be borrowed again until returned.  
- Fully console-based; simple and lightweight.

---

## 🚀 Future Enhancements

- Save and load book data from a file or database.  
- Add user accounts for borrowing tracking.  
- Implement book reservations.  
- Search books by **Title** or **Author**.  

---

## 👨‍💻 Author

**Khaled Amri**  
Created as a learning project to practice C# and console application development.
```

---