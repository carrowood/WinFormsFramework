using System;
using System.Drawing;
using System.Diagnostics;
using System.Windows.Forms;
using System.Threading;
using System.Reflection;
using System.IO;

namespace WinFormsFramework.UI
{
    internal class SplashForm : Form
    {
        private Label labelStatus;
        private Image image = null;
        private Label labelVersion;

        public Label StatusLabel
        {
            get { return labelStatus; }
            set { labelStatus = value; }
        }
        bool m_HideSplash = false;

        public SplashForm(FileVersionInfo version)
        {
            InitializeComponent();
            image = GetEmbeddedImage(Assembly.GetEntryAssembly().GetName().Name + ".UI.Splash.png");

            this.Paint += new PaintEventHandler(TextureBrush1);
            ClientSize = image.Size;

            labelVersion.Text = version.ProductVersion;
            labelStatus.Location = new Point(0, ClientSize.Height - labelStatus.Height);
            labelStatus.Width = ClientSize.Width - labelVersion.Width;
            labelVersion.Location = new Point(labelStatus.Width, ClientSize.Height - labelStatus.Height);
        }

        /// <summary>
        /// Loads the specified image from the resource file
        /// </summary>
        private System.Drawing.Image GetEmbeddedImage(string resourceName)
        {
            Stream resourceStream = Assembly.GetEntryAssembly().GetManifestResourceStream(resourceName);
            if (resourceStream == null)
                return null;
            System.Drawing.Image img = System.Drawing.Image.FromStream(resourceStream);
            return img;
        }

        public void TextureBrush1(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int width = this.Size.Width; // form width
            int height = this.Size.Height; // form height

            Brush bgbrush = new TextureBrush(image);
            // make rectangle at least the size of the window form
            g.FillRectangle(bgbrush, 0, 0, width, height);
        }

        #region Windows Form Designer generated code
        void InitializeComponent()
        {
            this.labelStatus = new System.Windows.Forms.Label();
            this.labelVersion = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // labelStatus
            // 
            this.labelStatus.BackColor = System.Drawing.Color.Transparent;
            this.labelStatus.Location = new System.Drawing.Point(-1, 123);
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new System.Drawing.Size(233, 23);
            this.labelStatus.TabIndex = 1;
            this.labelStatus.Text = "Status...";
            // 
            // labelVersion
            // 
            this.labelVersion.AutoSize = true;
            this.labelVersion.BackColor = System.Drawing.Color.Transparent;
            this.labelVersion.Location = new System.Drawing.Point(-1, 146);
            this.labelVersion.Name = "labelVersion";
            this.labelVersion.Size = new System.Drawing.Size(48, 13);
            this.labelVersion.TabIndex = 2;
            this.labelVersion.Text = "Version: ";
            // 
            // SplashForm
            // 
            this.ClientSize = new System.Drawing.Size(227, 172);
            this.ControlBox = false;
            this.Controls.Add(this.labelVersion);
            this.Controls.Add(this.labelStatus);
            this.Cursor = System.Windows.Forms.Cursors.AppStarting;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "SplashForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.TopMost = true;
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion

        public bool HideSplash
        {
            get
            {
                lock (this)
                {
                    return m_HideSplash;
                }
            }
            set
            {
                lock (this)
                {
                    m_HideSplash = value;
                }
            }
        }
    }
    public class SplashScreen
    {
        public SplashScreen()
        {
            FileVersionInfo version = FileVersionInfo.GetVersionInfo(Assembly.GetEntryAssembly().Location);
            Show(version);
        }

        public SplashScreen(FileVersionInfo version)
        {
            Show(version);
        }

        void Show(FileVersionInfo version)
        {
            m_SplashForm = new SplashForm(version);
            m_SplashForm.StatusLabel.BringToFront();
            m_SplashForm.Show();
        }

        public void Close()
        {
            if (m_SplashForm != null)
            {
                m_SplashForm.HideSplash = true;
                //m_WorkerThread.Join();
                m_SplashForm.Hide();
                m_SplashForm.Dispose();
            }
        }

        public void UpdateStatus(string text)
        {
            if (m_SplashForm != null)
            {
                m_SplashForm.StatusLabel.Text = text;
                m_SplashForm.StatusLabel.Invalidate();
                m_SplashForm.Invalidate();
                m_SplashForm.StatusLabel.Refresh();
                m_SplashForm.Refresh();
            }
        }
        SplashForm m_SplashForm;
    }
}