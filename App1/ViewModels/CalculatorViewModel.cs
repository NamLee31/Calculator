using App1.Models;
using App1.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Printing;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace App1.ViewModels
{
    internal class CalculatorViewModel : ObservableObject
    {
        private CalculatorModel _calmodel;
        private string _displayText1;
        private string _displayText2;
        private Visibility _historyVisible = Visibility.Hidden;
        private string _historyText;

        public CalculatorViewModel()
        {
            _calmodel = new CalculatorModel();
            DisplayText1 = _calmodel.CurrentInput;
            HistoryText = "Calculator History:";

            NumberCommand = new RelayCommand<object>(NumberPressed);
            OperationCommand = new RelayCommand<object>(OperationPressed);
            EqualsCommand = new RelayCommand (EqualsPressed);
            ClearCommand = new RelayCommand (ClearPressed);
            ClearEntryCommand = new RelayCommand (ClearEntryPressed);
            BackspaceCommand = new RelayCommand (BackspacePressed);
            SignCommand = new RelayCommand (SignPressed);
            SpecialCommand = new RelayCommand<object>(SpecialPressed);
            HistoryCommand = new RelayCommand(HistoryPressed);



        }

        public string DisplayText1
        {
            get => _displayText1;
            set
            {
                if (_displayText1 != value)
                {
                    _displayText1 = value;
                    OnPropertyChanged(nameof(DisplayText1));
                }
            }
        }

        public string DisplayText2
        {
            get => _displayText2;
            set
            {
                if (_displayText2 != value)
                {
                    _displayText2 = value;
                    OnPropertyChanged(nameof(DisplayText2));
                }
            }
        }

        public Visibility HistoryVisible
        {
            get => _historyVisible;
            set
            {
                if (_historyVisible != value)
                {
                    _historyVisible = value;
                    OnPropertyChanged(nameof(HistoryVisible));
                }
            }
        }

        public string HistoryText
        {
            get => _historyText;
            set
            {
                if (_historyText != value)
                {
                    _historyText = value;
                    OnPropertyChanged(nameof(HistoryText));
                }
            }
        }

        public string CurrentFilePath
        {
            get => _calmodel.CurrentFilePath;
            set
            {
                _calmodel.CurrentFilePath = value;
                OnPropertyChanged(nameof(CurrentFilePath));
            }
        }

        #region RelayCommand
        public IRelayCommand<object> NumberCommand { get;}
        public IRelayCommand<object> OperationCommand { get; }
        public IRelayCommand EqualsCommand { get; }
        public IRelayCommand ClearCommand { get; }
        public IRelayCommand ClearEntryCommand { get; }
        public IRelayCommand BackspaceCommand { get; }
        public IRelayCommand SignCommand { get; }
        public IRelayCommand<object> SpecialCommand { get; }
        public IRelayCommand HistoryCommand { get; }

        #endregion



        private void NumberPressed(object parameter)
        {
            string number = parameter.ToString();
            _calmodel.NumberPress(number);
            DisplayText1 = _calmodel.CurrentInput;
        }
        private void OperationPressed(object parameter)
        {
            string operation = parameter.ToString();
            if (!string.IsNullOrEmpty(_calmodel.Operation) &&! (_calmodel.IsNewInput))
            {
                EqualsPressed();
            }
                _calmodel.OperationPress(operation);
                DisplayText2 = _calmodel.PreviousInput + _calmodel.Operation;
                DisplayText1 = _calmodel.CurrentInput;
        }

        private void EqualsPressed()
        {
            _calmodel.EqualsPress();
            DisplayText2 = _calmodel.FullOperation;
            DisplayText1 = _calmodel.Result;
            HistoryText += "\n[" + DateTime.Now.ToString("HH:mm:ss") + "]: " + DisplayText2 + DisplayText1;
            _calmodel.PreviousInput = "";
            _calmodel.Operation = "";
            _calmodel.IsNewInput = true;
        }

        private void ClearPressed()
        {
            _calmodel.Clear();
            DisplayText1 = _calmodel.CurrentInput;
            DisplayText2 = _calmodel.PreviousInput;
        }

        private void ClearEntryPressed()
        {
            _calmodel.ClearEntry();
            DisplayText1 = _calmodel.CurrentInput;
        }

        public void BackspacePressed()
        {
            _calmodel.Backspace();
            DisplayText1 = _calmodel.CurrentInput;
        }
         public void SpecialPressed(object parameter)
        {
            string function = parameter.ToString();
            _calmodel.SpecialButton(function);
            DisplayText1 = _calmodel.CurrentInput;
        }

        public void SignPressed()
        {
            _calmodel.SignPress();
            DisplayText1 = _calmodel.CurrentInput;
        }

        public void DecimalPressed()
        {
            _calmodel.DecimalPress();
            DisplayText1 = _calmodel.CurrentInput;
        }
         public void HistoryPressed()
        {
            if (HistoryVisible == Visibility.Visible)
                HistoryVisible = Visibility.Hidden;
            else
                HistoryVisible = Visibility.Visible;
        }
    }
}

