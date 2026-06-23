using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _Os2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private static readonly Semaphore Sem = new Semaphore(3, 3, "Sem");
        public MainWindow()
        {

            InitializeComponent();

            if (!Sem.WaitOne(TimeSpan.Zero))
            {
                MessageBox.Show("Максимум 3 копии");
                Close();
                return;
            }

            Closed += (s, e) => Sem.Release();
        }
    }
}