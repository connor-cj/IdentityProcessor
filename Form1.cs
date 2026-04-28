using System.Xml.Linq;

namespace IdentityProcessor
{
    public partial class Form1 : Form
    {
        // Store the profile at the form level so both buttons can access it
        private CitizenProfile currentProfile;

        public Form1()
        {
            InitializeComponent();


            cmbCitizenship.Items.Add("South African");
            cmbCitizenship.Items.Add("Citizen");
            cmbCitizenship.Items.Add("Permanent Resident");
            cmbCitizenship.Items.Add("Visitor");

            lblValidationResult.Text = "";
        }

        private void btnValidate_Click(object sender, EventArgs e)
        {
            MessageBox.Show("The button is successfully connected!");
            string name = txtName.Text.Trim();
            string id = txtID.Text.Trim();
            string citizenship = cmbCitizenship.Text;


            currentProfile = new CitizenProfile(name, id, citizenship);


            lblValidationResult.Text = currentProfile.ValidateID();
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {

            if (currentProfile == null)
            {
                MessageBox.Show("Please validate the ID first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string validationMsg = currentProfile.ValidateID();


            string summary = "==== DIGITAL CITIZEN SUMMARY ====\r\n";
            summary += $"Name: {currentProfile.FullName}\r\n";
            summary += $"ID Number: {currentProfile.IDNumber}\r\n";
            summary += $"Age: {currentProfile.Age}\r\n";
            summary += $"Citizenship: {currentProfile.CitizenshipStatus}\r\n";
            summary += $"Validation: {validationMsg}\r\n";
            summary += "Processed at: Home Affairs Digital Desk\r\n";
            summary += $"Timestamp: {DateTime.Now:yyyy/MM/dd HH:mm:ss}";


            txtSummary.Text = summary;
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnValidate_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show("The button is successfully connected!");
            string name = txtName.Text.Trim();
            string id = txtID.Text.Trim();
            string citizenship = cmbCitizenship.Text;


            currentProfile = new CitizenProfile(name, id, citizenship);


            lblValidationResult.Text = currentProfile.ValidateID();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
