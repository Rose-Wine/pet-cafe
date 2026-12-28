<div align="center">

<img src="src/Resources/paw.png" width="48" alt="">

# ChocoMilk Pet Café

**An offline Windows app for running a café where customers can book time with pets.**

[Download portable demo](https://github.com/Rose-Wine/pet-cafe/releases/latest/download/PetCafe-Portable.zip) · [Download Windows installer](https://github.com/Rose-Wine/pet-cafe/releases/latest/download/PetCafe-Setup.exe) · [Release notes](https://github.com/Rose-Wine/pet-cafe/releases/latest)

<img src="docs/welcome.png" width="720" alt="ChocoMilk welcome screen with a waving bear and a password field">

</div>

I built ChocoMilk as a class project in C# and Windows Forms. I wanted to bring two parts of a pet café together in one place. Staff can take food and drink orders, then look up a pet’s health and availability while arranging a customer’s visit.

## Choose a Windows download

| | [Portable demo](https://github.com/Rose-Wine/pet-cafe/releases/latest/download/PetCafe-Portable.zip) | [Installer](https://github.com/Rose-Wine/pet-cafe/releases/latest/download/PetCafe-Setup.exe) |
|---|---|---|
| Best for | Trying the project | Starting with your own records |
| First run | Extract the whole ZIP to a writable folder. Run `Pet_Cafe.exe`. | Run setup and choose a password. |
| Login | **`demo`** (lowercase) | The password you set during installation |
| Starting data | 13 menu items, 3 customers, 3 pets, 2 orders and 1 reservation | Six empty tables on a fresh install |
| Data folder | `Data\` beside the executable | `%LOCALAPPDATA%\PetCafe\Data` |

Both editions run offline on Windows 10 or 11 with .NET Framework 4.8 or later. SQLite is bundled. The downloads are unsigned, so Windows may show a publisher warning.

## Try a sample order

1. Open the portable demo and sign in with **`demo`**.
2. Choose **Order → Order History**, select order **1** and click **View**.
3. Check Alex’s order. Two lattes at 4,000 K each and one muffin at 5,000 K add up to **13,000 K**. Click **Generate Bill** to open the printable bill.
4. Under **Report**, choose the date shown on the order and click **Generate Daily Sale Report**. The two sample orders total **21,700 K** before any changes.

![Order history showing Alex’s two lattes, one muffin and 13,000 K total](docs/history.png)

## Explore the café

| Screen | What you can do |
|---|---|
| Customer | Manage contact details and look up past visits by customer ID or name. |
| Pet | Search profiles by breed, type, health status or availability. |
| Menu | Filter by category and maintain item names and prices. |
| Order | Add or remove items, review past orders, cancel an order or print a bill. |
| Reservation | Book a table, choose a pet session and review the reservation summary. Enter times as `HH:mm:ss`. |
| Report | Review daily sales by item, print the report or export it as CSV. |

<details>
<summary><strong>See the menu and a sample bill</strong></summary>

![Menu management with category search and 13 café items](docs/menu.png)

![Printable bill with itemized prices, quantities and a CSV export option](docs/bill.png)

</details>

## How it works

The original Visual Studio 2012 project used SQL Server on an Ubuntu virtual machine and Crystal Reports. This edition keeps the WinForms design and moves storage and reporting onto the Windows computer.

- [Database schema](src/Schema.sql) defines six tables and three views for orders, reservations and daily sales.
- [Order calculations](src/OrderTotals.cs) update the order lines and saved total in one transaction. Removing the last item brings the total back to zero.
- [Reports](src/Reports.cs) use the recorded subtotals to calculate historical unit prices, so a later menu price change leaves past bills intact.

### Build and test

1. Open [Pet_Cafe.sln](Pet_Cafe.sln) in Visual Studio 2022 with **.NET desktop development** and the **.NET Framework 4.8 targeting pack**.
2. Select **Release** and **Any CPU**, then build the solution. Running from Visual Studio starts with an empty local database and the `demo` login.
3. To run the [packaging tests](Check.cs) and build both releases, install Inno Setup 6.7.3 and run the following from the repository root in PowerShell 7. Adjust the compiler path to match your installation.

```powershell
.\Package.ps1 -Compiler "C:\Program Files (x86)\Inno Setup 6\ISCC.exe"
```

The script checks isolated copies of the app, loads [fictional sample data](Demo.sql) for the portable ZIP and writes both packages to `release\`. The [installer](PetCafe.iss) excludes the demo database. The [SQLite provider](https://www.nuget.org/packages/Stub.System.Data.SQLite.Core.NetFramework/1.0.119) and its x86 and x64 libraries are bundled in `lib\`.

### Backups and privacy

Close the app and copy the entire data folder before updating. Extract portable updates into a new folder to avoid replacing your records. Reinstalling under the same Windows account keeps the installed data and password.

The installed edition stores a salted password verifier. The SQLite file itself is unencrypted. Use fictional data in the public demo and keep personal database files out of Git.

## Project history

I designed and wrote the original class project independently. I later used AI assistance for maintenance, the offline conversion and Windows packaging.
