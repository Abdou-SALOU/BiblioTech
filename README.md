# BiblioTech

Application web de gestion de bibliothèque construite avec ASP.NET Core MVC et Entity Framework Core.

## Fonctionnalités

- Gestion du catalogue, des auteurs, des genres et des membres.
- Suivi des emprunts, retours et demandes.
- Authentification par cookie avec rôles.
- Persistance SQLite locale par défaut ou SQL Server/Azure SQL via configuration.

## Démarrage local

```bash
dotnet restore Gestion_Bibliotheque/Gestion_Bibliotheque.csproj
dotnet run --project Gestion_Bibliotheque/Gestion_Bibliotheque.csproj
```

Sans chaîne de connexion, l'application utilise SQLite localement. Pour SQL Server ou Azure SQL, définissez `ConnectionStrings__DefaultConnection` dans vos variables d'environnement ou dans un fichier local non versionné `Gestion_Bibliotheque/appsettings.Local.json`.

Ne versionnez jamais de mots de passe, chaînes de connexion ou paramètres de publication.
