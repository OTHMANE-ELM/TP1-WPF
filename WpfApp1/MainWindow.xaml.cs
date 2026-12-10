using System.Windows;
using System.Collections.ObjectModel;
using System.Windows.Controls;
using System.Net;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void ButtonClick(object sender, RoutedEventArgs e)
        {
            /* Nous créons une ObservableCollection de type Customer
             * en améliorant ses propriétés */
            var customerList = new ObservableCollection<Customer>
            {
                new Customer
                {
                    Name = "EL MATLINI",
                    Surname = "Othmane",
                    Address = "Marrakech",
                    Email = "othmane.elmatlini61@gmail.com",
                    PhoneNumber = "0000000000",
                },
                new Customer
                {
                    Name = "EL MTN",
                    Surname = "Othy",
                    Address = "Rabat",
                    Email = "elmtN@gmail.com",
                    PhoneNumber = "0000000000",
                }
            };

            /* Nous assignons à la propriété ItemsSource du contrôle ListBox
             * le contenu de la liste des custmers */
            listbox1.ItemsSource = customerList;
        }

        // La classe Customer avec les cinq propriétés
        private class Customer
        {
            public string Name { get; set; }
            public string Surname { get; set; }
            public string PhoneNumber { get; set; }
            public string Address { get; set; }
            public string Email { get; set; }
        }
    }
}