# LawnLogic — NOAA-powered landscaping management

LawnLogic is a **C# / ASP.NET Core MVC** LawnLogic is a landscaping business management application built using C# and ASP.NET Core MVC. The application allows users to add, view, edit, delete, and search customer information and landscaping jobs. It also integrates real-time NOAA National Weather Service data to display weather forecasts, temperatures, rain chances, and weather alerts.

## Requirements

- Windows, macOS, or Linux with the **.NET 10 SDK** (same target as the supplied BooksMVC example)
- **VS Code**, preferably with the Microsoft **C# Dev Kit** extension
- Internet access for initial NuGet package restore and for **live NOAA forecasts**

A separate SQL Server instance is **not required**. Data is saved locally in SQLite.

## Run in Visual Studio / VS Code

1. Extract `LawnLogic_Project.zip` to your computer.
2. Open **VS Code → File → Open Folder... → LawnLogic** (the folder containing `LawnLogic.csproj`).
3. Open **Terminal → New Terminal**.
4. Run:

   ```bash
   dotnet restore
   dotnet run
   ```
5. In a browser, open **http://localhost:5190** (or the URL reported in the terminal).
6. To stop the application, press **Ctrl+C** in the terminal.

If port 5190 is already in use, start with `dotnet run --urls http://localhost:5200` and browse to that address.

The first run creates `App_Data/lawnlogic.db` and inserts **two explicitly fictional customers and three demo jobs**. You can update or remove them. Changes persist across restarts. To reset *all* sample/user data, stop the app and delete `App_Data/lawnlogic.db`; it will be recreated on the next run.

## How to demonstrate the assignment requirements

| Requirement | Where to test |
| --- | --- |
| **Create** | Customers → Add customer; Jobs → Schedule job |
| **Read** | Customer listing/details; Job listing/details |
| **Update** | Edit on either customer or job page |
| **Delete** | Delete confirmation pages for customers and jobs |
| **Search** | Customer search by name/city/email/phone; job search by service/customer/city and status |
| **NOAA integration** | NOAA Weather menu → coordinate-based forecast, rain chance, wind, temperature and alerts |
| **Entrepreneurship** | Weather planner → “Recommended services & actions” suggests drainage, irrigation, or mowing windows |

### Weather-based walk-through

1. Choose **NOAA Weather** in the menu.
2. The starting location is **Okeechobee, FL** at latitude `27.2439`, longitude `-80.8298`.
3. Click **Get forecast** to retrieve live NOAA / NWS data. Review the **Good / Caution / High** risk labels in the forecast table and the business suggestions below the forecast.
4. Go to **Customers**, open **Sample Customer B**, and click **Check NOAA forecast** to retrieve the Orlando forecast instead.
5. Create a new landscaping customer and a mowing job; edit the job from `Scheduled` to `Completed`, search for it, and test the delete workflow.

### NOAA data used

- [`https://api.weather.gov/points/{lat},{lon}`](https://www.weather.gov/documentation/services-web-api) — maps a U.S. latitude/longitude to its NWS forecast endpoint.
- The `properties.forecast` endpoint returned by `/points` — supplies official forecast periods with temperatures, wind, precipitation probabilities where available, and conditions.
- `https://api.weather.gov/alerts/active?point={lat},{lon}` — supplies active NWS warnings, watches, and advisories for that point.

No NOAA API key is required. A recognizable **User-Agent** is required: in `Program.cs`, replace `student@example.com` with your own contact if deploying this beyond a classroom demo. NOAA is a public internet service; it can be temporarily unavailable or return errors for locations outside its forecast coverage. LawnLogic **shows a failure message rather than inventing weather readings**. To avoid unnecessary API calls, responses are cached in memory for 15 minutes.

### Business-logic assumptions

The interface intentionally follows the simple white Bootstrap navigation, tables, and forms of the supplied BooksMVC example. The app applies **transparent rules** to NOAA forecast information. It flags a high concern when thunderstorms, hail, very strong winds, snow/ice or precipitation probability at least 60% appear. It flags caution for an elevated rain chance, hot weather or stronger winds. These are illustrative thresholds for this student app, **not NOAA-issued work-safety classifications**. A forecast may omit rain probability, and different lawn-care services may require special restrictions. No jobs are automatically cancelled. The operator makes the final scheduling decision.

Proposed offers include post-rain drainage checks, irrigation consultations during hot weather, and mowing/mulching during forecast-favorable periods. These recommendations are rules, **not actual demand predictions or confirmed sales**.

### Architecture

```
LawnLogic/
├── Controllers/       Home, Customers, Jobs, Weather
├── Models/            Customer, LandscapingJob, WeatherReport, Dashboard
├── Data/              EF Core SQLite context and fictional demo seed data
├── Services/          NOAA forecast/alerts service and recommendation logic
├── Views/             Razor pages for dashboard, CRUD, search, forecasts
├── wwwroot/css/       Dashboard styles
├── .vscode/           Build/run tasks
├── Program.cs         Dependency injection, database setup, routing
└── appsettings.json   Local database connection
```

### Notes / known limitations

- Requires .NET 10 and a first-time NuGet restore.
- The C# project was **structurally inspected but could not be compiled in the artifact-generation environment** because the .NET SDK was unavailable there. Run `dotnet build` in VS Code before submitting and share any compiler error to troubleshoot.
- Uses SQLite `EnsureCreated` rather than migrations to simplify setup. For a real deployed app, use migrations and user authentication.
- Stores contact details locally with no login. Use **fictional data** for the class demonstration; do not expose real customer information on a public server.
- Users enter location coordinates rather than rely on a geocoding service; forecasts are only available where NOAA/NWS supports the chosen point.
- No real payments, automated staffing decisions, SMS notifications, or sales transactions.

## Included report

`LawnLogic_NOAA_Assignment_Report.docx` is the required short Word document describing NOAA datasets, cloud/service tools, observations and entrepreneurial opportunities.

## Official references

- [National Weather Service: API Web Service](https://www.weather.gov/documentation/services-web-api)
- [National Weather Service: Alerts Web Service](https://www.weather.gov/documentation/services-web-alerts)
