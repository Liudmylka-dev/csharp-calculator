# 🧮 C# Taschenrechner

![.NET](https://img.shields.io/badge/.NET-11-blue)
![Language](https://img.shields.io/badge/C%23-Programming-green)
![Type](https://img.shields.io/badge/App-Console-lightgrey)
![OOP](https://img.shields.io/badge/Concept-OOP-blueviolet)
![Status](https://img.shields.io/badge/Status-Learning-orange)
---
📸 Demo

![Demo](./image.png)

---
## 📌 Beschreibung

Ein einfacher Konsolen-Taschenrechner, geschrieben in **C#**.
Das Projekt demonstriert grundlegende Konzepte der **objektorientierten Programmierung (OOP)** anhand eines praktischen Beispiels.

---

## ⚙️ Funktionen

✔ Grundlegende arithmetische Operationen (+, -, *, /)
✔ Sichere Eingabe durch Validierung (TryParse)
✔ Schutz vor Division durch 0 mit gezielter Wiederholung der Eingabe
✔ Kontinuierlicher Ablauf durch Schleifensteuerung
✔ Flexible Benutzereingabe (j/ja, n/nein, Groß-/Kleinschreibung)
✔ Intelligente Erkennung von Eingaben wie jaaa oder neeein

---

## 🧠 Projektlogik

Der Taschenrechner arbeitet in einer Schleife und beendet sich nur dann, wenn der Benutzer dies ausdrücklich bestätigt.

Die Anwendung enthält folgende Logik:

* Eingabe der ersten Zahl mit Validierung
* Eingabe der Rechenoperation (`+`, `-`, `*`, `/`)
* Eingabe der zweiten Zahl mit Validierung
* Bei Division durch 0 wird nur die zweite Zahl erneut abgefragt
* Nach jeder Berechnung fragt das Programm, ob noch einmal gerechnet werden soll
* Antworten wie `j`, `ja`, `n`, `nein` werden akzeptiert
* Groß- und Kleinschreibung werden ignoriert
* Eingaben wie `jaaa` oder `neeein` werden erkannt und durch Rückfrage bestätigt

---

## 🧱 Projektstruktur

```
MyFirstApp/
│
├── Program.cs      // Steuerung und Benutzerinteraktion
├── Calculator.cs   // Berechnungslogik (OOP)
└── MyFirstApp.csproj
```

---

## 🧠 OOP-Konzepte

* **Klasse** → `Calculator`
* **Objekt** → `new Calculator()`
* **Methoden** → mathematische Operationen
* **Kapselung** → Trennung von Logik und UI
* **Exception Handling** → kontrollierte Fehlerbehandlung

---

## 🚀 Starten

```bash
dotnet run
```

---

## 💡 Beispiel

```
Gib mir die erste Zahl ein: 10
Gib mir die Operation (+, -, *, /): /
Gib mir die zweite Zahl ein: 2
Ergebnis: 5
```

---

## 📈 Weiterentwicklung

* GUI (Windows Forms / WPF)
* Web-Version (ASP.NET)
* Erweiterte Funktionen (Potenz, Wurzel)

---

## 👩‍💻 Autor

**Liudmyla Parkhomchuk**
C# & .NET Lernprojekt