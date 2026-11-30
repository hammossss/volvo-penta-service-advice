# 04 – User stories

Prioritering följer MoSCoW: Must, Should, Could och Won't.

## Epic 1 – Skapa och fördela serviceråd

### US-1.1 – Skapa serviceråd (Must)

Som analytiker vill jag skapa ett serviceråd så att återförsäljaren vet vad som ska kontrolleras.

- **Givet** att jag är inloggad som analytiker
- **När** jag fyller i alla obligatoriska uppgifter och sparar
- **Så** skapas servicerådet med status Nytt

### US-1.2 – Skicka till rätt återförsäljare (Must)

Som analytiker vill jag välja mottagande återförsäljare så att rådet hamnar rätt.

- **Givet** att ett råd är färdigt
- **När** jag väljer en återförsäljare och skickar
- **Så** kan endast den valda återförsäljaren se rådet

### US-1.3 – Se inkommande råd (Must)

Som återförsäljarchef vill jag se nya råd till min återförsäljare så att inget glöms bort.

- **Givet** att ett råd har skickats till min återförsäljare
- **När** jag öppnar sidan Inkommande råd
- **Så** visas rådet med prioritet och status

### US-1.4 – Tilldela tekniker (Must)

Som återförsäljarchef vill jag tilldela ett råd till en tekniker så att ansvaret blir tydligt.

- **Givet** att rådet tillhör min återförsäljare
- **När** jag väljer en tekniker och bekräftar
- **Så** får rådet status Tilldelat och teknikern ser det

## Epic 2 – Utföra och rapportera arbetet

### US-2.1 – Se egna uppdrag (Must)

Som tekniker vill jag se mina tilldelade uppdrag så att jag vet vad jag ska göra.

- **Givet** att ett råd är tilldelat till mig
- **När** jag öppnar Mina uppdrag
- **Så** visas rådet i min lista

### US-2.2 – Starta uppdrag (Should)

Som tekniker vill jag markera ett uppdrag som påbörjat så att chefen ser att arbetet har startat.

- **Givet** att rådet är tilldelat till mig
- **När** jag väljer Starta arbete
- **Så** ändras status till Påbörjat

### US-2.3 – Lämna återkoppling (Must)

Som tekniker vill jag rapportera vad jag kontrollerade och hittade så att analytikern kan bedöma rådet.

- **Givet** att jag har utfört kontrollen
- **När** jag fyller i resultatet och slutför
- **Så** sparas återkopplingen och blir synlig för analytikern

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

### US-3.2 – Markera återkoppling som granskad (Should)

Som analytiker vill jag markera återkoppling som granskad så att teamet vet att den har lästs.

- **Givet** att ett slutfört råd har återkoppling
- **När** jag väljer Markera som granskad
- **Så** sparas statusen Granskad

### US-3.3 – Filtrera råd (Should)

Som användare vill jag filtrera råd på status och prioritet så att jag snabbt hittar rätt ärenden.

- **Givet** att det finns flera råd
- **När** jag väljer status eller prioritet
- **Så** visas endast råd som passar filtret

### US-3.4 – Se försenade råd (Could)

Som återförsäljarchef vill jag se vilka råd som väntat länge så att jag kan följa upp dem.

- **Givet** att ett råd inte har slutförts inom den överenskomna tiden
- **När** jag öppnar översikten
- **Så** markeras rådet som försenat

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

