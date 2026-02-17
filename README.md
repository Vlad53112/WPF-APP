# 🏦 BankManager — Aplicație Bancară Desktop (WPF + SQLite)

> Aplicație de tip client-bancă dezvoltată în **C# / WPF**, cu bază de date **SQLite** prin **Entity Framework Core**. Permite autentificarea clienților și gestionarea completă a conturilor, cardurilor, creditelor, filialelor și tichetelor de suport.

---

## 📋 Cuprins

- [Tehnologii utilizate](#-tehnologii-utilizate)
- [Arhitectura proiectului](#-arhitectura-proiectului)
- [Baza de date](#-baza-de-date)
- [Funcționalități](#-funcționalități)
  - [Autentificare](#1-autentificare--mainwindow)
  - [Dashboard](#2-dashboard)
  - [Credite](#3-credite)
  - [Carduri](#4-carduri)
  - [Filiale](#5-filiale)
  - [Tichete de suport](#6-tichete-de-suport)
- [Date de test (Seed Data)](#-date-de-test-seed-data)
- [Instalare și rulare](#-instalare-și-rulare)

---

## 🛠 Tehnologii utilizate

| Tehnologie | Rol |
|---|---|
| C# / .NET 8 | Limbajul principal de programare |
| WPF (Windows Presentation Foundation) | Framework UI desktop |
| Entity Framework Core 8 | ORM pentru accesul la baza de date |
| SQLite | Baza de date locală (`Product.db`) |
| Microsoft.Extensions.DependencyInjection | Injectare dependențe (DI) |
| MVVM (partial) | Pattern arhitectural: Binding, Commands, INotifyPropertyChanged |

---

## 🗂 Arhitectura proiectului

```
ProectGeneral/
│
├── App.xaml / App.xaml.cs          ← Punct de intrare, configurare DI și DbContext
│
├── MainWindow.xaml / .cs           ← Fereastra de Login
├── Principala.xaml / .cs           ← Fereastra principală (meniu lateral + Frame navigare)
│
├── Dashboard.xaml / .cs            ← Pagina principală cu conturi, tranzacții, credite
├── Credite.xaml / .cs              ← Gestionare credite
├── Carduri.xaml / .cs              ← Gestionare carduri
├── Filiale.xaml / .cs              ← Căutare filiale
├── Tiket.xaml / .cs                ← Gestionare tichete de suport
├── Inseraretiket.xaml / .cs        ← Formular creare/editare tichet
│
└── BazaDate/
    ├── BancaDb.cs                  ← DbContext EF Core + Seed Data
    ├── Adresa.cs                   ← Model: adresă
    ├── Card.cs                     ← Model: card bancar
    ├── Client.cs                   ← Model: client
    ├── Cont.cs                     ← Model: cont bancar
    ├── Credit.cs                   ← Model: credit
    ├── Dobinda.cs                  ← Model: dobândă credit
    ├── Filiala.cs                  ← Model: filială bancă
    ├── Status.cs                   ← Model: status credit
    ├── Tiketu.cs                   ← Model: tichet suport
    ├── Tranzactie.cs               ← Model: tranzacție bancară
    ├── SolicitCard.xaml / .cs      ← Formular emitere card nou
    └── SolicitCredit.xaml / .cs    ← Formular solicitare credit
```

---

## 🗄 Baza de date

Baza de date SQLite (`Product.db`) este creată automat la prima rulare folosind `Database.EnsureCreated()`. Schema include 10 tabele principale:


![image](Img/BazaDate.png)


### Modele principale

#### `Client`
```csharp
public class Client {
    public int IDClient { get; set; }
    public string Nume { get; set; }
    public string Prenume { get; set; }
    public string CNP { get; set; }
    public DateTime DataNasterii { get; set; }
    public string Email { get; set; }
    public string Parola { get; set; }
    public bool EsteActiv { get; set; }
    public int IDAdresa { get; set; }
}
```

#### `Cont`
```csharp
public class Cont {
    public int IDCont { get; set; }
    public int IDClient { get; set; }
    public string IBAN { get; set; }
    public string TipCont { get; set; }   // "Curent" / "Economii"
    public double Sold { get; set; }
    public string Moneda { get; set; }    // RON / EUR / USD
}
```

#### `Credit`
```csharp
public class Credit {
    public int IDCredit { get; set; }
    public int IDClient { get; set; }
    public string TipCredit { get; set; }
    public decimal Suma { get; set; }
    public int Perioada { get; set; }     // în luni
    public DateTime DataAcordarii { get; set; }
}
```

---

## 🚀 Funcționalități

### 1. Autentificare — `MainWindow`

Fereastra de login permite accesul securizat pe baza emailului și parolei stocate în baza de date.

![image](Img/Logare.png)

**Funcționalitate:**
- Câmpurile au placeholder-uri animate (dispar la scriere)
- Validare: câmpurile nu pot fi goale
- Căutare client după `Email` și `Parola` în `BancaDb.Clienti`
- La autentificare reușită: se deschide `Principala`, `MainWindow` se ascunde
- Butonul **"Forgot password?"** — acces rapid cu contul demo predefinit (`andrei.popescu@mail.com`)

---

### 2. Dashboard

Pagina principală afișată după login, cu o vedere de ansamblu asupra situației financiare.

![image](Img/Dashbord.png)

**Funcționalitate detaliată:**

- **Selecție cont activ** — carduri clickabile afișează IBAN, sold și monedă. La click, tranzacțiile se reîncarcă pentru contul selectat
- **Tranzacții recente** — ultimele 15 tranzacții asociate contului selectat (ieșiri și intrări). Coloane: Cont Sursă, Cont Destinație, Sumă, Data, Tip, Descriere, Monedă
- **Sortare interactivă** — click pe antetul coloanei sortează ascendent/descendent. Săgeți vizuale (🟢 ▲ ascendent, 🔴 ▼ descendent) sunt afișate în header
- **Credite active** — lista tuturor creditelor clientului cu suma, data acordării, perioada totală și **lunile rămase estimate**
- **Convertor `LuniRamaseConverter`** — calculează și colorează lunile rămase din credit:
  - 🟢 Verde: mai mult de 6 luni rămase
  - 🟠 OrangeRed: 1–6 luni rămase
  - ⚫ Gri: credit finalizat (0 luni)

---

### 3. Credite

Pagina de gestionare a creditelor permite căutarea, filtrarea și solicitarea de credite noi.

![image](Img/Credite.png)

**Funcționalitate:**
- **Filtrare multi-criteriu** după tip credit (text parțial), sumă minimă și perioadă minimă
- Filtrul funcționează pe colecția locală (`ToateCreditele`) fără interogări suplimentare la DB
- Butonul **"Solicit Credit"** deschide formularul `SolicitCredit`

#### Formularul `SolicitCredit`

![image](Img/SolicitCredit.png)

**Validări:**
- Tipul creditului este obligatoriu (selectat din ComboBox: Imobiliar, Auto, Nevoi personale, Refinanțare, Ipotechar, Consum)
- Suma trebuie să fie un număr pozitiv
- Perioada: între 1 și 600 luni
- Data acordării este precompletată cu data curentă

---

### 4. Carduri

Pagina afișează toate cardurile bancare ale clientului într-un design vizual tip card fizic.

![image](Img/Carduri.png)

**Funcționalitate:**
- Afișare vizuală cu număr mascat (doar ultimele 4 cifre), dată expirare, CVV mascat (`•••`)
- Badge **ACTIV** verde pentru fiecare card
- **Blocare card** — confirmare cu MessageBox. La confirmare: cardul este șters din DB și eliminat din UI instantaneu
- Hover cu efect de iluminare (schimbare culoare fundal + bordură albastră)
- La lista goală se afișează un mesaj informativ

#### Formularul `SolicitCard`

![image](Img/SolicitCard.png)

**Validări:**
- Contul trebuie selectat din lista conturilor clientului
- Numărul cardului: exact 16 cifre
- Data expirare: format `MM/YY` (5 caractere cu `/` pe poziția 3)
- CVV: exact 3 cifre
- Tipul cardului: selectat din ComboBox (Debit / Credit / Overdraft)

---

### 5. Filiale

Pagina permite căutarea și vizualizarea filialelor băncii din toată țara.

![image](Img/Filiale.png)

**Funcționalitate:**
- Filtrare după **denumire** (conținut parțial, case-insensitive)
- Filtrare după **adresă** (combină Oraș + Stradă + Nr. Bloc în căutare)
- Date de contact complete: telefon, email, IBAN filială
- Adresele sunt încărcate cu `.Include(f => f.AdresaFiliala)` (relație EF Core)
- Animație hover (ColorAnimation background 0.2s)
- Mesaj informativ la lista goală

---

### 6. Tichete de suport

Gestionarea completă a tichetelor de suport — creare, editare, filtrare, sortare și ștergere.

![image](Img/Tiket.png)

**Funcționalitate:**
- **Creare tichet nou** — formularul `Inseraretiket` cu câmpuri: Titlu, Descriere, Stare, Data Deschiderii, Data Rezolvării
- **Editare tichet** — același formular refolosit, preumplut cu datele existente
- **Ștergere** — confirmare cu MessageBox, eliminare din DB și UI
- **Filtrare** — după titlu, descriere și status (text parțial, interogare EF Core directă)
- **Sortare** — click pe coloanele Titlu, Status, Data Deschiderii (toggle ascendent/descendent)
- Coloane: Titlu (250px), Descriere (350px), Status (120px), Data Deschiderii (150px), butoane Updatare și Ștergere

#### Formularul `Inseraretiket`

![image](Img/SolicitTiket.png)

**Validări complete:**
- Titlul: obligatoriu, minimum 3 caractere, maximum 100 caractere
- Descrierea: obligatorie, minimum 5 caractere, maximum 500 caractere
- Starea: obligatorie, doar litere și spații
- Data deschiderii: obligatorie, nu poate fi în viitor
- Data rezolvării: dacă este completată, nu poate fi anterioară datei deschiderii

---

## 🗃 Date de test (Seed Data)

Baza de date este populată automat cu date demonstrative la prima rulare:

| Entitate | Nr. înregistrări | Detalii |
|---|---|---|
| Clienți | 5 | Popescu, Ionescu, Dumitru, Radu, Georgescu |
| Adrese | 8 | Moldova (Bălți, Cahul, Soroca) + România (București, Cluj, Iași, Timișoara, Constanța) |
| Conturi | 5 | Mixaj Curent/Economii în RON, EUR, USD |
| Carduri | 5 | Visa și MasterCard |
| Credite | 5 | Imobiliar, Auto, Nevoi, Ipotechar, Personal |
| Dobânzi | 5 | 4%–7% |
| Filiale | 5 | Centrală, Cluj, Iași, Timișoara, Constanța |
| Statusuri | 5 | Aprobat, În derulare, Finalizat |
| Tichete | 5 | Rezolvat, Deschis, În curs |
| Tranzacții | 5 | Transfer și Plată în RON, EUR, USD |

### Credențiale demo

| Email | Parolă |
|---|---|
| `andrei.popescu@mail.com` | `123456` |
| `maria.ionescu@mail.com` | `123456` |
| `alex.dumitru@mail.com` | `123456` |
| `ioana.radu@mail.com` | `123456` |
| `mihai.georgescu@mail.com` | `123456` |

---

## ⚙️ Instalare și rulare

### Cerințe
- Visual Studio 2022 (sau 2019 cu .NET 8 SDK)
- .NET 8 SDK instalat
- Windows 10/11 (WPF este Windows-only)

### Pași

```bash
# 1. Clonează sau dezarhivează proiectul
cd ProectGeneral

# 2. Restaurează pachetele NuGet (automat la build în VS)
dotnet restore

# 3. Rulează proiectul
dotnet run
# sau deschide ProectGeneral.sln în Visual Studio și apasă F5
```

### Dependențe NuGet

```xml
<PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="8.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="8.0.0" />
```

> **Nota:** Baza de date `Product.db` este creată automat în directorul de execuție la primul launch. Nu este necesară nicio configurare manuală.

---

## 🎨 Design UI

Aplicația folosește o paletă de culori **dark banking** consistentă:

| Rol | Culoare |
|---|---|
| Fundal principal | `#0B162A` — bleumarin închis |
| Panouri card | `#0F1E42` — albastru navy |
| Sidebar | `#050F29` — aproape negru |
| Accent albastru | `#1E90FF` — albastru electric |
| Accent verde (acțiuni pozitive) | `#22C55E` — verde emerald |
| Accent roșu (acțiuni destructive) | `#DC2626` — roșu |
| Text principal | `White` |
| Text secundar | `#94A3B8` — gri-albăstrui |
| Sume financiare | `#FFD700` — auriu |

---

## 📐 Pattern-uri arhitecturale

- **Dependency Injection** — `BancaDb` și `MainWindow` înregistrate în `ServiceCollection` din `App.xaml.cs`
- **INotifyPropertyChanged** — implementat în `Dashboard` și `Tiket` pentru actualizare automată UI
- **ObservableCollection** — folosit în toate paginile pentru liste reactive
- **RelayCommand\<T\>** — implementare `ICommand` generică pentru butoane din XAML (ex: selecție cont în Dashboard)
- **IValueConverter** — `LuniRamaseConverter` pentru calculul și colorarea lunilor rămase din credit
- **Navigation via Frame** — `Principala.xaml` folosește un `Frame` cu `NavigationUIVisibility="Hidden"` pentru navigare între pagini fără bara de navigare WPF

---

*Proiect realizat cu WPF + Entity Framework Core + SQLite. Toate drepturile rezervate.*
