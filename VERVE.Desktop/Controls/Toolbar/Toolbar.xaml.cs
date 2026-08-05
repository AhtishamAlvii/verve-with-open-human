using System.Windows.Controls;

namespace VERVE.Desktop.Controls.Toolbar;

public partial class Toolbar : UserControl
{
    public Toolbar()
    {
        InitializeComponent();
    }

    public void SetProvider(string provider)
    {
        ProviderText.Text = provider;
    }

    public void SetState(string state)
    {
        StateText.Text = state;
    }
}