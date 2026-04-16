# Gr8Food Management System Documentation

## 1. Main Classes

### Models
- `User` stores login information and role reference.
- `UserProfile` stores personal profile information and wallet balance.
- `Role` represents the user role.
- `Category` represents a menu category.
- `MenuItem` stores food item details.
- `Order` stores the main order record.
- `OrderItem` stores items inside an order.
- `WalletTransaction` stores wallet history.
- `Feedback` stores customer feedback.
- `FeedbackResponse` stores manager replies.
- `LoggedInUser` stores the authenticated user session data.
- `CartItem` stores temporary order cart data in the customer order form.

### Data Layer
- `DatabaseHelper` provides ADO.NET helper methods for SQL execution and transactions.
- `DatabaseInitializer` runs the database creation, table creation, and seed scripts.
- `UserRepository` handles user and profile CRUD.
- `CategoryRepository` reads menu categories.
- `MenuRepository` handles menu item CRUD.
- `WalletRepository` handles wallet balance and top-up logic.
- `OrderRepository` handles order creation, cancellation, status updates, and wallet deduction/refund.
- `FeedbackRepository` handles feedback submission and manager responses.
- `ReportRepository` handles sales and wallet report queries.

### Services
- `AuthenticationService` validates login credentials.
- `UserService` provides user/profile operations for forms.
- `MenuService` provides menu and category operations.
- `WalletService` provides wallet operations.
- `OrderService` provides ordering operations.
- `FeedbackService` provides feedback operations.
- `ReportService` provides report data and summaries.

### Utilities
- `ApplicationConstants` stores role names, order statuses, and wallet transaction types.
- `DatabaseConfiguration` resolves the SQL Server instance and builds connection strings.
- `ValidationHelper` provides business validation helpers.
- `UiHelper` provides simple WinForms helper methods.
- `AppServices` creates and stores shared service instances.
- `ComboOption` is used for filter ComboBox items.
- `BusinessException` represents friendly business-rule errors.

## 2. Main Forms

- `LoginForm` handles authentication and role-based routing.
- `AdminDashboardForm` provides navigation for admin features.
- `ManagerDashboardForm` provides navigation for manager features.
- `ChefDashboardForm` provides navigation for chef features.
- `CustomerDashboardForm` provides navigation for customer features and wallet top-up.
- `UserManagementForm` allows admin to add, edit, delete, and view users.
- `ProfileForm` allows each logged-in user to update their own profile.
- `MenuManagementForm` allows chef to manage menu items.
- `MenuBrowseOrderForm` allows customer to browse menu items, manage cart, and place orders.
- `OrderStatusManagementForm` allows chef to update order statuses.
- `CustomerOrdersForm` allows customer to view and cancel orders.
- `FeedbackManagementForm` is used by managers to respond to feedback and by customers to submit feedback.
- `WalletReportForm` displays wallet top-up and usage report.
- `SalesReportForm` displays sales report with filters.

## 3. Database Tables

- `Roles`
- `Users`
- `UserProfiles`
- `Categories`
- `MenuItems`
- `Orders`
- `OrderItems`
- `WalletTransactions`
- `Feedback`
- `FeedbackResponses`

## 4. Key Business Rules Implemented

- Login uses login ID and password only.
- Role is detected automatically after successful login.
- Customer can place an order only if wallet balance is enough.
- Order confirmation deducts wallet balance automatically.
- Order cancellation refunds wallet balance automatically.
- Customer cannot cancel a completed order.
- Customer cannot cancel the same order twice.
- Feedback can only be submitted after an order is completed.
- Manager can store one response for each feedback and update that response later.
- Menu items linked to previous orders cannot be deleted directly.
- Users with related transaction/order/feedback records cannot be deleted directly.

## 5. Assumptions Made

- Passwords are stored in plain text for assignment simplicity.
- One chef can be assigned to an order.
- Sales report is based on completed orders.
- Wallet amount is stored in `UserProfiles.WalletBalance` and also tracked in `WalletTransactions`.
- Customer top-up is available directly from the customer dashboard.
- Feedback contains comments only, without rating, to keep the design simple.
- If LocalDB is unavailable, the app can also use reachable SQL Server Express instances through automatic fallback or manual override.

## 6. Verification Notes

- The solution builds successfully.
- A verification console project is included for service-level testing:
  `Verification/Gr8FoodVerifier`
- Live database verification depends on whether a reachable SQL Server / LocalDB instance is available in the current machine environment.
