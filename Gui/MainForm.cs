using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;
using WinFormsFramework.Gui.Util;
using WinFormsFramework.Database;
using System.Configuration;

namespace WinFormsFramework.Gui
{
    public partial class MainForm : Form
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


        [STAThread]
        static void Main()
        {
            Application.ThreadException += new System.Threading.ThreadExceptionEventHandler(Application_ThreadException);
            AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler(CurrentDomain_UnhandledException);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }

        static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            try
            {
                Exception ex = (Exception)e.ExceptionObject;

                ExceptionDialog dialog = new ExceptionDialog(ex);
                dialog.Show();

                //  MessageBox.Show("Whoops! Please contact the developers "
                //+ "with the following information:\n\n"
                //+ ex.Message + ex.StackTrace, "Fatal Error",
                //MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
            finally
            {
                Application.Exit();
            }
        }

        public static void Application_ThreadException
              (object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            try
            {
                ExceptionDialog dialog = new ExceptionDialog(e.Exception);
                dialog.ShowDialog();
            }
            finally
            {
                Application.Exit();
            }
        }

        public MainForm()
        {
            InitializeComponent();
            PersistFormState();
        }

        private void OnLoad(object sender, EventArgs e)
        {

            Bitmap splashImage;
            splashImage = new Bitmap("Splash.bmp");

            SplashScreen splashScreen;
            splashScreen = new SplashScreen(splashImage, _appVersionInfo);

            try
            {
                splashScreen.UpdateStatus("Initializing...");
                if (!AppConfigExists())
                {
                    splashScreen.Close();
                    MessageBox.Show(this, "The configuration file is missing. \n\n Please re-install the application and try again.", "Critical Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Application.Exit();
                }
                Thread.Sleep(100);

                splashScreen.UpdateStatus("Checking Configuration...");
                try
                {
                    DatabaseManager databaseManager = new DatabaseManager();
                    if (databaseManager.IsConnectionStringDefaultValue() || !databaseManager.IsDefinedConnectionStringValid())
                    {
                        // TODO: This is temp code
                        splashScreen.Close();
                        MessageBox.Show(this, "You need to define your database." , "Invalid Configuration", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        Application.Exit();
                    }
                }
                catch (ConfigurationErrorsException ex)
                {
                    splashScreen.Close();
                    MessageBox.Show(this, "The configuration file is incomplete or invalid. \n\n Please re-install the application and try again. \n\n Details: " + ex.Message, "Critical Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Application.Exit();
                }

                Thread.Sleep(100);

                splashScreen.UpdateStatus("Validating Registration Keys...");
                Thread.Sleep(100);

                splashScreen.UpdateStatus("Testing DB Access...");
                Thread.Sleep(100);

                splashScreen.UpdateStatus("Loading...");
                Thread.Sleep(100);

            }
            catch (Exception ex)
            {
                splashScreen.Close();
                throw ex;
            }

            splashScreen.Close();
            Activate();
        }

        private static bool AppConfigExists()
        {
            Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            return (config.HasFile);
        }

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
    }
}
