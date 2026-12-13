# 02 – Kundfrågor

## Frågor till kunden

1. Vem skapar ett serviceråd?
2. Vilken information ska finnas i servicerådet?
3. Hur skickas rådet till rätt återförsäljare?
4. Vem väljer vilken tekniker som ska göra jobbet?
5. Vilka statusar ska ett ärende ha?
6. Vad ska teknikern skriva när arbetet är klart?
7. Vad händer om teknikern inte hittar något fel?
8. Ska systemet skicka påminnelser?
9. Vad får de olika användarna se och ändra?
10. Hur vet vi att systemet har hjälpt kunden?

## Kundens svar och påverkan

Kundsvaren togs emot den 7 december 2026. De används för att justera krav, design och planen för Del B.

| Nr | Kundens svar | Vad svaret ändrade |
|---|---|---|
| 1 | Analytikern skapar råden. | Bekräftar att endast analytikern får skapa råd. |
| 2 | Motor (serienummer), typ (Kontroll, Byte, Justering), prioritet (Låg, Medel, Hög) och en beskrivning av vad som syns i motordatan. Förfallodatum följer prioriteten: Hög = 3 dagar, Medel = 14 dagar och Låg = högst 30 dagar. | Formulär och datamodell får dessa obligatoriska fält. Systemet räknar själv ut förfallodatumet från prioriteten. |
| 3 | Varje motor hör till exakt en återförsäljare och rådet går dit. Fel råd skickas tillbaka till analytikern med en kommentar. | Återförsäljaren väljs automatiskt via motorn och ett returflöde läggs till. |
| 4 | Återförsäljarchefen väljer tekniker och kan tilldela om rådet. | Tilldelning och omtilldelning ska stödjas. |
| 5 | Skickat → Tilldelat → Rapporterat → Avslutat. Ett råd är försenat om förfallodatumet passerat utan utfall. | Tidigare statusarna Nytt och Påbörjat tas bort. Försening beräknas från förfallodatumet. |
| 6 | Utfall (Fel bekräftat, Inget fel hittat, Kunde inte utföra), vad som gjordes och hur lång tid det tog. | Återrapporteringen får fasta utfall, åtgärdstext och tidsåtgång. |
| 7 | Teknikern rapporterar Inget fel hittat. Analytikern läser och avslutar. | Negativa resultat sparas och rådet avslutas av analytikern. |
| 8 | Inga mejl eller påminnelser i första versionen. Försenade råd ska synas tydligt. | Notiser ingår inte. Försenade råd markeras för analytiker och återförsäljarchef. |
| 9 | Analytikern ser allt och ändrar råd. Chefen ser sin återförsäljares motorer och råd och fördelar. Teknikern ser egna tilldelade råd och återförsäljarens öppna råd och rapporterar. | Behörighetsmatrisen uppdateras efter dessa regler. |
| 10 | I dag besvaras ungefär vart tredje råd. Målet är svar på nästan alla och att kunna se träffsäkerhet per typ av råd. | Mätvärden blir svarsfrekvens och andel bekräftade fel per rådtyp. |

## Förtydliganden från återkopplingen

- Förfallodatum skrivs inte in manuellt. Systemet räknar Hög som 3 dagar, Medel som 14 dagar och Låg som 30 dagar.
- Analytikern får återkalla ett råd så länge det fortfarande är otilldelat. Ett tilldelat råd måste först hanteras i det vanliga flödet.

## Antaganden före kundens svar

- Ett råd innehåller motor-id, rubrik, beskrivning och prioritet.
- Återförsäljarchefen väljer tekniker.
- Statusarna är Nytt, Tilldelat, Påbörjat och Slutfört.
- Teknikern beskriver utförd kontroll, fynd och om rådet stämde.
- Varje återförsäljare ser endast sin egen data.

De viktigaste ändringarna är att rådet får typ och ett automatiskt beräknat förfallodatum, att motorn styr återförsäljare, att ett otilldelat råd kan återkallas, att statusflödet förenklas och att teknikern rapporterar ett fast utfall samt tidsåtgång.

