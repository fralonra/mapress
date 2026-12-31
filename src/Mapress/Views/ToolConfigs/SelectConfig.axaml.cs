using Mapress.ViewModels;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Mapress.Views;

public partial class SelectConfig : ReactiveUserControl<SelectConfigViewModel>
{
    public SelectConfig()
    {
        InitializeComponent();

        ViewModel = new SelectConfigViewModel();

        this.WhenActivated(d => { });
    }
}