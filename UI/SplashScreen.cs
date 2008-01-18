using System;
using System.Drawing;
using System.Windows.Forms;
using System.Threading;

namespace WinFormsFramework.UI
{
   internal class SplashForm : Form
   {
       //System.Windows.Forms.Timer m_Timer;
      //private System.ComponentModel.IContainer components;
      private Label labelStatus;
      private Bitmap bitmap = null;

      public Label StatusLabel
      {
          get { return labelStatus; }
          set { labelStatus = value; }
      }
      bool m_HideSplash = false;
      
      public SplashForm(Bitmap splashImage)
      {
         InitializeComponent();
          this.Paint += new PaintEventHandler(TextureBrush1);
          bitmap = splashImage;
          ClientSize = splashImage.Size;
         labelStatus.Location = new Point(0, ClientSize.Height - labelStatus.Height);
         labelStatus.Width = ClientSize.Width;

      }


      public void TextureBrush1(object sender, PaintEventArgs e)
      {
          Graphics g = e.Graphics;
          int width = this.Size.Width; // form width
          int height = this.Size.Height; // form height

          Image bgimage = bitmap;
          Brush bgbrush = new TextureBrush(bgimage);
          // make rectangle at least the size of the window form
          g.FillRectangle(bgbrush, 0, 0, width, height);
      }

      #region Windows Form Designer generated code
      void InitializeComponent()
      {
          this.labelStatus = new System.Windows.Forms.Label();
          this.SuspendLayout();
          // 
          // labelStatus
          // 
          this.labelStatus.BackColor = System.Drawing.Color.Transparent;
          this.labelStatus.Location = new System.Drawing.Point(-3, 151);
          this.labelStatus.Name = "labelStatus";
          this.labelStatus.Size = new System.Drawing.Size(233, 23);
          this.labelStatus.TabIndex = 1;
          this.labelStatus.Text = "Status...";
          // 
          // SplashForm
          // 
          this.ClientSize = new System.Drawing.Size(227, 172);
          this.ControlBox = false;
          this.Controls.Add(this.labelStatus);
          this.Cursor = System.Windows.Forms.Cursors.Cross;
          this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
          this.Name = "SplashForm";
          this.ShowInTaskbar = false;
          this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
          this.TopMost = true;
          this.ResumeLayout(false);

      }
      #endregion
      //private void OnTick(object sender,EventArgs e)
      //{
      //   if(HideSplash == true)
      //   {
      //      m_Timer.Enabled = false;
      //      Close();
      //   }
      //}
      public bool HideSplash
      {
         get
         {
            lock(this)
            {
               return m_HideSplash;
            }
         }
         set
         {
            lock(this)
            {
               m_HideSplash = value;   
            }
         }
      }
   }
   public class SplashScreen
   {
       public SplashScreen(Bitmap splash, System.Diagnostics.FileVersionInfo version)
      {
         m_SplashImage = splash;
         Show();
         //ThreadStart threadStart = new ThreadStart(Show);
         //m_WorkerThread = new Thread(threadStart);
         //m_WorkerThread.Start();
      }
      void Show()
      {          
         m_SplashForm = new SplashForm(m_SplashImage);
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
      Bitmap m_SplashImage;      
      SplashForm m_SplashForm;
      //Thread m_WorkerThread;
   }
 }