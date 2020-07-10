using Common.Database;
using Common.UserInterface.Log;
using Common.UserInterface.Utils;
using StoxTax.Core;
using System;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace StoxTax.View.Import
{
    class ImportViewModel : INotifyPropertyChanged
    {
        private readonly ITransactionParser parser;
        private readonly IDatabaseComponent<Transaction> databaseComponent;
        private readonly ILogger logger;

        public event PropertyChangedEventHandler? PropertyChanged;

        public ImportViewModel(ITransactionParser parser, IDatabaseComponent<Transaction> databaseComponent, ILogger logger)
        {
            this.parser = parser;
            this.databaseComponent = databaseComponent;
            this.logger = logger;
            LoadedCommand = new CustomCommand(OnLoadAsync, logger);
            PasteCommand = new CustomCommand(PasteTransactionAsync, logger);
            ImportCommand = new CustomCommand(ImportTransactionAsync, _ => Transaction != null, logger);
        }

        public ICommand LoadedCommand { get; }
        public ICommand PasteCommand { get; }
        public ICommand ImportCommand { get; }
        public Transaction? Transaction { get; set; }
               
        private Task OnLoadAsync(object arg)
        {
            Transaction = null;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Transaction)));

            return Task.CompletedTask;
        }

        private Task PasteTransactionAsync(object arg)
        {
            var rawTransaction = Clipboard.GetText();
            var transaction = parser.ParseTransaction(rawTransaction);
            Transaction = transaction;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Transaction)));

            return Task.CompletedTask;
        }

        private async Task ImportTransactionAsync(object arg)
        {
            if (Transaction is null)
            {
                return;
            }

            try
            {
                using (var tokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(2)))
                {
                    await databaseComponent.CreateItemAsync(Transaction, tokenSource.Token);
                    Transaction = null;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Transaction)));
                }
            }
            catch (TaskCanceledException)
            {
                await logger.LogErrorAsync("Transaction import has timed out.");
            }
            catch (InvalidOperationException ex)
            {
                await logger.LogWarningAsync("Duplicate transaction", ex);
            }
            catch(Exception ex)
            {
                await logger.LogErrorAsync("Error during import", ex);
            }
        }
    }
}
