# WalletTransactionSystem

A C# (.NET) console application for managing digital wallets and their transactions, backed by Entity Framework Core and SQL Server. It supports creating wallets, depositing and withdrawing funds, blocking wallets, and viewing full transaction history per wallet.

## Features

- Create a new wallet for an owner
- Select an active wallet to work with
- Deposit funds into the selected wallet
- Withdraw funds from the selected wallet
- Block a wallet (prevents further transactions)
- View all wallets with balance and status (Active / Blocked)
- View the full transaction history for the selected wallet

## Technologies

- C#
- .NET
- Console application
- Entity Framework Core
- SQL Server
- Layered architecture (DAL / BLL / UI) with repository and service patterns

## Architecture

The solution is split into three projects:

- **WalletTransactionSystem.DAL** — Data Access Layer: `AppDbContext`, entities, and EF Core repositories (`EfWalletRepository`, `EfTransactionRepository`).
- **WalletTransactionSystem.BLL** — Business Logic Layer: `WalletService` and `TransactionService`.
- **WalletTransactionSystem.UI** — Presentation Layer: the console menu and user interaction.

## Requirements

- .NET SDK installed (https://dotnet.microsoft.com/download)
- SQL Server (LocalDB or full instance)
- Important: the connection string is currently hardcoded in `Program.cs` (`Server=DESKTOP-AT927PS;Database=WalletDB;...`). Update it to match your own SQL Server instance before running.

## Installation and Run

git clone https://github.com/RenaMehdiyeva88/WalletTransactionSystem.git
cd WalletTransactionSystem/WalletTransactionSystem.UI

Update the connection string in `Program.cs` to point to your SQL Server instance, then apply migrations (if available) and run:

dotnet ef database update
dotnet run

## Usage Example

After running the program, a menu will appear:

1. Create Wallet
2. Select Wallet
3. Deposit
4. Withdraw
5. Block Wallet
6. Show All Wallets
7. Show Transactions
0. Exit
Choice:

Start by creating a wallet, then select it to deposit, withdraw, or view its transaction history.

## Project Structure

WalletTransactionSystem/
├── WalletTransactionSystem.DAL/
│   ├── AppDbContext.cs
│   ├── Interfaces/               # IWalletRepository, ITransactionRepository
│   └── Repositories/             # EfWalletRepository, EfTransactionRepository
├── WalletTransactionSystem.BLL/
│   └── Services/                 # WalletService, TransactionService
├── WalletTransactionSystem.UI/
│   └── Program.cs                # Entry point, console menu
└── README.md

## Author

RenaMehdiyeva88 (https://github.com/RenaMehdiyeva88)
