# TruckTrack — Authentication & Customer Portal (Individual Assignment)

This repository contains my individual assignment implementing an end-to-end **Authentication System** (Register, Login, Forgot/Reset Password, Change Password) and a **Protected Customer Services Page** backed by a real **PostgreSQL** database.

## Assignment Scope & Features

- **Customer Registration (`POST /api/auth/register`)**
  - Collects Full Name, Email, Password, Confirm Password, and optional Phone Number.
  - Inline field-level validation on the frontend and **FluentValidation** on the backend.
  - Rejects duplicate emails (`409 Conflict`).
  - Hashes passwords with **BCrypt** before saving to PostgreSQL (never stored or returned in plain text).
  - Assigns the `Customer` role server-side.
- **Login (`POST /api/auth/login`)**
  - Verifies credentials against BCrypt hashes and returns a signed **JWT**.
  - Displays a generic error (`Invalid email or password.`) on failure.
  - Persists session across page refresh (`localStorage` / `sessionStorage`) and clears it on **Logout**.
- **Forgot & Reset Password (`POST /api/auth/forgot-password`, `POST /api/auth/reset-password`)**
  - Anti-enumeration response on forgot-password requests.
  - Generates a secure token stored as a **SHA-256 hash** in the database.
  - Token expires after **15 minutes** and is **single-use**.
  - Sends the reset link via SMTP (`MailKit` / Mailtrap sandbox).
- **Change Password (`POST /api/auth/change-password`)**
  - Allows authenticated users to update their password.
- **Protected Route & API Security**
  - Angular `authGuard`, `guestGuard`, and `roleGuard` protect `/customer/services`.
  - Unauthenticated access redirects to `/auth/login`.
  - Protected backend endpoints return **`401 Unauthorized`** without a valid JWT.
  - The `/customer/services` page displays the signed-in user's name, demo service cards, and a **Logout** button.

## Tech Stack

- **Backend:** ASP.NET Core Web API (.NET), Entity Framework Core, PostgreSQL, FluentValidation, BCrypt, JWT Bearer, MailKit
- **Frontend:** Angular (Standalone + Signals), TypeScript, Bootstrap 5.3

## How to Run Locally

### 1. Backend
```powershell
cd Backend

# Configure JWT SecretKey via user-secrets
dotnet user-secrets set "JwtSettings:SecretKey" "YourSuperSecretKeyAtLeast32CharactersLong!" --project .\TruckTrack.API\TruckTrack.API.csproj

# Apply migrations (including AddCustomerRole)
dotnet ef database update --project .\TruckTrack.Infra\TruckTrack.Infra.csproj --startup-project .\TruckTrack.API\TruckTrack.API.csproj

# Run the API
dotnet run --project .\TruckTrack.API\TruckTrack.API.csproj
```

### 2. Frontend
```powershell
cd Frontend/TruckTrack-06
npm install
ng serve
```
Open `http://localhost:4200` in your browser.

## Environment Variables (Do Not Commit Real Secrets)

Configure locally via `dotnet user-secrets` or `appsettings.Development.json`:
- `ConnectionStrings:DefaultConnection`
- `JwtSettings:SecretKey`, `JwtSettings:Issuer`, `JwtSettings:Audience`, `JwtSettings:ExpiryMinutes`
- `EmailSettings:Host`, `EmailSettings:Port`, `EmailSettings:UserName`, `EmailSettings:Password`, `EmailSettings:FromEmail`, `EmailSettings:FromName`, `EmailSettings:ResetPasswordBaseUrl`

## Main Routes

### Frontend
- `/auth/register` — Customer Registration
- `/auth/login` — Sign In
- `/auth/forgot-password` — Request Password Reset
- `/auth/reset-password` — Reset Password
- `/auth/change-password` — Change Password (Protected)
- `/customer/services` — Customer Services (Protected)

### Backend Auth API
| Method | Endpoint | Access |
| --- | --- | --- |
| `POST` | `/api/auth/register` | Public |
| `POST` | `/api/auth/login` | Public |
| `POST` | `/api/auth/forgot-password` | Public |
| `POST` | `/api/auth/reset-password` | Public |
| `POST` | `/api/auth/change-password` | Bearer JWT |

### GitHub Link
  https://github.com/haneenTawalbeh/assignment.git