# FootballTeamManager ⚽

En C# WPF desktop-applikation til håndtering af fodboldkampe, spiller-tilmeldinger og låst holdopstilling (*Locked In*), bygget med lagdelt arkitektur (**Core**, **Tests**, **WPF**), **xUnit** og en **GitHub Actions CI-pipeline**.

Projektet er udviklet efter **Scrum for One**-metoden over 3 iterationer med fuld sporbarhed mellem GitHub Issues, Kanban Board, feature-branches, automatiserede tests og Pull Request Self-Reviews.

---

## Funktioner

* **Rollebaseret Login (`US-01`):** Understøtter både **Træner** (`john` / `1234`) og **Spillere** (`jane`, `bob`, `lucas`, `emma` / `1234`).
* **Kampadministration (`US-02` & `US-06`):** Træneren kan oprette nye kampe med modstander og kampdato.
* **Til- og framelding (`US-03` & `US-05`):** Spillere kan melde sig til og fra kommende kampe, så længe kampen er åben.
* **Udtagelse & Låst Hold (`US-04` & `US-06`):** Træneren udtager spillere blandt de tilmeldte og låser holdopstillingen (*LOCKED IN*), hvilket automatisk blokerer yderligere ændringer.

---

## Arkitektur & Kvalitetssikring

* **`FootballTeam.Core`:** Domæne- og forretningslogik (`User`, `Match`, `TeamService`) helt adskilt fra UI.
* **`FootballTeam.Tests`:** **13 automatiske xUnit-tests** (`[Fact]` og `[Theory]`), der tester login, kampoprettelse, til-/framelding og låsespærre.
* **`FootballTeam.WPF`:** Desktop-brugerflade med dynamiske visninger til henholdsvis spiller og træner.
* **CI-pipeline (`.github/workflows/dotnet.yml`):** Kører automatisk `dotnet restore`, `dotnet build` og `dotnet test` ved hver Pull Request.

---

## Sådan kører og tester du projektet

```bash
git clone https://github.com
cd FootballTeamManager
dotnet test
dotnet run --project FootballTeam.WPF
```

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
