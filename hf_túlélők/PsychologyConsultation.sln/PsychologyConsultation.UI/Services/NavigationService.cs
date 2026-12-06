using System;
using Microsoft.UI.Xaml.Controls;

namespace PsychologyConsultation.UI.Services
{
    public class NavigationService
    {
        private readonly Frame _frame;

        public NavigationService(Frame frame)
        {
            _frame = frame;
        }

        public void NavigateTo(Type pageType)
        {
            _frame.Navigate(pageType);
        }

        public void GoBack()
        {
            if (_frame.CanGoBack)
            {
                _frame.GoBack();
            }
        }

        public void ClearHistory()
        {
            _frame.BackStack.Clear();
        }
    }
}