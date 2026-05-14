using System.Windows;

namespace z1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("АРМ склада v3.0 (MVVM)\n\n" +
                "Архитектура: Model-View-ViewModel\n" +
                "Асинхронная загрузка данных (F5)\n" +
                "Сервис для работы с данными\n\n" +
                "Горячие клавиши:\n" +
                "F5 - Загрузить товары\n" +
                "Ctrl+N - Добавить\n" +
                "Ctrl+E - Редактировать\n" +
                "Ctrl+D/Del - Удалить", "О программе");
        }
    }
}