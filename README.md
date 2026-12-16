# Lam3et Raml — Resin Art Store

A bilingual (Arabic / English, RTL / LTR) online store for a handmade resin art studio.
Customers browse pieces by category, choose size and color, add to a cart and place an
order with a 50% deposit; the order is then confirmed over WhatsApp. Everything behind the
storefront (products, orders, content, site settings) is managed from a built-in admin
dashboard.

## Stack

- **ASP.NET Core MVC** (.NET 10) with Razor views
- **Entity Framework Core** — SQL Server by default, SQLite as a one-setting fallback
- **ASP.NET Core Identity** — admin sign-in, roles, password change
- **Admin area** — dashboard, products, categories, orders, customers, messages, content, settings
- Localization through `.resx` resource files (all UI text in Arabic and English)
- Fully self-hosted assets: CSS, JS, fonts and images ship with the project, no CDN calls

## What it does

- 9 categories and 40 seeded products with multi-image galleries, sizes and color options
- Session-based cart, checkout with order number and 50% deposit, order tracking by order number
- Order status workflow (pending, in production, shipped, delivered, cancelled) with Arabic/English labels
- Admin dashboard with sales counters, recent orders and low-stock hints
- Site settings (brand, contact, shipping, deposit, social links) editable without code
- Arabic/English toggle with full RTL layout

## Run it locally

Requirements: [.NET 10 SDK](https://dotnet.microsoft.com/) and SQL Server (Developer, Express or LocalDB).

```bash
dotnet restore
dotnet run
```

Set your connection string in `appsettings.json` → `ConnectionStrings:DefaultConnection`
(the default is `Server=localhost;Database=Lam3etRaml;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true`).
The first run creates the database, its tables and the demo seed data on its own.

- Storefront: `http://localhost:5008`
- Admin dashboard: `http://localhost:5008/Admin/Dashboard`

Seeded admin account (from `appsettings.json` → `SeedAdmin`):

- Email: `admin@lam3etraml.com`
- Password: `Lam3etRaml@2026`

That password is a local demo credential. Change it from the dashboard after the first
sign-in and remove the `SeedAdmin` block before putting the site anywhere public.

Prefer SQLite? Set `Database:Provider` to `"Sqlite"` and the connection string to
`Data Source=lam3etraml.db`. A ready-made SQL Server script is in
`database/Lam3etRaml-schema.sql`.

## Project layout

```
Areas/Admin/       admin dashboard (controllers and views)
Areas/Identity/    sign-in and password change
Controllers/       storefront pages (home, shop, product, cart, checkout, contact, track)
Data/              DbContext and the seeder
Models/            Product, Order, Category, Content, SiteSetting, AppUser
Repositories/      generic repository plus product, category and order repositories
Services/          cart, orders, settings, file upload, slugs, payments abstraction
Resources/         SharedResource.ar.resx / .en.resx (all UI strings)
wwwroot/           css, js, fonts, images, runtime uploads
```

## Notes

- Product photos are Pexels stock placeholders, credited file by file in `CREDITS.md`.
  Replace them with real photos of the actual pieces from the admin dashboard.
- No payment gateway is wired up: `Payments:Provider` is `"none"`, deposits are collected
  manually. `Services/Payments/IPaymentProvider.cs` is the place to plug Paymob or Fawry in.
- The contact and WhatsApp numbers in the seed data are placeholders. Set the real ones in
  Admin → Settings → Contact.
- Arabic documentation: `README.ar.md` (full Arabic guide) and `DEPLOY-AR.md`
  (SQL Server setup, deployment steps and common errors).
