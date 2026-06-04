using Infragistics.Controls.Menus;
using Infragistics.Windows;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;

namespace XamDataTree_ContextMenu
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        MainTreeViewModel vm = new MainTreeViewModel();
        public MainWindow()
        {
            InitializeComponent();

            DataContext = vm;
        }

        private void xamDataTree1_PreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            var node = Utilities.GetAncestorFromType(e.OriginalSource as DependencyObject, typeof(XamDataTreeNodeControl), false) as XamDataTreeNodeControl;

            if (node != null)
            {
                node.Node.IsActive = true;
                node.Node.IsSelected = true;
            }
        }
    }

    public class MainTreeViewModel : INotifyPropertyChanged
    {
        public ICommand MyCommand1 { get; set; }
        public MainTreeViewModel()
        {
            MyCommand1 = new DelegateCommand(ExecuteMyCommand1);

            treeSource = new ObservableCollection<PClass>();

            for (var i = 0; i < 5; i++)
            {
                var n = new PClass { ParentName = "PNode" + i };

                var children = new ObservableCollection<CClass>();
                for (var j = 1; j < 5; j++)
                {
                    children.Add(new CClass { ChildName = "CNode" + ((i * 10) + j) });
                }

                n.Children = children;

                treeSource.Add(n);
            }
        }

        private ObservableCollection<PClass> treeSource;

        public ObservableCollection<PClass> TreeSource
        {
            get { return treeSource; }
            set { treeSource = value; NotifyPropertyChanged("TreeSource"); }
        }

        private void ExecuteMyCommand1(object param)
        {
            var data = (param as XamDataTreeNode)?.Data;
            var nodeName = "";

            if (data != null)
            {
                if (data.GetType() == typeof(PClass))
                {
                    nodeName = (data as PClass)?.ParentName;
                }
                else if (data.GetType() == typeof(CClass))
                {
                    nodeName = (data as CClass)?.ChildName;
                }
            }
            MessageBox.Show("Clicked: " + nodeName);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void NotifyPropertyChanged(String info)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(info));
            }
        }
    }

    public class PClass
    {
        public string? ParentName { get; set; }
        public ObservableCollection<CClass>? Children { get; set; }
    }

    public class CClass
    {
        public string? ChildName { get; set; }
    }

    public class DelegateCommand : ICommand
    {
        Action<object>? _execute;
        Func<object, bool>? _canExecute;

        public DelegateCommand(Action<object> execute)
        {
            _execute = execute;
        }

        public DelegateCommand(Action<object> execute, Func<object, bool> canExecute)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter)
        {
            if (_canExecute != null && parameter != null)
                return _canExecute(parameter);
            else
                return true;
        }

        public event EventHandler? CanExecuteChanged;

        public void Execute(object? parameter)
        {
            if (_execute != null && parameter != null)
            {
                _execute(parameter);
            }
        }
    }
}