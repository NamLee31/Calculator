using App1.Models;
using App1.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Threading;

namespace App1.ViewModels
{

    class MainViewModels : ObservableObject
    {
        private DispatcherTimer _timer;
        private string _timeNow;
        private object _currentView;
        MainModels mainmodel = new MainModels();
        private Calculator _calculator;
        private Stopwatch _stopwatch;
        public CalculatorViewModel _calculatorVM;
        public StopwatchViewModel _stopwatchVM;

        public string TimeNow
        {
            get { return _timeNow; }
            set
            {
                if (value != _timeNow)
                {
                    _timeNow = value;
                    OnPropertyChanged(nameof(TimeNow));
                }
            }
        }

        public object CurrentView
        {
            get => _currentView;
            set
            {
                _currentView = value;
                OnPropertyChanged(nameof(CurrentView));
            }
        }
        public MainViewModels()
        {
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += (s, e) =>
            {
                TimeNow = mainmodel.GetTime();
            };
            _timer.Start();
            _calculatorVM = new CalculatorViewModel();
            _stopwatchVM = new StopwatchViewModel();
            _calculator = new Calculator();
            _calculator.DataContext = _calculatorVM;
            _stopwatch = new Stopwatch();
            _stopwatch.DataContext = _stopwatchVM;
            CurrentView = _calculator;
            
        }

        public IRelayCommand ShowStopwatch
        {
            get
            {
                return new RelayCommand(() =>
                {
                    CurrentView = _stopwatch;
                });
            }
        }

        public IRelayCommand ShowCalculator
        {
            get
            {
                return new RelayCommand(() =>
                {
                    CurrentView = _calculator;
                });
            }
        }


    }
}

