# Tauschboerse-BKH

Probeprojekt für die Berufsschule.

## Projekt auf einem Windows-PC öffnen

### Voraussetzungen

- Windows 10 oder 11
- Visual Studio 2022 (Community ist kostenlos) mit der Workload **.NET-Desktopentwicklung** und dem **.NET 8 SDK**
- Internetverbindung beim ersten Öffnen, damit Visual Studio die benötigten NuGet-Pakete herunterladen kann

### Schritte

1. Öffnen Sie das [GitHub-Projekt](https://github.com/PatrykDockz/Tauschboerse-BKH) und wählen Sie **Code > Download ZIP**.
2. Entpacken Sie die heruntergeladene ZIP-Datei auf Ihrem PC.
3. Öffnen Sie in Visual Studio die Datei `Tauschboerse BKH/Tauschboerse.sln`.
4. Warten Sie, bis Visual Studio die NuGet-Pakete wiederhergestellt hat.
5. Starten Sie das Programm mit **F5** (oder über **Debuggen > Debuggen starten**).

Die Access-Datenbank `DBTauschboerseJRPP.accdb` ist im Projekt enthalten und wird beim Erstellen automatisch in den Programmordner kopiert. Sie muss nicht separat heruntergeladen werden.

### Falls die Datenbank nicht geöffnet werden kann

Die Anwendung benötigt den Microsoft-ACE-OLE-DB-Provider `Microsoft.ACE.OLEDB.12.0`, um die Access-Datei zu lesen. Falls beim Start eine Meldung erscheint, dass dieser Provider nicht registriert ist, installieren Sie die Microsoft Access Runtime beziehungsweise Access Database Engine in einer zur Anwendung passenden 32- oder 64-Bit-Version und starten Sie Visual Studio danach neu.