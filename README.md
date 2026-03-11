## StockMarketAgent – Fundamental & Teknisk Analys

Detta projekt är endast ett analysverktyg och ska inte ses som finansiell rådgivning eller köprekommendationer. All användning sker på egen risk.

## Bakgrund
Jag märkte att folk i olika aktieforum ofta skriver att ett bolag är "Skitbra bolag… Läs på och köp!".
Istället för att bara rygga andras köp byggde jag ett eget verktyg för att analysera aktier baserat på bolagets rapporter, nyckeltal och trender och på så sätt spara tid.

Syftet är att snabbt kunna få en egen datadriven bild av ett bolag istället för att följa hype i forum.

## Funktioner
Projektet körs med WinForms och följer Clean Architecture så mycket som möjligt.
All data hämtas från Börsdata.se och används för att beräkna fundamental analys och teknisk analys.
Det krävs ett medlemskap hos Börsdata för att få tillgång till en API-nyckel.

Projektet kan även generera en PDF-fil baserad på valt bolag med både Fundamental analys och Teknisk analys. Tanken med PDF-filen är att man kan skicka den vidare till valfri AI och be om ytterligare analys eller råd.

Alla beräkningsmodeller är inspirerade av kända investerare och etablerade analysmetoder.

Syftet är inte att kopiera en exakt strategi, utan att kombinera flera idéer för att snabbt kunna göra en screening och analys.

## Teknik

Projektet är utvecklat med hjälp av Claude Opus 4.6 och GPT Codex 5.3 via Copilot som stöd i utvecklingen. Logiken och strukturen i analysen är dock designad och testad i projektet.
Genererade .md-filer med tydliga principer finns i projektet för att hjälpa AI-assistenter att hålla sig till rätt arkitektur när ny kod utvecklas.

## Kom igång

Skapa ett konto hos https://borsdata.se

En API-nyckel (apikey) från Börsdata

Lägg in API-nyckeln i endpoints.json i projektet.

Detta projekt är ett experiment i att kombinera API-data, kvantitativ analys och AI-assisterad utveckling.

## Samples

<img width="2548" height="1394" alt="image" src="https://github.com/user-attachments/assets/d51ea178-3b3a-4af3-af16-90bc4b1c72ab" /><img width="2515" height="1369" alt="image" src="https://github.com/user-attachments/assets/ef7dc2c3-9bf4-452b-94a4-155145145c85" />
<img width="2554" height="1389" alt="image" src="https://github.com/user-attachments/assets/37fb7b05-15a4-4449-b1cc-3e5e38e1cce5" />

