
namespace FlappyBird
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            menuStrip1 = new MenuStrip();
            oyunMenu = new ToolStripMenuItem();
            yeniOyunMenu = new ToolStripMenuItem();
            duraklatMenu = new ToolStripMenuItem();
            ayiriciMenu = new ToolStripSeparator();
            cikisMenu = new ToolStripMenuItem();
            yardimMenu = new ToolStripMenuItem();
            oyunTimer = new System.Windows.Forms.Timer(components);
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { oyunMenu, yardimMenu });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(400, 24);
            menuStrip1.TabIndex = 0;
            // 
            // oyunMenu
            // 
            oyunMenu.DropDownItems.AddRange(new ToolStripItem[] { yeniOyunMenu, duraklatMenu, ayiriciMenu, cikisMenu });
            oyunMenu.Name = "oyunMenu";
            oyunMenu.Size = new Size(48, 20);
            oyunMenu.Text = "Oyun";
            // 
            // yeniOyunMenu
            // 
            yeniOyunMenu.Name = "yeniOyunMenu";
            yeniOyunMenu.ShortcutKeys = Keys.F2;
            yeniOyunMenu.Size = new Size(147, 22);
            yeniOyunMenu.Text = "Yeni Oyun";
            // 
            // duraklatMenu
            // 
            duraklatMenu.Name = "duraklatMenu";
            duraklatMenu.ShortcutKeyDisplayString = "P";
            duraklatMenu.Size = new Size(147, 22);
            duraklatMenu.Text = "Duraklat";
            // 
            // ayiriciMenu
            // 
            ayiriciMenu.Name = "ayiriciMenu";
            ayiriciMenu.Size = new Size(144, 6);
            // 
            // cikisMenu
            // 
            cikisMenu.Name = "cikisMenu";
            cikisMenu.Size = new Size(147, 22);
            cikisMenu.Text = "Çıkış";
            // 
            // yardimMenu
            // 
            yardimMenu.Name = "yardimMenu";
            yardimMenu.Size = new Size(95, 20);
            yardimMenu.Text = "Nasıl Oynanır?";
            // 
            // oyunTimer
            // 
            oyunTimer.Interval = 20;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SkyBlue;
            ClientSize = new Size(400, 624);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            KeyPreview = true;
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Flappy Bird";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem oyunMenu;
        private ToolStripMenuItem yeniOyunMenu;
        private ToolStripMenuItem duraklatMenu;
        private ToolStripSeparator ayiriciMenu;
        private ToolStripMenuItem cikisMenu;
        private ToolStripMenuItem yardimMenu;
        private System.Windows.Forms.Timer oyunTimer;
    }
}