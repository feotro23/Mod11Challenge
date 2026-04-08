# Bangkok Sweetheart Web Application

A web application for Bangkok Sweetheart, a Thai-inspired pop-up bakery based in Minneapolis/St. Paul, Minnesota. Built with ASP.NET Core Razor Pages, Entity Framework Core, and SQLite.

## Features

- **Menu** — Browse sweet rolls, cookies, and custard buns with images, descriptions, prices, ingredients, allergens, and dietary tags. Filter by category (Cookie, Sweet Roll, Custard Bun) or dietary preference (Nut-Free, Contains Nuts). Expandable ingredients list and allergen warnings on each item.
- **Home Page** — Hero section with Bangkok Sweetheart logo, dynamic stats (total sweets, sweet roll flavors, cookie varieties pulled from database), and featured sweets carousel.
- **Pre-Order System** — Reserve sweets before the next pop-up event. Select items and quantities, enter contact info, and receive Venmo payment instructions with subtotal, tax (7.375% MN rate), and total.
- **Order Tracking** — Customers look up orders by email to check status, payment confirmation, and pickup event details.
- **Events** — View upcoming pop-up locations and times, synced live from the owner's Apple Calendar (iCal/webcal feed). Admin can import calendar events into the database to add images and edit details.
- **Admin Dashboard** — Manage menu items (CRUD with image upload, ingredients, allergens, dietary tags), events (CRUD + iCal import), orders (status workflow, payment confirmation), and editable site content (CMS).
- **Payment** — Venmo-based payment (@Miley_Page) with admin manual confirmation. Refund policy enforced (no refunds within 5 days of event or for no-shows).
- **Stock Management** — Real-time stock tracking with automatic restoration on cancellation/deletion and race condition protection via semaphore.
- **Authentication** — ASP.NET Core Identity with role-based authorization (Admin role required for management pages).
- **Social Media** — Instagram link (@bangkoksweetheart) in footer across all pages.

## Tech Stack

- **Framework:** ASP.NET Core 10 Razor Pages
- **Language:** C# (.NET 10)
- **Database:** SQLite via Entity Framework Core
- **Authentication:** ASP.NET Core Identity with roles
- **Calendar Sync:** iCal/webcal feed parser (Apple Calendar)
- **CSS:** Custom stylesheet with CSS variables (no Bootstrap)
- **Fonts:** Google Fonts (Playfair Display + DM Sans)

## Setup Instructions

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2022+ or VS Code

### Run the Application
1. Clone the repository
2. Navigate to the project folder:
   ```
   cd Mod11Challenge/BangkokSweetheart
   ```
3. Run the application:
   ```
   dotnet run
   ```
4. Open http://localhost:5078 in your browser

The database is created automatically on first run via EF Core migrations. Sample data (menu items, events, site content) is seeded automatically.

### Default Admin Account
- **Email:** admin@bangkoksweetheart.com
- **Password:** Admin123

### Restore the Database
To reset the database to its initial state, delete the SQLite file and restart:
```
del bangkoksweetheart.db
dotnet run
```

## Project Structure

```
BangkokSweetheart/
  Models/           - Data models (Sweet, Order, OrderItem, Event, SiteContent)
  Data/             - EF Core DbContext and seed data
  Pages/            - Razor Pages (views and code-behind)
    Account/        - Login, Register, Logout
    Admin/          - ManageOrders, EditHome, EditAbout, EditOrder
    Events/         - CRUD for pop-up events
    Sweets/         - CRUD for menu items
  Services/         - GoogleCalendarService (iCal feed parser)
  wwwroot/
    css/site.css    - Custom stylesheet
    Images/         - Product and branding images
```

## C# Concepts Demonstrated

- **Variables** — String, decimal, int, DateTime, bool used throughout models and page handlers
- **Mathematical Operators** — Price x quantity, subtotal + tax (7.375%), stock decrement/increment
- **Boolean Operators** — Availability checks (isAvailable && stockQuantity > 0), payment confirmation, role-based access
- **Conditional Statements** — If/else for stock validation, order status workflow, dietary filtering; switch expressions for status badges
- **Loops** — Foreach loops rendering menu cards, order items, calendar events; LINQ queries with Where/OrderBy
- **Data Structures** — List<Sweet>, Dictionary<int, int> for cart quantities, List<Order> for search results
- **OOP** — Classes (Sweet, Order, Event), enums (SweetCategory, OrderStatus), encapsulation, navigation properties
- **Database** — SQLite with EF Core, full CRUD operations, LINQ queries, seed data, migrations

## Author

Drew Page — ITEC 2505 Visual C# .NET Programming, Spring 2026
*This project uses AI assisted workflows
