# Demo-manus Del B – högst 5 minuter

## 0:00–0:25 – problemet

"Volvo Pentas analytiker skickar råd utifrån motordata. Systemet gör det möjligt att fördela rådet till rätt tekniker och få tillbaka ett tydligt verkstadsutfall."

## 0:25–1:20 – analytiker

1. Logga in som `analytiker@demo.se`.
2. Visa statistiken och att ett försenat råd markeras.
3. Skapa ett råd för en motor med typ, prioritet, datum och beskrivning.
4. Förklara att systemet automatiskt skickar rådet till motorns återförsäljare.

## 1:20–2:20 – återförsäljarchef

1. Logga in som `chef@demo.se`.
2. Visa att chefen endast ser den egna återförsäljarens råd.
3. Tilldela det nya rådet till en tekniker.
4. Visa kort att chefen även kan tilldela om eller skicka tillbaka med kommentar.

## 2:20–3:20 – tekniker

1. Logga in som `tekniker@demo.se`.
2. Visa tilldelade råd och återförsäljarens öppna råd.
3. Rapportera ett utfall, vad som gjordes och arbetstid.

## 3:20–4:00 – avsluta flödet

1. Logga in som analytiker igen.
2. Visa rapporten från teknikern.
3. Avsluta rådet.
4. Peka på flödet: `Skickat → Tilldelat → Rapporterat → Avslutat`.

## 4:00–4:35 – nekat missbruksfall

Visa ett enda tydligt fall: en tekniker försöker rapportera ett råd som är tilldelat någon annan. Förklara att API:t nekar försöket med 403 eller döljer annan återförsäljares data med 404.

## 4:35–4:55 – teknik

"Lösningen använder React, .NET 10 Web API, EF Core och SQLite. Lösenorden är hashade, inloggningen använder JWT och projektet har 18 enhetstester, 9 integrationstester och GitHub Actions."

Avsluta videon före fem minuter.
