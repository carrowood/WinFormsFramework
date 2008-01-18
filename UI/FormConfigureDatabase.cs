using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using WinFormsFramework.Database;
using System.Data.SqlClient;

namespace WinFormsFramework.UI
{
    public partial class FormConfigureDatabase : Form
    {
        private DatabaseManager _databaseManager;
        internal FormConfigureDatabase(DatabaseManager databaseManager)
        {
            _databaseManager = databaseManager;
            InitializeComponent();
        }

        private void checkBoxUseSSPI_CheckedChanged(object sender, EventArgs e)
        {
            textBoxPassword.Enabled = !checkBoxUseSSPI.Checked;
            textBoxUsername.Enabled = !checkBoxUseSSPI.Checked;
        }

        //private void buttonOkay_Validating(object sender, CancelEventArgs e)
        //{
        //    if (!_databaseManager.IsConnectionStringValid(BuildConnectionStringFromForm()))
        //    {                
        //        MessageBox.Show(this, "Unable to connect to the database.", "Unable to connect", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //        e.Cancel=true;
        //    }
        //}

        internal void PopulateFormWithConnectionString(string connString)
        {
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(connString);
            textBoxServer.Text = (string) builder["Server"];
            textBoxDatabase.Text = builder.InitialCatalog;
            if (builder.IntegratedSecurity || ((bool)builder["Trusted_Connection"] == true))
            {
                checkBoxUseSSPI.Checked = true;
            }
            else
            {
                checkBoxUseSSPI.Checked = false; ;
                textBoxUsername.Text = builder.UserID;
                textBoxPassword.Text = builder.Password;
            }
        }

        internal string BuildConnectionStringFromForm()
        {
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder();
            builder["Server"] = textBoxServer.Text;
            builder.ConnectTimeout = 5;
            builder.InitialCatalog = textBoxDatabase.Text;
            if (checkBoxUseSSPI.Checked)
            {
                builder["Trusted_Connection"] = true;
            }
            else
            {
                builder.UserID = textBoxUsername.Text;
                builder.Password = textBoxPassword.Text;
            }
            return builder.ConnectionString;
        }
    }
}
