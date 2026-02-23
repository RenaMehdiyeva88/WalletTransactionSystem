using Microsoft.EntityFrameworkCore;
using WalletTransactionSystem.BLL.Services;
using WalletTransactionSystem.DAL;
using WalletTransactionSystem.DAL.Interfaces;
using WalletTransactionSystem.DAL.Repositories;

namespace WalletTransactionSystem
{
    public class Program
    {
        private IWalletService _walletService;
        private ITransactionService _txService;
        private int? _currentWalletId;

        static void Main()
        {
            string connectionString =
                "Server=DESKTOP-AT927PS;Database=WalletDB;Trusted_Connection=True;TrustServerCertificate=True;";
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlServer(connectionString)
                .Options;

            var context = new AppDbContext(options);
            IWalletRepository walletRepo = new EfWalletRepository(context);
            ITransactionRepository txRepo = new EfTransactionRepository(context);
            ITransactionService txService = new TransactionService(txRepo);
            IWalletService walletService = new WalletService(walletRepo, txService);

            var program = new Program
            {
                _walletService = walletService,
                _txService = txService
            };

            program.Menu();
        }

        public void Menu()
        {
            while (true)
            {
                Console.WriteLine("\n1. Create Wallet");
                Console.WriteLine("2. Select Wallet");
                Console.WriteLine("3. Deposit");
                Console.WriteLine("4. Withdraw");
                Console.WriteLine("5. Block Wallet");
                Console.WriteLine("6. Show All Wallets");
                Console.WriteLine("7. Show Transactions");
                Console.WriteLine("0. Exit");
                Console.Write("Choice: ");

                switch (Console.ReadLine())
                {
                    case "1": CreateWallet(); break;
                    case "2": SelectWallet(); break;
                    case "3": Deposit(); break;
                    case "4": Withdraw(); break;
                    case "5": BlockWallet(); break;
                    case "6": ShowWallets(); break;
                    case "7": ShowTransactions(); break;
                    case "0": return;
                    default: Console.WriteLine("Invalid choice."); break;
                }
            }
        }

        public void CreateWallet()
        {
            Console.Write("Owner name: ");
            var name = Console.ReadLine();

            try
            {
                _walletService.CreateWallet(name);
                Console.WriteLine("Wallet created.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void SelectWallet()
        {
            ShowWallets();
            Console.Write("Wallet ID: ");

            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID.");
                return;
            }

            if (!_walletService.GetAllWallets().Any(w => w.Id == id))
            {
                Console.WriteLine("Wallet not found.");
                return;
            }

            _currentWalletId = id;
            Console.WriteLine($"Selected wallet {id}");
        }

        public void Deposit()
        {
            if (!EnsureSelected()) return;

            Console.Write("Amount: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal amount))
            {
                Console.WriteLine("Invalid amount.");
                return;
            }

            try
            {
                _walletService.Deposit(_currentWalletId.Value, amount);
                Console.WriteLine("Deposit successful.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void Withdraw()
        {
            if (!EnsureSelected()) return;

            Console.Write("Amount: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal amount))
            {
                Console.WriteLine("Invalid amount.");
                return;
            }

            try
            {
                _walletService.Withdraw(_currentWalletId.Value, amount);
                Console.WriteLine("Withdraw successful.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void BlockWallet()
        {
            if (!EnsureSelected()) return;

            try
            {
                _walletService.BlockWallet(_currentWalletId.Value);
                Console.WriteLine("Wallet blocked.");
                _currentWalletId = null;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void ShowWallets()
        {
            var wallets = _walletService.GetAllWallets();

            foreach (var w in wallets)
            {
                var selected = (_currentWalletId == w.Id) ? "<-- Selected" : "";
                var status = w.IsBlocked ? "BLOCKED" : "ACTIVE";

                Console.WriteLine($"{w.Id} | {w.OwnerName} | {w.Balance} | {status} {selected}");
            }
        }

        public void ShowTransactions()
        {
            if (!EnsureSelected())
                return;

            var txs = _txService.GetByWallet(_currentWalletId.Value);
            foreach (var t in txs)
                Console.WriteLine($"{t.Id} | {t.Type} | {t.Amount} | {t.Date}");
        }

        public bool EnsureSelected()
        {
            if (_currentWalletId == null)
            {
                Console.WriteLine("Select wallet first.");
                return false;
            }
            return true;
        }
    }
}