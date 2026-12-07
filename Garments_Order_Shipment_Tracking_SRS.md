# Software Requirements Specification (SRS)

## Garments Order & Shipment Tracking Management System

**Project Type:** University Project\
**Application Type:** Web-based MVC Application\
**Technology:** ASP.NET Core MVC (.NET 10), C#, Entity Framework Core (Database-First), Microsoft SQL Server\
**Document Version:** 1.1

---

## 1. Introduction

### 1.1 Purpose

The Garments Order & Shipment Tracking Management System is a web application for managing garment buyer orders and tracking their production and shipment status.

The system allows authorized internal staff to create and manage orders, update production progress, record shipment information, and view reports from a centralized application, while allowing buyers to log in and track their own orders and shipments.

### 1.2 Project Objectives

- Store and manage buyer information.
- Create and manage garment orders.
- Track the status of each order from confirmation to shipment.
- Record basic production progress with full status history.
- Manage shipment information and batch deliveries.
- Allow buyers to view and track their own orders and shipments.
- Provide dynamic, responsive UI updates (using AJAX where appropriate) to reduce full-page reloads.
- Reduce manual record-keeping and improve information accuracy.

### 1.3 Project Scope

The system is intended for a small or medium-sized garment business demonstration. It focuses on order management, production status tracking, and shipment tracking.

The project will not include complex ERP features, automatic third-party courier/logistics API integration, online payments, GPS tracking, or advanced warehouse/inventory management.

---

## 2. User Roles

The system supports **four user roles**:

| Role | Responsibilities |
| :--- | :--- |
| **Admin** | Manage users and roles, manage buyers and products, create/edit/cancel orders, update production/shipment statuses, and view all dashboards and reports. |
| **Merchandiser** | Manage buyer and product information, create and edit orders, and update order production status. |
| **Shipment Officer** | View orders marked **Ready for Shipment**, create shipment records, and update shipment status. |
| **Buyer** | Log in to view their own company's order list, order details, production status history, and shipment tracking history (read-only). |

---

## 3. Functional Requirements

### 3.1 Authentication and Authorization (`FR-1`)

- **FR-1.1:** Users must log in using their username/email and password.
- **FR-1.2:** Users must be able to log out securely.
- **FR-1.3:** The system must restrict pages, controllers, and actions based on user roles.
- **FR-1.4:** Admin can create, edit, assign roles to, and activate/deactivate user accounts.
- **FR-1.5:** When creating a **Buyer** user account, Admin must link the user account to an existing **Buyer** record.
- **FR-1.6:** Passwords must be stored securely using ASP.NET Core Identity or an equivalent secure password-hashing mechanism.

### 3.2 Buyer Management (`FR-2`)

- **FR-2.1:** Admin and Merchandiser can add new buyer records.
- **FR-2.2:** Admin and Merchandiser can view, edit, and activate/deactivate buyer records.
- **FR-2.3:** Each buyer record must contain:
  - Buyer/Company name (required)
  - Contact person (required)
  - Email address (required, valid email format)
  - Phone number (required)
  - Address (required)
  - Active status (`IsActive`)
- **FR-2.4:** The system must display each buyer's order history.

### 3.3 Product Management (`FR-3`)

- **FR-3.1:** Admin and Merchandiser can add, view, and edit garment products.
- **FR-3.2:** Each product must contain:
  - Product name (required)
  - Product code (required, unique)
  - Description (optional)
  - Category (required)
  - Active status (`IsActive`)
- **FR-3.3:** Products can be activated or deactivated (soft-deleted) without breaking historical orders.
- **FR-3.4:** Only active products can be selected when creating a new order.

### 3.4 Order Management (`FR-4`)

- **FR-4.1:** Admin and Merchandiser can create new orders.
- **FR-4.2:** Each order must have a unique order number.
- **FR-4.3:** An order must be associated with one active buyer.
- **FR-4.4:** An order must contain one or more order items (products).
- **FR-4.5:** For each order item, the user must enter:
  - Product
  - Quantity (must be greater than 0)
  - Unit price (must be 0 or greater)
  - Size or size details (optional)
  - Color (optional)
- **FR-4.6:** Order item rows should be dynamically addable/removable on the form without refreshing the page (using JavaScript/AJAX), and the system must calculate line totals and the total order amount automatically.
- **FR-4.7:** Users must set the order date and expected delivery date (expected delivery date must be on or after the order date).
- **FR-4.8:** Admin and Merchandiser can view and edit order details while the order is in **Pending** or **Confirmed** status.
- **FR-4.9:** Admin can cancel an order (provided no shipment has been dispatched).
- **FR-4.10:** The system must display the current order status and full status history.

### 3.5 Production Status Tracking (`FR-5`)

- **FR-5.1:** Admin and Merchandiser can update the production status of an order.
- **FR-5.2:** The system uses the following order/production statuses:
  1. **Pending** (initial status)
  2. **Confirmed**
  3. **In Production**
  4. **Production Completed**
  5. **Ready for Shipment**
  6. **Cancelled**
- **FR-5.3:** Production status updates should support AJAX submission (without full page reload) with optional remarks.
- **FR-5.4:** Every status update must record the new status, update timestamp (`UpdatedAt`), remarks (optional), and the user (`UpdatedBy`) who made the change.
- **FR-5.5:** Authorized users can view the order's complete status history.

### 3.6 Shipment Management (`FR-6`)

- **FR-6.1:** Shipment Officer and Admin can create shipment records only for orders marked **Ready for Shipment**.
- **FR-6.2:** Each shipment must have a unique tracking number.
- **FR-6.3:** A shipment must be linked to an existing order.
- **FR-6.4:** Shipment information must include:
  - Tracking number (required, unique)
  - Shipment date (required)
  - Expected delivery date (required, on or after shipment date)
  - Shipping method (required, e.g., Sea, Air, Land, Courier)
  - Destination (required)
  - Remarks / Batch details (optional)
- **FR-6.5:** An order may have more than one shipment if it is delivered in separate batches.
- **FR-6.6:** Shipment Officer and Admin can update shipment status (supporting AJAX updates without full page reload) through the following workflow:
  1. **Prepared**
  2. **Shipped**
  3. **In Transit**
  4. **Delivered**
- **FR-6.7:** The system must record shipment status history, including the update timestamp, remarks (optional), and responsible user.
- **FR-6.8:** Users with access can view shipment details and tracking history.

### 3.7 Buyer Portal & Tracking (`FR-7`)

- **FR-7.1:** A logged-in **Buyer** can view a personal dashboard summarizing only their own orders and shipments.
- **FR-7.2:** A Buyer can view a list of their own orders and filter them by status or date.
- **FR-7.3:** A Buyer can view the details, line items, and production status history of their own orders.
- **FR-7.4:** A Buyer can view shipments and tracking history associated with their own orders.
- **FR-7.5:** Buyers have read-only access and cannot create, edit, or delete buyers, products, orders, or shipments, nor view data belonging to other buyers.

### 3.8 Search and Filtering (`FR-8`)

- **FR-8.1:** Users can search orders by order number or buyer name.
- **FR-8.2:** Users can filter orders by order status and date range.
- **FR-8.3:** Users can search shipments by tracking number or order number.
- **FR-8.4:** Users can filter shipments by shipment status and date range.
- **FR-8.5:** Search, filtering, and pagination in list views should use AJAX/partial-view updates where appropriate to avoid full-page refreshes.

### 3.9 Dashboard and Reports (`FR-9`)

- **FR-9.1:** For internal staff (Admin, Merchandiser, Shipment Officer), the dashboard must display:
  - Total buyers
  - Total products
  - Total orders
  - Pending orders
  - Orders in production
  - Ready-for-shipment orders
  - Total shipments
  - Delivered shipments
- **FR-9.2:** For **Buyer** users, the dashboard must display summary counts scoped strictly to their own orders and shipments (e.g., total orders, in-production orders, ready-for-shipment orders, total shipments, delivered shipments).
- **FR-9.3:** The system must provide simple reports for Admin:
  - Order list report
  - Order status report
  - Shipment report
- **FR-9.4:** Admin must be able to filter reports by date range and status.

### 3.10 Email Notifications (`FR-10`)

- **FR-10.1:** The system must send an automated email notification to the buyer's registered email address when an order is **Confirmed**, marked **Ready for Shipment**, or **Cancelled**.
- **FR-10.2:** The system must send an automated email notification to the buyer when a shipment is created (including tracking number, shipping method, and expected delivery date) and when the shipment status is updated to **Shipped** or **Delivered**.
- **FR-10.3:** The system should notify the **Shipment Officer** (or configured internal email) when an order is marked **Ready for Shipment**.
- **FR-10.4:** Email sending failures must not block or roll back order or shipment database transactions; any SMTP error must be caught and logged gracefully.
- **FR-10.5:** SMTP settings (Host, Port, EnableSsl, SenderEmail, Username, Password) must be stored in `appsettings.json` (or User Secrets) rather than hardcoded.

---

## 4. Business Rules

- **BR-01:** Every order must have a unique order number.
- **BR-02:** Every shipment must have a unique tracking number.
- **BR-03:** Every product must have a unique product code.
- **BR-04:** An order must belong to an existing active buyer and contain at least one product.
- **BR-05:** Shipment creation is allowed only when the order is marked **Ready for Shipment**.
- **BR-06:** Shipment status must follow the defined shipment workflow (`Prepared` → `Shipped` → `In Transit` → `Delivered`).
- **BR-07:** Delivered shipments cannot be moved back to an earlier status without Admin intervention.
- **BR-08:** Cancelled orders cannot be edited or processed for shipment.
- **BR-09:** Orders cannot be cancelled once a shipment has been marked **Shipped**, **In Transit**, or **Delivered**.
- **BR-10:** Only authorized users can access or modify system data, and **Buyer** users are strictly isolated to records linked to their own `BuyerId`.
- **BR-11:** Every order and shipment status update must store the responsible user and update timestamp.
- **BR-12:** Email notifications are sent only to active recipients with a valid email address, and SMTP delivery failures must not prevent core order or shipment updates from saving.

---

## 5. Non-Functional Requirements

### 5.1 Usability (`NFR-1`)

- **NFR-1.1:** The application must have a clean, responsive, and user-friendly interface (using Bootstrap).
- **NFR-1.2:** Forms must provide clear client-side and server-side validation messages.
- **NFR-1.3:** Navigation menus must adapt dynamically based on the logged-in user's role.
- **NFR-1.4:** Frequent interactions (such as search/filtering, status updates, modal forms, and order item calculations) should use AJAX to minimize full-page reloads.

### 5.2 Security (`NFR-2`)

- **NFR-2.1:** Authentication is required for all protected pages.
- **NFR-2.2:** Role-based authorization (`[Authorize(Roles = ...)]`) must be enforced on controllers and actions.
- **NFR-2.3:** Resource-level ownership checks must prevent a Buyer from accessing another buyer's orders or shipments via URL/ID manipulation.
- **NFR-2.4:** Passwords must never be stored as plain text.
- **NFR-2.5:** Server-side validation and anti-forgery tokens must be applied to all submitted forms and AJAX POST requests.

### 5.3 Performance (`NFR-3`)

- **NFR-3.1:** Common pages should load within a reasonable time under normal university-project usage.
- **NFR-3.2:** Search, filtering, and reporting queries should use efficient EF Core queries and SQL Server indexes on frequently searched columns (`OrderNumber`, `TrackingNumber`, `ProductCode`).

### 5.4 Reliability and Data Integrity (`NFR-4`)

- **NFR-4.1:** Required fields, data types, and business constraints must be validated before saving.
- **NFR-4.2:** Related tables must enforce foreign key constraints and referential integrity in SQL Server.
- **NFR-4.3:** Deleting records referenced by orders or shipments must be restricted; soft deactivation (`IsActive = false`) should be used for buyers, products, and users.

### 5.5 Maintainability (`NFR-5`)

- **NFR-5.1:** The application must follow a clear ASP.NET Core MVC structure.
- **NFR-5.2:** Business logic should be separated from controllers and views (e.g., via service/repository classes or partial views/view models) where practical.
- **NFR-5.3:** The database schema must be managed using the **Database-First approach** in SQL Server (`GarmentsTrackingDB`), with Entity Framework Core models and `DbContext` scaffolded/updated from the database.

---

## 6. Technology Requirements

| Layer | Technology |
| :--- | :--- |
| Application Framework | ASP.NET Core MVC (.NET 10) |
| Programming Language | C# |
| ORM & Data Approach | Entity Framework Core (Database-First via `Scaffold-DbContext`) |
| Database | Microsoft SQL Server (`SQLEXPRESS`, database: `GarmentsTrackingDB`) |
| Frontend | HTML, CSS, Bootstrap, JavaScript, jQuery / Fetch API (AJAX) |
| Authentication | ASP.NET Core Identity (or custom Identity tables integrated with Database-First) |
| Email Notifications | SMTP (`System.Net.Mail` / `MailKit`) configured via `appsettings.json` |
| IDE | Visual Studio |
| Version Control | Git and GitHub |

### 6.1 Database Connection Configuration

The local development database connection string is configured in `appsettings.json`:

```json
"DbConnections": {
  "Local": "data source=.\\SQLEXPRESS;initial catalog=GarmentsTrackingDB;integrated security=True;MultipleActiveResultSets=True;App=EntityFramework;trustServerCertificate=true"
}
```

### 6.2 Application Architecture

The application follows the Model-View-Controller (MVC) pattern:

- **Model:** Represents database-scaffolded entities, view models, and validation rules.
- **View:** Razor views and partial views (`.cshtml`) that render pages, forms, and AJAX-updated UI fragments.
- **Controller:** Handles HTTP/AJAX requests, validates input, enforces role/ownership authorization, and coordinates operations.
- **Database:** SQL Server (`GarmentsTrackingDB`) storing users, buyers, products, orders, order items, status histories, and shipments.

---

## 7. Main System Modules

| Module | Main Functions |
| :--- | :--- |
| Login & User Management | Login, logout, manage users, roles, and Buyer-to-user linkage |
| Buyer Management | Add, edit, view, and deactivate buyers |
| Product Management | Add, edit, view, and deactivate products |
| Order Management | Create, edit, view, and cancel orders with dynamic line items |
| Production Tracking | Update and view order production status and history (AJAX-enabled) |
| Shipment Management | Create batch/full shipments and update shipment tracking status |
| Buyer Tracking Portal | Buyer-scoped dashboard, order history, and shipment tracking |
| Dashboard & Reports | Role-specific summaries, AJAX search/filter, and admin reports |
| Email Notifications | Automated SMTP email alerts for order, production, and shipment updates |

---

## 8. Proposed Database Entities (Database-First Schema)

All tables below are designed in SQL Server (`GarmentsTrackingDB`) and scaffolded into EF Core models:

| Entity / Table | Important Fields |
| :--- | :--- |
| **ApplicationUser** | `Id`, `FullName`, `Email`, `UserName`, `PasswordHash`, `Role`, `BuyerId` (nullable FK to `Buyer`), `IsActive` |
| **Buyer** | `BuyerId`, `CompanyName`, `ContactPerson`, `Email`, `Phone`, `Address`, `IsActive` |
| **Product** | `ProductId`, `ProductCode`, `ProductName`, `Description`, `Category`, `IsActive` |
| **Order** | `OrderId`, `OrderNumber`, `BuyerId`, `OrderDate`, `ExpectedDeliveryDate`, `TotalAmount`, `Status`, `CreatedBy` |
| **OrderItem** | `OrderItemId`, `OrderId`, `ProductId`, `Quantity`, `UnitPrice`, `Size`, `Color` |
| **OrderStatusHistory** | `HistoryId`, `OrderId`, `Status`, `UpdatedAt`, `UpdatedBy`, `Remarks` |
| **Shipment** | `ShipmentId`, `OrderId`, `TrackingNumber`, `ShipmentDate`, `ExpectedDeliveryDate`, `ShippingMethod`, `Destination`, `Status`, `Remarks` |
| **ShipmentStatusHistory** | `HistoryId`, `ShipmentId`, `Status`, `UpdatedAt`, `UpdatedBy`, `Remarks` |

### 8.1 Main Database Relationships

- One **Buyer** can have many **Orders** (and optionally one or more linked **ApplicationUser** accounts for Buyer login).
- One **Order** can have many **OrderItems**.
- One **Product** can appear in many **OrderItems**.
- One **Order** can have many **OrderStatusHistory** records.
- One **Order** can have many **Shipments**.
- One **Shipment** can have many **ShipmentStatusHistory** records.
- One **ApplicationUser** can create orders and record status history updates.

---

## 9. Basic System Workflow

1. Admin creates user accounts, assigns roles, and links **Buyer** user accounts to their respective **Buyer** company records.
2. Admin or Merchandiser registers buyer and product information.
3. Merchandiser (or Admin) creates an order for a buyer with one or more products; the order starts as **Pending**.
4. Admin or Merchandiser confirms the order (**Confirmed**).
5. Merchandiser updates production status as work progresses (**In Production** → **Production Completed** → **Ready for Shipment**).
6. Shipment Officer (or Admin) creates one or more shipments with unique tracking numbers for orders marked **Ready for Shipment**.
7. Shipment Officer updates shipment status (**Prepared** → **Shipped** → **In Transit** → **Delivered**).
8. Admin and Merchandiser monitor overall order and shipment progress and view reports.
9. Buyer logs in to track their own orders, production status history, and shipment delivery progress.

---

## 10. Main Pages / Screens

| Page | Access |
| :--- | :--- |
| Login | All users |
| Dashboard | All authenticated users (role-scoped) |
| User List and User Form | Admin |
| Buyer List and Buyer Form | Admin, Merchandiser |
| Product List and Product Form | Admin, Merchandiser |
| Order List | Admin, Merchandiser, Buyer (own orders only) |
| Create/Edit Order | Admin, Merchandiser |
| Order Details and Status History | Admin, Merchandiser, Buyer (own orders only) |
| Production Status Update | Admin, Merchandiser |
| Shipment List | Admin, Shipment Officer, Buyer (own shipments only) |
| Create/Edit Shipment | Admin, Shipment Officer |
| Shipment Details and Tracking History | Admin, Shipment Officer, Buyer (own shipments only) |
| Reports | Admin |

---

## 11. Out of Scope

To keep the university project focused and achievable, the following features will not be included:

- GPS-based live shipment tracking.
- Integration with external courier or shipping company APIs.
- Online payment gateway or invoicing/billing.
- Advanced inventory and warehouse management.
- Fabric consumption calculation.
- Complex production planning and machine monitoring.
- Buyer self-service order placement or profile editing (Buyers have read-only tracking access).
- Mobile application.
- SMS, WhatsApp, and push notification integration.
- Multi-company or multi-factory management.

---

## 12. Project Acceptance Criteria

The project will be considered complete when:

1. Users in all four roles (Admin, Merchandiser, Shipment Officer, Buyer) can log in and access only features permitted for their role.
2. Admin can manage users and link Buyer accounts to Buyer records.
3. Admin and Merchandiser can manage buyers and products.
4. Admin and Merchandiser can create and manage orders, and the system calculates order totals accurately.
5. Authorized users can update and view production status history.
6. Shipment Officer can create shipments for eligible (**Ready for Shipment**) orders and update shipment status history.
7. Buyers can log in and view only their own orders, production progress, and shipment tracking history.
8. Search, filtering, and key status/item interactions work smoothly (using AJAX where applicable without unnecessary page refreshes).
9. The dashboard displays accurate, role-appropriate summary information, and Admin can view filtered reports.
10. All data is persisted and retrieved from SQL Server (`GarmentsTrackingDB`) using the Database-First EF Core approach.
11. Required validations, business rules, and role/ownership restrictions are tested.
12. Automated email notifications are triggered on key order and shipment updates without blocking core operations if SMTP is unavailable.

---

## 13. Conclusion

The Garments Order & Shipment Tracking Management System provides a centralized solution for managing garment orders, monitoring production progress, and tracking shipments. By using ASP.NET Core MVC (.NET 10), C#, Entity Framework Core (Database-First), SQL Server, and AJAX-enhanced views, the project demonstrates practical web application development, relational database design, authentication, role-based and data-scoped authorization, and CRUD operations within a university project timeline.
