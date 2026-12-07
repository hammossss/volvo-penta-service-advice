# 05 – Enkla wireframes

Wireframes visar struktur och flöde, inte färdig grafisk design.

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
| SA-103  Temperatur Låg   Skickat                  |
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
| Förfallodatum*  [ÅÅÅÅ-MM-DD]                      |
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
| SA-103  Temperatur Låg  Tilldelat till Sara      |
+--------------------------------------------------+
```

## Vy 5 – Teknikerns uppdrag och återkoppling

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

## Vy 6 – Analytikerns granskning

```text
+--------------------------------------------------+
| SA-101 – Återkoppling                             |
| Tekniker: Amir                                    |
| Utfall: Fel bekräftat                             |
| Vad gjordes: Kontroll och påfyllning              |
| Tidsåtgång: 30 minuter                            |
| [Behöver mer information] [Avsluta råd]            |
+--------------------------------------------------+
```

## Huvudflöden

- **Analytiker:** Logga in → översikt → skapa råd → skicka → öppna rapporterat råd → avsluta.
- **Återförsäljarchef:** Logga in → inkommande råd → tilldela eller skicka tillbaka.
- **Tekniker:** Logga in → mina uppdrag → lämna återkoppling → skicka rapport.

