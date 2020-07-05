using Common.UserInterface.Log;
using Common.UserInterface.Utils;
using StoxTax.Core;
using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace StoxTax.View.Import
{
    class ImportViewModel : INotifyPropertyChanged
    {
        private readonly ITransactionParser parser;

        public event PropertyChangedEventHandler? PropertyChanged;

        public ImportViewModel(ITransactionParser parser, Logger logger)
        {
            this.parser = parser;

            PasteCommand = new CustomCommand(PasteTransactionAsync, logger);
        }

        public ICommand PasteCommand { get; }
        public Transaction? Transaction { get; set; }


        private Task PasteTransactionAsync(object arg)
        {
            var rawTransaction = Clipboard.GetText();
            var transaction = parser.ParseTransaction(rawTransaction);
            Transaction = transaction;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Transaction)));

            return Task.CompletedTask;
        }
    }
}
