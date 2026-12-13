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
    DEALER ||--o{ ENGINE : ansvarar_for
    DEALER ||--o{ USER : har
    ENGINE ||--o{ SERVICE_ADVICE : far
    USER ||--o{ SERVICE_ADVICE : skapar
    USER ||--o{ SERVICE_ADVICE : tilldelas
    SERVICE_ADVICE ||--o| FEEDBACK : far

    DEALER {
      int Id
      string Name
    }
    ENGINE {
      int Id
      string SerialNumber
      string Segment
      int DealerId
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
      int EngineId
      int CreatedByUserId
      string AdviceType
      string Description
      string Priority
      string Status
      int AssignedTechnicianId
      datetime DueDate
      datetime CreatedAt
    }
    FEEDBACK {
      int Id
      int ServiceAdviceId
      string Outcome
      string ActionTaken
      int WorkMinutes
      datetime CompletedAt
    }
```

## Planerade API-endpoints

| Metod | Endpoint | Syfte | Roll |
|---|---|---|---|
| POST | `/api/auth/login` | Logga in | Alla |
| GET | `/api/service-advices` | Lista råd användaren får se | Inloggad |
| GET | `/api/service-advices/{id}` | Visa ett råd | Behörig användare |
| GET | `/api/reference/engines` | Lista motorer med serienummer, segment och återförsäljare | Inloggad, dataavgränsad |
| GET | `/api/reference/technicians` | Lista tekniker hos rätt återförsäljare | Återförsäljarchef |
| GET | `/api/stats` | Visa svarsfrekvens och träffsäkerhet per rådtyp | Analytiker |
| POST | `/api/service-advices` | Skapa råd | Analytiker |
| PUT | `/api/service-advices/{id}/assign` | Tilldela tekniker | Återförsäljarchef |
| PUT | `/api/service-advices/{id}/return` | Skicka tillbaka felriktat råd med kommentar | Återförsäljarchef |
| POST | `/api/service-advices/{id}/feedback` | Lämna återkoppling | Tilldelad tekniker |
| PUT | `/api/service-advices/{id}/close` | Avsluta rapporterat råd | Analytiker |
| PUT | `/api/service-advices/{id}/recall` | Återkalla ett otilldelat råd | Analytiker |

## Behörighetsmatris

| Funktion/data | Analytiker | Återförsäljarchef | Tekniker |
|---|---|---|---|
| Skapa serviceråd | Ja | Nej | Nej |
| Se råd | Alla råd | Endast egna återförsäljarens råd | Egna tilldelade råd och återförsäljarens öppna råd |
| Ändra råd | Ja | Nej | Nej |
| Tilldela tekniker | Nej | Ja, inom egen återförsäljare | Nej |
| Skicka tillbaka råd | Nej | Ja, inom egen återförsäljare och med kommentar | Nej |
| Återkalla råd | Ja, endast otilldelat råd | Nej | Nej |
| Lämna återkoppling | Nej | Nej | Ja, endast eget uppdrag |
| Läsa återkoppling | Ja | Ja, för egen återförsäljare | Ja, för eget uppdrag |
| Avsluta råd | Ja | Nej | Nej |

## Dataavgränsning

- Återförsäljarens användare filtreras alltid på sitt `DealerId` i backend.
- Teknikern får läsa öppna råd hos sin återförsäljare men får bara rapportera på råd där `AssignedTechnicianId` är användarens id.
- Ett id i webbadressen räcker aldrig som behörighet.
- Obehörig åtkomst ger 401, 403 eller 404 utan att känslig data visas.
- Endast påhittad testdata används.

## Två mätvärden

1. **Svarsfrekvens:** andel serviceråd som får ett rapporterat utfall. Nuläget är ungefär en tredjedel och målet är minst 90 procent i testscenariot.
2. **Träffsäkerhet per rådtyp:** andel råd med utfallet Fel bekräftat, uppdelat på Kontroll, Byte och Justering.

## Enkel testplan för Del B

- Enhetstesta validering, statusflödet Skickat → Tilldelat → Rapporterat → Avslutat, förseningsregeln och behörighetsregler.
- Integrationstesta inloggning, de viktigaste endpointsen och alla tre missbruksberättelser.
- Testa huvudflödet med en analytiker, en chef och två tekniker hos två olika återförsäljare.

