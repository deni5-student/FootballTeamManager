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
