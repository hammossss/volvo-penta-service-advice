# 06 – Teknisk plan

Planen är avsiktligt enkel. Ingen programkod skrivs i Del A.

## Arkitektur

```mermaid
flowchart LR
    U[React-klient] -->|HTTPS + JWT| A[.NET 10 Web API]
    A --> S[Applikationslager]
    S --> D[EF Core]
    D --> DB[(SQL-databas)]
```

- **Frontend:** React med separata vyer för rollerna.
- **Backend:** .NET 10 Web API med controllers, service-lager och DTO:er.
- **Databas:** EF Core och en relationsdatabas.
- **Inloggning:** Hashade lösenord och JWT.
- **Behörighet:** Roller och kontroll av återförsäljar-id och tekniker-id i API:t.

## Domänmodell

```mermaid
erDiagram
    DEALER ||--o{ USER : har
    DEALER ||--o{ SERVICE_ADVICE : tar_emot
    USER ||--o{ SERVICE_ADVICE : skapar
    USER ||--o{ SERVICE_ADVICE : tilldelas
    SERVICE_ADVICE ||--o| FEEDBACK : far

    DEALER {
      int Id
      string Name
    }
    USER {
      int Id
      string Name
      string Email
      string PasswordHash
      string Role
      int DealerId
    }
    SERVICE_ADVICE {
      int Id
      string EngineDemoId
      string Title
      string Description
      string Priority
      string Status
      int DealerId
      int AssignedTechnicianId
      datetime CreatedAt
    }
    FEEDBACK {
      int Id
      int ServiceAdviceId
      string Checked
      string Finding
      string ActionTaken
      bool AdviceWasCorrect
      datetime CompletedAt
    }
```

## Planerade API-endpoints

| Metod | Endpoint | Syfte | Roll |
|---|---|---|---|
| POST | `/api/auth/login` | Logga in | Alla |
| GET | `/api/service-advices` | Lista råd användaren får se | Inloggad |
| GET | `/api/service-advices/{id}` | Visa ett råd | Behörig användare |
| POST | `/api/service-advices` | Skapa råd | Analytiker |
| PUT | `/api/service-advices/{id}/assign` | Tilldela tekniker | Återförsäljarchef |
| PUT | `/api/service-advices/{id}/start` | Starta uppdrag | Tilldelad tekniker |
| POST | `/api/service-advices/{id}/feedback` | Lämna återkoppling | Tilldelad tekniker |
| PUT | `/api/service-advices/{id}/review` | Markera granskad | Analytiker |
| GET | `/api/dealers/{id}/technicians` | Lista tekniker hos rätt återförsäljare | Återförsäljarchef |

## Behörighetsmatris

| Funktion/data | Analytiker | Återförsäljarchef | Tekniker |
|---|---|---|---|
| Skapa serviceråd | Ja | Nej | Nej |
| Se råd | Alla råd som analytikern arbetar med | Endast egna återförsäljarens råd | Endast egna tilldelade råd |
| Tilldela tekniker | Nej | Ja, inom egen återförsäljare | Nej |
| Ändra arbetsstatus | Nej | Nej | Ja, endast eget uppdrag |
| Lämna återkoppling | Nej | Nej | Ja, endast eget uppdrag |
| Läsa återkoppling | Ja | Ja, för egen återförsäljare | Ja, för eget uppdrag |
| Markera granskad | Ja | Nej | Nej |

## Dataavgränsning

- Återförsäljarens användare filtreras alltid på sitt `DealerId` i backend.
- Teknikern filtreras dessutom på `AssignedTechnicianId`.
- Ett id i webbadressen räcker aldrig som behörighet.
- Obehörig åtkomst ger 401, 403 eller 404 utan att känslig data visas.
- Endast påhittad testdata används.

## Två mätvärden

1. **Andel serviceråd med återkoppling inom 48 timmar.** Målet är minst 80 procent i testscenariot.
2. **Median tid från skickat råd till slutförd återkoppling.** Målet är under 48 timmar i testscenariot.

## Enkel testplan för Del B

- Enhetstesta validering, statusbyten och behörighetsregler.
- Integrationstesta inloggning, de viktigaste endpointsen och alla tre missbruksberättelser.
- Testa huvudflödet med en analytiker, en chef och två tekniker hos två olika återförsäljare.

