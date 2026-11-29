DJ Clothing & Cosmetics Inventory System

A desktop-based Inventory Management System built for DJ Clothing & Cosmetics using C# Windows Forms (.NET Framework) in Microsoft Visual Studio 2022.

Features

Based on the project structure and interface, this application supports the following core functionalities:

Welcome & Authentication (Welcome.cs, LoginForm.cs): Displays a splash/welcome screen followed by a secure login form featuring username/password authentication, a "Show Password" toggle, and field clearing.

Main Navigation & Dashboard (MainForm.cs, DashboardForm.cs): Centralized navigation hub and overview dashboard to monitor inventory status and key metrics.

Product Management (ProductsForm.cs, ProductAddForm.cs, ProductEditForm.cs): Dedicated interfaces to view, add, and update clothing and cosmetics product records, stock levels, and pricing.

Category Management (CategoryForm.cs, CategoryAddForm.cs, CategoryEditForm.cs): Organize inventory items into structured categories with full create and edit capabilities.

User Management (UsersForm.cs, UserAddForm.cs, UserEditForm.cs): Manage staff and administrator accounts, allowing authorized users to add new accounts or modify existing user details.

Technologies Used

IDE: Microsoft Visual Studio 2022

Language: C#

Framework: .NET Framework (Windows Forms)

Database: SQL Server / ADO.NET (configured via App.config)

Project Structure

CosmeticsClothingInventorySystem/
├── Properties/              # Project assembly info and settings
├── References/              # .NET Framework libraries and dependencies
├── Resources/               # Application images, logos, and UI assets
├── App.config               # Application configuration and database connection strings
├── CategoryAddForm.cs       # Form for creating new product categories
├── CategoryEditForm.cs      # Form for editing existing product categories
├── CategoryForm.cs          # Main category listing and management view
├── DashboardForm.cs         # Inventory overview and summary dashboard
├── LoginForm.cs             # User authentication screen
├── MainForm.cs              # Main application container and navigation menu
├── ProductAddForm.cs        # Form for adding new clothing/cosmetics items
├── ProductEditForm.cs       # Form for updating existing product details
├── ProductsForm.cs          # Main product inventory listing and management view
├── Program.cs               # Application entry point
├── UserAddForm.cs           # Form for registering new system users
├── UserEditForm.cs          # Form for updating existing user accounts
├── UsersForm.cs             # Main user account management view
└── Welcome.cs               # Application splash/welcome screen


Getting Started

Prerequisites

Visual Studio 2022 with the .NET desktop development workload installed.

SQL Server / LocalDB (if using a database connection configured in App.config).

Installation & Setup

Clone or Download the repository to your local machine.

Open the Solution: Double-click CosmeticsClothingInventorySystem.sln to open the project in Visual Studio 2022.

Configure Database Connection:

Open App.config in Solution Explorer and verify that the connection string matches your local SQL Server instance and database name.

Build the Project: Press Ctrl + Shift + B or select Build > Build Solution from the top menu to compile the project and verify all references.

Run the Application: Press F5 or click Start in the Visual Studio toolbar.

Usage

Launch the application to view the welcome screen (Welcome.cs) and proceed to the login screen (LoginForm.cs).

Enter your authorized User Name and Password (use the Show Password checkbox if needed) and click Login.

Use the navigation menu in MainForm.cs to switch between the Dashboard, Products, Categories, and Users modules to manage inventory records.

Contributing

Contributions, issues, and feature requests are welcome. Feel free to fork the repository and submit a pull request.

License

This project is open-source and available for educational and personal use.
