# HOG Network

This is an ASP.NET Core Razor Pages website for HOG Network.

## Features
- Data plan management with discount price, validity, speeds, devices, and payment links.
- Admin-managed vouchers and controller sync points for Omada/TP-Link-style voucher generation.
- Admin notifications and site settings, including site name, logo, and Wi-Fi redirect link.
- OAuth2 authentication via Google and built-in admin account support.
- Paystack payment integration stubs for initialization and transaction sync.

## Setup
1. Install .NET SDK 8.0 or later.
2. Open the `HOGNetwork` folder.
3. Run `dotnet restore`.
4. Run `dotnet ef database update` to create the SQLite database.
5. Start the app with `dotnet run`.

## Default admin credentials
- Email: `admin@hognetwork.com`
- Password: `Admin@123`

## Notes
- The current controller integration is configured for a generic Omada-style API endpoint. Update `appsettings.json` values under `OmAndaController` and adjust controller endpoints in `Services/OmAndaControllerClient.cs` for the exact controller API protocol.
- Paystack API keys and callback URL should be configured in `appsettings.json` and in the admin payment page.
