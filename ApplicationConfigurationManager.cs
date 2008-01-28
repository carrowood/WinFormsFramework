using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;

namespace WinFormsFramework
{
    internal class ApplicationConfigurationManager
    {
        internal ApplicationConfigurationManager()
        {
                        Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            if (!config.HasFile){
                throw new ConfigurationErrorsException(Properties.Resources.ConfigurationMissingErrorMessage);
            }
        }
    }
}
