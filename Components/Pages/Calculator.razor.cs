using Microsoft.AspNetCore.Components;

namespace MauiApp2.Components.Pages
{
    public partial class Calculator
    {
        public double Number1 { get; set; }
        public double Number2 { get; set; }
        public double Result { get; set; }
        public string ErrorMessage { get; set; }

        private void Add()
        {
            ResetError();
            Result = Number1 + Number2;
        }

        private void Subtract()
        {
            ResetError();
            Result = Number1 - Number2;
        }

        private void Multiply()
        {
            ResetError();
            Result = Number1 * Number2;
        }

        private void Divide()
        {
            ResetError();
            if (Number2 == 0)
            {
                ErrorMessage = "Cannot divide by zero.";
            }
            else
            {
                Result = Number1 / Number2;
            }
        }

        private void ResetError()
        {
            ErrorMessage = string.Empty;
        }
    }
}
