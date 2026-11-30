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
| SA-102  Oljetryck   Medel Slutfört                |
| SA-103  Temperatur Låg   Nytt                     |
+--------------------------------------------------+
```

## Vy 3 – Skapa serviceråd

```text
+--------------------------------------------------+
| Nytt serviceråd                                  |
| Motor-id*       [____________]                    |
| Rubrik*         [________________________]        |
| Beskrivning*    [________________________]        |
|                 [________________________]        |
| Prioritet*      [Medel v]                         |
| Återförsäljare* [Välj v]                          |
|             [Avbryt] [Skicka råd]                 |
+--------------------------------------------------+
```

## Vy 4 – Återförsäljarens inkommande råd

```text
+--------------------------------------------------+
| Inkommande råd                                   |
|--------------------------------------------------|
| SA-101  Kylvätska  Hög  Nytt                     |
| Tilldela tekniker: [Amir v] [Tilldela]            |
|--------------------------------------------------|
| SA-103  Temperatur Låg  Tilldelat till Sara      |
+--------------------------------------------------+
```

## Vy 5 – Teknikerns uppdrag och återkoppling

```text
+--------------------------------------------------+
| SA-101 – Kontrollera kylvätska                    |
| Motor: DEMO-1001   Prioritet: Hög                |
| [ Starta arbete ]                                 |
|--------------------------------------------------|
| Vad kontrollerades? [________________________]    |
| Vad hittades?       [________________________]    |
| Resultat: [Fel hittat v]                          |
|                         [Slutför och skicka]       |
+--------------------------------------------------+
```

## Vy 6 – Analytikerns granskning

```text
+--------------------------------------------------+
| SA-101 – Återkoppling                             |
| Tekniker: Amir                                    |
| Kontrollerat: Kylvätskenivå och slangar           |
| Resultat: Låg nivå hittades                       |
| Kommentar: Vätska fylldes på                      |
| [Behöver mer information] [Markera granskad]       |
+--------------------------------------------------+
```

## Huvudflöden

- **Analytiker:** Logga in → översikt → skapa råd → skicka → öppna slutfört råd → granska.
- **Återförsäljarchef:** Logga in → inkommande råd → tilldela tekniker.
- **Tekniker:** Logga in → mina uppdrag → starta → lämna återkoppling → slutför.

