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

**Lösung:** Eine Person erstellt eine Gruppe, die anderen treten per Code bei. Jedes Mitglied liked oder disliked Filmvorschläge. Sobald alle Mitglieder denselben Film geliked haben, entsteht ein Match.

``Anmerkung ER: Was für ein Code? Genauer sein bei den Formulierungen; Gibt es ein Fallback-Mechanismus wenn man nach einer Zeit keinen Film findet den alle "liken"?``

**Nutzen aus Anbietersicht:**  ``ER: komische Formulierung``
    • Schnelle, faire Entscheidung für Gruppen von 2 bis 10 Personen  
    • Einfache Bedienung, die ohne Anleitung auskommt  ``ER: Das ist kein Nutzen sondern eine Eigenschaft``
    • Erweiterbarer Kern (Filter, Streaming-Anbieter, Echtzeit), der sich in Sprints schrittweise ausbauen lässt  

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


### 2.2 Nicht-funktionale Anforderungen

| ID | Anforderung |
| :--- | :--- |
| NFA-01 | Das System ist eine Webanwendung und wird nur mit aktuellem Chrome und Firefox unter Windows getestet. Safari und Mobilgeräte werden nicht gezielt unterstützt. |
| NFA-02 | Eine Gruppe hat 2 bis 10 Mitglieder. Für größere Gruppen werden keine Optimierungen vorgenommen. |
| NFA-03 | Passwörter werden gehasht gespeichert. Gruppendaten sind nur für Mitglieder per JWT abrufbar. Der TMDB-Schlüssel liegt nur in User Secrets oder Umgebungsvariablen, nie im Repository. |
| NFA-04 | Eingaben werden auf Pflichtfelder und Format geprüft (gültige E-Mail, Passwort mit mindestens 8 Zeichen). Weitergehende Plausibilitätsprüfungen entfallen. |
| NFA-05 | Die Daten liegen in einer lokalen SQLite-Datei. Es gibt kein produktives Hosting und keine Backups. ``ER: Naja, man will ja als Gruppe auf gemeinsame Daten zugreifen oder auch von einer Gruppe (mit einzelnen Endgeräten sammeln), daher müssen Sie schon was hosten oder intelligente P2P Kommunikation betreiben. Hosting klingt einfacher!`` |
| NFA-06 | Die Oberfläche ist nur auf Deutsch. Filmdaten werden von TMDB auf Deutsch angefragt. |
| NFA-07 | Ein Match erscheint spätestens 5 Sekunden nach dem letzten Like. |
| NFA-08 | Die Match-Logik und die Services erreichen mindestens 70 % Zeilenabdeckung durch Unit-Tests. Jeder Muss-Use-Case hat mindestens einen automatisierten Test. |
| NFA-09 | Die TMDB-Quellenangabe wird in der Oberfläche angezeigt, wie in den TMDB-Nutzungsbedingungen verlangt. |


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

```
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

### 3.3 Externe Schnittstellen

Beschreiben Sie alle externen Schnittstellen Ihres Systems in einer Tabelle:

| Schnittstelle | Art | Typ der Implementierung | Verantwortliche Komponente |
|----------------|-----|--------------------------|-----------------------------|
| Beispiel: Dateiimport | Datei | Dateizugriff | ImportManager |
| Beispiel: API-Anbindung | Serveranwendung | HTTP-Zugriff | NetworkController |

## 4. Entwicklungs- und Teststrategie

Definieren Sie Ihre Entwicklungs- und Teststrategie für Phase 2.  

**Aspekte:**
- Verwendung von Unit-Tests oder Funktionstests je Use Case  
- Branching-Strategie (z. B. mehrere Branches, klare Namenskonventionen, wann wird ein Merge durchgeführt)  
- Kommunikationsstruktur im Team, Zeitplan und Meilensteine: Notieren Sie hier auch möglichst konkret, wie Sie Ihre Kommunikation organisieren. Wann treffen Sie sich und wo? Was sind wichtige Meilensteine? Welchen (groben) Zeitplan haben Sie? Wann und wie wird die Einhaltung des Zeitplans überprüft?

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