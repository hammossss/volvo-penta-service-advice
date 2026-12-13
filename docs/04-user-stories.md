# 04 – User stories

Prioritering följer MoSCoW: Must, Should, Could och Won't.

## Epic 1 – Skapa och fördela serviceråd

### US-1.1 – Skapa serviceråd (Must)

Som analytiker vill jag skapa ett serviceråd så att återförsäljaren vet vad som ska kontrolleras.

- **Givet** att jag är inloggad som analytiker
- **När** jag fyller i alla obligatoriska uppgifter och sparar
- **Så** skapas rådet med motor, typ, prioritet och beskrivning, systemet räknar förfallodatum och rådet får status Skickat

### US-1.2 – Skicka till rätt återförsäljare (Must)

Som analytiker vill jag att motorn styr mottagande återförsäljare så att rådet hamnar rätt.

- **Givet** att ett råd är färdigt
- **När** jag väljer motor och skickar
- **Så** går rådet automatiskt till motorns återförsäljare

### US-1.3 – Se inkommande råd (Must)

Som återförsäljarchef vill jag se nya råd till min återförsäljare så att inget glöms bort.

- **Givet** att ett råd har skickats till min återförsäljare
- **När** jag öppnar sidan Inkommande råd
- **Så** visas rådet med prioritet, förfallodatum och status

### US-1.4 – Tilldela tekniker (Must)

Som återförsäljarchef vill jag tilldela ett råd till en tekniker så att ansvaret blir tydligt.

- **Givet** att rådet tillhör min återförsäljare
- **När** jag väljer eller byter tekniker och bekräftar
- **Så** får rådet status Tilldelat och teknikern ser det

### US-1.5 – Skicka tillbaka felriktat råd (Must)

Som återförsäljarchef vill jag skicka tillbaka ett felriktat råd med en kommentar så att analytikern kan rätta det.

- **Givet** att rådet tillhör min återförsäljare och inte är rapporterat eller avslutat
- **När** jag skriver en kommentar och väljer Skicka tillbaka
- **Så** tas eventuell tilldelning bort, rådet får status Skickat och kommentaren visas för analytikern

### US-1.6 – Återkalla otilldelat råd (Must)

Som analytiker vill jag återkalla ett råd som ännu inte är tilldelat så att ett felaktigt råd inte utförs.

- **Givet** att rådet har status Skickat och saknar tilldelad tekniker
- **När** jag väljer Återkalla råd
- **Så** får rådet status Återkallat och kan inte längre tilldelas

## Epic 2 – Utföra och rapportera arbetet

### US-2.1 – Se egna uppdrag (Must)

Som tekniker vill jag se mina tilldelade uppdrag så att jag vet vad jag ska göra.

- **Givet** att ett råd är tilldelat till mig
- **När** jag öppnar Mina uppdrag
- **Så** visas rådet i min lista

### US-2.2 – Se återförsäljarens öppna råd (Should)

Som tekniker vill jag se min återförsäljares öppna råd så att jag känner till pågående arbete.

- **Givet** att jag tillhör en återförsäljare
- **När** jag öppnar listan med öppna råd
- **Så** ser jag återförsäljarens öppna råd men kan bara rapportera på mina egna

### US-2.3 – Lämna återkoppling (Must)

Som tekniker vill jag rapportera vad jag kontrollerade och hittade så att analytikern kan bedöma rådet.

- **Givet** att jag har utfört kontrollen
- **När** jag väljer utfall, beskriver vad som gjordes och anger tidsåtgång
- **Så** sparas återkopplingen, status blir Rapporterat och den blir synlig för analytikern

### US-2.4 – Rapportera att inget fel hittades (Must)

Som tekniker vill jag kunna rapportera att inget fel hittades så att även negativa resultat tas tillvara.

- **Givet** att kontrollen är utförd
- **När** jag väljer Inget fel hittades och skriver en kommentar
- **Så** kan uppdraget slutföras med detta resultat

## Epic 3 – Följa upp och förbättra

### US-3.1 – Se återkoppling (Must)

Som analytiker vill jag se teknikerns återkoppling så att jag vet vad som hände.

- **Givet** att teknikern har slutfört uppdraget
- **När** jag öppnar servicerådet
- **Så** visas resultat, kommentar och tidpunkt

### US-3.2 – Avsluta granskat råd (Must)

Som analytiker vill jag avsluta ett rapporterat råd efter granskning så att flödet blir färdigt.

- **Givet** att ett slutfört råd har återkoppling
- **När** jag väljer Avsluta råd
- **Så** ändras status till Avslutat

### US-3.3 – Filtrera råd (Should)

Som användare vill jag filtrera råd på status och prioritet så att jag snabbt hittar rätt ärenden.

- **Givet** att det finns flera råd
- **När** jag väljer status eller prioritet
- **Så** visas endast råd som passar filtret

### US-3.4 – Se försenade råd (Must)

Som analytiker eller återförsäljarchef vill jag se försenade råd så att jag kan följa upp dem.

- **Givet** att förfallodatumet har passerat och rådet saknar utfall
- **När** jag öppnar översikten
- **Så** markeras rådet som försenat

Spårning: [UC-5](03-use-cases.md#uc-5-följa-upp-försenade-råd) och [GitHub issue #15](https://github.com/hammossss/volvo-penta-service-advice/issues/15).

## Missbruksberättelser

### MB-1 – Läsa en annan återförsäljares data

Som obehörig återförsäljare vill jag öppna en annan återförsäljares råd.

- **Givet** att rådet tillhör en annan återförsäljare
- **När** jag försöker öppna dess adress eller API-id
- **Så** nekas åtkomsten med 403 eller 404 och ingen data visas

### MB-2 – Ändra en annan teknikers uppdrag

Som tekniker vill jag ändra ett uppdrag som inte är tilldelat till mig.

- **Givet** att uppdraget tillhör en annan tekniker
- **När** jag försöker ändra status eller återkoppling
- **Så** nekas ändringen och uppdraget förblir oförändrat

### MB-3 – Använda systemet utan inloggning

Som anonym användare vill jag läsa eller skapa serviceråd.

- **Givet** att jag inte är inloggad
- **När** jag anropar en skyddad sida eller endpoint
- **Så** får jag 401 och ingen information lämnas ut

## Won't i första versionen

- Koppla systemet till riktiga motorer eller sensorer.
- Använda riktiga kunder eller serienummer.
- Låta AI skapa diagnoser automatiskt.
- Skicka mejl, notiser eller automatiska påminnelser.

