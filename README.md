# 🐱 Walter Happy CMS

**Your Website. Your Creativity.**

![C#](https://img.shields.io/badge/C%23-512BD4?logo=dotnet&logoColor=white) ![.NET](https://img.shields.io/badge/.NET-10-512BD4) ![Blazor](https://img.shields.io/badge/Blazor-Interactive_Server-8B5CF6) ![Storage](https://img.shields.io/badge/Storage-JSON-333333) ![Status](https://img.shields.io/badge/Status-Prototype-orange)

A dark-mode visual website builder with a planned catering e-commerce module. Build pages from configurable content blocks without editing HTML.

## 🖼️ Interface previews

These SVG mockups illustrate the current source layout. They are not screenshots captured from a running application.

### Visual CMS editor

![CMS editor mockup](docs/images/editor-preview.svg)

### Public storefront

![Storefront mockup](docs/images/storefront-preview.svg)

## ✨ Features

| Feature | Status |
| --- | --- |
| 🧩 Three-panel page builder | Initial implementation |
| 🖱️ Drag and drop, reorder, duplicate, delete | Initial implementation |
| 🎨 Title, content, color and padding settings | Initial implementation |
| 🎬 YouTube and HTTPS images | Initial implementation |
| 🔒 Customer-only sample prices | Initial implementation |
| 💾 JSON page persistence | Initial implementation |
| 📧 Contact form, gallery, hero, button | Placeholder or generic text |
| 🛒 Product CRUD, checkout and catering orders | Planned |

## 🚀 Getting started

Install the .NET 10 SDK.

```bash
git clone https://github.com/1x4x/walter-happy-cms.git
cd walter-happy-cms
dotnet run
```

Open the URL printed in the console.

| Route | Purpose |
| --- | --- |
| / | Public website |
| /admin | Admin-only editor |
| /login | Sign in |

## 🔐 Accounts and roles

Configure environment variables Accounts__Admin__Name and Accounts__Admin__Hash (likewise Customer and User). Generate hashes using ASP.NET Core PasswordHasher<string>().HashPassword(username, password). No default credentials are included. One configured account per role is supported; registration and account CRUD are not yet implemented.

Only Customer accounts receive the sample storefront price in server-rendered output. Admin accounts can access the editor.

## 🏗️ Project structure

```text
WalterHappyCMS.csproj
Program.cs
Store.cs
Components/
  Admin.razor
  App.razor
  BlockView.razor
  Home.razor
  Login.razor
  Routes.razor
  _Imports.razor
wwwroot/app.css
App_Data/home.json (generated at runtime)
docs/images/
```

JSON page data is stored outside wwwroot, with serialized writes and atomic replacement. The current project is a single-project prototype; Clean Architecture separation is planned.

## 📋 Roadmap

- [ ] Multiple pages, templates, drafts and version history
- [ ] Media uploads and per-content-type settings
- [ ] Product and category CRUD, allergens and customer pricing
- [ ] Contact form submissions and customer management
- [ ] Cart, catering orders, bookings and payments
- [ ] Theme editor and custom cat logo
- [ ] Clean Architecture separation, security hardening and automated tests
- [ ] Actual runtime screenshots

## ⚠️ Development status

Compilation and browser testing have not been performed. The interface previews are illustrative, not verified screenshots. Do not deploy this prototype as a production store.
