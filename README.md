# Masayef Backend

## Guest-first access

Browsing, budget planning, city/place details, activities, published experiences, and temporary destination saves are public. Authentication is required for saving personal trip plans, favourites, publishing or editing an experience, writing a review, and admin operations.

## Production configuration

Never commit production credentials. Configure `ConnectionStrings__DefaultConnection`, `Jwt__Key`, and `Cors__AllowedOrigins__0` through environment variables or a secret manager. `GET /health` checks the API and database readiness. Swagger is enabled in Development only by default.

Backend لمنصة مصايف مصر: منصة واحدة بدون Multi-Tenant، SQL Server، ASP.NET Core 8، Clean Architecture.

## التشغيل

1. عدل ConnectionStrings في `src/Masayef.Api/appsettings.json`.
2. ثبت dotnet-ef لو مش موجود:
   ```bash
   dotnet tool install --global dotnet-ef
   ```
3. اعمل Migration:
   ```bash
   dotnet ef migrations add InitialCreate -p src/Masayef.Infrastructure -s src/Masayef.Api
   dotnet ef database update -p src/Masayef.Infrastructure -s src/Masayef.Api
   ```
4. شغل:
   ```bash
   dotnet run --project src/Masayef.Api
   ```

## أول Admin
Seed بيضيف:
- admin@masayef.local
- Password: set a new admin password after first login
