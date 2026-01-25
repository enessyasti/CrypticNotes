# 🎨 CrypticNotes - Secure Note Management System

CrypticNotes is a comprehensive web application built on **ASP.NET Core MVC**. It features a robust **User Authentication system**, an **Admin Dashboard**, **PDF Export functionality**, and **Secure Note Sharing**.

---

## 🚀 How to Run the Project

To ensure the project runs smoothly on your local machine, please follow these steps:

1.  **Open the Project:** Navigate to the root folder and double-click the `CrypticNotes.sln` file to open it in Visual Studio.
2.  **Restore Packages:** Once Visual Studio is open, right-click on the **Solution 'CrypticNotes'** in the Solution Explorer and select **"Restore NuGet Packages"**. This will automatically download all necessary libraries.
3.  **Database Configuration:** This project uses **SQLite**. The `app.db` file is already included in the repository. No extra SQL Server setup or manual migrations are required.
4.  **Run the Application:** Press **F5** or click the green **"CrypticNotes"** (Play) button in the top menu to start the application.

---

## 🔐 Login Credentials (Admin Access)

The application includes a **Data Seeder** that automatically creates an Admin account upon the first run. Use the following credentials to access the full features (User Management, Activity Logs, etc.):

* **Email:** `admin@test.com`
* **Password:** `Admin123!`

---

## 🛠 Key Features
* **Note Management:** Full CRUD operations (Create, Read, Update, Delete) with search functionality.
* **PDF Export:** Download any note as a PDF file with a single click.
* **Secure Sharing:** Share specific notes with other registered users in the system.
* **Admin Panel:** Manage all users and monitor system activity logs.
* **Encryption:** Secure note content handling for privacy.

---

## 📁 Project Structure
* **Solution Level:** Contains the `.sln` entry point.
* **Project Level:** Includes Controllers, Views (including the fixed `Edit.cshtml`), and the SQLite database.
