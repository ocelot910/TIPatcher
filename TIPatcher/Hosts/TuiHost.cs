using System.Collections.ObjectModel;
using Terminal.Gui.App;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;
using TIPatcher.Loggers;

namespace TIPatcher.Hosts
{

    public sealed class TuiHost : IHost
    {
        private readonly ObservableCollection<string> _lines = [];
        private readonly TuiLogger _logger;


        public TuiHost()
        {
            _logger = new(_lines);

        }

        public void Execute()
        {
            MainWindow mainWindow = new(_lines);
            Application
                .Create()
                .Run(mainWindow);
        }

        public void Wait()
        {
            throw new NotImplementedException();
        }
    }

    public class MainWindow : Window
    {
        private readonly ObservableCollection<string> _lines;

        private readonly ListView _logView = new();
        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            _lines.CollectionChanged -= OnLinesChanged;
        }
        public MainWindow(ObservableCollection<string> lines)
        {
            _lines = lines;
            _lines.CollectionChanged += OnLinesChanged;

            Title = "TIPatcher";

            // Layout is DECLARATIVE — position/size with Pos/Dim, don't hardcode coordinates:
            //   Pos.Center(), Pos.Right(view), Pos.AnchorEnd();  Dim.Fill(), Dim.Auto(), Dim.Percent(50).
            Label welcome = new()
            {
                Text = "Welcome to Terminal.Gui v2!",
                X = Pos.Center(),
                Y = 1
            };

            Button quit = new()
            {
                Text = "_Quit",        // the leading _ defines the hotkey (Alt+Q)
                X = Pos.Center(),
                Y = Pos.Center(),
            };

            // v2 has NO `Clicked` event. Use `Accepted` for side effects like this — it fires when
            // the user activates the view (Enter / click / hotkey). Use `Accepting` only to inspect
            // or cancel the activation (set e.Handled = true). See AGENTS.md (#Events).
            // `App!` is the running IApplication, reachable from any view in the tree.
            quit.Accepted += (_, _) => App!.RequestStop();

            View topView = new() { Height = Dim.Fill() };
            topView.Add(_logView);


            View bottomView = new() { Height = Dim.Auto() };




            Add(welcome, quit);

        }


        private void OnLinesChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {

        }

    }
}
