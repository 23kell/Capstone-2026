# Community Resource Support System (CRS)

> *Empowering communities by connecting people in need with pro bono service providers in their region.*

**CIS-802-CRF01 — Software Development Capstone | Spring 2026**
Kirkwood Community College · Cedar Rapids, Iowa

---

## About the Project

The Community Resource Support (CRS) System is a full-stack capstone application built by a team of 17 developers across five Scrum groups during the Spring 2026 semester. CRS serves as a community resource directory designed to connect people experiencing hardship with charitable services from pro bono providers in their geographical region.

The system is delivered as **two fully functional platforms sharing a single SQL Server database:**

- **WPF Desktop Application**: A C# Windows Presentation Foundation client for staff and administrators
- **ASP.NET Core MVC Web Application**: A browser-based interface covering all the same features, built for public-facing and industry-presentation use

Every developer on the team was responsible for full-stack development, from database stored procedures and data access layers through business logic to both presentation platforms, ensuring each team member gained experience across the entire technology stack.

> While the Community Resource Support System demonstrates our technical capabilities, **the real product is the talented team of developers behind it.** This project was built to showcase job-ready software professionals prepared to contribute to your organization from day one.

---

## Key Features

| Feature | Description |
|---|---|
| **Service Provider Directory** | Comprehensive directory of charitable providers covering appointment, walk-in, emergency, classroom, and group service types |
| **Appointment Management** | Schedule and track appointments with service providers; manage drop-off times and walk-in periods |
| **Donation Management** | Facilitate tangible item donations (food, clothing, supplies); includes donation drives, check-in, receipts, and inventory integration |
| **Volunteer Coordination** | Connect volunteers with organizations, manage schedules, and track service commitments |
| **Community Search** | Search for services by type, location, and availability |
| **Referral & Case Management** | Create and track service referral cases through a full workflow |
| **Announcements & Notices** | Broadcast system-wide announcements with subscriber management |
| **Role-Based Access Control** | Clients, volunteers, service providers, coordinators, and administrators each see role-appropriate features |
| **Inventory & Perishables Tracking** | Track inventory items and perishable batches with location management |
| **Shipment & Receiving Records** | Log inbound shipments and generate receiving records |
| **Admin Panel** | User management, deactivation requests, dependency groups, system roles, and ban management |
| **Education & Classes** | Course listings, section sign-up, and class provider hub |
| **Events** | Create and manage community events with detail pages |
| **Sponsor Management** | Track organizational sponsors |
| **Support Tickets** | Internal support ticket submission and management |

---

## Technology Stack

| Layer | Technology |
|---|---|
| **Desktop Client** | C# · WPF (XAML) · .NET |
| **Web Application** | ASP.NET Core MVC · Razor Views · Bootstrap 5 · Bootstrap Icons |
| **Business Logic** | C# class libraries · Interface-driven design · SOLID principles |
| **Data Access** | ADO.NET · SQL Server stored procedures (no ORM / no Entity Framework) |
| **Database** | Microsoft SQL Server · T-SQL |
| **Testing** | Unit tests via MSTest · Manager and Accessor fakes |
| **Version Control** | Git · GitHub (private organization repository) |
| **Methodology** | Agile Scrum · 5 Scrum teams · Sprint-based delivery |

---

## Architecture

CRS follows a strict **n-tier architecture**:

```
Presentation Layer  (WpfPresentation / MVCPresentation)
        │
Logic Layer         (Managers — business rules, validation)
        │
Data Access Layer   (Accessors — ADO.NET, stored procedures)
        │
Database            (SQL Server — tables, stored procedures, seed data)
```

- The presentation layer communicates **only** through interface types injected at the logic layer
- The web application uses ASP.NET Core's built-in dependency injection container
- The desktop application instantiates managers locally per page
- No direct database calls exist in the presentation layer

---

## Project Structure

```
Capstone-2026/
└── CommunityResourceSystem/
    ├── DataAccessLayer/         # Accessor classes (ADO.NET)
    ├── DataAccessFakes/         # Test fakes for the accessor layer
    ├── DataDomain/              # Shared data transfer objects
    ├── LogicLayer/              # Manager classes (business logic)
    ├── LogicLayerTests/         # Unit tests with manager fakes
    ├── MVCPresentation/         # ASP.NET Core MVC web application
    │   ├── Controllers/
    │   ├── Views/
    │   └── wwwroot/             # CSS, JS, static assets
    └── WpfPresentation/         # WPF desktop application
        └── Pages/               # XAML pages and code-behind
```

---

## Team

**Project Manager / Scrum Master:** Cameron Bredberg
**Product Owner:** Edward McKeown

17 active developers organized across 5 Scrum groups, each responsible for full-stack feature delivery from stored procedures through both the WPF and web presentation layers.

---

## Academic Context

This repository represents the final deliverable for **CIS-802-CRF01 Software Development Capstone** at Kirkwood Community College (Spring 2026). The project was presented to industry professionals on May 1, 2026 at Nielsen Hall 237D.

All team members have consented to the inclusion of this repository in individual portfolios per course instructor guidance and FERPA requirements. Attribution comments within source files reference only developers who completed the course; former team members are noted as *"Former Team Member"* per instructor direction.

---

## License

This project was developed as academic coursework at Kirkwood Community College. All rights are retained by the individual contributors. Reuse of substantial portions of this codebase requires permission from the respective authors.
