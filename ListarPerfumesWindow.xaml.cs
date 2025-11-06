using System.Linq;
using System.Windows;
using EstoquePerfumes.Data;

namespace EstoquePerfumes
{
    public partial class ListarPerfumesWindow : Window
    {
        public ListarPerfumesWindow()
        {
            InitializeComponent();
            CarregarPerfumes();
        }

        private void CarregarPerfumes()
        {
            using (var context = new AppDbContext())
            {
                var lista = context.Perfumes.ToList();
                dgPerfumes.ItemsSource = lista;
            }
        }

        private void btnVoltar_Click(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow(""); 
            main.Show();
            this.Close();
        }
    }
}