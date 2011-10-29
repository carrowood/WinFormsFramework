using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data.SqlClient;

namespace WinFormsFramework.Database
{
    class DatabaseManager
    {
        private ConnectionStringSettings _connString = null;
        private const string CONNECTION_STRING_NAME = "AppNameDatabase";
        private const string DEFAULT_CONNECTION_STRING = "server=servername;user id=username;password=mypassword;database=databasename";
        private const string CONFIG_FILE_SECTION_CONN_STRINGS = "connectionStrings";

        internal DatabaseManager()
        {
            if (!IsConnectionStringDefined(CONNECTION_STRING_NAME))
            {
                //writeConnectionString(CONNECTION_STRING_NAME);
                throw new ConfigurationErrorsException("The configuration file must contain a value for the following connection string: " + CONNECTION_STRING_NAME);
            }
            _connString = ConfigurationManager.ConnectionStrings[CONNECTION_STRING_NAME];
        }

        internal string ConnectionStringDefined( )
        {
            return ConfigurationManager.ConnectionStrings[CONNECTION_STRING_NAME].ConnectionString;
        }

        private bool IsConnectionStringDefined(string connectionName)
        {
            return (ConfigurationManager.ConnectionStrings[connectionName] != null);
        }

        internal bool IsConnectionStringDefaultValue()
        {
            return IsConnectionStringDefaultValue(ConfigurationManager.ConnectionStrings[CONNECTION_STRING_NAME].ConnectionString);
        }

        internal bool IsConnectionStringDefaultValue(string connString)
        {
            return (connString == DEFAULT_CONNECTION_STRING);
        }

        internal bool IsConnectionStringValid()
        {
            ConfigurationManager.RefreshSection("connectionStrings");
            return IsConnectionStringValid(ConfigurationManager.ConnectionStrings[CONNECTION_STRING_NAME].ConnectionString);
        }

        internal bool IsConnectionStringValid(string connString)
        {
            if (IsConnectionStringDefaultValue(connString)) return false;

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    conn.Close();
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        internal static void WriteConnectionString(string connectionString)
        {
            WriteConnectionString(CONNECTION_STRING_NAME,connectionString);
        }

        private static void WriteConnectionString(string connectionName, string connectionString)
        {
            Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            ConnectionStringsSection conSection = (ConnectionStringsSection)config.GetSection(CONFIG_FILE_SECTION_CONN_STRINGS);
            
            //ConnectionStringSettings newSettings = new ConnectionStringSettings(connectionName, DEFAULT_CONNECTION_STRING);
            //conSection.ConnectionStrings.Add(newSettings);

            conSection.ConnectionStrings[connectionName].ConnectionString = connectionString;

            //config.Sections.Remove(CONFIG_FILE_SECTION_CONN_STRINGS);
            //config.Sections.Add(CONFIG_FILE_SECTION_CONN_STRINGS, conSection);
            config.Save(ConfigurationSaveMode.Full);
        }
    }
}
