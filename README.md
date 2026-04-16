# News CMS MVC

ASP.NET Core MVC starter project for a news and article CMS with JWT-based privileges and two editorial roles:

- `Admin`: manage writers, review pending articles, publish or archive content
- `Writer`: create and edit their own stories, then submit them for review

## Demo Accounts

- `admin / Admin@123`
- `writer / Writer@123`

## Run

```powershell
cd D:\Codex\NewsCmsMvc
dotnet restore
dotnet run
```

## Notes

- Authentication uses a JWT stored in the `cms_access_token` HTTP-only cookie
- Data is currently in-memory for easy demo and extension
- Replace the JWT secret in `appsettings.json` before using this outside local development
