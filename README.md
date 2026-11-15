# Programmierprojekt: <Themenname oder Fancy-Projekttitel>

* Teammitglieder:
	1. Fabrice Dylan Abouem A Messe
	2. Mario Krüger
	3. Yunus Yesilöz
* Team: Team Löwe
* Semester: 5

Projektbeschreibung:

CineMatch hilft Gruppen, sich auf einen gemeinsamen Film zu einigen: Jedes Mitglied bewertet Filmvorschläge mit Like oder Dislike. Sobald alle Mitglieder denselben Film geliked haben, entsteht ein Match und der Filmabend kann beginnen.


<img src="CineMatch.png" alt="Project Logo" width="408">

## Übersicht

- ``concept/`` - Pflichtenheft/Spezifikation des Projektes
- ``program/`` - Visual Studio Projekt
- ``.gitignore`` - bereits erstelltes Git-Ignore (muss evtl. aktualisiert werden)

## Installationsanweisungen

### Voraussetzungen

- .NET 8 SDK
- Visual Studio 2022 oder JetBrains Rider
- Git

### Projekt klonen

```
git clone [https://gitlab.rz.htw\-berlin.de/programmierprojekt/wise202627/team\-loewe.git](https://gitlab.rz.htw-berlin.de/programmierprojekt/wise202627/team-loewe.git)
```

### Projekt starten

```
cd team-loewe/program
dotnet restore
dotnet build
```
Backend starten:

```
dotnet run --project src/CineMatch.Api
```
Frontend starten:

```
dotnet run --project src/CineMatch.Web
```

## Erste Schritte

Die Web-Oberfläche starten:
Nach dem Start die im Terminal angezeigte Adresse im Browsser öffnen. CineMatch befindet sich in Entwicklung, weitere Funktionen folgen.

1. Anwendung starten.
2. Benutzerkonto registrieren.
3. Eine Gruppe erstellen oder einer Gruppe per Code beitreten.
4. Filme mit Like oder Dislike bewerten.
5. Warten, bis alle Mitglieder abgestimmt haben.
6. Das gemeinsame Match anzeigen lassen.

### Verwendete Technologien

- C\#
- .NET 8
- ASP.NET Core Web API
- Blazor Web App
- Entity Framework Core
- SQLite
- xUnit
- TMDB API


## Links & Hinweise

1. Markdown Syntax im Gitlab: https://docs.gitlab.com/ee/user/markdown.html (das HTW Gitlab unterstützt nicht alles)
2. PlantUML: https://plantuml.com/ (falls Sie nicht gerne klicken und Diagramme auch gern im Git verwalten)
3. Gitlab bietet auch eine Kanban-Funktionalität (siehe Boards & Issues) - nutzen Sie dies für Ihr Projektmanagement
4. Vorlesungsunterlagen Programmierung 2 - mehr zu Git etc. https://www.erodner.de/prog2-lecture/
