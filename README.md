# 🎨 CrypticNotes - Secure Note Management System

CrypticNotes is a web application built with **ASP.NET Core MVC** designed for personal note management. It includes features like **Secure Authentication**, **Note Sharing**, and **PDF Export functionality**.

---

## 🚀 How to Run the Project

To ensure the project runs smoothly on your local machine, please follow these steps:

1.  **Open the Project:** Navigate to the root folder and double-click the `CrypticNotes.sln` file to open it in Visual Studio.
2.  **Restore Packages:** Once Visual Studio is open, right-click on the **Solution 'CrypticNotes'** in the Solution Explorer and select **"Restore NuGet Packages"**. This ensures all necessary libraries are installed.
3.  **Database Configuration:** This project uses **SQLite**. The `app.db` file is already included in the root folder. No additional database setup or manual migrations are required.
4.  **Run the Application:** Press **F5** or click the green **"CrypticNotes"** button in the top menu to start the application.

---

## 🔐 Test Login Credentials

To test the core features of the application (creating, editing, and sharing notes), you can use the following pre-configured user account:

* **Email:** `user@test.com`
* **Password:** `User123!`

---

## 🛠 Key Features
* **Note Management:** Full CRUD (Create, Read, Update, Delete) operations for personal notes.
* **PDF Export:** Download any note as a PDF document with a single click.
* **Secure Sharing:** Share notes with other registered users in the system.
* **Fixed Views:** Includes the corrected `Edit.cshtml` to ensure a smooth editing experience.
* **Encryption:** Secure handling of note contents for user privacy.

---

## 📁 Project Structure
* **Solution Level:** Contains the `.sln` file for easy access.
* **Project Level:** Contains Controllers, Views, Models, and the SQLite `app.db` database.
