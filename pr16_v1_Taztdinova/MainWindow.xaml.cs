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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace pr16_v1_Taztdinova
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        public List<string> student = new List<string>();
        public List<string> groups = new List<string>();

        public MainWindow()
        {
            InitializeComponent();
            UpdateDataGrid();
        }

        public class StudentView
        {
            public string LastName { get; set; }
            public string Group { get; set; }
        }

        private void UpdateDataGrid()
        {
            if (cmbSort.SelectedIndex == 1)
            {
                for (int i = 0; i < student.Count - 1; i++)
                {
                    for (int j = i + 1; j < student.Count; j++)
                    {
                        if (student[i].CompareTo(student[j]) > 0)
                        {
                            string tmpName = student[i];
                            string tmpGroup = groups[i];
                            student[i] = student[j];
                            groups[i] = groups[j];
                            student[j] = tmpName;
                            groups[j] = tmpGroup;
                        }
                    }
                }
            }

            List<StudentView> displayList = new List<StudentView>();

            for (int i = 0; i < student.Count; i++)
            {
                if (cmbFilter.SelectedIndex == 1 && groups[i] != "ПР-21") continue;
                if (cmbFilter.SelectedIndex == 2 && groups[i] != "ПР-22") continue;
                if (cmbFilter.SelectedIndex == 3 && groups[i] != "ПР-23") continue;

                displayList.Add(new StudentView { LastName = student[i], Group = groups[i] });
            }

            dgStudents.ItemsSource = displayList;
            txtStatus.Text = "Всего: " + displayList.Count;
        }

        private void add_Click(object sender, RoutedEventArgs e)
        {
            string name = txtLastName.Text.Trim();
            if (name == "")
            {
                MessageBox.Show("Введите фамилию!");
                return;
            }

            string group = "";
            if (cmbGroup.SelectedIndex == 0) group = "ПР-21";
            if (cmbGroup.SelectedIndex == 1) group = "ПР-22";
            if (cmbGroup.SelectedIndex == 2) group = "ПР-23";

            student.Add(name);
            groups.Add(group);

            UpdateDataGrid();
            txtLastName.Text = "";
        }

        private void delete_Click(object sender, RoutedEventArgs e)
        {
            if (dgStudents.SelectedItem != null)
            {
                StudentView selected = (StudentView)dgStudents.SelectedItem;
                string selectedFull = selected.LastName + " - " + selected.Group;

                MessageBoxResult result = MessageBox.Show("Удалить " + selectedFull + "?", "Подтверждение", MessageBoxButton.YesNo);

                if (result == MessageBoxResult.Yes)
                {
                    for (int i = 0; i < student.Count; i++)
                    {
                        string full = student[i] + " - " + groups[i];
                        if (full == selectedFull)
                        {
                            student.RemoveAt(i);
                            groups.RemoveAt(i);
                            break;
                        }
                    }
                    UpdateDataGrid();
                    txtStatus.Text = "Удалён: " + selectedFull;
                }
            }
            else
            {
                MessageBox.Show("Выберите студента!");
            }
        }

        private void cmbFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateDataGrid();
        }

        private void cmbSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateDataGrid();
        }
    }
}
