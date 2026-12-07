// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace FluxTick.App.Views;

/// <summary>
/// The dashed "New group" placeholder. Clicking it starts a new group.
/// </summary>
public sealed partial class NewGroupPlaceholder : UserControl
{
    /// <summary>
    /// Initializes a new instance of the <see cref="NewGroupPlaceholder"/> class.
    /// </summary>
    public NewGroupPlaceholder()
    {
        InitializeComponent();
        Inner.Click += (_, e) => Click?.Invoke(this, e);
    }

    /// <summary>
    /// Raised when the placeholder is clicked.
    /// </summary>
    public event EventHandler<RoutedEventArgs>? Click;
}
