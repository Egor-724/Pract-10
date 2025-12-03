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
using System.Xml.Linq;
using Classs;

namespace Практическая_10
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
       private Cinema cinema;
       private int selectedIndex = -1;

            public MainWindow()
            {
                InitializeComponent();
                cinema = new Cinema();
                UpdateListBox();
            }

            // --- Добавление фильма ---
            private void Add_Click(object sender, RoutedEventArgs e)
            {
                if (string.IsNullOrWhiteSpace(tbName.Text) ||
                    string.IsNullOrWhiteSpace(tbDuration.Text) ||
                    string.IsNullOrWhiteSpace(tbAge.Text))
                {
                    MessageBox.Show("Заполните все поля!");
                    return;
                }

                if (cbType.SelectedIndex == -1)
                {
                    MessageBox.Show("Выберите тип фильма!");
                    return;
                }

                Film newFilm = CreateFilmByType();
                if (newFilm != null)
                {
                    newFilm.UpdateFilm(tbName.Text, int.Parse(tbDuration.Text), tbAge.Text);
                    cinema.AddFilm(newFilm);
                    UpdateListBox();
                    ClearFields();
                }
            }

            // --- Изменение выбранного фильма ---
            private void Edit_Click(object sender, RoutedEventArgs e)
            {
                if (selectedIndex == -1)
                {
                    MessageBox.Show("Выберите фильм для изменения!");
                    return;
                }

                if (string.IsNullOrWhiteSpace(tbName.Text) ||
                    string.IsNullOrWhiteSpace(tbDuration.Text) ||
                    string.IsNullOrWhiteSpace(tbAge.Text))
                {
                    MessageBox.Show("Заполните все поля!");
                    return;
                }

                if (cbType.SelectedIndex == -1)
                {
                    MessageBox.Show("Выберите тип фильма!");
                    return;
                }

                Film newFilm = CreateFilmByType();
                if (newFilm != null)
                {
                    newFilm.UpdateFilm(tbName.Text, int.Parse(tbDuration.Text), tbAge.Text);
                    cinema.UpdateFilm(selectedIndex, newFilm);
                    UpdateListBox();
                    ClearFields();
                    selectedIndex = -1;
                }
            }

            // --- Удаление фильма ---
            private void Delete_Click(object sender, RoutedEventArgs e)
            {
                if (selectedIndex == -1)
                {
                    MessageBox.Show("Выберите фильм для удаления!");
                    return;
                }

                cinema.RemoveFilm(selectedIndex);
                UpdateListBox();
                ClearFields();
                selectedIndex = -1;
            }

            // --- Выход ---
            private void Exit_Click(object sender, RoutedEventArgs e)
            {
                this.Close();
            }

            // --- О программе ---
            private void About_Click(object sender, RoutedEventArgs e)
            {
                MessageBox.Show("Разработал: ФИО\nЛабораторная работа: Кинотеатр\nАбстрактные классы: Film → FeatureFilm / DocumentaryFilm / AnimatedFilm");
            }

            // --- Выбор фильма в списке ---
            private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
            {
                selectedIndex = lbFilms.SelectedIndex;
                if (selectedIndex != -1)
                {
                    Film selectedFilm = cinema.Films[selectedIndex];
                    if (selectedFilm != null)
                    {
                        tbName.Text = selectedFilm.Name;
                        tbDuration.Text = selectedFilm.Duration.ToString();
                        tbAge.Text = selectedFilm.AgeRating;

                        if (selectedFilm is FeatureFilm)
                            cbType.SelectedIndex = 0;
                        else if (selectedFilm is DocumentaryFilm)
                            cbType.SelectedIndex = 1;
                        else if (selectedFilm is AnimatedFilm)
                            cbType.SelectedIndex = 2;
                    }
                }
            }

            
            // --- Создание экземпляра фильма ---
            private Film CreateFilmByType()
            {
                switch (cbType.Text)
                {
                    case "Feature Film": return new FeatureFilm();
                    case "Documentary": return new DocumentaryFilm();
                    case "Animation": return new AnimatedFilm();
                    default: return null;
                }
            }

            // --- Обновление списка ---
            private void UpdateListBox()
            {
                lbFilms.Items.Clear();
                var filmsInfo = cinema.Films.Select(f => f.ToString()).ToList();

                foreach (var info in filmsInfo)
                    lbFilms.Items.Add(info);
            }

            // --- Очистка полей ---
            private void ClearFields()
            {
                tbName.Text = "";
                tbDuration.Text = "";
                tbAge.Text = "";
                cbType.SelectedIndex = -1;
            }            
        }
    }
