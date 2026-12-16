# DIYPlatform

Full-stack platform for DIY (do-it-yourself) projects, built as a layered .NET solution.

## Architecture

- **DIYPlatform.WebAPI** — REST API layer exposing the platform endpoints.
- **DIYPlatform.BL** — business logic layer, keeping domain rules separate from the API and UI.
- **DIYPlatform.WebApp** — web front end consuming the API.
- **Database/Database.sql** — relational database schema for the platform data.

## Tech stack

- C# / .NET
- REST APIs
- SQL (relational database)

## What this project shows

- Layered architecture (API / business logic / presentation) in a single solution.
- Database design with a versioned SQL schema.
- Separation of concerns between data, business rules and user interface.

## Author

Francesca Mendoza — Computer Engineering student at Universidad Complutense de Madrid.
