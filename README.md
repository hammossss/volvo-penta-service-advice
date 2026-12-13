# Volvo Penta – Service Advice Portal

En enkel fullstacklösning där Volvo Pentas analytiker skickar serviceråd till en återförsäljare, återförsäljarchefen fördelar rådet och teknikern rapporterar vad verkstaden hittade. Analytikern kan sedan avsluta rådet och följa svarsfrekvens och träffsäkerhet.

## Del B – funktioner

- Säker inloggning med hashade lösenord och JWT.
- Tre roller: analytiker, återförsäljarchef och tekniker.
- Analytikern skapar råd och ser statistik.
- Förfallodatum räknas automatiskt från prioritet, och ett otilldelat råd kan återkallas.
- Återförsäljarchefen tilldelar eller skickar tillbaka råd med en kommentar.
- Teknikern rapporterar utfall, åtgärd och arbetstid.
- Flödet är `Skickat → Tilldelat → Rapporterat → Avslutat`.
- Försenade råd markeras tydligt.
- Varje återförsäljare ser endast sin egen data.
- API:t svarar med 401, 403 eller 404 när en obehörig användare försöker komma åt data.

## Testkonton

Alla konton använder lösenordet `Demo123!`.

| Roll | E-post |
|---|---|
| Analytiker | `analytiker@demo.se` |
| Återförsäljarchef | `chef@demo.se` |
| Tekniker | `tekniker@demo.se` |

Kontona är endast fake testdata. Inga riktiga personuppgifter eller produktionshemligheter finns i repot.

## Starta lokalt

Du behöver .NET 10 och Node.js.

1. Starta API:t:

   ```powershell
   dotnet run --project src/ServiceAdvice.Api
   ```

2. Öppna en ny terminal och starta React:

   ```powershell
   cd src/service-advice-web
   npm install
   npm run dev
   ```

3. Öppna `http://localhost:5173` och logga in med ett testkonto.

Databasen skapas automatiskt med EF Core-migrationer och fake testdata. Den lokala JWT-nyckeln i `launchSettings.json` är uttryckligen en ofarlig demo-nyckel. I drift anges en separat hemlig miljövariabel `Jwt__Key`.

## Tester

```powershell
dotnet test tests/ServiceAdvice.UnitTests/ServiceAdvice.UnitTests.csproj
dotnet test tests/ServiceAdvice.IntegrationTests/ServiceAdvice.IntegrationTests.csproj
```

Projektet innehåller 18 enhetstester och 9 integrationstester med `WebApplicationFactory`. GitHub Actions bygger backend och frontend och kör alla tester på varje pull request.

## Teknik och struktur

- Backend: .NET 10 Web API, controllers, tjänstelager, DTO:er och central felhantering.
- Databas: EF Core och SQLite med migrationer.
- Frontend: React och Vite med rollstyrda vyer, laddningstillstånd och felmeddelanden.
- Säkerhet: PBKDF2-hashade lösenord, JWT, roller och kontroll av återförsäljarens data i tjänstelagret.
- Drift: Docker-konfiguration och Render Blueprint.

```text
React → Controllers → Services → EF Core → SQLite
                 ↘ behörighet och datakontroll
```

## Länkar

- [GitHub Project](https://github.com/users/hammossss/projects/1)
- [Klickbar prototyp](docs/05-design/prototyp/start.md)
- [Driftsatt app](https://volvo-penta-service-advice.onrender.com)

## Del A-dokumentation

- [Företaget och avgränsningen](docs/01-foretaget.md)
- [Kundfrågor](docs/02-kundfragor.md)
- [Use cases](docs/03-use-cases.md)
- [User stories och missbruksberättelser](docs/04-user-stories.md)
- [Wireframes](docs/05-design/wireframes.md)
- [Teknisk plan](docs/06-teknisk-plan.md)
- [AI-logg](docs/ai-logg.md)

## Arbetsflöde

Arbetet planeras i GitHub Project. Varje user story har en issue, en egen branch och en pull request som stänger motsvarande issue. Versionen som lämnas in märks med taggen `v1.0`.
