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
  2. Analytikern väljer motor och fyller i typ, prioritet, förfallodatum och beskrivning.
  3. Systemet hittar automatiskt motorns återförsäljare.
  4. Systemet kontrollerar uppgifterna och sparar rådet som Skickat.
  5. Rådet blir synligt för rätt återförsäljare.
- **Alternativt flöde:** Återförsäljarchefen skickar tillbaka ett felriktat råd med en kommentar.
- **Felflöde:** Obligatorisk information saknas eller motorn saknar återförsäljare. Systemet visar fel och skickar inte rådet.

## UC-2: Tilldela tekniker

- **Aktör:** Återförsäljarchef.
- **Förvillkor:** Chefen är inloggad och rådet tillhör chefens återförsäljare.
- **Huvudflöde:**
  1. Chefen öppnar listan med nya råd.
  2. Chefen öppnar ett råd.
  3. Chefen väljer en tekniker.
  4. Systemet sparar tilldelningen och ändrar status till Tilldelat.
  5. Teknikern ser uppdraget i sin lista.
- **Alternativt flöde:** Chefen tilldelar om rådet till en annan tekniker.
- **Felflöde:** Teknikern tillhör en annan återförsäljare. Systemet nekar tilldelningen.

## UC-3: Utföra kontroll och rapportera

- **Aktör:** Tekniker.
- **Förvillkor:** Teknikern är inloggad och har fått rådet tilldelat.
- **Huvudflöde:**
  1. Teknikern öppnar sitt uppdrag.
  2. Teknikern utför arbetet.
  3. Teknikern väljer utfall: Fel bekräftat, Inget fel hittat eller Kunde inte utföra.
  4. Teknikern beskriver vad som gjordes och anger tidsåtgång.
  5. Teknikern skickar rapporten och status ändras till Rapporterat.
  6. Systemet visar återkopplingen för analytikern.
- **Alternativt flöde:** Teknikern hittar inget fel och väljer Inget fel hittades.
- **Felflöde:** Obligatorisk återkoppling saknas. Systemet låter inte teknikern slutföra uppdraget.

## UC-4: Granska återkoppling

- **Aktör:** Analytiker.
- **Förvillkor:** Teknikern har slutfört uppdraget.
- **Huvudflöde:**
  1. Analytikern öppnar listan med rapporterade råd.
  2. Analytikern öppnar ett råd och läser teknikerns återkoppling.
  3. Analytikern avslutar rådet.
  4. Systemet ändrar status till Avslutat och sparar tidpunkten.
- **Alternativt flöde:** Analytikern markerar att mer information behövs.
- **Felflöde:** Analytikern försöker öppna ett råd som rollen inte har tillgång till. Systemet nekar åtkomst.

