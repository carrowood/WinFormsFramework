using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;
using WinFormsFramework.UI.Util;
using WinFormsFramework.Database;
using System.Web.Security;
using WinFormsEx;

namespace WinFormsFramework.UI
{
    public partial class FormMain : Form
    {
        private PersistWindowState _windowState;
        static internal System.Diagnostics.FileVersionInfo _appVersionInfo =
            System.Diagnostics.FileVersionInfo.GetVersionInfo
            (System.Reflection.Assembly.GetExecutingAssembly().Location);
        static private string _appTitle = _appVersionInfo.ProductName.Trim();
        static private string _appVersion = _appVersionInfo.FileMajorPart.ToString() +
            "." + _appVersionInfo.FileMinorPart.ToString();
        static internal string _appKey = @"Software\OpenSource\" + _appTitle;
        static internal string _appVersionKey = @"Software\OpenSource\" + _appTitle + @"\(" + _appVersion + @")";

        private ApplicationConfigurationManager _appConfigMgr;

        [STAThread]
        static void Main()
        {
            // Setup unhandled exception handlers
            AppDomain.CurrentDomain.UnhandledException += // CLR
              new UnhandledExceptionEventHandler(OnUnhandledException);

            // Unhandled Forms exceptions will be delivered to our ThreadException handler
            Application.ThreadException += new System.Threading.ThreadExceptionEventHandler(AppThreadException);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            SingletonApp.Run(new FormMain());
        }


        // CLR unhandled exception
        private static void OnUnhandledException(Object sender, UnhandledExceptionEventArgs e)
        {
            HandleUnhandledException(e.ExceptionObject);
        }


        /// <summary>
        /// Displays dialog with information about exceptions that occur in the application. 
        /// </summary>
        private static void AppThreadException(object source, System.Threading.ThreadExceptionEventArgs e)
        {
            HandleUnhandledException(e.Exception);
        }

        static void HandleUnhandledException(Object o)
        {
            string error;
            Exception ex = o as Exception;
            if (ex != null)
            { // Report System.Exception info
                error = ex.Message;
            }
            else
            { // Report exception Object info
                error = o.ToString();
            }
            string errorMsg = string.Format(Properties.Resources.AppErrorMessage, error);

            DialogResult result = MessageBox.Show(errorMsg, Properties.Resources.AppErrorTitle, MessageBoxButtons.OK, MessageBoxIcon.Stop);

            Application.Exit(); // Shutting down
        }

        public FormMain()
        {
            InitializeComponent();
            PersistFormState();
        }

        //private void OnLoad(object sender, EventArgs e)
        //{

        //    Bitmap splashImage;
        //    splashImage = new Bitmap("Splash.bmp");

        //    SplashScreen splashScreen;
        //    splashScreen = new SplashScreen(splashImage, _appVersionInfo);

        //    try
        //    {
        //        splashScreen.UpdateStatus("Initializing...");
        //        if (!AppConfigExists())
        //        {
        //            splashScreen.Close();
        //            MessageBox.Show(this, "The configuration file is missing. \n\n Please re-install the application and try again.", "Critical Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //            Application.Exit();
        //        }
        //        Thread.Sleep(100);

        //        splashScreen.UpdateStatus("Checking Configuration...");
        //        DatabaseManager databaseManager = null;
        //        try
        //        {
        //            databaseManager = new DatabaseManager();
        //            if (databaseManager.IsConnectionStringDefaultValue())
        //            {
        //                splashScreen.Close();
        //                MessageBox.Show(this, "You need to define your database.", "Invalid Configuration", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        //                FormConfigureDatabase dialog = new FormConfigureDatabase(databaseManager);
        //                dialog.PopulateFormWithConnectionString(databaseManager.ConnectionStringDefined());
        //                DialogResult result = dialog.ShowDialog();
        //                if (result == DialogResult.Cancel)
        //                {
        //                    dialog.Dispose();
        //                    this.Dispose();
        //                    Application.Exit();
        //                }
        //                else
        //                {
        //                    DatabaseManager.WriteConnectionString(dialog.BuildConnectionStringFromForm());
        //                    splashScreen = new SplashScreen(splashImage, _appVersionInfo);
        //                }
        //            }
        //        }
        //        catch (ConfigurationErrorsException ex)
        //        {
        //            splashScreen.Close();
        //            MessageBox.Show(this, "The configuration file is incomplete or invalid. \n\n Please re-install the application and try again. \n\n Details:\n" + ex.Message, "Critical Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //            this.Dispose();
        //            Application.Exit();
        //        }

        //        Thread.Sleep(100);

        //        splashScreen.UpdateStatus("Validating Registration Keys...");
        //        Thread.Sleep(100);

        //        splashScreen.UpdateStatus("Testing DB Access...");
        //        Thread.Sleep(100);
        //        if (!databaseManager.IsConnectionStringValid())
        //        {
        //            bool isValid = false;
        //            splashScreen.Close();
        //            FormConfigureDatabase dialog = new FormConfigureDatabase(databaseManager);
        //            dialog.PopulateFormWithConnectionString(databaseManager.ConnectionStringDefined());
        //            DialogResult result = DialogResult.OK;

        //            while (!isValid && result == DialogResult.OK)
        //            {
        //                MessageBox.Show("Unable to connect to the database.", "Unable to connect", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //                result = dialog.ShowDialog();

        //                isValid = databaseManager.IsConnectionStringValid(dialog.BuildConnectionStringFromForm());
        //            }
        //            if (result == DialogResult.Cancel)
        //            {
        //                Application.Exit();
        //            }
        //            splashScreen = new SplashScreen(splashImage, _appVersionInfo);
        //        }

        //        splashScreen.UpdateStatus("Loading...");
        //        Thread.Sleep(100);

        //    }
        //    catch (Exception ex)
        //    {
        //        splashScreen.Close();
        //        throw ex;
        //    }

        //    splashScreen.Close();
        //    Activate();
        //}


        #region PersistFormState
        private void PersistFormState()
        {
            // TODO: Make PersistFormState use User config file instead of registry
            _windowState = new PersistWindowState();
            _windowState.Parent = this;
            _windowState.RegistryPath = _appVersionKey + @"\User\";// +_user.Name;
            _windowState.LoadStateEvent += new PersistWindowState.WindowStateDelegate(LoadState);
            _windowState.SaveStateEvent += new PersistWindowState.WindowStateDelegate(SaveState);
        }

        private void LoadState(object sender, RegistryKey key)
        {
            // get additional state information from registry
            //_lastNodeSelected = (string)key.GetValue("_lastNodeSelected", String.Empty);
            //_dockManagerConfig = (byte[])key.GetValue("_dockManagerConfig", null);

            //now, everything is populated; do we need to do anything?
            //PerformAfterLoadState();
        }

        private void SaveState(object sender, RegistryKey key)
        {
            // save additional state information to registry
            //key.SetValue("_lastNodeSelected", _lastNodeSelected);
            //key.SetValue("_dockManagerConfig", _manager.SaveConfigToArray());


            //anything else before we close?
            //PerformAfterSaveState();
        }

        #endregion PersistFormState

        private void FormMain_Load(object sender, EventArgs e)
        {
            SplashScreen splashScreen;
            splashScreen = new SplashScreen();            
            try
            {
                splashScreen.UpdateStatus(Properties.Resources.InitializingSplashScreenMessage);
               _appConfigMgr = new ApplicationConfigurationManager();
                Thread.Sleep(100);

                //verify db is up and that we have connectivity
                splashScreen.UpdateStatus(Properties.Resources.VerifyingDatabaseSplashScreenMessage);
                Membership.GetUser("test");  //it doesn't matter if we actually return a user or not.
                Thread.Sleep(100);
            }
            finally
            {
                splashScreen.Close();
            }
        }
    }
}
