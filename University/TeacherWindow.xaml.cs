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
    public partial class TeacherWindow : Window
    {
        public static int[] Marks { get; } = { 2, 3, 4, 5 };
        private List<GradeRow> rows = new List<GradeRow>();

        public TeacherWindow()
        {
            InitializeComponent();
            GroupBox.ItemsSource = Data.Groups;
            SubjectBox.ItemsSource = Data.Subjects;
            GroupBox.SelectedIndex = 0;
            SubjectBox.SelectedIndex = 0;
        }

        private void Filter_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (!(GroupBox.SelectedItem is string group) || !(SubjectBox.SelectedItem is string subject)) return;
            rows = Data.Students.Where(s => s.Group == group)
                .Select(s => new GradeRow { Student = s, Grade = s[subject] }).ToList();
            GradeGrid.ItemsSource = rows;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string subject = (string)SubjectBox.SelectedItem;
            foreach (var row in rows) row.Student[subject] = row.Grade;
            MessageBox.Show("Оценки сохранены");
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            Close();
        }
    }
}
