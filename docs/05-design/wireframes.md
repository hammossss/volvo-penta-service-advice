# 05 – Enkla wireframes

Wireframes visar struktur och flöde, inte färdig grafisk design.

## Tidiga skisser

De första lågdetaljerade skisserna visar översikten, återförsäljarens försenade råd och teknikerns två listor.

![Tidiga skisser för tre roller](skisser/rollvyer.svg)

## Vy 1 – Logga in

```text
+--------------------------------------+
| Service Advice                       |
|--------------------------------------|
| E-post      [____________________]    |
| Lösenord    [____________________]    |
|                                      |
|              [ Logga in ]            |
+--------------------------------------+
```

## Vy 2 – Analytikerns översikt

```text
+--------------------------------------------------+
| Serviceråd                 [ + Skapa nytt ]       |
|--------------------------------------------------|
| Filter: [Status v] [Prioritet v]                  |
| SA-101  Kylvätska   Hög   Tilldelat               |
| SA-102  Oljetryck   Medel Rapporterat             |
| ! SA-103 Temperatur Hög  FÖRSENAT  [Återkalla]    |
+--------------------------------------------------+
```

## Vy 3 – Skapa serviceråd

```text
+--------------------------------------------------+
| Nytt serviceråd                                  |
| Motor*          [Serienummer v]                   |
| Typ*            [Kontroll v]                      |
| Beskrivning*    [________________________]        |
|                 [________________________]        |
| Prioritet*      [Medel v]                         |
| Förfallodatum   3 dagar (räknas från Hög)         |
| Återförsäljare  Demo Marinservice (automatisk)    |
|             [Avbryt] [Skicka råd]                 |
+--------------------------------------------------+
```

## Vy 4 – Återförsäljarens inkommande råd

```text
+--------------------------------------------------+
| Inkommande råd                                   |
|--------------------------------------------------|
| SA-101  Kylvätska  Hög  Skickat                  |
| [Skicka tillbaka] [Amir v] [Tilldela]             |
|--------------------------------------------------|
| Filter: [Status v] [Prioritet v]                  |
| ! SA-103 Temperatur Hög FÖRSENAT, Sara           |
+--------------------------------------------------+
```

## Vy 5 – Teknikerns lista med egna och öppna råd

```text
+--------------------------------------------------+
| Mina tilldelade råd                              |
| SA-101 Kylvätska  Hög  [Öppna och rapportera]    |
|--------------------------------------------------|
| Återförsäljarens öppna råd                       |
| SA-105 Filter     Medel  Inte tilldelat          |
| SA-106 Tomgång    Låg    Tilldelat till Sara     |
| (Jag kan läsa alla öppna men rapporterar bara    |
|  på mitt eget tilldelade råd.)                   |
+--------------------------------------------------+
```

## Vy 6 – Teknikerns återkoppling

```text
+--------------------------------------------------+
| SA-101 – Kontrollera kylvätska                    |
| Motor: DEMO-1001   Prioritet: Hög                |
|--------------------------------------------------|
| Utfall: [Fel bekräftat v]                         |
| Vad gjordes? [_______________________________]    |
| Tidsåtgång: [____] minuter                        |
|                         [Skicka rapport]           |
+--------------------------------------------------+
```

## Vy 7 – Analytikerns granskning

```text
+--------------------------------------------------+
| SA-101 – Återkoppling                             |
| Tekniker: Amir                                    |
| Utfall: Fel bekräftat                             |
| Vad gjordes: Kontroll och påfyllning              |
| Tidsåtgång: 30 minuter                            |
|                         [Avsluta råd]              |
+--------------------------------------------------+
```

## Huvudflöden

- **Analytiker:** Logga in → översikt → skapa råd → skicka → öppna rapporterat råd → avsluta.
- **Återförsäljarchef:** Logga in → inkommande råd → tilldela eller skicka tillbaka.
- **Tekniker:** Logga in → mina uppdrag → lämna återkoppling → skicka rapport.

