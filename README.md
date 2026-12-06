# 🐱 Walter Happy CMS

**Your Website. Your Creativity.**

Dark-mode Blazor CMS and planned catering storefront.

## 🚀 Run locally
Install .NET 10 SDK, then run `dotnet run` from the repository root. Open the URL printed in the console. Editor: `/admin`.

## 🔐 Accounts
Configure `Accounts__Admin__Name` and `Accounts__Admin__Hash` environment variables (likewise Customer and User). Hashes must be generated using ASP.NET Core `PasswordHasher<string>().HashPassword(username, password)`. No default credentials are included. This initial implementation supports one configured account per role, not registration or full account CRUD.

## 🧩 Initial implementation
- Visual three-panel editor with HTML drag/drop, arrow reordering, duplication and deletion.
- Title, content, color and padding settings.
- Text, HTTPS images, YouTube URLs and sample product display.
- Customer-role-only sample price rendering on the server.
- JSON page storage outside wwwroot, with serialized atomic replacement.

## ⚠️ Status
Initial single-project prototype; compilation and browser tests have not been performed. Contact form, gallery, hero and button are placeholders or generic text renderers. No actual product database, checkout, payment processing, multi-page management, draft history, full identity management, screenshots or Clean Architecture project separation yet. Do not deploy as a production store.

## 📋 Next steps
Product/category CRUD, customer management, real contact forms, page management, media uploads, per-type settings, drafts and version history, catering orders and bookings, security hardening, tests and screenshots.
