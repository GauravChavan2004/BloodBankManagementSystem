# 🩸 Blood Bank Management System

A web-based **Blood Bank Management System** developed using **ASP.NET Core 8 MVC, C#, Entity Framework Core, and Microsoft SQL Server**. The system aims to simplify and digitize blood bank operations, including donor management, blood donations, inventory tracking, blood requests, hospital management, notifications, and reporting.

The project is being developed as a collaborative team project with a modular architecture and role-based access control.

---

## 📌 Project Overview

The Blood Bank Management System provides a centralized platform to manage blood bank activities efficiently.

The main goal is to connect donors, blood banks, hospitals, and patients through a single system.

### Main Objectives

- Manage donor registration and donor information.
- Record and manage blood donations.
- Maintain blood group-wise inventory.
- Track blood availability and stock levels.
- Allow hospitals to submit blood requests.
- Manage blood requests and their status.
- Provide notifications for important activities.
- Generate reports and analyze system data.
- Secure the application using role-based authentication and authorization.

---

## 🛠️ Technology Stack

| Technology | Purpose |
|---|---|
| ASP.NET Core 8 MVC | Backend web application framework |
| C# | Programming language |
| Entity Framework Core 8 | ORM and database operations |
| Microsoft SQL Server | Relational database |
| ASP.NET Core Identity | Authentication and user management |
| Bootstrap 5 | Responsive user interface |
| HTML5 & CSS3 | Frontend structure and styling |
| JavaScript | Client-side functionality |
| jQuery | Client-side scripting and AJAX where needed |
| Git & GitHub | Version control and collaboration |
| Visual Studio 2022 | Development environment |

---

## 👥 User Roles

The system supports the following roles:

| Role | Responsibility |
|---|---|
| SuperAdmin | Manages users, system access, and overall administration |
| BloodBankAdmin | Manages blood bank operations and staff |
| BloodBankStaff | Handles day-to-day blood bank activities |
| Donor | Registers and manages donor-related information |
| HospitalStaff | Manages hospital-related blood requests |
| Patient | Accesses patient-related services and information |

Access to system features is controlled through role-based authorization.

---

## 📦 Project Modules

The project is divided into the following modules:

### 1. Authentication & User Management
- User registration and login.
- Secure password management.
- Role-based authentication and authorization.
- User activation and deactivation.
- User role management.
- Logout and access-denied handling.

### 2. Donor Management
- Register new blood donors.
- View donor details.
- Update donor information.
- Search and filter donors.
- Manage donor eligibility and availability.

### 3. Blood Donation Management
- Record blood donations.
- Manage donation details.
- Track donation history.
- Maintain donation-related information.
- Manage donation status.

### 4. Blood Inventory Management
- Maintain blood group-wise stock.
- Track available blood units.
- Update inventory after donation and blood issue.
- Monitor low-stock levels.
- Manage blood availability.

### 5. Blood Availability & Search
- Search blood by blood group.
- Check available blood units.
- Filter availability by blood bank.
- View blood stock information.

### 6. Hospital Management
- Register hospitals.
- Manage hospital information.
- View and update hospital details.
- Manage hospital staff information.

### 7. Blood Request Management
- Submit blood requests.
- View incoming requests.
- Approve or reject requests.
- Track request status.
- Manage blood issue and request history.

### 8. Notification Management
- Notify users about important activities.
- Send blood request status updates.
- Provide stock-related alerts.
- Maintain notification history.

### 9. Reports & Analytics
- Generate donor reports.
- View donation statistics.
- Analyze blood inventory.
- Track blood requests.
- Display dashboard statistics and charts.

### 10. Audit & Activity Management
- Track important user activities.
- Maintain activity logs.
- Record administrative actions.
- Support accountability and monitoring.

---

## 🔄 System Workflow

1. A user registers or logs in to the application.
2. The system authenticates the user and checks their assigned role.
3. The user is redirected to the appropriate dashboard.
4. Donors can register and provide their information.
5. Blood bank staff manage donation records and inventory.
6. Hospitals can submit blood requests.
7. Blood bank administrators and staff process requests.
8. Inventory is updated when blood is received or issued.
9. Notifications communicate important status changes.
10. Administrators monitor activities and view reports.

---

## 🏗️ Project Architecture

The application follows the ASP.NET Core MVC architecture.

```text
BloodBankManagementSystem/
│
├── Controllers/
│   ├── AccountController.cs
│   ├── DashboardController.cs
│   └── ...
│
├── Models/
│   └── Identity/
│       └── ApplicationUser.cs
│
├── ViewModels/
│   ├── Account/
│   ├── Dashboard/
│   └── ...
│
├── Views/
│   ├── Account/
│   ├── Dashboard/
│   ├── Shared/
│   └── ...
│
├── Data/
│   ├── ApplicationDbContext.cs
│   └── RoleSeeder.cs
│
├── wwwroot/
│   ├── css/
│   ├── js/
│   └── images/
│
├── Migrations/
│
├── appsettings.json
├── Program.cs
└── README.md
```

*Additional folders and files will be added as the modules are developed.*

## 📁 Detailed Project Structure

The project follows the **ASP.NET Core MVC architecture**. Each folder has a specific responsibility to keep the application organized, maintainable, and easy to extend.

```text
BloodBankManagementSystem/
│
├── Controllers/
│   ├── AccountController.cs
│   ├── DashboardController.cs
│   ├── UserManagementController.cs
│   ├── DonorController.cs
│   ├── DonationController.cs
│   ├── BloodInventoryController.cs
│   ├── HospitalController.cs
│   ├── BloodRequestController.cs
│   ├── NotificationController.cs
│   └── ReportsController.cs
│
├── Models/
│   ├── Identity/
│   │   └── ApplicationUser.cs
│   ├── Donor.cs
│   ├── Donation.cs
│   ├── BloodInventory.cs
│   ├── Hospital.cs
│   ├── BloodRequest.cs
│   ├── Notification.cs
│   └── ActivityLog.cs
│
├── ViewModels/
│   ├── Account/
│   ├── Dashboard/
│   ├── UserManagement/
│   ├── Donor/
│   ├── Donation/
│   ├── BloodInventory/
│   ├── Hospital/
│   └── BloodRequest/
│
├── Views/
│   ├── Account/
│   ├── Dashboard/
│   ├── UserManagement/
│   ├── Donor/
│   ├── Donation/
│   ├── BloodInventory/
│   ├── Hospital/
│   ├── BloodRequest/
│   ├── Notification/
│   ├── Reports/
│   └── Shared/
│       ├── _AdminLayout.cshtml
│       ├── _Layout.cshtml
│       └── _ValidationScriptsPartial.cshtml
│
├── Data/
│   ├── ApplicationDbContext.cs
│   └── RoleSeeder.cs
│
├── Services/
│   ├── Interfaces/
│   └── Implementations/
│
├── wwwroot/
│   ├── css/
│   ├── js/
│   ├── images/
│   └── lib/
│
├── Migrations/
│
├── Properties/
│
├── appsettings.json
├── Program.cs
├── BloodBankManagementSystem.csproj
└── README.md
```

*Note: This is the target structure as modules are developed. Some folders and files shown above may not exist yet.*

### 1. Controllers

**Purpose:** Controllers receive requests from the browser, execute application logic, communicate with services or the database, and return views or responses.

| Controller | Responsibility |
|---|---|
| AccountController | Login, registration and logout |
| DashboardController | Role-based dashboards |
| UserManagementController | Manage users and roles |
| DonorController | Donor-related operations |
| DonationController | Blood donation records |
| BloodInventoryController | Blood stock management |
| HospitalController | Hospital management |
| BloodRequestController | Blood request processing |
| NotificationController | Notifications |
| ReportsController | Reports and analytics |

Example: When a user clicks **View Donors**, the request is sent to `DonorController`, which retrieves donor information and returns the donor list view.

### 2. Models

**Purpose:** Models represent the application's data and database entities.

| Model | Purpose |
|---|---|
| ApplicationUser | Stores user and Identity information |
| Donor | Stores donor details |
| Donation | Stores blood donation records |
| BloodInventory | Stores available blood units |
| Hospital | Stores hospital information |
| BloodRequest | Stores requests for blood |
| Notification | Stores user notifications |
| ActivityLog | Stores system activity records |

Models define properties and, where appropriate, relationships between entities.

### 3. ViewModels

**Purpose:** ViewModels transfer the specific data required by a page between controllers and views.

They help avoid passing complete database entities directly to the user interface.

Examples:

- `LoginViewModel.cs` – Login form data.
- `RegisterViewModel.cs` – Registration form data.
- `AdminDashboardViewModel.cs` – Dashboard statistics.
- `UserListViewModel.cs` – User listing and filtering data.
- `DonorViewModel.cs` – Donor form and display data.

**Important:** Create ViewModels inside the appropriate module folder.

### 4. Views

**Purpose:** Views contain the user interface using Razor (`.cshtml`), HTML, CSS, Bootstrap and JavaScript.

Each controller normally has a corresponding folder inside `Views`.

For example:

```text
Views/
└── Donor/
    ├── Index.cshtml
    ├── Details.cshtml
    ├── Create.cshtml
    └── Edit.cshtml
```

| View | Purpose |
|---|---|
| Index.cshtml | Display records |
| Details.cshtml | Display individual record details |
| Create.cshtml | Add new records |
| Edit.cshtml | Update existing records |
| Delete.cshtml | Delete records, where supported |

**Shared folder:** Contains layouts and common UI components reused throughout the application.

- `_AdminLayout.cshtml` – Administrative dashboard layout.
- `_Layout.cshtml` – General application layout.
- `_ValidationScriptsPartial.cshtml` – Client-side validation scripts.

### 5. Data

**Purpose:** Contains database configuration and initialization-related code.

| File | Responsibility |
|---|---|
| ApplicationDbContext.cs | Database context and entity configuration |
| RoleSeeder.cs | Creates default roles and the development SuperAdmin account |

`ApplicationDbContext` is the central connection between application models and SQL Server through Entity Framework Core.

**Important:** Coordinate changes to this folder with the integration lead.

### 6. Services

**Purpose:** Contains reusable business logic so controllers do not become too large.

The folder is divided into:

- `Interfaces/` – Defines service contracts.
- `Implementations/` – Contains actual service logic.

For example, a future `BloodInventoryService` can handle stock updates and availability calculations.

### 7. wwwroot

**Purpose:** Stores static files that the browser can access directly.

| Folder | Contents |
|---|---|
| css/ | Stylesheets |
| js/ | JavaScript files |
| images/ | Logos, icons and images |
| lib/ | Frontend libraries such as Bootstrap and jQuery |

### 8. Migrations

**Purpose:** Stores Entity Framework Core migration files.

Migrations track database schema changes when models or database configurations are updated.

Common commands:

```powershell
Add-Migration MigrationName
Update-Database
```

Coordinate migrations with the team before merging changes.

### 9. Program.cs

**Purpose:** Main application startup and configuration file.

It configures:

- MVC services.
- SQL Server database connection.
- ASP.NET Core Identity.
- Authentication and authorization.
- Dependency injection.
- Middleware and routing.
- Application startup.

**Important:** Since this is a shared file, discuss changes with the integration lead.

### 10. appsettings.json

**Purpose:** Stores application configuration, such as:

- Database connection strings.
- Logging settings.
- Other application configuration values.

Never store production passwords, API keys or sensitive credentials in a publicly accessible repository.

---

## 🔄 How the folders work together

The following example explains how a donor registration request travels through the application.

```text
       User opens Donor Registration
                   |
                   ▼
           Donor/Create.cshtml
                   |
                   ▼
           DonorController
                   |
                   ▼
           DonorViewModel
                   |
                   ▼
          Business Logic / Service
                   |
                   ▼
          ApplicationDbContext
                   |
                   ▼
             SQL Server
                   |
                   ▼
          Save donor information
                   |
                   ▼
          Return success response
                   |
                   ▼
          Display confirmation
```

### MVC responsibilities at a glance

| Layer | Main responsibility |
|---|---|
| View | Displays information and collects user input |
| Controller | Handles requests and coordinates operations |
| ViewModel | Transfers and validates page-specific data |
| Service | Handles reusable business logic |
| Model | Represents application data |
| DbContext | Communicates with the database |
| SQL Server | Stores application information |

---

## 👥 Folder Ownership for Team Members

| Team Member | Main folders |
|---|---|
| Member 1 | AccountController, DashboardController, UserManagementController, Account/Dashboard/UserManagement Views and ViewModels |
| Member 2 | DonorController, Donor Models, Donor Views and ViewModels |
| Member 3 | DonationController, Donation Models, Donation Views and ViewModels |
| Member 4 | BloodInventoryController, BloodInventory Models, Views and ViewModels |
| Member 5 | HospitalController, BloodRequestController, related Models, Views and ViewModels |
| Member 6 | NotificationController, ReportsController, ActivityLog-related files and corresponding Views/ViewModels |

Shared files such as `Program.cs`, `ApplicationDbContext.cs`, `ApplicationUser.cs`, and `RoleSeeder.cs` must be coordinated before changes are made.

**Development rule:** Follow the existing folder naming conventions, keep controller logic organized, use ViewModels for page data, and coordinate database changes with the integration lead.
---

## ⚙️ Installation & Setup

### Prerequisites

Install the following software:

- Visual Studio 2022
- .NET 8 SDK
- Microsoft SQL Server
- SQL Server Management Studio (SSMS) or SQL Server Object Explorer
- Git

### Step 1: Clone the Repository

```bash
git clone YOUR_GITHUB_REPOSITORY_URL
```

Move into the project directory:

```bash
cd BloodBankManagementSystem
```

### Step 2: Open the Project

Open `BloodBankManagementSystem.sln` in Visual Studio 2022.

### Step 3: Configure Database Connection

Open `appsettings.json` and configure the SQL Server connection string.

Example for SQL Server Express:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS;Database=BloodBankDB;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
  }
}
```

Update the server name according to your local SQL Server installation.

### Step 4: Restore NuGet Packages

Run in the Package Manager Console:

```powershell
Restore
```

Alternatively, use Visual Studio's NuGet package restore option.

### Step 5: Apply Database Migrations

Open **Tools → NuGet Package Manager → Package Manager Console** and execute:

```powershell
Update-Database
```

This creates the database and applies the available Entity Framework migrations.

### Step 6: Run the Application

Press `F5` or `Ctrl + F5` in Visual Studio.

The application will launch in your browser.

---

## 🔐 Development Admin Account

The initial development SuperAdmin account is created by the role seeder:

| Field | Development Value |
|---|---|
| Email | admin@bloodbank.com |
| Password | Admin@12345 |
| Role | SuperAdmin |

**Important:** This is a temporary development account. Change the password after the first login. Do not use these credentials in production or commit real passwords and secrets to GitHub.

---

## 👨‍💻 Team Responsibilities

The project is divided among six team members.

| Member | Assigned Module |
|---|---|
| Member 1 | Authentication, User Management & Admin Dashboard |
| Member 2 | Donor Management |
| Member 3 | Blood Donation Management |
| Member 4 | Blood Inventory Management & Blood Availability |
| Member 5 | Hospital Management & Blood Request Management |
| Member 6 | Notification Management, Reports & Analytics, Audit & Activity Management |

Each member is responsible for developing, testing, and integrating their assigned module.

---

## 🌿 Git & GitHub Collaboration Guidelines

To avoid conflicts, every team member should work on a separate feature branch.

### 1. Get the Latest Code

```bash
git checkout main
git pull origin main
```

### 2. Create Your Feature Branch

Example:

```bash
git checkout -b feature/donor-management
```

Use your assigned module name for the branch.

### 3. Make Changes and Commit

```bash
git add .
git commit -m "Implement donor management module"
```

### 4. Push Your Branch

```bash
git push -u origin feature/donor-management
```

### 5. Create a Pull Request

- Open the project repository on GitHub.
- Create a Pull Request from your feature branch to `main`.
- Add a description of the changes.
- Request a review before merging.

### Important Team Rules

- Do not push directly to the `main` branch.
- Do not modify shared files without discussing with the integration lead.
- Shared files include `Program.cs`, `ApplicationDbContext.cs`, `ApplicationUser.cs`, and `RoleSeeder.cs`.
- Follow the existing folder structure and naming conventions.
- Coordinate database tables, relationships, and migrations before integration.
- Test your module before creating a Pull Request.
- Do not commit passwords, API keys, or other sensitive information.

---

## 🗄️ Database

The project uses Microsoft SQL Server as its relational database.

Entity Framework Core is used for:

- Database connectivity.
- Entity and table management.
- Relationships between modules.
- Database migrations.
- CRUD operations.

Database changes should be coordinated between team members to avoid migration conflicts.

---

## 🚀 Development Status

The project is being developed module by module.

| Module | Status |
|---|---|
| Project Setup & Database Configuration | Completed |
| Authentication & User Management | Developed |
| Role-Based Authorization | Implemented |
| SuperAdmin Dashboard | Developed |
| BloodBank Admin Dashboard | In Progress |
| Donor Management | Planned |
| Blood Donation Management | Planned |
| Blood Inventory Management | Planned |
| Hospital & Blood Request Management | Planned |
| Notifications | Planned |
| Reports & Analytics | Planned |
| Audit & Activity Management | Planned |

*Update this table as modules are completed, tested, and integrated.*

---

## 🎯 Future Enhancements

- Email and SMS notifications.
- Advanced dashboard analytics.
- Automated low-stock alerts.
- Improved blood donor search.
- PDF report generation.
- Enhanced security and audit tracking.
- Responsive user interface improvements.

---

## 👨‍💻 Project Development

**Project Name:** Blood Bank Management System  
**Framework:** ASP.NET Core 8 MVC  
**Language:** C#  
**Database:** Microsoft SQL Server  
**ORM:** Entity Framework Core 8  
**Version Control:** Git & GitHub  

**Developed as a collaborative team project.**

---

## 📄 License

This project is developed for academic and learning purposes. Add an appropriate license before distributing or using it commercially.
