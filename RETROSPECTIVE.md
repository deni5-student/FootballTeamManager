# Sprint Retrospective – FootballTeamManager ⚽

## 1. Hvad gik godt?
* **Lagdelt arkitektur (`Core`, `Tests`, `WPF`):** Ved at bygge og gennemteste hele forretningslogikken i `FootballTeam.Core` først (Iteration 1 og 2), kørte selve WPF-brugerfladen i Iteration 3 nærmest fejlfrit fra første forsøg, fordi reglerne for login, tilmelding og hold-låsning allerede var på plads.
* **Unit tests som konkret sikkerhedsnet:** Mine **13 xUnit-tests** beviste deres værdi i praksis – blandt andet da en ældre test fra `US-02` straks fangede, at antallet af kampe ændrede sig, da jeg tilføjede standardkampe i `US-05`.
* **Struktureret Scrum for One-flow:** Alle 6 User Stories er gennemført med sporbarhed fra Issue -> Feature-branch -> Grøn GitHub Actions CI-pipeline -> Self-Review med Definition of Done -> Done.

## 2. Hvad drillede undervejs, og hvad lærte jeg?
* **Automatisering med PowerShell (`setup-project.ps1`):** Det tog et par forsøg at få escaping af strenge (`@" ... "@`) og mappestrukturen på plads i mit opsætningsscript, så `FootballTeam.Core` lå i den rigtige undermappe, men nu har jeg en genbrugelig skabelon til fremtidige projekter.
* **CI-pipeline på tværs af OS og .NET-version:** Da GitHub Actions kører på Linux (`ubuntu-latest`), lærte jeg at målrette `dotnet test` specifikt mod testprojektet (`FootballTeam.Tests.csproj`), så WPF-projektet ikke blokerer Linux-buildet, samt at matche SDK-versionen (`.NET 11.0`) i workflow-filen.
* **XAML-fejlfinding:** Under opbygningen af WPF-vinduet løste jeg XAML-namespace- og dubletfejl i `TeamService`, og lærte at styre flere brugerroller (Træner vs. Spiller) i ét vindue via `Visibility.Collapsed` / `Visible`.

## 3. Næste skridt (Hvis projektet skulle videreudvikles)
* Tilføje vedvarende datalagring (f.eks. JSON-fil eller SQLite-database), så oprettede kampe og låste holdopstillinger huskes, når appen lukkes og åbnes igen.
* Udbygge med en funktion til at oprette nye spillere direkte fra Træner-skærmen.
