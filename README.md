# Banking (WinForms)

Kleine Banking-Demo als **Windows Forms**-Anwendung mit einfachen Konto-Operationen.

## Funktionen

- Einzahlung auf ein Konto
- Abhebung von einem Konto (nur bis zum aktuellen Kontostand)
- Transaktionsprotokoll für ausgeführte Buchungen

## Projektstruktur

- `/home/runner/work/Banking/Banking/fskdshgksjgdcbvdksjrgt/` – C#-WinForms-Projekt
- `/home/runner/work/Banking/Banking/fskdshgksjgdcbvdksjrgt/Konto.cs` – Konto-Logik (Einzahlen/Abheben/Protokoll)
- `/home/runner/work/Banking/Banking/fskdshgksjgdcbvdksjrgt/Form1.cs` – UI-Eventhandling
- `/home/runner/work/Banking/Banking/fskdshgksjgdcbvdksjrgt/Form1.Designer.cs` – UI-Layout (Designer)

## Voraussetzungen

- .NET SDK 10
- Windows (Target Framework: `net10.0-windows`)

## Starten

Im Repository-Root ausführen:

```bash
dotnet run --project /home/runner/work/Banking/Banking/fskdshgksjgdcbvdksjrgt/Banking.csproj
```

## Hinweise

- Das Projekt ist auf Windows-Targeting ausgelegt und lässt sich auf Linux/macOS ohne zusätzliche Einstellungen nicht direkt bauen.
