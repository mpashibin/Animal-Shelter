// Author: Mady Pashibin
// Purpose: Instantiate the Pet Class
// Date: 03/13/2024


using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AnimalShelter
{
    public partial class AnimalShelterListForm : Form
    {
        public AnimalShelterListForm()
        {
            InitializeComponent();
            this.Load += AnimalShelterListForm_Load;
        }

        // Class Level Object- Binding List

        private BindingList<AnimalShelter.Pet> petList = new BindingList<AnimalShelter.Pet>();
        private BindingSource petBindingSource = new BindingSource();

        // Create a random class object to avoid CPU issues with Random

        private Random numberGenRandom = new Random();

        // Class Level Object - Pet

        private AnimalShelter.Pet petObject = new AnimalShelter.Pet();

        // Global Variable

        int petIDLastNumber = 0;

        public void Msg(string msg)
        {
            MessageBox.Show(msg, "Pet Application", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
        }

        private void AnimalShelterListForm_Load(object sender, EventArgs e)
        {
            // Bind BindingSource to petList
            petBindingSource.DataSource = petList;

            // Bind petBindingSource to petListBox
            petListBox.DataSource = petBindingSource;

            // Set the listbox to display the petID
            petListBox.DisplayMember = "PetID";

            // Load Pets From the Database
            Reload_Pets();

            // Set the Cursor to Insert Record
            nameTextBox.Focus();

            //Add types to the Type combobox on Load
            this.typeComboBox.Items.Add("dog");
            this.typeComboBox.Items.Add("cat");
            this.typeComboBox.Items.Add("bird");
            this.typeComboBox.Items.Add("rabbit");
            this.typeComboBox.Items.Add("hamster");
            this.typeComboBox.Items.Add("reptile");
            this.typeComboBox.Items.Add("other");

            //Add genders to the Gender combobox on Load
            this.genderComboBox.Items.Add("male");
            this.genderComboBox.Items.Add("female");
            this.genderComboBox.Items.Add("unknown gendered");

            //Add status' to the Status combobox on Load
            this.statusComboBox.Items.Add("ready to be adopted");
            this.statusComboBox.Items.Add("on hold for surgery");
            this.statusComboBox.Items.Add("on hold until I am old enough");
            this.statusComboBox.Items.Add("on hold for another family");
            this.statusComboBox.Items.Add("on hold for owner identification");

            //Add descriptions to the Description combobox on Load
            this.descriptionComboBox.Items.Add("shy, and would do best in a home without other pets or kids");
            this.descriptionComboBox.Items.Add("shy, and would do best in a home without other pets");
            this.descriptionComboBox.Items.Add("shy at first, but once I am settled in I would do well with other pets or kids");
            this.descriptionComboBox.Items.Add("very friendly and energetic, so I would do well in an active home with other pets or children");
            this.descriptionComboBox.Items.Add("very friendly, energetic, and I need a lot of attention, so I would do best in a home without other pets");
            this.descriptionComboBox.Items.Add("very friendly and affectionate and would do best in a home that is looking for a pet to relax and cuddle with");

            //Select the first option to show for each combobox
            this.typeComboBox.SelectedIndex = 0;
            this.genderComboBox.SelectedIndex = 0;
            this.statusComboBox.SelectedIndex = 0;
            this.descriptionComboBox.SelectedIndex = 0;

            // Make delete checkbox nonvisible
            deleteCheckBox.Visible = false;
        }
        private void petList_Load(object sender, EventArgs e)
        {
            // Force Listbox to refresh
            petListBox.DataSource = petList;
            petListBox.DataSource = petBindingSource;
            Reload_Pets();
        }

        private SqlConnection OpenDBConnection()
        {
            // This gives the path into the bin/debug folder

            string path = Application.StartupPath;
            int pathLength = path.Length;

            // This strips off the bin/debug folder to point to the project folder
            // to ensure we use the right database

            path = path.Substring(0, pathLength - 9);

            // Create a connection string

            string connection = @"Server=(LocalDB)\MSSQLLocalDB;Integrated Security=true;AttachDbFileName=" + path + "AnimalShelter.mdf";

            // Create a Connection Object to the database
            var dbConnection = new System.Data.SqlClient.SqlConnection(connection);

            // Open Database
            dbConnection.Open();

            return dbConnection;
        }

        private void generateButton_Click(object sender, EventArgs e)
        {
            //Create two List of prefix and suffix parts of names
            var namePrefixList = new List<string>();
            var nameSuffixList = new List<string>();

            //Create Variables
            string name;

            //Create Random Numbers
            var numberPrefixRandom = new Random();
            var numberSuffixRandom = new Random();

            // Populate Name Prefix List.
            namePrefixList.Add("Nor");
            namePrefixList.Add("Al");
            namePrefixList.Add("Oak");
            namePrefixList.Add("Mar");
            namePrefixList.Add("Lai");
            namePrefixList.Add("Mai");
            namePrefixList.Add("Shot");
            namePrefixList.Add("Munch");
            namePrefixList.Add("Char");
            namePrefixList.Add("Lu");
            namePrefixList.Add("Bell");
            namePrefixList.Add("Li");
            namePrefixList.Add("Mi");
            namePrefixList.Add("Lo");
            namePrefixList.Add("Sass");
            namePrefixList.Add("Stell");
            namePrefixList.Add("Ol");
            namePrefixList.Add("Bay");
            namePrefixList.Add("Jas");
            namePrefixList.Add("Love");
            namePrefixList.Add("Ax");
            namePrefixList.Add("Air");
            namePrefixList.Add("Bamb");
            namePrefixList.Add("Bean");
            namePrefixList.Add("Bent");
            namePrefixList.Add("Bin");
            namePrefixList.Add("Ham");
            namePrefixList.Add("Hunt");
            namePrefixList.Add("Herk");
            namePrefixList.Add("Scar");
            namePrefixList.Add("Wall");
            namePrefixList.Add("Pen");

            // Populate Name Suffix List.
            nameSuffixList.Add("bert");
            nameSuffixList.Add("ley");
            nameSuffixList.Add("cie");
            nameSuffixList.Add("zi");
            nameSuffixList.Add("a");
            nameSuffixList.Add("na");
            nameSuffixList.Add("ly");
            nameSuffixList.Add("lo");
            nameSuffixList.Add("ky");
            nameSuffixList.Add("o");
            nameSuffixList.Add("eo");
            nameSuffixList.Add("ie");
            nameSuffixList.Add("tee");
            nameSuffixList.Add("den");
            nameSuffixList.Add("ive");
            nameSuffixList.Add("e");
            nameSuffixList.Add("el");
            nameSuffixList.Add("ow");
            nameSuffixList.Add("bee");
            nameSuffixList.Add("per");
            nameSuffixList.Add("pie");
            nameSuffixList.Add("bug");
            nameSuffixList.Add("ies");
            nameSuffixList.Add("dey");
            nameSuffixList.Add("nay");
            nameSuffixList.Add("s");
            nameSuffixList.Add("bear");
            nameSuffixList.Add("oot");
            nameSuffixList.Add("dee");
            nameSuffixList.Add("er");
            nameSuffixList.Add("say");
            nameSuffixList.Add("ter");
            nameSuffixList.Add("lett");
            nameSuffixList.Add("mo");

            //Generate Name
            name = namePrefixList[numberPrefixRandom.Next(namePrefixList.Count - 1)].ToString() + nameSuffixList[numberSuffixRandom.Next(nameSuffixList.Count)].ToString();

            //Output Name
            this.nameTextBox.Text = name;
        }

        private void submitButton_Click(object sender, EventArgs e)
        {
            // Declare Variables

            decimal valueDEC;

            //Validate all data in Textboxes

            if ((nameTextBox.Text ?? "") == (string.Empty ?? ""))
            {
                Msg("Pet Name cannot be blank.");
                nameTextBox.Focus();
                return;
            }
            else if ((typeComboBox.Text ?? "") == (string.Empty ?? ""))
            {
                Msg("Pet Type cannot be blank.");
                typeComboBox.Focus();
                return;
            }
            else if ((breedTextBox.Text ?? "") == (string.Empty ?? ""))
            {
                Msg("Breed cannot be blank. If unknown, put 'Unknown'");
                breedTextBox.Focus();
                return;
            }
            else if ((colorTextBox.Text ?? "") == (string.Empty ?? ""))
            {
                Msg("Color cannot be blank.");
                colorTextBox.Focus();
                return;
            }
            else if ((genderComboBox.Text ?? "") == (string.Empty ?? ""))
            {
                Msg("Gender cannot be blank.");
                genderComboBox.Focus();
                return;
            }
            else if ((ageTextBox.Text ?? "") == (string.Empty ?? ""))
            {
                Msg("Age cannot be blank.");
                ageTextBox.Focus();
                return;
            }
            else if ((weightTextBox.Text ?? "") == (string.Empty ?? ""))
            {
                Msg("Weight cannot be blank.");
                weightTextBox.Focus();
                return;
            }
            else if ((locationTextBox.Text ?? "") == (string.Empty ?? ""))
            {
                Msg("Location Found cannot be blank.");
                locationTextBox.Focus();
                return;
            }
            else if ((statusComboBox.Text ?? "") == (string.Empty ?? ""))
            {
                Msg("Adoption Status cannot be blank.");
                statusComboBox.Focus();
                return;
            }
            else if ((descriptionComboBox.Text ?? "") == (string.Empty ?? ""))
            {
                Msg("Description cannot be blank.");
                descriptionComboBox.Focus();
                return;
            }
            else if ((dateTextBox.Text ?? "") == (string.Empty ?? ""))
            {
                Msg("Date Found field must be a date.");
                dateTextBox.Focus();
                return;
            }
            else if (decimal.TryParse(ageTextBox.Text, out valueDEC) == false)
            {
                Msg("Age must be an integer.");
                ageTextBox.Focus();
                return;
            }
            else if (decimal.TryParse(weightTextBox.Text, out valueDEC) == false)
            {
                Msg("Weight must be a decimal value.");
                weightTextBox.Focus();
                return;
            }
            else
            {
                // Assign Pet Properties

                if (petIDTextBox.Text == String.Empty)
                {
                    // Increment number from petIDLastNumber if new record
                    petIDLastNumber++;
                    petObject.PetID = petIDLastNumber;
                }
                else
                {
                    petObject.PetID = int.Parse(petIDTextBox.Text);
                }

                petObject.PetName = nameTextBox.Text;
                petObject.PetType = typeComboBox.Text;
                petObject.Breed = breedTextBox.Text;
                petObject.Color = colorTextBox.Text;
                petObject.PetGender = genderComboBox.Text;
                petObject.PetAge = valueDEC;
                petObject.PetName = nameTextBox.Text;
                petObject.PetWeight = valueDEC;
                petObject.DateFound = dateTextBox.Text;
                petObject.PetLocation = locationTextBox.Text;
                petObject.AdoptionStatus = statusComboBox.Text;
                petObject.PetDescription = descriptionComboBox.Text;

                // Process and Display Output

                if (submitButton.Text == "Enter New Pet")
                {
                    // Add new pet object to list of pets
                    petList.Add(petObject);
                    InsertPet();
                }
                else if (submitButton.Text == "Edit Entry")
                {
                    UpdatePet();
                    petList.Clear();
                }
                else if (submitButton.Text == "Delete Pet")
                {
                    DeletePet();
                    petList.Remove(petObject);
                    petList.Clear();
                }
                ClearLabels();
                Reload_Pets();
            }
        }
        private void clearButton_Click(object sender, EventArgs e)
        {
            ClearLabels();
        }

        private void petListBox_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            DisplayRecord();
        }

        private void deleteCheckBox_CheckedChanged_1(object sender, EventArgs e)
        {
            if (deleteCheckBox.Checked == true)
            {
                submitButton.Text = "Delete Pet";
            }
            else
            {
                submitButton.Text = "Edit Entry";
            }
        }

        private void Reload_Pets()
        {
            // Clear Listbox and perList
            petListBox.ClearSelected();
            petList.Clear();

            // Open Database
            var connection = OpenDBConnection();

            // Create a Command Object
            var selectCommand = new SqlCommand("Select * from PetInformation", connection);

            // Execute Command into a DataReader
            var petReader = selectCommand.ExecuteReader();

            if (petReader.HasRows)
            {
                while (petReader.Read())
                {
                    var storedPetObject = new AnimalShelter.Pet(int.Parse(petReader["Pet_ID"].ToString()));
                    storedPetObject.PetName = petReader["Pet_Name"].ToString();
                    storedPetObject.PetType = petReader["Pet_Type"].ToString();
                    storedPetObject.Breed = petReader["Pet_Breed"].ToString();
                    storedPetObject.Color = petReader["Pet_Color"].ToString();
                    storedPetObject.PetGender = petReader["Pet_Gender"].ToString();
                    storedPetObject.PetAge = decimal.Parse(petReader["Pet_Age"].ToString());
                    storedPetObject.PetWeight = decimal.Parse(petReader["Pet_Weight"].ToString());
                    storedPetObject.DateFound = petReader["Date_Found"].ToString();
                    storedPetObject.PetLocation = petReader["Pet_Location"].ToString();
                    storedPetObject.AdoptionStatus = petReader["Pet_Status"].ToString();
                    storedPetObject.PetDescription = petReader["Pet_Description"].ToString();

                    // Update petIDLastNumber
                    if (storedPetObject.PetID > petIDLastNumber)
                    {
                        petIDLastNumber = storedPetObject.PetID;
                    }

                    MessageBox.Show(petIDLastNumber.ToString());

                    petList.Add(storedPetObject);
                }
            }

            connection.Close();
            connection.Dispose();
        }

        private void InsertPet()
        {
            // Open Database
            var connection = OpenDBConnection();

            // Create SQL String
            string SQL = "Insert into PetInformation (Pet_Name,Pet_Type,Pet_Breed,Pet_Color,Pet_Gender,Pet_Age,Pet_Weight,Date_Found,Pet_Location,Pet_Status,Pet_Description) values (@PetName,@PetType,@Breed,@Color,@PetGender,@PetAge,@PetWeight,@PetLocation,@DateFound,@AdoptionStatus, @PetDescription)";
            MessageBox.Show(SQL.ToString());

            // Create Command
            var insertCommand = new SqlCommand(SQL, connection);

            // Get the last item in the petList
            AnimalShelter.Pet lastPet = petList[petList.Count - 1];

            // Populate Parameters of the Insert
            insertCommand.Parameters.AddWithValue("PetName", lastPet.PetName);
            insertCommand.Parameters.AddWithValue("PetType", lastPet.PetType);
            insertCommand.Parameters.AddWithValue("Breed", lastPet.Breed);
            insertCommand.Parameters.AddWithValue("Color", lastPet.Color);
            insertCommand.Parameters.AddWithValue("PetGender", lastPet.PetGender);
            insertCommand.Parameters.AddWithValue("PetAge", lastPet.PetAge);
            insertCommand.Parameters.AddWithValue("PetWeight", lastPet.PetWeight);
            insertCommand.Parameters.AddWithValue("PetLocation", lastPet.PetLocation);
            insertCommand.Parameters.AddWithValue("DateFound", lastPet.DateFound);
            insertCommand.Parameters.AddWithValue("AdoptionStatus", lastPet.AdoptionStatus);
            insertCommand.Parameters.AddWithValue("PetDescription", lastPet.PetDescription);

            int intRowsAffected = insertCommand.ExecuteNonQuery();
            if (intRowsAffected == 1)
            {
                MessageBox.Show(lastPet.PetName + " was inserted");
            }
            else
            {
                MessageBox.Show("The entry failed.");
            }
        }

        public void UpdatePet()
        {
            // Open Database
            var dbConnection = OpenDBConnection();

            // Create SQL String
            string SQL = "Update PetInformation set Pet_Name ='" + nameTextBox.Text + "',Pet_Type = '" + typeComboBox.Text + "',Pet_Breed ='" + breedTextBox.Text + "',Pet_Color ='" + colorTextBox.Text + "',Pet_Gender ='" + genderComboBox.Text + "',Pet_Age ='" + ageTextBox.Text + "',Pet_Weight ='" + weightTextBox.Text + "',Pet_Location ='" + locationTextBox.Text + "',Date_Found ='" + dateTextBox.Text + "',Pet_Status ='" + statusComboBox.Text + "',Pet_Description ='" + descriptionComboBox.Text + "' where Pet_ID = '" + petIDTextBox.Text + "'";
            MessageBox.Show(SQL);

            // Create Command
            var updateCommand = new SqlCommand(SQL, dbConnection);

            int intRowsAffected = updateCommand.ExecuteNonQuery();
            if (intRowsAffected == 1)
            {
                MessageBox.Show(petObject.PetID + " was updated");
            }
        }

        private void DeletePet()
        {
            // Open Database
            var dbConnection = OpenDBConnection();

            // Create SQL string
            string SQL = "Delete from PetInformation where Pet_ID = '" + petObject.PetID + "'";
            MessageBox.Show(SQL);

            // Create Command
            var deleteCommand = new SqlCommand(SQL, dbConnection);

            var intRowsAffected = deleteCommand.ExecuteNonQuery();
            if (intRowsAffected == 1)
            {
                MessageBox.Show("This pet's record was deleted.");
            }
        }

        private void DisplayRecord()
        {

            if (petListBox.SelectedIndex >= 0)
            {
                // Get the selected pet object from the list
                AnimalShelter.Pet selectedPetObject = (AnimalShelter.Pet)petListBox.SelectedItem;

                // Populate Textboxes with the selected pet's information
                petIDTextBox.Text = selectedPetObject.PetID.ToString();
                nameTextBox.Text = selectedPetObject.PetName;
                typeComboBox.Text = selectedPetObject.PetType;
                breedTextBox.Text = selectedPetObject.Breed;
                colorTextBox.Text = selectedPetObject.Color;
                genderComboBox.Text = selectedPetObject.PetGender;
                ageTextBox.Text = selectedPetObject.PetAge.ToString();
                weightTextBox.Text = selectedPetObject.PetWeight.ToString();
                locationTextBox.Text = selectedPetObject.PetLocation;
                dateTextBox.Text = selectedPetObject.DateFound;
                statusComboBox.Text = selectedPetObject.AdoptionStatus;
                descriptionComboBox.Text = selectedPetObject.PetDescription;


                // Call PetPrice method to calculate adoption price
                petObject = selectedPetObject; 
                PetPrice(); // Calculate adoption price for the selected pet

                // Show delete checkbox
                deleteCheckBox.Visible = true;

                // Change submit button text
                submitButton.Text = "Edit Entry";

                // Update output label
                outputLabel.Text = selectedPetObject.Pet_Description(selectedPetObject.AdoptionPrice);
            }
            else
            {
                ClearLabels();
            }
        }
 
        private void ClearLabels()
        {
            // Clear inputs
            petIDTextBox.Text = String.Empty;
            nameTextBox.Text = String.Empty;
            typeComboBox.Text = String.Empty;
            breedTextBox.Text = String.Empty;
            colorTextBox.Text = String.Empty;
            genderComboBox.Text = String.Empty;
            ageTextBox.Text = String.Empty;
            weightTextBox.Text = String.Empty;
            locationTextBox.Text = String.Empty;
            dateTextBox.Text = String.Empty;
            statusComboBox.Text = String.Empty;
            descriptionComboBox.Text = String.Empty;
            outputLabel.Text = String.Empty;

            // New Record
            submitButton.Text = "Enter New Pet";
            deleteCheckBox.Checked = false;
            deleteCheckBox.Visible = false;
            outputLabel.Text = String.Empty;
            nameTextBox.Focus();
        }
        public void PetPrice()
        {
            // Convert the input to lowercase for case-insensitive comparison
            string petType = typeComboBox.Text;

            // Set adoption price for each pet type
            switch (petType)
            {
                case "dog":
                    petObject.AdoptionPrice = 200;
                    break;
                case "cat":
                    petObject.AdoptionPrice = 100;
                    break;
                case "bird":
                    petObject.AdoptionPrice = 50;
                    break;
                case "rabbit":
                    petObject.AdoptionPrice = 40;
                    break;
                case "hamster":
                    petObject.AdoptionPrice = 10;
                    break;
                case "reptile":
                    petObject.AdoptionPrice = 30;
                    break;
                case "other":
                    petObject.AdoptionPrice = 5;
                    break;
            }
        }
    }
}