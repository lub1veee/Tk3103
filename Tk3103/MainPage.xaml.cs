using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Tk3103
{
    public partial class MainPage : Page
    {
        private List<string> _descriptions = new List<string>();
        private string _currentFigure = "";

        public MainPage()
        {
            InitializeComponent();
        }

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            _currentFigure = (sender as RadioButton).Content.ToString();

            switch (_currentFigure)
            {
                case "Треугольник": _descriptions = new List<string> { "1-я сторона", "2-я сторона", "3-я сторона" }; break;
                case "Круг": _descriptions = new List<string> { "Радиус" }; break;
                case "Прямоугольник": _descriptions = new List<string> { "1-я сторона", "2-я сторона" }; break;
                default: _descriptions = new List<string>(); break;
            };

            ListBoxFigure.ItemsSource = null;
            ListBoxFigure.ItemsSource = _descriptions;
            ListBoxFigure.Visibility = Visibility.Visible;
            ResultText.Text = "Периметр =";
            ResultText.Visibility = Visibility.Visible;
        }

        private List<double> GetInputValues()
        {
            var values = new List<double>();
            ListBoxFigure.UpdateLayout();

            for (int i = 0; i < ListBoxFigure.Items.Count; i++)
            {
                var container = ListBoxFigure.ItemContainerGenerator.ContainerFromIndex(i) as ListBoxItem;
                if (container == null) continue;
                var tb = FindVisualChild<TextBox>(container);
                double.TryParse(tb?.Text, out double val);
                values.Add(val);
            }

            return values;
        }

        private T FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is T result) return result;
                var found = FindVisualChild<T>(child);
                if (found != null) return found;
            }
            return null;
        }

        public double Formula()
        {
            var v = GetInputValues();
            return FigureCalculator.Calculate(_currentFigure, v.ToArray());
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_currentFigure))
            {
                MessageBox.Show("Выберите фигуру");
                return;
            }

            ListBoxFigure.UpdateLayout();
            for (int i = 0; i < ListBoxFigure.Items.Count; i++)
            {
                var container = ListBoxFigure.ItemContainerGenerator.ContainerFromIndex(i) as ListBoxItem;
                var tb = FindVisualChild<TextBox>(container);
                if (tb == null || !double.TryParse(tb.Text, out _))
                {
                    MessageBox.Show($"Заполните поле «{_descriptions[i]}»");
                    return;
                }
            }

            ResultText.Text = $"Периметр = {Formula():F2}";
        }
    }
}