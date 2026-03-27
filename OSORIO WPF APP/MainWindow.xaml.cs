using System.DirectoryServices;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Xml.Linq;

namespace OSORIO_WPF_APP
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        //declare the array storage
        string[] Author = new string[100];
        string[] Song = new string[100];
        string[] Genre = new string[100];
        string[] Rate = new string[100];
        char status = 'A';

        int index = 0;
        int updatedIndex = -1;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            string Rate = "";
            string Author = txtFullname.Text;
            string Song = txtAddress.Text; ;
            string Genre = comboBoxProgram.Text;
            if (rbOne.IsChecked == true) Rate = "1";
            else if (rbTwo.IsChecked == true) Rate = "2";
            else if (rbThree.IsChecked == true) Rate = "3";
            else if (rbFour.IsChecked == true) Rate = "4";
            else if (rbFive.IsChecked == true) Rate = "5";

            string data = $"{Author} - {Song} - {Genre} = {Rate}";

            if (Author == "" || Song == "" || Genre == "" || Rate == "")
            {
                MessageBox.Show("Please fill all fields", "Student Data", MessageBoxButton.OK);
                return;
            }
            SaveData(Author, Song, Genre, Rate);
            ClearData();
        }
        /**
         * Clears the form data after the sava action
         */
        private void ClearData()
        {
            txtFullname.Clear();
            txtAddress.Clear();
            comboBoxProgram.SelectedIndex = -1;
            rbOne.IsChecked = false;
            rbTwo.IsChecked = false;
            rbThree.IsChecked = false;
            rbFour.IsChecked = false;
            rbFive.IsChecked = false;
        }

        private void dataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int index = dataGrid.SelectedIndex;
            if (index >= 0)
            {
                txtFullname.Text = Author[index];
                txtAddress.Text = Song[index];
                comboBoxProgram.Text = Genre[index];
                if (Rate[index] == "1") rbOne.IsChecked = true;
                else if (Rate[index] == "2") rbTwo.IsChecked = true;
                else if (Rate[index] == "3") rbThree.IsChecked = true;
                else if (Rate[index] == "4") rbFour.IsChecked = true;
                else if (Rate[index] == "5") rbFive.IsChecked = true;
                //make the delete data button enabled
                btnDeleteData.IsEnabled = true;
                //change the status to E or Update
                status = 'E';
                updatedIndex = index;
            }
        }
        /**
         * Perform the save action. There are two save action here.
         * Add - Add the new data to the array
         * Update - updates the data from the array
         */
        private void SaveData(string n, string a, string p, string y)
        {
            if (status == 'A')
            {
                //save to array
                Author[index] = n;
                Song[index] = a;
                Genre[index] = p;
                Rate[index] = y;
                //add to datagrid
                dataGrid.Items.Add(new
                {
                    Author = Author[index],
                    Song = Song[index],
                    Genre= Genre[index],
                    Rate = Rate[index]
                });
                //increment index
                index++;
                //display message
                MessageBox.Show("New data successfully added!", "Student Form", MessageBoxButton.OK);
            }
            else if (status == 'E' && updatedIndex >= 0)
            {
                //update data on the given index
                Author[updatedIndex] = n;
                Song[updatedIndex] = a;
                Genre[updatedIndex] = p;
                Rate[updatedIndex] = y;
                //refresh datagrid
                RefreshGrid();
                //set the status and updatedIndex to default
                status = 'A';
                updatedIndex = -1;
                //display message
                MessageBox.Show("Student data successfully updated!", "Student Form", MessageBoxButton.OK);
            }
        }

        private void btnDeleteData_Click(object sender, RoutedEventArgs e)
        {
            int deleteIndex = dataGrid.SelectedIndex;

            if (deleteIndex == -1)
            {
                MessageBox.Show("Please select a row to delete.");
                return;
            }
            ShiftElements(deleteIndex);
            //decrement the size
            index--;
            //update the grid
            RefreshGrid();
            //disables the delete button after deleting
            btnDeleteData.IsEnabled = false;
            //clears the data
            ClearData();
            MessageBox.Show("Student data deleted successfully!", "Student Form", MessageBoxButton.OK);
        }

        /**
         * This function refreshes the data grid
         */
        private void RefreshGrid()
        {
            dataGrid.Items.Clear();
            for (int i = 0; i < index; i++)
            {
                dataGrid.Items.Add(new
                {
                    Author = Author[i],
                    Song = Song[i],
                    Genre = Genre[i],
                    Rate = Rate[i]
                });
            }
        }

        /**
         * This function shifts the elements to the left after performing delete
         */
        private void ShiftElements(int deletedIndex)
        {
            for (int i = deletedIndex; i < index; i++)
            {
                Author[i] = Author[i + 1];
                Song[i] = Song[i + 1];
                Genre[i] = Genre[i + 1];
                Rate[i] = Rate[i + 1];
            }
        }
    }
}