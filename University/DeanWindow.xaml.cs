using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace University
{
    public partial class DeanWindow : Window
    {
        public DeanWindow()
        {
            InitializeComponent();
            GroupBox.ItemsSource = Data.Groups;
            GroupBox.SelectedIndex = 0;
        }

        private void Group_Changed(object sender, SelectionChangedEventArgs e)
        {
            GradeGrid.ItemsSource = Data.Students.Where(s => s.Group == (string)GroupBox.SelectedItem).ToList();
        }

        private void Export_Click(object sender, RoutedEventArgs e)
        {
            GradeGrid.CommitEdit(DataGridEditingUnit.Row, true);
            string group = (string)GroupBox.SelectedItem;
            var dialog = new SaveFileDialog { Filter = "Текстовый файл|*.txt", FileName = $"vedomost_{group}.txt" };
            if (dialog.ShowDialog() != true) return;

            var lines = new List<string> { $"Ведомость группы {group} от {DateTime.Today:dd.MM.yyyy}" };
            foreach (var s in Data.Students.Where(st => st.Group == group))
            {
                string marks = string.Join(", ", Data.Subjects.Select(x => $"{x}: {s[x]}"));
                lines.Add($"{s.FullName}; {marks}; средний: {s.Average:F2}");
            }
            File.WriteAllLines(dialog.FileName, lines, Encoding.UTF8);
            MessageBox.Show("Ведомость сохранена");
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            Close();
        }
    }
}
