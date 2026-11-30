# 03 – Use cases

## Diagram

```mermaid
flowchart LR
    A[Analytiker] --> UC1((Skapa och skicka serviceråd))
    C[Återförsäljarchef] --> UC2((Tilldela tekniker))
    T[Tekniker] --> UC3((Utföra kontroll och rapportera))
    A --> UC4((Granska återkoppling))
    UC1 --> UC2 --> UC3 --> UC4
```

## UC-1: Skapa och skicka serviceråd

- **Aktör:** Analytiker.
- **Förvillkor:** Analytikern är inloggad och återförsäljaren finns i systemet.
- **Huvudflöde:**
  1. Analytikern väljer Skapa serviceråd.
  2. Analytikern fyller i motor-id, rubrik, beskrivning och prioritet.
  3. Analytikern väljer återförsäljare.
  4. Systemet kontrollerar uppgifterna och sparar rådet som Nytt.
  5. Rådet blir synligt för vald återförsäljare.
- **Alternativt flöde:** Analytikern sparar ett utkast och skickar senare.
- **Felflöde:** Obligatorisk information saknas eller återförsäljaren finns inte. Systemet visar fel och skickar inte rådet.

## UC-2: Tilldela tekniker

- **Aktör:** Återförsäljarchef.
- **Förvillkor:** Chefen är inloggad och rådet tillhör chefens återförsäljare.
- **Huvudflöde:**
  1. Chefen öppnar listan med nya råd.
  2. Chefen öppnar ett råd.
  3. Chefen väljer en tekniker.
  4. Systemet sparar tilldelningen och ändrar status till Tilldelat.
  5. Teknikern ser uppdraget i sin lista.
- **Alternativt flöde:** Chefen byter tekniker innan arbetet har startat.
- **Felflöde:** Teknikern tillhör en annan återförsäljare. Systemet nekar tilldelningen.

## UC-3: Utföra kontroll och rapportera

- **Aktör:** Tekniker.
- **Förvillkor:** Teknikern är inloggad och har fått rådet tilldelat.
- **Huvudflöde:**
  1. Teknikern öppnar sitt uppdrag.
  2. Teknikern ändrar status till Påbörjat.
  3. Teknikern utför kontrollen.
  4. Teknikern skriver vad som kontrollerades och vad som hittades.
  5. Teknikern anger om servicerådet stämde och slutför uppdraget.
  6. Systemet visar återkopplingen för analytikern.
- **Alternativt flöde:** Teknikern hittar inget fel och väljer Inget fel hittades.
- **Felflöde:** Obligatorisk återkoppling saknas. Systemet låter inte teknikern slutföra uppdraget.

## UC-4: Granska återkoppling

- **Aktör:** Analytiker.
- **Förvillkor:** Teknikern har slutfört uppdraget.
- **Huvudflöde:**
  1. Analytikern öppnar listan med slutförda råd.
  2. Analytikern öppnar ett råd och läser teknikerns återkoppling.
  3. Analytikern markerar återkopplingen som granskad.
  4. Systemet sparar tidpunkten för granskningen.
- **Alternativt flöde:** Analytikern markerar att mer information behövs.
- **Felflöde:** Analytikern försöker öppna ett råd som rollen inte har tillgång till. Systemet nekar åtkomst.

