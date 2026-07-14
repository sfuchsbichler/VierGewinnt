# Vier Gewinnt

Eine klassische Vier-Gewinnt-Umsetzung als Windows-Anwendung (C# / WinForms) mit eigener Zeichenlogik, Tastatursteuerung und Punktezählung über mehrere Runden.

## Screenshot / Demo

![Vier Gewinnt Gameplay](VierGewinntAnimation.gif)

## Funktionen

- **Spielfeld (7 Spalten × 6 Reihen)**, komplett selbst gezeichnet (GDI+), kein vorgefertigtes UI-Steuerelement
- **Tastatursteuerung:** Pfeiltasten (bzw. A/D) zum Bewegen des Zeigers, Leertaste zum Fallenlassen des Steins
- **Automatische Gewinnprüfung** in alle vier Richtungen: horizontal, vertikal und beide Diagonalen
- **Erkennung von Unentschieden**, wenn das Spielfeld komplett gefüllt ist
- **Punktezählung** für beide Spieler (Rot/Gelb) über mehrere Runden hinweg
- **Neustart per Tastendruck** (R), Startspieler wechselt automatisch mit jeder neuen Runde

## Technologien

- C# (.NET, Windows Forms)
- GDI+ für die eigene Zeichenlogik (`Graphics`, `FillEllipse`)
- Objektorientierte Trennung von Spiellogik (`cls_VierGewinnt`) und Darstellung/Steuerung (`frm_Vier_Gewinnt`)

## Architektur

Die Spiellogik ist komplett von der GUI getrennt:

- **`cls_VierGewinnt`** – enthält den kompletten Spielzustand (Spielfeld, Zeigerposition, Punktestand) sowie die Logik zum Fallenlassen der Steine, zur Gewinnprüfung und zum Zurücksetzen des Spiels
- **`frm_Vier_Gewinnt`** – reines Steuerungs- und Anzeige-Formular, verarbeitet Tastatureingaben und ruft die Zeichenmethode der Spiellogik im `Paint`-Event auf

Die Gewinnprüfung durchsucht bei horizontalen und vertikalen Vierer-Reihen gezielt nur die Reihe bzw. Spalte des zuletzt gefallenen Steins. Für beide Diagonalen-Richtungen wird das gesamte Spielfeld nach gültigen Vierer-Kombinationen durchsucht.

## Was ich dabei gelernt habe

- Eigene Zeichenlogik mit GDI+ statt fertiger UI-Komponenten
- Umsetzung einer vollständigen Gewinnprüfung in alle vier Richtungen (horizontal, vertikal, beide Diagonalen)
- Sauberer Umgang mit Properties zur Kapselung von Spielzustand (z. B. `Rot` mit privatem Setter)
- Trennung von Spiellogik und Darstellung in getrennte Klassen

## Ausführen

1. Projekt in Visual Studio öffnen
2. Build starten (F5) – Zielplattform: Windows (.NET)
3. Steuerung: Pfeiltasten/A+D zum Bewegen, Leertaste zum Fallenlassen, R für ein neues Spiel
