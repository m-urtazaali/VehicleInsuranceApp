Vehicle Insurance Management System

A complete ASP.NET Core MVC web application to allow administrators and customers to administer vehicle insurance policies, claims, and billing with contemporary, role-based access control and PDF exportation.

Features

Authentication & Authorization
- Session-based role management registration and login system
- Customer and Admin roles
- Role-based dashboards and access restricted per role

Admin Module
- Administration of Customers, Vehicles, Policies, Claims, Billing, and Expenses
- Report generation (monthly sales, renewals, lapsed, claims)
- Export to PDF

Customer Module
- View own dashboard
- Receive estimates
- Lodge claims
- View active policies and bills

Reports Module
- Monthly Policy Sales Report
- Claims Summary Report
- Lapsed & Renewal Policy Reports
- Rotativa.AspNetCore PDF export

Responsive UI
- Navigation using sidebar
- Dark/Light mode switch
- Mobile-responsive layout



Technologies Used

| Area                | Tech Stack                          |
|---------------------|-------------------------------------|
| Backend             | ASP.NET Core MVC (.NET 6)           |
| Frontend            | Bootstrap 5, Razor Views            |
| Database            | SQL Server + Entity Framework Core |
| PDF Export          | Rotativa.AspNetCore (wkhtmltopdf)   |
| Charts              | Chart.js (if applicable)                  |
| Session Management  | ASP.NET Core Session Middleware     |


Screenshots

Provide screenshots of:
- Admin Dashboard
- Customer Dashboard
- Policies Table
- Claims Form
- Report PDF Export


Getting Started

Requirements

- Visual Studio 2022+
- .NET 6 SDK
- SQL Server (Full or LocalDB)
- wkhtmltopdf.exe (preconfigured under `wwwroot/Rotativa`)

Setup Steps

1. Download or clone the project
2. Open `.sln` in Visual Studio
3. Set your `appsettings.json` connection string:

json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=VehicleInsuranceDB;Trusted_Connection=True;"
}
