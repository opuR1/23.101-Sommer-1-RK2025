using System;
using System.Collections.Generic;
using System.Data.Entity;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using _23._101_Sommer_1.Entity;

namespace _23._101_Sommer_1
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Student> allStudents;
        private Entities db;
        public MainWindow()
        {
            InitializeComponent();
            LoadDG();
        }
        private void LoadDG()
        {
            db = Entities.GetContext();
            allStudents = db.Student.Include(s => s.Group.Speciality).Include(s => s.StatusStudent).ToList();

            if (!string.IsNullOrWhiteSpace(TxtSearch.Text))
            {
                allStudents = allStudents.Where(p => p.FirstName.ToLower().Contains(TxtSearch.Text.ToLower())).ToList();
            }

            if (allStudents.Count == 0)
            {
                MessageBox.Show("Результаты поиска отсутствуют", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            }

            if (ComboSort.SelectedIndex == 0) allStudents = allStudents.OrderBy(p => p.FirstName).ToList();
            else if (ComboSort.SelectedIndex == 1) allStudents = allStudents.OrderByDescending(p => p.FirstName).ToList();
            LoadData.ItemsSource = allStudents;
        }



        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            LoadDG();
        }

        private void ComboSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadDG();
        }
    }
}
