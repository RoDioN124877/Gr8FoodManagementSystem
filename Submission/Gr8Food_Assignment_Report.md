# Gr8Food Management System

## Group Assignment Report

### Module Code and Title
CT044-3-1 Introduction to Object-Oriented Programming

### Intake
[Replace with your intake code]

### Student IDs and Names
- [Replace with Student 1 ID and Name]
- [Replace with Student 2 ID and Name]
- [Replace with Student 3 ID and Name]
- [Replace with Student 4 ID and Name]

### Institution
Asia Pacific University of Technology and Innovation

### Formatting Note
When preparing the final submission document for Moodle, copy this report into Word and apply:
- Font: Times New Roman
- Font size: 12 pt
- Header: module code and module name on the left, page number on the right
- Footer: intake code on the left, institution name in the center

---

## Contents

1. Introduction  
2. Storyboard  
3. Use-Case Diagram and Use-Case Summary  
4. Class Diagram and Class Explanation  
5. Test Plan and Test Cases  
6. Conclusion  
7. References  
8. Workload Matrix  

---

## 1. Introduction

### 1.1 Project Background

Gr8Food Management System is a desktop application developed for a restaurant environment called **Gr8Food**. The system is designed to support daily restaurant operations through role-based access for **System Admin**, **Manager**, **Chef**, and **Customer**. The application allows users to log in, access role-specific functions, manage menu items, place orders, manage order status, handle e-wallet transactions, collect customer feedback, and produce reports.

The project demonstrates the practical use of **object-oriented programming**, **Windows Forms GUI development**, and **database integration** with **Microsoft SQL Server / SQL Server LocalDB** using **ADO.NET** and parameterized SQL queries.

### 1.2 Project Objectives

The objectives of this project are:

- to develop a desktop application using C#
- to apply object-oriented programming concepts in a database-based system
- to implement a role-based restaurant management solution
- to validate user input and prevent common runtime errors
- to provide a clean and beginner-friendly solution suitable for academic presentation

### 1.3 Scope of the System

The system supports the following high-level modules:

- login and role identification
- user and profile management
- menu management
- food ordering
- e-wallet deduction and refund
- order tracking and status updates
- feedback and manager response
- sales report and e-wallet report

### 1.4 Technologies Used

- Language: C#
- Framework: .NET 7
- UI: Windows Forms
- IDE target: Visual Studio / VS Code with .NET CLI
- Database: Microsoft SQL Server / SQL Server LocalDB
- Data access: ADO.NET with parameterized queries

---

## 2. Storyboard

This section summarizes the main screens implemented in the application and the intended user interaction flow.

### 2.1 Login Form

| Item | Description |
|---|---|
| Form name | `LoginForm` |
| Purpose | Authenticate user with login ID and password |
| Main controls | `TextBox` for login ID, `TextBox` for password, `Button` for login, `Button` for exit |
| Output | Redirects user to the correct dashboard based on the detected role |

### 2.2 System Admin Dashboard

| Item | Description |
|---|---|
| Form name | `AdminDashboardForm` |
| Purpose | Main navigation screen for admin |
| Main controls | Buttons for user management, sales report, own profile, logout |
| Output | Opens admin modules |

### 2.3 User Management Form

| Item | Description |
|---|---|
| Form name | `UserManagementForm` |
| Purpose | Add, edit, delete, and view users |
| Main controls | `DataGridView`, `TextBox`, `ComboBox`, `NumericUpDown`, `CheckBox`, save/delete/refresh buttons |
| Output | Stores user and profile data in the database |

### 2.4 Manager Dashboard

| Item | Description |
|---|---|
| Form name | `ManagerDashboardForm` |
| Purpose | Main navigation screen for manager |
| Main controls | Buttons for feedback management, wallet report, profile, logout |
| Output | Opens manager modules |

### 2.5 Feedback Management Form

| Item | Description |
|---|---|
| Form name | `FeedbackManagementForm` |
| Purpose | Manager views feedback and responds, customer submits feedback for completed orders |
| Main controls | `DataGridView`, `TextBox`, save/refresh buttons |
| Output | Saves feedback or manager response |

### 2.6 Wallet Report Form

| Item | Description |
|---|---|
| Form name | `WalletReportForm` |
| Purpose | Display wallet top-up, usage, and refund transactions |
| Main controls | Filter `ComboBox` controls for customer, month, year; `DataGridView`; summary label |
| Output | Filtered report shown to manager |

### 2.7 Chef Dashboard

| Item | Description |
|---|---|
| Form name | `ChefDashboardForm` |
| Purpose | Main navigation screen for chef |
| Main controls | Buttons for menu management, order status management, profile, logout |
| Output | Opens chef modules |

### 2.8 Menu Management Form

| Item | Description |
|---|---|
| Form name | `MenuManagementForm` |
| Purpose | Add, edit, delete, and update availability of menu items |
| Main controls | `DataGridView`, `ComboBox`, `TextBox`, `NumericUpDown`, `CheckBox`, action buttons |
| Output | Saves menu data and pricing changes |

### 2.9 Order Status Management Form

| Item | Description |
|---|---|
| Form name | `OrderStatusManagementForm` |
| Purpose | Chef views placed orders and updates order status |
| Main controls | `DataGridView`, status `ComboBox`, update button |
| Output | Updates order to Pending, In Progress, or Completed |

### 2.10 Customer Dashboard

| Item | Description |
|---|---|
| Form name | `CustomerDashboardForm` |
| Purpose | Main navigation screen for customer |
| Main controls | Buttons for browse/order, my orders, feedback, profile, logout, wallet top-up controls |
| Output | Opens customer modules and updates wallet balance |

### 2.11 Browse Menu and Order Form

| Item | Description |
|---|---|
| Form name | `MenuBrowseOrderForm` |
| Purpose | Customer browses menu, adds items to cart, confirms order |
| Main controls | Filter `ComboBox`, menu `DataGridView`, cart `DataGridView`, quantity input, total label, place order button |
| Output | Creates order, stores order items, deducts wallet balance |

### 2.12 Customer Orders Form

| Item | Description |
|---|---|
| Form name | `CustomerOrdersForm` |
| Purpose | Customer checks order status and cancels allowed orders |
| Main controls | `DataGridView`, cancel button, feedback button, refresh button |
| Output | Updates order status to Cancelled and refunds wallet when valid |

### 2.13 Profile Form

| Item | Description |
|---|---|
| Form name | `ProfileForm` |
| Purpose | Allow each logged-in user to update own profile |
| Main controls | `TextBox` controls for login ID, password, name, email, phone, address |
| Output | Saves updated profile information |

---

## 3. Use-Case Diagram and Use-Case Summary

### 3.1 Use-Case Diagram

```mermaid
flowchart LR
    admin["System Admin"]
    manager["Manager"]
    chef["Chef"]
    customer["Customer"]

    uc1(("Login"))
    uc2(("Manage Users"))
    uc3(("View Sales Report"))
    uc4(("Filter Sales Report"))
    uc5(("View Feedback"))
    uc6(("Respond to Feedback"))
    uc7(("View Wallet Report"))
    uc8(("Filter Wallet Report"))
    uc9(("Manage Menu"))
    uc10(("Update Menu Availability"))
    uc11(("View Orders"))
    uc12(("Update Order Status"))
    uc13(("Browse Menu"))
    uc14(("Place Order"))
    uc15(("Cancel Order"))
    uc16(("View Order Status"))
    uc17(("Send Feedback"))
    uc18(("Update Own Profile"))
    uc19(("Top Up Wallet"))

    admin --> uc1
    manager --> uc1
    chef --> uc1
    customer --> uc1

    admin --> uc2
    admin --> uc3
    admin --> uc4
    admin --> uc18

    manager --> uc5
    manager --> uc6
    manager --> uc7
    manager --> uc8
    manager --> uc18

    chef --> uc9
    chef --> uc10
    chef --> uc11
    chef --> uc12
    chef --> uc18

    customer --> uc13
    customer --> uc14
    customer --> uc15
    customer --> uc16
    customer --> uc17
    customer --> uc18
    customer --> uc19
```

### 3.2 Use-Case Summary

| Actor | Use Case | Description |
|---|---|---|
| System Admin | Manage Users | Add, update, remove, activate, and view user records |
| System Admin | View Sales Report | View completed order sales data |
| System Admin | Filter Sales Report | Filter by month, year, category, and chef |
| Manager | View Feedback | Read feedback from customers |
| Manager | Respond to Feedback | Save a manager response to customer feedback |
| Manager | View Wallet Report | View top-up, payment, and refund transactions |
| Manager | Filter Wallet Report | Filter by customer, month, and year |
| Chef | Manage Menu | Add, edit, delete menu items and pricing |
| Chef | Update Menu Availability | Set menu item as available or unavailable |
| Chef | View Orders | View customer orders |
| Chef | Update Order Status | Update order to In Progress or Completed |
| Customer | Browse Menu | View menu items by category |
| Customer | Place Order | Confirm order if wallet balance is sufficient |
| Customer | Cancel Order | Cancel order if not completed |
| Customer | View Order Status | Check current status of orders |
| Customer | Send Feedback | Submit feedback after order completion |
| All Roles | Update Own Profile | Maintain their own personal data |

---

## 4. Class Diagram and Class Explanation

### 4.1 Class Diagram

```mermaid
classDiagram
    class User {
        +int UserId
        +int RoleId
        +string LoginId
        +string Password
        +bool IsActive
    }

    class UserProfile {
        +int UserId
        +string FullName
        +string Email
        +string Phone
        +string Address
        +decimal WalletBalance
    }

    class Role {
        +int RoleId
        +string RoleName
    }

    class Category {
        +int CategoryId
        +string CategoryName
    }

    class MenuItem {
        +int MenuItemId
        +int CategoryId
        +string ItemName
        +string Description
        +decimal Price
        +bool IsAvailable
    }

    class Order {
        +int OrderId
        +int CustomerUserId
        +int AssignedChefUserId
        +string Status
        +decimal TotalAmount
        +DateTime OrderDate
    }

    class OrderItem {
        +int OrderItemId
        +int OrderId
        +int MenuItemId
        +int Quantity
        +decimal UnitPrice
        +decimal LineTotal
    }

    class WalletTransaction {
        +int WalletTransactionId
        +int CustomerUserId
        +string TransactionType
        +decimal Amount
        +decimal BalanceAfter
        +int ReferenceOrderId
    }

    class Feedback {
        +int FeedbackId
        +int OrderId
        +int CustomerUserId
        +string Comments
    }

    class FeedbackResponse {
        +int FeedbackResponseId
        +int FeedbackId
        +int ManagerUserId
        +string ResponseText
    }

    class AuthenticationService {
        +Login(loginId, password)
    }

    class UserService {
        +GetUsers()
        +SaveUser()
        +DeleteUser()
        +UpdateOwnProfile()
    }

    class MenuService {
        +GetMenuItems()
        +SaveMenuItem()
        +DeleteMenuItem()
    }

    class WalletService {
        +GetWalletBalance()
        +TopUpWallet()
    }

    class OrderService {
        +PlaceOrder()
        +CancelOrder()
        +UpdateOrderStatus()
    }

    class FeedbackService {
        +SubmitFeedback()
        +SaveManagerResponse()
    }

    class ReportService {
        +GetSalesReport()
        +GetWalletReport()
        +GetTotalSales()
    }

    Role --> User
    User --> UserProfile
    Category --> MenuItem
    User --> Order
    Order --> OrderItem
    MenuItem --> OrderItem
    User --> WalletTransaction
    Order --> Feedback
    Feedback --> FeedbackResponse
    AuthenticationService --> UserService
    OrderService --> WalletService
```

### 4.2 Class Explanation

#### Model Classes

- `User` stores login credentials and role mapping.
- `UserProfile` stores personal information and wallet balance.
- `Role` stores valid system roles.
- `Category` stores menu categories such as Breakfast and Drinks.
- `MenuItem` stores menu details, price, and availability.
- `Order` stores the main order record.
- `OrderItem` stores each ordered item.
- `WalletTransaction` stores top-up, payment, and refund history.
- `Feedback` stores customer comments after order completion.
- `FeedbackResponse` stores manager replies to feedback.

#### Service Classes

- `AuthenticationService` verifies login ID and password and returns the logged-in user.
- `UserService` handles user management and own-profile updates.
- `MenuService` handles menu CRUD operations and category retrieval.
- `WalletService` handles balance retrieval and top-up logic.
- `OrderService` handles business logic for placing, cancelling, and updating orders.
- `FeedbackService` handles feedback submission and manager response logic.
- `ReportService` returns filtered report data and summary values.

#### Data Access Classes

- `DatabaseHelper` centralizes parameterized SQL execution and transactions.
- `UserRepository`, `MenuRepository`, `OrderRepository`, `WalletRepository`, `FeedbackRepository`, and `ReportRepository` isolate database access from the user interface.
- `DatabaseInitializer` automatically creates the database, creates the tables, and inserts sample data.

---

## 5. Test Plan and Test Cases

### 5.1 Test Plan

The system was tested using functional black-box testing. The objective was to verify that:

- each role can log in successfully
- role-specific screens open correctly
- CRUD operations save correctly into the database
- wallet balance is updated according to business rules
- invalid input is rejected
- reports return filtered data correctly

### 5.2 Test Cases

| Test Case ID | Module | Test Scenario | Input / Action | Expected Result |
|---|---|---|---|---|
| TC01 | Login | Login with valid admin account | `admin / admin123` | Admin dashboard opens |
| TC02 | Login | Login with valid manager account | `manager / manager123` | Manager dashboard opens |
| TC03 | Login | Login with valid chef account | `chef / chef123` | Chef dashboard opens |
| TC04 | Login | Login with valid customer account | `customer / customer123` | Customer dashboard opens |
| TC05 | Login | Login with empty fields | Empty login ID and password | Validation message is displayed |
| TC06 | User Management | Add valid user | Enter all required data and save | User record is created |
| TC07 | User Management | Update existing user | Edit profile fields and save | User record is updated |
| TC08 | User Management | Delete user without linked records | Select test user and delete | User record is removed |
| TC09 | Menu Management | Add valid menu item | Enter valid category, name, price | Menu item is saved |
| TC10 | Menu Management | Reject negative price | Enter `-1` price | Validation message is displayed |
| TC11 | Menu Management | Update availability | Uncheck availability and save | Menu item becomes unavailable |
| TC12 | Ordering | Place order with sufficient balance | Add available item and confirm | Order created, wallet deducted |
| TC13 | Ordering | Reject insufficient balance | Confirm expensive cart over balance | Order is blocked |
| TC14 | Orders | Cancel pending order | Customer cancels pending order | Order becomes Cancelled and refund is added |
| TC15 | Orders | Prevent cancellation of completed order | Customer cancels completed order | Action is blocked |
| TC16 | Orders | Prevent duplicate cancellation | Cancel same order again | Action is blocked |
| TC17 | Order Processing | Set order to In Progress | Chef updates pending order | Status changes to In Progress |
| TC18 | Order Processing | Set order to Completed | Chef updates in-progress order | Status changes to Completed |
| TC19 | Feedback | Submit feedback after completion | Customer selects completed order and submits comment | Feedback saved successfully |
| TC20 | Feedback | Prevent feedback before completion | Customer chooses non-completed order | Action is blocked |
| TC21 | Feedback | Manager responds to feedback | Manager enters response and saves | Response saved |
| TC22 | Sales Report | Filter by month and category | Select filters and apply | Filtered sales shown |
| TC23 | Sales Report | Filter by chef | Select specific chef and apply | Chef-specific completed sales shown |
| TC24 | Wallet Report | Filter by customer and date | Select customer, month, year | Matching wallet transactions shown |

### 5.3 Service-Level Verification Summary

The repository also includes a verification console project that exercises:

- login routing
- user CRUD flow
- menu CRUD flow
- wallet top-up
- order placement
- order completion
- feedback submission
- manager response
- order cancellation and refund
- report retrieval

Project path:

`Verification/Gr8FoodVerifier`

---

## 6. Conclusion

### 6.1 Strengths

The Gr8Food Management System successfully demonstrates a working desktop application built with object-oriented programming and database integration. The solution has clear separation between the user interface, business logic, and data access layers. It also includes role-based access, input validation, transaction handling, and realistic business processes such as wallet deduction, refund, and report filtering.

### 6.2 Weaknesses

The application is intentionally simple and beginner-friendly, so the user interface is functional rather than highly styled. Passwords are stored in plain text for assignment simplicity. The reporting module uses tabular output rather than advanced graphical charts. In addition, deployment still depends on having a reachable SQL Server instance available on the machine.

### 6.3 Recommendations for Future Enhancement

Future improvements may include:

- password hashing and stronger authentication
- export of reports to PDF or Excel
- receipt generation and print support
- dashboard charts and visual analytics
- image support for menu items
- stronger role permission logging and audit trail

---

## 7. References

Microsoft. (2025). *Windows Forms Overview*. Microsoft Learn. https://learn.microsoft.com/en-us/dotnet/desktop/winforms/overview/

Microsoft. (2024). *What’s new in ADO.NET*. Microsoft Learn. https://learn.microsoft.com/en-us/dotnet/framework/data/adonet/whats-new

Microsoft. (2021). *SqlClient Support for LocalDB*. Microsoft Learn. https://learn.microsoft.com/en-us/dotnet/framework/data/adonet/sql/sqlclient-support-for-localdb

Microsoft. (2025). *Command-Line management tool: SqlLocalDB.exe*. Microsoft Learn. https://learn.microsoft.com/en-us/sql/relational-databases/express-localdb-instance-apis/command-line-management-tool-sqllocaldb-exe

Microsoft. (2020). *DataAdapter Parameters*. Microsoft Learn. https://learn.microsoft.com/en-us/dotnet/framework/data/adonet/dataadapter-parameters

---

## 8. Workload Matrix

Use the following table in the final group submission.

| Team Member | Student ID | Programming Tasks Completed | Documentation Tasks Completed | Percentage Contribution |
|---|---|---|---|---|
| Member 1 | [Replace] | [Replace] | [Replace] | [Replace] |
| Member 2 | [Replace] | [Replace] | [Replace] | [Replace] |
| Member 3 | [Replace] | [Replace] | [Replace] | [Replace] |
| Member 4 | [Replace] | [Replace] | [Replace] | [Replace] |

---

## Appendix A. Source Code Structure

```text
Gr8FoodManagementSystem.sln
Gr8FoodManagementSystem/
  Models/
  Data/
  Services/
  Forms/
  Utilities/
  Reports/
  Database/
Verification/
  Gr8FoodVerifier/
```

## Appendix B. Sample Accounts

- admin / admin123
- manager / manager123
- chef / chef123
- customer / customer123

## Appendix C. Database Tables

- Roles
- Users
- UserProfiles
- Categories
- MenuItems
- Orders
- OrderItems
- WalletTransactions
- Feedback
- FeedbackResponses
