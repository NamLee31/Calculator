using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;
using App1.ViewModels;

namespace App1.Models
{
    internal class CalculatorModel
    {
        public CalculatorModel()
        {
            CurrentInput = "0";
            PreviousInput = "";
            Operation = "";
            IsNewInput = true;
            CurrentFilePath = "";
            Result = "";
            FullOperation = "";
        }
        public string CurrentInput { get; set; }
        public string PreviousInput { get; set; }
        public string Operation { get; set; }
        public string Result { get; set; }
        public string FullOperation { get; set; }

        public bool IsNewInput { get; set; }
        public string CurrentFilePath { get; set; }
        
        public void NumberPress(string number)
        {
            if (IsNewInput)
            {
                CurrentInput = number;
                IsNewInput = false;
            }
            else
            {
                CurrentInput += number;
            }
        }

        public void OperationPress(string operation)
        {
            PreviousInput = CurrentInput;
            CurrentInput = "0";
            Operation = operation;
            IsNewInput = true;
        }

        public void EqualsPress()
        {
            if (string.IsNullOrEmpty(Operation))
            {
                FullOperation = CurrentInput + "=";
                Result = CurrentInput;
                return;
            }

            double previous = double.Parse(PreviousInput);
            double current = double.Parse(CurrentInput);

            switch (Operation)
            {
                case "+":
                    Result = Math.Round(previous + current,8).ToString();
                    break;
                case "-":
                    Result = Math.Round(previous - current,8).ToString();
                    break;
                case "*":
                    Result = Math.Round(previous * current,8).ToString();
                    break;
                case "/":
                    if (current != 0)
                        Result = Math.Round(previous / current,8).ToString();
                    else
                    {
                        Result = "Error";
                        return;
                    }
                    break;
            }
            CurrentInput = Result;
            FullOperation = previous + Operation + current + "=";
            PreviousInput = "";
            Operation = "";
            IsNewInput = true;

        }
        public void Clear()
        {
            CurrentInput = "0";
            PreviousInput = "";
            Operation = "";
            IsNewInput = true;
        }

        public void ClearEntry()
        {
            if (IsNewInput)
                return;
            CurrentInput = "0";
            IsNewInput = true;
        }

        public void Backspace()
        {
            if (IsNewInput)
                return;

            if (CurrentInput.Length > 1)
            {
                CurrentInput = CurrentInput.Remove(CurrentInput.Length - 1, 1);
            }
            else
            {
                CurrentInput = "0";
                IsNewInput = true;
            }
        }

        public void SignPress()
        {
            double value = double.Parse(CurrentInput);
            value = -value;
            CurrentInput = value.ToString();
        }

        public void DecimalPress()
        {
            if (IsNewInput)
            {
                CurrentInput = "0.";
                IsNewInput = false;
            }
            else if (!CurrentInput.Contains("."))
            {
                CurrentInput += ".";
            }
        }

        public void SpecialButton(string function)
        {
            double value = double.Parse(CurrentInput);
            switch(function)
            {
                case "Percent":
                    value /= 100;
                    break;
                case "Inverse":
                    value = 1 / value;
                    break;
                case "Square":
                    value = value * value;
                    break;
                case "Squareroot":
                    value = Math.Sqrt(value);
                    break;
            }
            CurrentInput = value.ToString();

        }


    }
}
