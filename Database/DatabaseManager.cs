using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;

namespace WinFormsFramework.Database
{
    class DatabaseManager
    {
        private ConnectionStringSettings _connString = null;
        private const string CONNECTION_STRING_NAME = "AppNameDatabase";
        private const string DEFAULT_CONNECTION_STRING = "server=servername;user id=username;password=mypassword;database=databasename";
        //private const string CONFIG_FILE_SECTION_CONN_STRINGS = "connectionStrings";

        internal DatabaseManager()
        {
            if (!IsConnectionStringDefined(CONNECTION_STRING_NAME))
            {
                //writeConnectionString(CONNECTION_STRING_NAME);
                throw new ConfigurationErrorsException("The configuration file must contain a value for the following connection string: " + CONNECTION_STRING_NAME);
            }
            _connString = ConfigurationManager.ConnectionStrings[CONNECTION_STRING_NAME];
        }

        private bool IsConnectionStringDefined(string connectionName)
        {
            return (ConfigurationManager.ConnectionStrings[connectionName] != null);
        }

        internal bool IsConnectionStringDefaultValue()
        {
            return (ConfigurationManager.ConnectionStrings[CONNECTION_STRING_NAME].ConnectionString == DEFAULT_CONNECTION_STRING);
        }

        internal bool IsDefinedConnectionStringValid()
        {
            return false;
        }

        //private static void writeConnectionString(string connectionName)
        //{
        //    Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
        //    ConnectionStringsSection conSection = (ConnectionStringsSection)config.GetSection(CONFIG_FILE_SECTION_CONN_STRINGS);

        //    ConnectionStringSettings newSettings = new ConnectionStringSettings(connectionName, DEFAULT_CONNECTION_STRING);
        //    conSection.ConnectionStrings.Add(newSettings);

        //    config.Sections.Remove(CONFIG_FILE_SECTION_CONN_STRINGS);
        //    config.Sections.Add(CONFIG_FILE_SECTION_CONN_STRINGS, conSection);
        //    config.Save(ConfigurationSaveMode.Full);
        //}
    }
}
