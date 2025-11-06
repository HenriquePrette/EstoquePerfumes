using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using EstoquePerfumes.Data;
using EstoquePerfumes.Models;

namespace EstoquePerfumes
{
    /// <summary>
    /// Lógica interna para CadastrarPerfumeWindow.xaml
    /// </summary>
    public partial class CadastrarPerfumeWindow : Window
    {
        public CadastrarPerfumeWindow()
        {
            InitializeComponent();
        }

        private void Salvar_Click(object sender, RoutedEventArgs e)
        {
            using (var context = new AppDbContext())
            {
                var perfume = new Perfume
                {
                    Nome = txtNome.Text,
                    Valor = decimal.Parse(txtValor.Text),
                    Genero = txtGenero.Text,
                };

                context.Perfumes.Add(perfume);
                context.SaveChanges();
            }

            MessageBox.Show("Perfume cadastrado com sucesso!");
            this.Close();
        }

        private void Voltar_Click(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow("");
            main.Show();
            this.Close();
        }
    }
}
