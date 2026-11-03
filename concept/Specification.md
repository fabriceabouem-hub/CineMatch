# CineMatch

## Technische Spezifikation im Programmierprojekt

**MitarbeiterInnen:**
- <<Fabrice Dylan Abouem A Messe>>
- <<Mario Krüger>>
- <<Yunus Yesilöz>>

## Inhaltsverzeichnis

[TOC]

> **Anmerkung:**  
> Mit der hier vorgegebenen Gliederung haben Sie einen ausführlichen Rahmen zur Planung Ihres Projektes.  
> Entfernen Sie bei der Bearbeitung des Dokumentes allen Fülltext und Kommentare.  
>  
> Bitte versuchen Sie, möglichst alle Abbildungen in guter (=lesbarer) Qualität direkt in das Dokument einzufügen. 
> Wenn möglich, ist hier die Verwendung von Vektorgrafikformaten (SVG) für Diagramme zu bevorzugen. Die lässt sich auch direkt im Markdown-Dokument einbinden. 
> In Einzelfällen können Sie sehr komplexe Darstellungen als separate Dateien im Verzeichnis ablegen.

## 1. Visionen und Ziele

CineMatch beendet die endlose Diskussion „Welchen Film schauen wir heute?“: Eine Gruppe wählt gemeinsam einen Film, ohne dass jemand ausführlich verhandeln muss.

Problem: Bei Filmabenden mit mehreren Personen dauert die Auswahl oft länger als der Film. Streamingdienste zeigen nur persönliche Empfehlungen, nicht die Schnittmenge einer Gruppe.

Lösung: Eine Person erstellt eine Gruppe, die anderen treten per Code bei. Jedes Mitglied liked oder disliked Filmvorschläge. Sobald alle Mitglieder denselben Film geliked haben, entsteht ein Match.

Nutzen aus Anbietersicht:
    • Schnelle, faire Entscheidung für Gruppen von 2 bis 10 Personen
    • Einfache Bedienung, die ohne Anleitung auskommt
    • Erweiterbarer Kern (Filter, Streaming-Anbieter, Echtzeit), der sich in Sprints schrittweise ausbauen lässt
Priorisierung der Ziele:
    1. Muss: Nutzerverwaltung, Gruppen, Filmvorschläge, Like/Dislike, Match
    2. Soll: Filter nach Genre und Erscheinungsjahr, Gruppe verlassen
    3. Kann: Filter nach Schauspieler, Streaming-Anbieter, Match-Historie, Profilverwaltung

Nicht Ziel des Projekts: 
    • Abspielen von Filmen
    • Bezahlfunktionen
## 2. Anforderungsanalyse

### 2.1 Funktionale Anforderungen / Use-Cases


Beschreiben Sie die wesentlichen funktionalen Anforderungen bzw. Use-Cases Ihres Systems. In diesem Abschnitt dreht sich alles um Anforderungen aus
Nutzersicht. Eine Definition von internen Abläufen ist hier nicht sinnvoll.
Erstellen Sie ein Use-Case-Diagramm sowie eine Tabelle mit einer Beschreibung der funktionalen Anforderungen.  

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
| UC-12 | Streaming-Anbieter anzeigen | Zu einem Film werden Streaming-Anbieter angezeigt. | Kann | Fabrice |




**Hinweise:**
- Wenn Sie mehr als 15 Use Cases haben, beschränken Sie sich in der Tabelle auf die kompliziertesten 15.  
- Optional: wichtige Prozesse als Prozessdiagramm festhalten.  
- Legen Sie fest, welches Teammitglied für welchen Use Case verantwortlich ist.  
- Nummerieren Sie alle Anforderungen (damit Sie sich in Abschnitt 4 darauf beziehen können).

**Empfohlene Aufgabenverteilung:** Nicht nach Architekturkomponente, sondern nach Funktionalität/Use Case.

Beispiel:
- A implementiert „Bild Erkennen“ inkl. Frontend/KI  
- B kümmert sich um die Nutzerverwaltung inkl. Datenbasis  
- C ist zuständig für Frontend

### 2.2 Nicht-funktionale Anforderungen

| ID | Anforderung |
| :--- | :--- |
| NFA-01 | Das System ist eine Webanwendung und wird nur mit aktuellem Chrome und Edge unter Windows getestet. Safari und Mobilgeräte werden nicht gezielt unterstützt. |
| NFA-02 | Eine Gruppe hat 2 bis 10 Mitglieder. Für größere Gruppen werden keine Optimierungen vorgenommen. |
| NFA-03 | Passwörter werden gehasht gespeichert. Gruppendaten sind nur für Mitglieder per JWT abrufbar. Der TMDB-Schlüssel liegt nur in User Secrets oder Umgebungsvariablen, nie im Repository. |
| NFA-04 | Eingaben werden auf Pflichtfelder und Format geprüft (gültige E-Mail, Passwort mit mindestens 8 Zeichen). Weitergehende Plausibilitätsprüfungen entfallen. |
| NFA-05 | Die Daten liegen in einer lokalen SQLite-Datei. Es gibt kein produktives Hosting und keine Backups. |
| NFA-06 | Die Oberfläche ist nur auf Deutsch. Filmdaten werden von TMDB auf Deutsch angefragt. |
| NFA-07 | Ein Match erscheint spätestens 5 Sekunden nach dem letzten Like. |
| NFA-08 | Die Match-Logik und die Services erreichen mindestens 70 % Zeilenabdeckung durch Unit-Tests. Jeder Muss-Use-Case hat mindestens einen automatisierten Test. |
| NFA-09 | Die TMDB-Quellenangabe wird in der Oberfläche angezeigt, wie in den TMDB-Nutzungsbedingungen verlangt. |

Führen Sie alle nicht-funktionalen Anforderungen Ihres Systems auf.  
Beispiele: Betriebssystem, Antwortzeiten, Performancegrenzen.

**Schreiben Sie konkret und realistisch:**

**Nicht so:**
- „Unser System soll skalierbar und sicher sein.“ (Was heißt das denn?) 
- „Unser System soll auf allen Betriebssystemen laufen“ (völlig unrealistisch)

**Besser:**
- Die Bilderkennung soll nicht länger als 10 Sek. dauern bei min. 51 % Accuracy.  
- Das System wird nur für Windows Edge entwickelt. Safari wird nicht unterstützt.  
- Die Bedienung wird nur für einen Nutzer unterstützt.  
- Nutzereingaben werden nicht auf Korrektheit überprüft.
- Der Prozess soll in 1 Minute abschließbar sein, darüber hinaus werden keine Bemühungen unternommen, die Geschwindigkeit zu verbessern.

### 2.3 Risiken

Beschreiben Sie mögliche Risiken für die erfolgreiche Umsetzung Ihres Projekts!  
Welche Maßnahmen können Sie ergreifen, um die Risiken zu reduzieren?  
Stellen Sie dies in einer Tabelle dar.

**Beispiele:**

| Risiko | Maßnahme |
|--------|-----------|
| Störung in der Teamkommunikation | Verpflichtende Teilnahme am Teammeeting jeden Montag 12 Uhr via Zoom, klare Kapselung der Zuständigkeiten, Pair Programming Donnerstag 10–11:30 |
| Programm funktioniert nicht | Review der Zielerreichung im Vergleich mit der Meilensteinplanung jeden Montag |
| Bilderkennung liefert unzureichende Qualität | Fallback auf Methode X oder Methode Y (aus der Recherche) |


### 2.4 GUI

Erstellen Sie ein Mockup Ihrer GUI.  
Zeichnen Sie die wichtigen Oberflächen und beschreiben Sie deren Funktion.

**Hinweise:**
- Jeder weiß, wie ein Login aussieht – konzentrieren Sie sich auf spezifische Teile.  
- Nutzen Sie Tools wie PowerPoint, Figma, Inkscape, Paint oder WPF.  
- Denken Sie an Usability und Konsistenz mit dem Use-Case-Diagramm.  
- Vermeiden Sie, dass ein Teammitglied nur GUI „malt“ ohne zu programmieren.

## 3. Realisierung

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

- Arbeiten Sie mit anderen Teams oder Studiengängen zusammen?  
- Erstellen Sie einen Meilensteinplan (welche Funktion bis wann, durch wen?).  
- Beschreiben Sie einen Verwertungsplan: Was passiert nach Projektende?  
  (z. B. GitHub-Veröffentlichung, Startup, Bachelorarbeit, private Nutzung etc.)
- Lizenz: Überlegen Sie, ob Ihre Software Open Source sein soll (z. B. MIT-Lizenz).  Nutzen Sie ggf. ein Online-Tool zur Lizenzerstellung: https://choosealicense.com/

## Letzter Check

✅ Sind alle Use Cases aus dem Diagramm im Klassendiagramm enthalten?  
✅ Passen GUI und Komponenten zusammen?  
✅ Rechtschreibung und konsistente Namen geprüft?

> Ihre Spezifikation ist eine ernsthafte Planung — behandeln Sie sie so!  
> Änderungen während der Entwicklung sind normal, aber Ihre Spec dient als verbindliche Grundlage.

Werfen Sie die Spec nicht weg, die ist „ernst gemeint“: es ist völlig okay und normal, wenn am Ende des Semesters eine Klasse dann doch anders aussieht als ursprünglich geplant. Dennoch ist Ihre Spec eine ernst gemeinte Planung, an die Sie sich grundsätzlich halten sollten. In der Berufswelt stellt eine Spec einen Vertrag mit Ihrem Auftraggeber dar, der eine Einhaltung aller Versprechen im Dokument verlangt! Insbesondere sollten Sie Ihre Priorisierung, Ihren Meilensteinplan und Ihre Testing- und Verwertungsstrategie nicht aus den Augen verlieren – bzw. von vornherein so schreiben, dass Sie sich wirklich daran halten (können).