# Reflektion: Övning 5, MovieAPI med clean architecture

## Hur skiljer sig detta från tidigare övningar?

I Övning 3 låg allt i ett projekt: controllers pratade direkt med DbContext, och logik, mappning och felhantering låg blandat i controllerna. Nu är samma API uppdelat i sex projekt där varje lager har ett eget ansvar. Controllers vet inte att det finns en databas, och services vet inte att det finns HTTP. Felhanteringen har flyttat från `NotFound()` i varje controller till exceptions som fångas på ett ställe i en middleware.

Det är betydligt mer omfattande än tidigare övningar, och det är för mycket för att ha i huvudet på en gång. Men jag förstår varför varje del finns och hur de hänger ihop.

Jag har också fått öva otroligt mycket på GitHub, både i detta projekt och mitt eget vid sidan av. Tidigare har jag inte jobbat så mycket med branches merges och liknande.

## Vad är fördelarna med flerlagerarkitektur?

Lagren är separerade och pratar med varandra genom interface. Det ger tre fördelar som jag har sett i det här projektet:

- **Testbarhet.** I enhetstesterna ersätter jag databasen med en fejkad `IUnitOfWork`. Det går bara för att servicen beror på ett interface och inte på den riktiga databasen.
- **Utbytbarhet.** Vill vi byta databas räcker det att skriva nya repositories som implementerar samma interface. Services och controllers behöver inte röras.
- **En plats för varje sak.** Affärsreglerna finns i servicelagret och gränsvärdena i `BusinessRules`. När PATCH lades till i Del 7 kunde den återanvända samma regler som PUT.

Nackdelen nu är att det blir många filer och projekt för ett litet API. Arkitekturen passar bäst för större projekt som ska underhållas länge och där kanske flera personer jobbar samtidigt?

## Hur kan du använda detta i ett riktigt projekt?

Mönstret med Controller, Service och Repository används även i Spring Boot, som jag jobbat med tidigare, så det här är kunskap jag kan använda oavsett språk. I ett riktigt projekt skulle jag använda strukturen som grund från början, så att affärslogiken hamnar i servicelagret och kan testas utan databas. Det här projektet kan också fungera som en mall för nästa API.

I ett team gör uppdelningen att flera kan jobba i olika delar samtidigt, och testerna gör att man vågar ändra i koden utan att vara rädd för att något annat går sönder.
