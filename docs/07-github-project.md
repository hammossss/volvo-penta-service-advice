# 07 – GitHub Project

Detta dokument är underlaget för den riktiga [GitHub Project-tavlan](https://github.com/users/hammossss/projects/1).

GitHub reserverar fältnamnet `Type` i den här typen av användarägt Project. Det synliga custom-fältet heter därför `Type (custom)` och innehåller exakt de typer som uppgiften kräver.

## Fält

| Fält | Värden |
|---|---|
| Status | Backlog, Ready, In progress, In review, Done |
| Priority | Must, Should, Could, Won't |
| Size | XS, S, M, L, XL |
| Type (custom) | Epic, Story, Missbruksberättelse, Task, Design, Docs, Bug |
| Role | Analytiker, Återförsäljarchef, Tekniker, Alla |
| Iteration | Del A – v49, Del B – v50 |

## Milestones

- **Del A – Förstå kunden:** 6 december 2026.
- **Del B – Bygg och leverera:** 13 december 2026.

## Epics

1. Epic 1 – Skapa och fördela serviceråd.
2. Epic 2 – Utföra och rapportera arbetet.
3. Epic 3 – Följa upp och förbättra.

## Stories och fält

| Issue | Epic | Priority | Size | Role | Iteration | Etiketter |
|---|---|---|---|---|---|---|
| US-1.1 Skapa serviceråd | Epic 1 | Must | M | Analytiker | Del B – v50 | story, backend, frontend |
| US-1.2 Skicka automatiskt till rätt återförsäljare | Epic 1 | Must | S | Analytiker | Del B – v50 | story, backend |
| US-1.3 Se inkommande råd | Epic 1 | Must | M | Återförsäljarchef | Del B – v50 | story, frontend, backend |
| US-1.4 Tilldela tekniker | Epic 1 | Must | M | Återförsäljarchef | Del B – v50 | story, frontend, backend |
| US-1.5 Skicka tillbaka felriktat råd | Epic 1 | Must | S | Återförsäljarchef | Del B – v50 | story, frontend, backend |
| US-1.6 Återkalla otilldelat råd | Epic 1 | Must | S | Analytiker | Del B – v50 | story, frontend, backend |
| US-2.1 Se egna uppdrag | Epic 2 | Must | M | Tekniker | Del B – v50 | story, frontend, backend |
| US-2.2 Se återförsäljarens öppna råd | Epic 2 | Should | S | Tekniker | Del B – v50 | story, frontend, backend |
| US-2.3 Lämna återkoppling | Epic 2 | Must | M | Tekniker | Del B – v50 | story, frontend, backend |
| US-2.4 Inget fel hittades | Epic 2 | Must | S | Tekniker | Del B – v50 | story, backend |
| US-3.1 Se återkoppling | Epic 3 | Must | M | Analytiker | Del B – v50 | story, frontend, backend |
| US-3.2 Avsluta granskat råd | Epic 3 | Must | S | Analytiker | Del B – v50 | story, backend |
| US-3.3 Filtrera råd | Epic 3 | Should | M | Alla | Del B – v50 | story, frontend |
| US-3.4 Se försenade råd | Epic 3 | Must | S | Alla | Del B – v50 | story, frontend, backend |
| MB-1 Blockera annan återförsäljare | Epic 1 | Must | M | Alla | Del B – v50 | security, backend |
| MB-2 Blockera annan teknikers uppdrag | Epic 2 | Must | M | Tekniker | Del B – v50 | security, backend |
| MB-3 Blockera anonym användare | Epic 1 | Must | S | Alla | Del B – v50 | security, backend |

## Del A-issues

Skapa även följande issues i iterationen **Del A – v49**:

- Docs: Beskriv företag, personas och scope.
- Docs: Samla kundfrågor och svar.
- Use-case: Skapa diagram och fyra use cases.
- Docs: Skriv user stories och missbruksberättelser.
- Design: Skapa sex wireframes.
- Design: Skapa klickbar prototyp.
- Docs: Skapa teknisk plan och behörighetsmatris.
- Docs: Uppdatera README och AI-logg.
- Task: Skapa Project-fält, milestones och vyer.
- Task: Ta skärmbilder av Project-vyerna.

## Innehåll i varje story-issue

```text
Som [roll] vill jag [mål] så att [nytta].

Acceptanskriterier
- [ ] Givet ... När ... Så ...

Use case
- Länk till docs/03-use-cases.md#...
```

Varje story kopplas som sub-issue till rätt epic och får värden i samtliga Project-fält.

## Etiketter

`story`, `security`, `use-case`, `design`, `docs`, `bug`, `frontend`, `backend`, `infra`

## Fyra Project-vyer

1. **Board:** grupperad efter Status.
2. **Tabell per epic:** grupperad per epic med Priority, Size, Role och Iteration.
3. **Roadmap:** använder start och slut från Iteration.
4. **Must:** filtrerad på Priority = Must och sorterad per epic.

## Automatiseringar

- **Item added to project** är aktiverad och sätter nya objekt till Backlog.
- **Pull request merged** är aktiverad och sätter kopplat objekt till Done.

## Arbetsflöde i Del B

En branch och en pull request används per story. Pull requesten innehåller exempelvis `Closes #12` så att rätt issue stängs automatiskt.

