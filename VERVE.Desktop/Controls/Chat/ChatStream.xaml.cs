using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;

namespace VERVE.Desktop.Controls.Chat;

public partial class ChatStream : UserControl
{
    private ScrollViewer? _scrollViewer;

    public ChatStream()
    {
        InitializeComponent();

        Loaded += ChatStream_Loaded;
        DataContextChanged += ChatStream_DataContextChanged;
    }

    private void ChatStream_Loaded(object sender, RoutedEventArgs e)
    {
        FindScrollViewer(this);

        SubscribeToMessages();
    }

    private void ChatStream_DataContextChanged(
        object sender,
        DependencyPropertyChangedEventArgs e)
    {
        SubscribeToMessages();
    }

    private void FindScrollViewer(DependencyObject parent)
    {
        for (int i = 0; i < System.Windows.Media.VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = System.Windows.Media.VisualTreeHelper.GetChild(parent, i);

            if (child is ScrollViewer scrollViewer)
            {
                _scrollViewer = scrollViewer;
                return;
            }

            FindScrollViewer(child);
        }
    }

    private void SubscribeToMessages()
    {
        if (DataContext is not VERVE.Desktop.ViewModels.ChatStreamViewModel viewModel)
            return;

        viewModel.Messages.CollectionChanged -= Messages_CollectionChanged;
        viewModel.Messages.CollectionChanged += Messages_CollectionChanged;
    }

    private void Messages_CollectionChanged(
        object? sender,
        NotifyCollectionChangedEventArgs e)
    {
        if (e.Action != NotifyCollectionChangedAction.Add)
            return;

        Dispatcher.BeginInvoke(
            new Action(ScrollToBottom),
            System.Windows.Threading.DispatcherPriority.Background);
    }

    private void ScrollToBottom()
    {
        _scrollViewer?.ScrollToEnd();
    }
}