using System;
using System.Collections.ObjectModel;
using System.IO;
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
using System.Xml;
using Newtonsoft.Json;
using Formatting = Newtonsoft.Json.Formatting;

/***********************************************************************************************************
    Name: Mitchell Jordan
    Date: 10 Dec, 2024
	Description: Takes in students information then checks if they are able to apply for schools then saves them in a file
**********************************************************************************************************/

namespace DC_Registration_APP
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // File path to store student information in JSON format
        string filepath = System.IO.Path.Combine(Environment.CurrentDirectory, "DC_Student.json");

        // Collections to store student data
        private ObservableCollection<Student> students;
        private ObservableCollection<Admission> admissions;
        private ObservableCollection<NewAdmission> newAdmissions;

        /// <summary>
        /// Constructor to initialize the window and its data.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();

            // Initialize collections
            newAdmissions = new ObservableCollection<NewAdmission>();
            admissions = new ObservableCollection<Admission>();
            students = new ObservableCollection<Student>();

            // Bind the list of new admissions to the UI component
            registeredStudentList.ItemsSource = newAdmissions;

            // Populate SIN ComboBox with existing data
            PopulateSinComboBox();

            // Initialize textboxes for total cost and study period
            totalCostTbx.Text = "0.0$";
            studyPeriodTbx.Text = "0";

        }

        /// <summary>
        /// Event handler for the Check button. Validates the entered student data.
        /// </summary>
        private void checkBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Get the student data from the UI input fields
                string firstName = firstNameTbx.Text;
                string lastName = lastNameTbx.Text;
                string email = emailTbx.Text;
                string sin = sinTbx.Text;
                string highSchoolGrade = gradeCbx.Text;
                string admissionTestScore = testScoreCbx.Text;

                // Check if SIN already exists in sinCbx
                foreach (var item in sinCbx.Items)
                {
                    if (item.ToString() == sin)
                    {
                        MessageBox.Show("This SIN already exists. Please enter a unique SIN.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }

                // Use the constructor to validate
                var student = new Student(firstName, lastName, sin, email, highSchoolGrade, admissionTestScore);

                // Check if the student meets eligibility criteria (not implemented in this example)
                checkEligibilty(highSchoolGrade, admissionTestScore);

                // Show a success message if validation passes
                MessageBox.Show("Validation passed. Student data is valid.", "Validation Success");
            }
            catch (ArgumentException ex)
            {
                // Catch validation exceptions and display messages
                MessageBox.Show($"Validation error: {ex.Message}", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }


        /// <summary>
        /// Event handler for campus location selection. Updates available programs based on the selected province.
        /// </summary>
        private void campusLocationCbx_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (campusLocationCbx.SelectedItem != null)
            {
                string selectedCampus = campusLocationCbx.SelectedItem.ToString();

                // Define a dictionary to map provinces to their respective programs
                var provincePrograms = new Dictionary<string, List<string>>
                {
                    { "ON", new List<string> { "Engineering", "Health", "Law", "Architectural" } },
                    { "QC", new List<string> { "Law", "Music", "Business", "Arts" } },
                    { "NS", new List<string> { "Marine Biology", "Engineering", "Law" } },
                    { "NB", new List<string> { "Arts", "Education", "Engineering" } },
                    { "MB", new List<string> { "Computer Science", "Engineering", "Health" } },
                    { "BC", new List<string> { "Computer Science", "Environmental Science", "Law" } },
                    { "PE", new List<string> { "Engineering", "Arts", "Education" } },
                    { "SK", new List<string> { "Engineering", "Agriculture", "Business" } },
                    { "AB", new List<string> { "Business", "Health", "Engineering" } },
                    { "NL", new List<string> { "Marine Science", "Engineering", "Law" } }
                };

                // Clear any existing items in the Programs ComboBox
                programsCbx.Items.Clear();

                // Check if the selected province has associated programs
                if (provincePrograms.ContainsKey(selectedCampus))
                {
                    // Add programs for the selected province
                    foreach (var program in provincePrograms[selectedCampus])
                    {
                        programsCbx.Items.Add(program);
                    }

                    // Enable the Programs ComboBox
                    programsCbx.IsEnabled = true;
                }
            }
        }

        /// <summary>
        /// Event handler for program selection. Updates the study period and cost based on the selected program.
        /// </summary>
        private void programsCbx_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (programsCbx.SelectedItem != null)
            {
                string selectedProgram = programsCbx.SelectedItem.ToString();

                // Define a dictionary to map programs to their corresponding study period and cost
                var programLengthAndCost = new Dictionary<string, Tuple<string, string>>
                {
                    { "Engineering", new Tuple<string, string>("4 Y", "20000$") },
                    { "Health", new Tuple<string, string>("3 Y", "15000$") },
                    { "Law", new Tuple<string, string>("3 Y", "18000$") },
                    { "Architectural", new Tuple<string, string>("5 Y", "25000$") },
                    { "Music", new Tuple<string, string>("3 Y", "12000$") },
                    { "Business", new Tuple<string, string>("4 Y", "22000$") },
                    { "Arts", new Tuple<string, string>("4 Y", "21000$") },
                    { "Marine Biology", new Tuple<string, string>("4 Y", "23000$") },
                    { "Education", new Tuple<string, string>("3 Y", "16000$") },
                    { "Environmental Science", new Tuple<string, string>("4 Y", "24000$") },
                    { "Agriculture", new Tuple<string, string>("4 Y", "20000$") }
                };

                // Check if the selected program exists in the dictionary
                if (programLengthAndCost.ContainsKey(selectedProgram))
                {
                    var programInfo = programLengthAndCost[selectedProgram];

                    // Update the study period and cost based on the selected program
                    studyPeriodTbx.Text = programInfo.Item1; // Example: "4 Years"
                    totalCostTbx.Text = programInfo.Item2; // Example: "20000"
                }
                // Enable the Register button
                registerStudentBtn.IsEnabled = true;
            }
        }

        /// <summary>
        /// Event handler for the Register button. Adds the new admission to the list.
        /// </summary>
        private void registerBtn_Click(object sender, RoutedEventArgs e)
        {
            string firstName = firstNameTbx.Text;
            string lastName = lastNameTbx.Text;
            string email = emailTbx.Text;
            string sin = sinTbx.Text;
            string highSchoolGrade = gradeCbx.Text;
            string admissionTestScore = testScoreCbx.Text;
            string campus = campusLocationCbx.Text;
            string program = programsCbx.Text;

            // Create a new admission and add it to the list
            var admission = new NewAdmission(firstName, lastName, sin, email, highSchoolGrade, admissionTestScore, campus, program);
            newAdmissions.Add(admission);
            // Add the SIN to the ComboBox if it's not already present
            if (!sinCbx.Items.Contains(sin))
            {
                sinCbx.Items.Add(sin);
            }
            // Clear the form after registration
            ClearForm();
        }

        /// <summary>
        /// Event handler for the Delete button. Deletes an admission record based on the selected SIN.
        /// </summary>
        private void deleteBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Check if a SIN is selected in sinCbx
                if (sinCbx.SelectedItem == null)
                {
                    MessageBox.Show("Please select a SIN to delete.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Get the selected SIN
                string selectedSin = sinCbx.SelectedItem.ToString();

                // Attempt to find and remove the admission in both collections
                var admissionToDelete = admissions.FirstOrDefault(a => a.SIN == selectedSin);
                if (admissionToDelete != null)
                {
                    admissions.Remove(admissionToDelete);
                }
                else
                {
                    var newAdmissionToDelete = newAdmissions.FirstOrDefault(a => a.SIN == selectedSin);
                    if (newAdmissionToDelete != null)
                    {
                        newAdmissions.Remove(newAdmissionToDelete);
                    }
                    else
                    {
                        MessageBox.Show("Admission not found in the current collections.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                }

                // Remove the SIN from the ComboBox
                sinCbx.Items.Remove(selectedSin);

                // Read all lines from the file
                var lines = File.ReadAllLines(filepath).ToList();

                // Write the updated lines back to the file
                var updatedLines = lines.Where(line => !line.Contains($"| {selectedSin} |")).ToList();
                File.WriteAllLines(filepath, updatedLines);

                MessageBox.Show("Admission deleted successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while deleting the admission: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private void updateBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Check if a SIN is selected in sinCbx
                if (sinCbx.SelectedItem == null)
                {
                    MessageBox.Show("Please select a SIN to update.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Get the selected SIN
                string selectedSin = sinCbx.SelectedItem.ToString();

                // Find the admission in the collection
                var admissionToUpdate = admissions.FirstOrDefault(a => a.SIN == selectedSin);
                if (admissionToUpdate == null)
                {
                    var newAdmissionToUpdate = newAdmissions.FirstOrDefault(a => a.SIN == selectedSin);
                    if (newAdmissionToUpdate == null)
                    {
                        MessageBox.Show("Admission not found in the current collections.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                 
                    // Populate the form fields with the admission's data
                    firstNameTbx.Text = newAdmissionToUpdate.FirstName;
                    lastNameTbx.Text = newAdmissionToUpdate.LastName;
                    emailTbx.Text = newAdmissionToUpdate.Email;
                    sinTbx.Text = newAdmissionToUpdate.SIN;
                    gradeCbx.Text = newAdmissionToUpdate.HighSchoolGrade;
                    testScoreCbx.Text = newAdmissionToUpdate.AdmissionTestScore;
                    campusLocationCbx.Text = newAdmissionToUpdate.CampusLocation;
                    programsCbx.Text = newAdmissionToUpdate.ProgramName;
                    campusLocationCbx.IsEnabled = false;
                    programsCbx.IsEnabled = false;
                    registerStudentBtn.IsEnabled = false;
                    sinTbx.IsEnabled = false;
                    deleteBtn_Click(sender, e);

                    MessageBox.Show("Admission loaded for updating. Make changes and press Register to save.", "Update Ready", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                   
                   
                }

                // Populate the form fields with the admission's data
                firstNameTbx.Text = admissionToUpdate.FirstName;
                lastNameTbx.Text = admissionToUpdate.LastName;
                emailTbx.Text = admissionToUpdate.Email;
                sinTbx.Text = admissionToUpdate.SIN;
                gradeCbx.Text = admissionToUpdate.HighSchoolGrade;
                testScoreCbx.Text = admissionToUpdate.AdmissionTestScore;
                campusLocationCbx.Text = admissionToUpdate.CampusLocation;
                programsCbx.Text = admissionToUpdate.ProgramName;
                campusLocationCbx.IsEnabled = false;
                programsCbx.IsEnabled = false;
                registerStudentBtn.IsEnabled = false;
                sinTbx.IsEnabled = false;
                deleteBtn_Click(sender, e);

                MessageBox.Show("Admission loaded for updating. Make changes and press Register to save.", "Update Ready", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while loading the admission: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Function to populate the SIN ComboBox with values from the file.
        /// </summary>
        private void PopulateSinComboBox()
        {
            try
            {
                // Check if the file exists
                if (!File.Exists(filepath))
                {
                    MessageBox.Show("No data file found. SIN ComboBox will remain empty.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                // Read each line and populate the admissions collection
                sinCbx.Items.Clear(); // Clear existing items
                foreach (var line in File.ReadLines(filepath))
                {
                    var parts = line.Split('|'); // Split pipe-separated values
                    if (parts.Length == 8) // Ensure correct number of fields
                    {
                        var admission = new Admission(
                            parts[0].Trim(), // FirstName
                            parts[1].Trim(), // LastName
                            parts[2].Trim(), // SIN
                            parts[3].Trim(), // Email
                            parts[4].Trim(), // HighSchoolGrade
                            parts[5].Trim(), // AdmissionTestScore
                            parts[6].Trim(), // CampusLocation
                            parts[7].Trim()  // ProgramName
                        );
                        admissions.Add(admission);
                        sinCbx.Items.Add(admission.SIN);
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while populating the SIN ComboBox: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private void removeAllBtn_Click(object sender, RoutedEventArgs e)
        {
            newAdmissions.Clear();
            ClearForm();
        }

        private void loadRecordsBtn_Click(object sender, RoutedEventArgs e)
        {
                try
                {
                    // Serialize the admissions list to JSON format
                    string json = JsonConvert.SerializeObject(newAdmissions);

                    // Write JSON to the file
                    using (StreamWriter writer = new StreamWriter(filepath, true))
                    {
                        foreach (var admission in newAdmissions)
                        {
                            // Write each admission in a custom format
                            writer.WriteLine($"{admission.FirstName} | {admission.LastName} | {admission.SIN} | {admission.Email} | " +
                                             $"{admission.HighSchoolGrade} | {admission.AdmissionTestScore} | {admission.CampusLocation} | {admission.ProgramName}");
                        }
                    }
                    newAdmissions.Clear();
                    PopulateSinComboBox();

                // Notify the user of success
                MessageBox.Show($"File saved at: {filepath}", "File Location", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    // Handle any errors during the upload process
                    MessageBox.Show($"An error occurred while uploading the admissions: {ex.Message}",
                                    "Upload Error", MessageBoxButton.OK, MessageBoxImage.Error);
              }
        }

        /// <summary>
        /// Function to clear all input fields after a registration.
        /// </summary>
        private void ClearForm()
        {
            firstNameTbx.Clear();
            lastNameTbx.Clear();
            sinTbx.Clear();
            emailTbx.Clear();
            gradeCbx.SelectedIndex = -1;
            testScoreCbx.SelectedIndex = -1;
            campusLocationCbx.SelectedIndex = -1;
            programsCbx.SelectedIndex = -1;
            campusLocationCbx.IsEnabled = false;
            programsCbx.IsEnabled = false;
            registerStudentBtn.IsEnabled = false;
            sinTbx.IsEnabled = true;
            totalCostTbx.Text = "0.0$";
            studyPeriodTbx.Text = "0";

        }

        private void checkEligibilty(string highSchoolGrade, string admissionTestScore)
        {
            // Define eligibility criteria based on high school grade and admission test score
            // For this example, we use a simple dictionary to map provinces to eligibility criteria
                    Dictionary<string, Tuple<int, int>> eligibilityCriteria = new Dictionary<string, Tuple<int, int>>
            {
                { "ON", new Tuple<int, int>(30, 50) },  // Ontario requires at least grade 60 and score 50
                { "QC", new Tuple<int, int>(70, 50) },  // Quebec requires at least grade 65 and score 55
                { "NS", new Tuple<int, int>(80, 80) },  // Nova Scotia requires at least grade 55 and score 45
                { "NB", new Tuple<int, int>(30, 30) },  // New Brunswick
                { "MB", new Tuple<int, int>(70, 60) },  // Manitoba
                { "BC", new Tuple<int, int>(60, 40) },  // British Columbia
                { "PE", new Tuple<int, int>(100, 100) },  // Prince Edward Island
                { "SK", new Tuple<int, int>(60, 50) },  // Saskatchewan
                { "AB", new Tuple<int, int>(70, 80) },  // Alberta
                { "NL", new Tuple<int, int>(20, 20) }   // Newfoundland and Labrador
            };

            // Clear existing items in the campus location combo box
            campusLocationCbx.Items.Clear();

            // Convert input grades to integers
            int grade = Int32.Parse(highSchoolGrade);
            int testScore = Int32.Parse(admissionTestScore);

            // Track if any valid provinces are found
            bool eligibleProvinceFound = false;

            // Check eligibility for each province and add to combo box if valid
            foreach (var province in eligibilityCriteria)
            {
                if (grade >= province.Value.Item1 && testScore >= province.Value.Item2)
                {
                    campusLocationCbx.Items.Add(province.Key); // Add eligible province to the combo box
                    eligibleProvinceFound = true;
                    campusLocationCbx.IsEnabled = true;
                }
            }

            // If no eligible campuses are found, inform the user
            if (!eligibleProvinceFound)
            {
                MessageBox.Show("Unfortunately, you are not eligible for admission to any campus.", "Eligibility Check", MessageBoxButton.OK, MessageBoxImage.Information);
                campusLocationCbx.IsEnabled = false;  // Disable combo box if no valid options
            }
        }

        /// <summary>
        ///  Closes Application
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ExitMenu_Click(object sender, EventArgs e)
        {
            Close();
        }

        /// <summary>
        /// Goes to Help Page
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OpenReadHelp_Click(object sender, RoutedEventArgs e)
        {
            var readHelpWindow = new ReadHelpWindow();
            readHelpWindow.ShowDialog();
        }

        /// <summary>
        /// Goes to Technical Support Page
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OpenTechnicalSupport_Click(object sender, RoutedEventArgs e)
        {
            var technicalSupportWindow = new TechnicalSupportWindow();
            technicalSupportWindow.ShowDialog();
        }

        /// <summary>
        /// Goes to About Page
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OpenAboutApp_Click(object sender, RoutedEventArgs e)
        {
            var aboutAppWindow = new AboutAppWindow();
            aboutAppWindow.ShowDialog();
        }

    }
}