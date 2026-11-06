# CineMatch

## Technische Spezifikation im Programmierprojekt

**MitarbeiterInnen:**

- Fabrice Dylan Abouem A Messe
- Mario Krüger
- Yunus Yesilöz

## Inhaltsverzeichnis

[TOC]


## 1. Visionen und Ziele

CineMatch beendet die endlose Diskussion „Welchen Film schauen wir heute?“: Eine Gruppe wählt gemeinsam einen Film, ohne dass jemand ausführlich verhandeln muss.

**Problem:** Bei Filmabenden mit mehreren Personen dauert die Auswahl oft länger als der Film. Streamingdienste zeigen nur persönliche Empfehlungen, nicht die Schnittmenge einer Gruppe.

**Lösung:** ``Antwort Team:``
Eine Person erstellt eine Gruppe, das System erzeugt dafür einen eindeutigen Beitrittscode (als QR-Code anzeigbar). Die anderen Mitglieder geben diesen Code in der App ein und treten der Gruppe bei. Das System stellt der Gruppe einen gemeinsamen Pool von Filmen bereit. Jedes Mitglied liked oder disliked die Filme des Pools. Sobald alle Mitglieder denselben Film geliked haben, entsteht ein Match. Haben alle Mitglieder den gesamten Pool bewertet und es gibt kein Match, zeigt die App die Filme mit den meisten Likes („Beinahe-Match“) und bietet an, einen neuen Pool zu laden.

``Anmerkung ER: Was für ein Code? Genauer sein bei den Formulierungen; Gibt es ein Fallback-Mechanismus wenn man nach einer Zeit keinen Film findet den alle "liken"?``


**Nutzen für die Nutzerinnen und Nutzer:** 
    • Schnelle, faire Entscheidung für Gruppen von 2 bis 10 Personen. 
    • Zeitersparnis gegenüber einer langen Diskussion vor dem Filmabend.
    • Erweiterbarer Kern (Filter, Streaming-Anbieter, Echtzeit), der sich in Sprints schrittweise ausbauen lässt.  

**Priorisierung der Ziele:**  
    1. Muss: Nutzerverwaltung, Gruppen, Filmvorschläge, Like/Dislike, Match  
    2. Soll: Filter nach Genre und Erscheinungsjahr, Gruppe verlassen  
    3. Kann: Filter nach Schauspieler, Streaming-Anbieter, Match-Historie, Profilverwaltung  

``ER: Sehr gut!``
**Nicht Ziel des Projekts:**  
    • Abspielen von Filmen  
    • Bezahlfunktionen

## 2. Anforderungsanalyse

### 2.1 Funktionale Anforderungen / Use-Cases  

``ER: Ich glaube man muss sich auch überlegen, welche Filme eigentlich der Gruppe präsentiert werden. Woher kommt die Menge von Filmen die man bewerten sollte? Wenn man alle Filme bewerten lässt, dauert das ja auch ziemlich lang. Hier sollte Sie sich noch etwas einfallen lassen. Ergänzen Sie auch gern die UCs um optionale UC die wir besprochen hatten: QR-Code anzeigen, IMDB-Rating, etc.``

| ID | Use Case | Beschreibung | Priorität | Verantwortlich |
| :--- | :--- | :--- | :--- | :--- | 
| UC-01 | Registrieren | Nutzer legt ein Konto mit Benutzername, E-Mail und Passwort an. | Muss | Fabrice |
| UC-02 | Anmelden/Abmelden | Nutzer meldet sich mit E-Mail und Passwort an und erhält eine Sitzung. | Muss | Fabrice |
| UC-03 | Gruppe erstellen | Nutzer erstellt eine Gruppe mit Namen, das System erzeugt einen Beitrittscode. | Muss | Mario |
| UC-04 | Gruppe per Code beitreten | Nutzer gibt einen Code ein und wird Mitglied der Gruppe. | Muss | Mario |
| UC-05 | Gruppen und Mitglieder ansehen | Nutzer sieht seine Gruppen, deren Mitglieder und kann eine Gruppe verlassen. | Muss/Soll | Mario |
| UC-06 | Filmvorschläge ansehen | Mitglied sieht den nächsten noch nicht bewerteten Film mit Poster, Titel, Jahr und Beschreibung. | Muss | Yunus |
| UC-07 | Film liken/disliken | Mitglied bewertet den angezeigten Film, die Bewertung wird gespeichert. | Muss | Yunus |
| UC-08 | Match anzeigen | Haben alle Mitglieder einen Film geliked, zeigt die Gruppe das Match an. | Muss | Yunus |
| UC-09 | Filme filtern | Mitglied filtert Vorschläge nach Genre, Erscheinungsjahr (Soll) und Schauspieler (Kann). | Soll | Yunus |
| UC-10 | Profil verwalten | Nutzer ändert Benutzernamen oder löscht sein Konto. | Kann | Fabrice |
| UC-11 | Match-Historie | Gruppe sieht alle bisherigen Matches. | Kann | Mario |
| ``Antwort Team:``UC-12 | QR-Code anzeigen | Die Gruppe zeigt den Beitrittscode als QR-Code an. | Kann | Mario |
| UC-13 | Filmbewertung anzeigen | Zu einem Film wird eine Bewertung angezeigt (TMDB-Bewertung). | Kann | Yunus |



### 2.2 Nicht-funktionale Anforderungen

| ID | Anforderung |
| :--- | :--- |
| NFA-01 | Das System ist eine Webanwendung und wird nur mit aktuellem Chrome und Firefox unter Windows getestet. Safari und Mobilgeräte werden nicht gezielt unterstützt. |
| NFA-02 | Eine Gruppe hat 2 bis 10 Mitglieder. Für größere Gruppen werden keine Optimierungen vorgenommen. |
| NFA-03 | Passwörter werden gehasht gespeichert. Gruppendaten sind nur für Mitglieder per JWT abrufbar. Der TMDB-Schlüssel liegt nur in User Secrets oder Umgebungsvariablen, nie im Repository. |
| NFA-04 | Eingaben werden auf Pflichtfelder und Format geprüft (gültige E-Mail, Passwort mit mindestens 8 Zeichen). Weitergehende Plausibilitätsprüfungen entfallen. |
| NFA-05 | Die Daten liegen in einer lokalen SQLite-Datei. Es gibt kein produktives Hosting und keine Backups. ``ER: Naja, man will ja als Gruppe auf gemeinsame Daten zugreifen oder auch von einer Gruppe (mit einzelnen Endgeräten sammeln), daher müssen Sie schon was hosten oder intelligente P2P Kommunikation betreiben. Hosting klingt einfacher!`` |
| ``Antwort Team:``NFA-05 | Die API wird auf einem Server gehostet, damit alle Gruppenmitglieder mit eigenen Geräten auf dieselben Daten zugreifen können. Die Daten liegen in einer SQLite-Datenbank auf diesem Server. Der Hosting-Ort wird im Team geklärt. Es gibt keine Backups. |
| NFA-06 | Die Oberfläche ist nur auf Deutsch. Filmdaten werden von TMDB auf Deutsch angefragt. |
| NFA-07 | Ein Match erscheint spätestens 5 Sekunden nach dem letzten Like. |
| NFA-08 | Die Match-Logik und die Services erreichen mindestens 70 % Zeilenabdeckung durch Unit-Tests. Jeder Muss-Use-Case hat mindestens einen automatisierten Test. |
| NFA-09 | Die TMDB-Quellenangabe wird in der Oberfläche angezeigt, wie in den TMDB-Nutzungsbedingungen verlangt. |
| NFA-10 | Die Bedienung ist ohne Anleitung verständlich: Ein neues Mitglied kann nach der Registrierung einer Gruppe beitreten und Filme bewerten, ohne weitere Hilfe zu benötigen. |


### 2.3 Risiken

| Risiko | Maßnahme |
| :--- | :--- |
| Störung in der Teamkommunikation | Wöchentliches Teammeeting, Pflichtteilnahme, klare Zuständigkeit je Use Case. |
| Ausfall oder Krankheit eines Mitglieds | Muss-Umfang klein halten, jeder Merge Request wird von einer zweiten Person geprüft, sodass Aufgaben übernommen werden können. |
| TMDB ist nicht erreichbar oder drosselt Anfragen | Geladene Filme in der Datenbank zwischenspeichern. Für Tests eine Fake-Implementierung von IMovieProvider nutzen. ``ER: Sehr gut`` |
| Einarbeitung ins Frontend (Blazor) dauert zu lange | In den ersten zwei Wochen ein einfaches Beispiel-UI aufbauen. Fallback: Razor Pages ohne interaktive Komponenten. ``ER: hier gerne mal in die neuen Prog2 Unterlagen schauen: https://www.erodner.de/prog2-lecture/``|
| Merge-Konflikte durch gleichzeitige Arbeit | Kleine Feature-Branches, regelmäßige Integration in develop, Merge Requests innerhalb von zwei Tagen prüfen. |
| Zeitplan wird nicht eingehalten | Wöchentlicher Abgleich mit dem Meilensteinplan. |


### 2.4 GUI

Die GUI besteht aus sechs Hauptansichten. 

| Ansicht | Funktion | Use Cases |
| :--- | :--- | :--- |
| Registrierung/Anmeldung | Zwei Formulare mit Umschalter | UC-01, UC-02 |
| Gruppenübersicht | Liste der eigenen Gruppen, Buttons „Gruppe erstellen“ und „Beitreten“ | UC-03, UC-04, UC-05 |
| Gruppendetail | Name, Beitrittscode zum Kopieren, Mitgliederliste, Link zu Matches | UC-05, UC-11 |
| Swipe-Ansicht | Große Filmkarte mit Poster, Titel, Jahr, Kurzbeschreibung und Buttons „Like“ und „Dislike“ | UC-06, UC-07 |
| Filter | Auswahl von Genre, Erscheinungsjahr und Schauspieler | UC-09 |
| Match-Ansicht | Hervorgehobene Anzeige des gemeinsam gelikten Films, bei mehreren Matches eine Liste | UC-08, UC-11 |

``ER: Hier sollten Sie mal etwas "skizzieren"/malen/generieren etc. - wir brauchen eine visuelle Vorstellung von der App``

![CineMatch – GUI-Skizzen der sechs Hauptansichten](../img/CineMatch__GUI-Skizzen.png)
```
![CineMatch – GUI-Skizzen der sechs Hauptansichten](../img/CineMatch___GUI-Skizzen.png)
Bis hierhin:
      _
     /(|
    (  :
   __\  \  _____
 (____)  `|
(____)|   |
 (____).__|
  (___)__.|_____
  
```

## 3. Realisierung

``ER: Den Rest brauchen wir natürlich noch! :P`` 

### 3.1 Komponenten

Legen Sie die zu erstellenden Komponenten fest und ordnen Sie sie den Teammitgliedern zu.  
Erstellen Sie ggf. ein Komponentendiagramm und zeigen Sie Abhängigkeiten auf.  
Falls Sie externe Tools oder Bibliotheken verwenden, fügen Sie Zitate und Begründungen hinzu, warum Sie Tool A statt B gewählt haben.

``Antwort Team:``
| Komponente | Aufgabe | Verantwortlich | Abhängig von |
| :--- | :--- | :--- | :--- |
| AppDbContext (Data) | Zugriff auf SQLite, gemeinsames Datenmodell, Migrationen | Fabrice | – |
| AuthComponent (AuthController, AuthService, Login- und Registrierungsseiten) | Registrierung, Anmeldung, JWT, Profil (UC-01, UC-02, UC-10) | Fabrice | AppDbContext |
| GroupComponent (GroupController, GroupService, Gruppenseiten) | Gruppen erstellen, beitreten, verlassen, Mitglieder anzeigen, QR-Code (UC-03, UC-04, UC-05, UC-11, UC-13) | Mario | AuthComponent, AppDbContext |
| MovieComponent (MovieController, IMovieProvider, TmdbMovieProvider, IMovieFilter, MoviePoolService, Swipe- und Filterseite) | Filmpool laden und speichern, Filme filtern und anzeigen, Streaming-Anbieter und Bewertung (UC-06, UC-09, UC-12, UC-14) | Yunus (UC-12: Fabrice) | TMDB, AppDbContext |
| VoteComponent (VoteController, VoteService, MatchService, Match-Seite) | Likes speichern, Matches und Beinahe-Matches erkennen und anzeigen (UC-07, UC-08) | Yunus | GroupComponent, MovieComponent |

**Abhängigkeiten.** Die Komponenten hängen wie folgt voneinander ab; Pfeile bedeuten „nutzt“:

```plantuml
@startuml
package "Client (Blazor)" {
  [Login und Registrierung] as UI1
  [Gruppenseiten] as UI2
  [Swipe-, Filter- und Match-Seiten] as UI3
}
package "API (ASP.NET Core)" {
  [AuthComponent] as Auth
  [GroupComponent] as Group
  [MovieComponent] as Movie
  [VoteComponent] as Vote
}
[AppDbContext] as Db
database SQLite
cloud TMDB
UI1 --> Auth
UI2 --> Group
UI3 --> Movie
UI3 --> Vote
Group --> Auth
Vote --> Group
Vote --> Movie
Auth --> Db
Group --> Db
Movie --> Db
Vote --> Db
Db --> SQLite
Movie --> TMDB
@enduml
```

![Komponentendiagramm](../img/komponentendiagramm.png)

**Begründung der Werkzeug- und Bibliothekswahl.**

| Entscheidung | Alternative | Begründung |
| :--- | :--- | :--- |
| C# und ASP.NET Core 8 Web API | Node.js mit Express | Bekannte Sprache aus dem Studium, gute Werkzeuge (Visual Studio, xUnit), starke Typisierung. Quelle: Microsoft Learn, ASP.NET-Core-Dokumentation (https://learn.microsoft.com/aspnet/core) |
| Entity Framework Core mit SQLite | ADO.NET, PostgreSQL | Migrationen und typsicherer Datenzugriff; SQLite braucht keine eigene Datenbankinstallation. Quelle: Microsoft Learn, EF-Core-Dokumentation (https://learn.microsoft.com/ef/core) |
| JWT-Authentifizierung | Cookie-Sessions | Zustandslos und passend zu einer vom Client getrennten API; Abmelden erfolgt im Client durch Verwerfen des Tokens. |
| TMDB als Filmquelle | OMDb | Kostenlose API mit Postern, Genres, Schauspielern, Bewertungen und Streaming-Anbietern. Quelle: TMDB-Dokumentation (https://developer.themoviedb.org) |
| Blazor Web App | MAUI, React | Gleiche Sprache wie das Backend, kein zusätzliches Framework. |
| xUnit und Moq | NUnit | Standard im .NET-Umfeld, Moq für Fakes von `IMovieProvider`. |
| Hosting der API | lokaler Betrieb | Gruppenmitglieder nutzen eigene Geräte und brauchen gemeinsame Daten (NFA-05). Der Hosting-Ort ist noch offen und wird im Team geklärt. |


### 3.2 Interne Schnittstellen / Klassendiagramm

Erstellen Sie ein Klassendiagramm, um die Schnittstellen zu spezifizieren. 
Überlegen Sie, welche Funktionen von welcher Klasse bereitgestellt werden müssen.  
Übertragen Sie Ihr Klassendiagramm außerdem in Code im GitLab – legen Sie entsprechend Ihres Entwurfs die notwendigen Dateien, Methoden, Felder etc. an. Die Methoden bleiben natürlich noch leer, Sie füllen den Entwurf später. Nutzen Sie diese Arbeit auch, um Ihren theoretischen Entwurf auf Sinnhaftigkeit zu prüfen.

Das Klassendiagramm ist „ernst gemeint“ und stellt eine fundamentale Vorarbeit dar. Es ist vielleicht der „härteste“ Teil der technischen Spezifikation. Lagern Sie diese Aufgabe nicht an ein Teammitglied aus – stattdessen sollte jedes Teammitglied hier die notwendigen Methoden und Klassen für „seine“ Funktionalität einfügen (Use Cases!). Dies erfordert intensive Detailabsprachen und viel Zeitaufwand. Dieser lohnt sich aber. Durch gute Vorarbeit können Sie sich hier sehr, sehr viel Zeit und Ärger in den folgenden Wochen ersparen.

**Hinweise:**
- Arbeiten Sie gemeinsam am Diagramm – es ist zentrale Vorarbeit für die späteren Phasen.  
- Gute Planung spart später viel Zeit.  
- Nutzen Sie sinnvolle Entwurfsmuster (siehe Vorlesung Programmierung 2).
- Für die Diagrammerstellung können Sie auch gern PlantUML nutzen (direkte Einbindung beim HTW gitlab leider noch nicht möglich).

``Antwort Team:``

Das Klassendiagramm wird im GitLab als Code-Gerüst unter `program/src` umgesetzt (Klassen, Interfaces, Felder und leere Methoden in `CineMatch.Core`, `CineMatch.Data` und `CineMatch.Api`). Jede Person trägt Klassen und Methoden für ihre Use Cases ein.

**Verwendete Entwurfsmuster:**
- Dependency Injection und Service-Schicht: Controller kennen nur Interfaces.
- Adapter: `IMovieProvider` kapselt die TMDB-API; Tests nutzen eine Fake-Implementierung.
- Strategy: `IMovieFilter` ermöglicht austauschbare Filter (Genre, Erscheinungsjahr, Schauspieler).

**Datenmodell (Namespace `CineMatch.Core.Models`):**

| Klasse | Felder | Zweck |
| :--- | :--- | :--- |
| User | Id, Username, Email, PasswordHash | Konto |
| Group | Id, Name, JoinCode, CreatedByUserId | Gruppe mit QR-Code |
| GroupMember | GroupId, UserId, JoinedAt | Mitgliedschaft (zusammengesetzter Schlüssel) |
| Movie | TmdbId, Title, PosterPath, Overview, Year, Rating | Zwischengespeicherter Film von TMDB |
| GroupMovie | GroupId, TmdbId, Position | Filmpool der Gruppe (30 Filme pro Pool) |
| Vote | Id, GroupId, UserId, TmdbId, IsLike | Bewertung; pro Gruppe, Person und Film nur eine |
| Match | Id, GroupId, TmdbId, CreatedAt | Gemeinsam gelikter Film; pro Gruppe und Film nur einer |

**Services (Namespace `CineMatch.Core.Services`):**

| Interface | Methoden | Use Cases | Verantwortlich |
| :--- | :--- | :--- | :--- |
| IAuthService | Register(dto) : User; Login(dto) : string; UpdateProfile(userId, dto) : User; DeleteAccount(userId) : void | UC-01, UC-02, UC-10 | Fabrice |
| IGroupService | CreateGroup(userId, name) : Group; JoinGroup(userId, code) : Group; LeaveGroup(userId, groupId) : void; GetGroups(userId) : List; GetMembers(groupId) : List; IsMember(userId, groupId) : bool; GetJoinCodeQr(groupId) : byte[] | UC-03, UC-04, UC-05, UC-13 | Mario |
| IMovieProvider | GetMovies(filter, page) : List; GetProviders(tmdbId) : List | UC-06, UC-09, UC-12, UC-14 | Yunus (GetProviders: Fabrice) |
| IMovieFilter | Apply(query) : query | UC-09 | Yunus |
| IMoviePoolService | LoadPool(groupId, filter) : List; GetNextMovie(userId, groupId) : Movie; IsPoolCompleted(groupId) : bool | UC-06, UC-09 | Yunus |
| IVoteService | CastVote(userId, groupId, tmdbId, isLike) : Vote | UC-07 | Yunus |
| IMatchService | CheckMatch(groupId, tmdbId) : Match; GetMatches(groupId) : List; GetNearMatches(groupId) : List; RecheckMatches(groupId) : void | UC-08, UC-11 | Yunus (GetMatches für UC-11: Mario) |

Implementierungen: `AuthService`, `GroupService`, `TmdbMovieProvider`, `GenreFilter`, `YearFilter`, `ActorFilter`, `MoviePoolService`, `VoteService`, `MatchService`. Alle Services nutzen `AppDbContext` (Namespace `CineMatch.Data`) mit den Tabellen Users, Groups, GroupMembers, Movies, GroupMovies, Votes und Matches.

```plantuml
@startuml
skinparam classAttributeIconSize 0
package Models {
  class User { +Id : int +Username : string +Email : string +PasswordHash : string }
  class Group { +Id : int +Name : string +JoinCode : string +CreatedByUserId : int }
  class GroupMember { +GroupId : int +UserId : int +JoinedAt : DateTime }
  class Movie { +TmdbId : int +Title : string +PosterPath : string +Overview : string +Year : int +Rating : double }
  class GroupMovie { +GroupId : int +TmdbId : int +Position : int }
  class Vote { +Id : int +GroupId : int +UserId : int +TmdbId : int +IsLike : bool }
  class Match { +Id : int +GroupId : int +TmdbId : int +CreatedAt : DateTime }
}
package Services {
  interface IAuthService
  interface IGroupService
  interface IMovieProvider
  interface IMovieFilter
  interface IMoviePoolService
  interface IVoteService
  interface IMatchService
  class AuthService
  class GroupService
  class TmdbMovieProvider
  class MoviePoolService
  class VoteService
  class MatchService
}
package Data { class AppDbContext }
User "1" -- "*" GroupMember
Group "1" -- "*" GroupMember
Group "1" -- "*" GroupMovie
Movie "1" -- "*" GroupMovie
Group "1" -- "*" Vote
Group "1" -- "*" Match
Movie "1" -- "*" Vote
IAuthService <|.. AuthService
IGroupService <|.. GroupService
IMovieProvider <|.. TmdbMovieProvider
IMoviePoolService <|.. MoviePoolService
IVoteService <|.. VoteService
IMatchService <|.. MatchService
MoviePoolService ..> IMovieProvider
TmdbMovieProvider ..> IMovieFilter
VoteService ..> IMatchService
AuthService ..> AppDbContext
GroupService ..> AppDbContext
MoviePoolService ..> AppDbContext
VoteService ..> AppDbContext
MatchService ..> AppDbContext
@enduml
```

![Klassendiagramm](../img/klassendiagramm.png)

**Regeln für Filmpool und Match.**
- Beim Start einer Runde lädt `MoviePoolService.LoadPool` über `IMovieProvider` 30 Filme, die für die Gruppe noch nicht im Pool waren, und speichert sie als `GroupMovie`. Alle Mitglieder bewerten denselben Pool.
- Nach jedem Like prüft `MatchService.CheckMatch`, ob die Anzahl der Likes für diesen Film in der Gruppe der aktuellen Mitgliederzahl entspricht. Ist das der Fall und existiert noch kein Match, wird es gespeichert.
- Tritt später ein Mitglied bei, bleiben bestehende Matches erhalten; das neue Mitglied bewertet den Pool ab seinem Beitritt. Verlässt ein Mitglied die Gruppe, ruft `GroupService` `RecheckMatches` auf.
- Haben alle Mitglieder den Pool bewertet (`IsPoolCompleted`) und es gibt kein Match, liefert `GetNearMatches` die Filme mit den meisten Likes („Beinahe-Match“). Die Gruppe kann einen neuen Pool laden.
- Der Client fragt den Match-Status in Intervallen von wenigen Sekunden ab (Polling), damit NFA-07 (spätestens 5 Sekunden nach dem letzten Like) eingehalten wird. Echtzeit-Push ist nicht Teil des Muss-Umfangs.

### 3.3 Externe Schnittstellen

Beschreiben Sie alle externen Schnittstellen Ihres Systems in einer Tabelle:

| Schnittstelle | Art | Typ der Implementierung | Verantwortliche Komponente |
|----------------|-----|--------------------------|-----------------------------|
| Beispiel: Dateiimport | Datei | Dateizugriff | ImportManager |
| Beispiel: API-Anbindung | Serveranwendung | HTTP-Zugriff | NetworkController |

``Antwort Team:``

| Schnittstelle | Art | Typ der Implementierung | Verantwortliche Komponente |
| :--- | :--- | :--- | :--- |
| TMDB API | Webdienst (extern) | HTTP/REST mit `HttpClient`, JSON | TmdbMovieProvider (MovieComponent) |
| Datenbank | Datei (SQLite) | Entity Framework Core | AppDbContext (Data) |
| API zwischen Client und Server | Serveranwendung | HTTP/JSON, JWT im Authorization-Header | Controller und ApiClient |
| Konfiguration und Secrets | Datei und Umgebungsvariablen | .NET Configuration, User Secrets | Program.cs |
| QR-Code-Erzeugung (UC-13, Kann) | Bibliothek | NuGet-Paket, Ausgabe als Bild | GroupService |

**Endpunkte der API zwischen Client und Server:**

| Methode und Pfad | Zweck | Use Case |
| :--- | :--- | :--- |
| POST /api/auth/register | Konto anlegen | UC-01 |
| POST /api/auth/login | Anmelden, JWT erhalten | UC-02 |
| POST /api/groups | Gruppe erstellen | UC-03 |
| POST /api/groups/join | Gruppe per Code beitreten | UC-04 |
| GET /api/groups | Eigene Gruppen anzeigen | UC-05 |
| GET /api/groups/{id}/members | Mitglieder anzeigen | UC-05 |
| DELETE /api/groups/{id}/members/me | Gruppe verlassen | UC-05 |
| POST /api/groups/{id}/pool | Filmpool laden (optional mit Filtern) | UC-06, UC-09 |
| GET /api/groups/{id}/next-movie | Nächsten unbewerteten Film abrufen | UC-06 |
| POST /api/groups/{id}/votes | Film liken oder disliken | UC-07 |
| GET /api/groups/{id}/matches | Matches und Beinahe-Matches abrufen | UC-08, UC-11 |

## 4. Entwicklungs- und Teststrategie

Definieren Sie Ihre Entwicklungs- und Teststrategie für Phase 2.  

**Aspekte:**
- Verwendung von Unit-Tests oder Funktionstests je Use Case  
- Branching-Strategie (z. B. mehrere Branches, klare Namenskonventionen, wann wird ein Merge durchgeführt)  
- Kommunikationsstruktur im Team, Zeitplan und Meilensteine: Notieren Sie hier auch möglichst konkret, wie Sie Ihre Kommunikation organisieren. Wann treffen Sie sich und wo? Was sind wichtige Meilensteine? Welchen (groben) Zeitplan haben Sie? Wann und wie wird die Einhaltung des Zeitplans überprüft?

``Antwort Team:``
**Tests:**
- Unit-Tests mit xUnit für alle Services, besonders `MatchService` (Gruppen mit 2, 3 und 10 Mitgliedern, späterer Beitritt, Austritt, Beinahe-Match).
- Je Use Case mindestens ein automatisierter Test: Funktionstest über die API mit `WebApplicationFactory` und einer SQLite-In-Memory-Datenbank.
- TMDB wird in Tests durch eine Fake-Implementierung von `IMovieProvider` ersetzt (Moq).
- Ziel: mindestens 70 % Zeilenabdeckung für Match-Logik und Services (NFA-08).
- Vor jedem Merge laufen alle Tests lokal und, falls im GitLab verfügbar, in der Pipeline.

**Branching-Strategie:**
- `master`: stabiler Stand, nur über Merge Request aus `develop` zu Meilensteinen.
- `develop`: Integrationszweig, immer lauffähig.
- Je Funktion ein Branch mit sprechendem Namen, z. B. `feature/db-init`, `feature/UC03-group-create`, `feature/UC07-vote`, `docs/spec-feedback`. Keine Branches nach Personennamen.
- Merge nach `develop` nur per Merge Request; mindestens eine andere Person prüft, innerhalb von zwei Tagen.
- Commit-Nachrichten kurz und im Imperativ, z. B. „Add vote endpoint“.

**Kommunikation und Zeitplan:**
- Wöchentliches Teammeeting: Dienstags, 12h , HTW(Campus Wilhelminenhof). Inhalt: Stand je Use Case.
- Aufgaben als GitLab-Issues mit Board (To do, In Arbeit, Review, Fertig), je Issue ein Use Case.
- Schnelle Absprachen in der WhatsApp-Gruppe; Entscheidungen werden im Issue oder in dieser Spezifikation festgehalten.
- Der Meilensteinplan (Abschnitt 5) wird im Wochenmeeting abgeglichen. Bei Abweichungen entfallen zuerst Soll- und Kann-Punkte, bevor Muss-Punkte gefährdet sind.

**Vermeiden Sie Branches nach Namen!**

❌ `Branch_Alphonso`  
✅ `Branch_DB_init`, `Branch_Login_Button`, `Branch_User_Profile`

## 5. Kooperationen, Zeitschiene und Verwertungsplan

**Kooperationen:** Es gibt keine Zusammenarbeit mit anderen Teams oder Studiengängen. Als externe Datenquelle dient TMDB.

**Meilensteinplan:**
| Bis | Meilenstein | Verantwortlich |
| :--- | :--- | :--- |
| 08.11.2026 | Technische Spezifikation, GitLab-Setup (Solution, .gitignore, Klassen und Methoden, README) | alle |
| 22.11.2026 | UC-01, UC-02 (Registrierung, Anmeldung) und Datenbasis | Fabrice |
| 22.11.2026 | UC-03, UC-04 (Gruppe erstellen, beitreten) | Mario |
| 22.11.2026 | UC-06 (Filmvorschläge mit TMDB) | Fabrice |
| 06.12.2026 | UC-05 (Gruppen und Mitglieder), UC-07 (Like/Dislike) | Mario, Yunus |
| 20.12.2026 | UC-08 (Match) inklusive Unit- und Funktionstests, lauffähiger Gesamtablauf | Yunus mit allen |
| 17.01.2027 | UC-09 (Filter), Soll-Funktionen, Fehlerbehebung | Mario, Yunus |
| nach Kursplan | Kann-Funktionen (UC-10, UC-11, UC-12), Abschlusstest, Dokumentation | alle |

**Verwertungsplan:** Nach Projektende wird der Quellcode mit README und Screenshots auf GitHub veröffentlicht. Eine Weiterentwicklung als private Anwendung für Freundeskreise ist möglich.

**Lizenz:** MIT-Lizenz. Die Filmdaten stammen von TMDB und unterliegen deren Nutzungsbedingungen.

## Letzter Check

✅ Sind alle Use Cases aus dem Diagramm im Klassendiagramm enthalten?  
✅ Passen GUI und Komponenten zusammen?  
✅ Rechtschreibung und konsistente Namen geprüft?

> Ihre Spezifikation ist eine ernsthafte Planung — behandeln Sie sie so!  
> Änderungen während der Entwicklung sind normal, aber Ihre Spec dient als verbindliche Grundlage.

Werfen Sie die Spec nicht weg, die ist „ernst gemeint“: es ist völlig okay und normal, wenn am Ende des Semesters eine Klasse dann doch anders aussieht als ursprünglich geplant. Dennoch ist Ihre Spec eine ernst gemeinte Planung, an die Sie sich grundsätzlich halten sollten. In der Berufswelt stellt eine Spec einen Vertrag mit Ihrem Auftraggeber dar, der eine Einhaltung aller Versprechen im Dokument verlangt! Insbesondere sollten Sie Ihre Priorisierung, Ihren Meilensteinplan und Ihre Testing- und Verwertungsstrategie nicht aus den Augen verlieren – bzw. von vornherein so schreiben, dass Sie sich wirklich daran halten (können).