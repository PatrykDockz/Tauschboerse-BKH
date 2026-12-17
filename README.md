# Tauschboerse-BKH

Probeprojekt für die Berufsschule.

## Projekt auf einem Windows-PC öffnen

### Voraussetzungen

- Windows 10 oder 11
- Visual Studio 2022 (Community ist kostenlos) mit der Workload **.NET-Desktopentwicklung** und dem **.NET 8 SDK**
- Internetverbindung beim ersten Öffnen, damit Visual Studio die benötigten NuGet-Pakete herunterladen kann

### Schritte

1. Öffne das [GitHub-Projekt](https://github.com/PatrykDockz/Tauschboerse-BKH) und wähle **Code > Download ZIP**.
2. Entpacke die heruntergeladene ZIP-Datei auf dem PC.
3. Öffne in Visual Studio die Datei `Tauschboerse BKH/Tauschboerse.sln`.
4. Warte, bis Visual Studio die NuGet-Pakete wiederhergestellt hat.
5. Starte das Programm mit **F5** (oder über **Debuggen > Debuggen starten**).

Die Access-Datenbank `DBTauschboerseJRPP.accdb` ist im Projekt enthalten und wird beim Erstellen automatisch in den Programmordner kopiert. Sie muss nicht separat heruntergeladen werden.

### Falls die Datenbank nicht geöffnet werden kann

Die Anwendung benötigt den Microsoft-ACE-OLE-DB-Provider `Microsoft.ACE.OLEDB.12.0`, um die Access-Datei zu lesen. Falls beim Start eine Meldung erscheint, dass dieser Provider nicht registriert ist, installiere die Microsoft Access Runtime beziehungsweise Access Database Engine in einer zur Anwendung passenden 32- oder 64-Bit-Version und starte Visual Studio danach neu.