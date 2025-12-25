namespace HarmonyMusicPlayer
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            lstSongs = new ListBox();
            btnLoadFolder = new Button();
            btnPlay = new Button();
            imageList1 = new ImageList(components);
            btnPause = new Button();
            lblNowPlaying = new Label();
            panel1 = new Panel();
            button5 = new Button();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            panel2 = new Panel();
            textBox1 = new TextBox();
            flowLayoutPanel1 = new FlowLayoutPanel();
            panel3 = new Panel();
            button9 = new Button();
            button8 = new Button();
            label1 = new Label();
            panel8 = new Panel();
            panel6 = new Panel();
            panel7 = new Panel();
            button6 = new Button();
            button1 = new Button();
            button7 = new Button();
            panel4 = new Panel();
            trackBar1 = new TrackBar();
            panel5 = new Panel();
            trackBar2 = new TrackBar();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel6.SuspendLayout();
            panel7.SuspendLayout();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackBar1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBar2).BeginInit();
            SuspendLayout();
            // 
            // lstSongs
            // 
            lstSongs.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lstSongs.BackColor = Color.FromArgb(34, 34, 34);
            lstSongs.BorderStyle = BorderStyle.None;
            lstSongs.FormattingEnabled = true;
            lstSongs.Location = new Point(-2, 231);
            lstSongs.Name = "lstSongs";
            lstSongs.Size = new Size(226, 0);
            lstSongs.TabIndex = 0;
            lstSongs.Click += lstSongs_Click;
            lstSongs.SelectedIndexChanged += lstSongs_SelectedIndexChanged;
            // 
            // btnLoadFolder
            // 
            btnLoadFolder.Location = new Point(977, 3);
            btnLoadFolder.Name = "btnLoadFolder";
            btnLoadFolder.Size = new Size(94, 29);
            btnLoadFolder.TabIndex = 1;
            btnLoadFolder.Text = "Load Folder";
            btnLoadFolder.UseVisualStyleBackColor = true;
            btnLoadFolder.Click += btnLoadFolder_Click;
            // 
            // btnPlay
            // 
            btnPlay.BackColor = Color.Cyan;
            btnPlay.ImageKey = "play-button-arrowhead.png";
            btnPlay.ImageList = imageList1;
            btnPlay.Location = new Point(634, 90);
            btnPlay.Name = "btnPlay";
            btnPlay.Size = new Size(50, 29);
            btnPlay.TabIndex = 2;
            btnPlay.UseVisualStyleBackColor = false;
            btnPlay.Click += btnPlay_Click;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "musical-note.png");
            imageList1.Images.SetKeyName(1, "artist.png");
            imageList1.Images.SetKeyName(2, "heart (1).png");
            imageList1.Images.SetKeyName(3, "next-button.png");
            imageList1.Images.SetKeyName(4, "pause.png");
            imageList1.Images.SetKeyName(5, "play-button-arrowhead.png");
            imageList1.Images.SetKeyName(6, "playlist.png");
            imageList1.Images.SetKeyName(7, "previous.png");
            imageList1.Images.SetKeyName(8, "speaker-filled-audio-tool.png");
            imageList1.Images.SetKeyName(9, "shuffle.png");
            imageList1.Images.SetKeyName(10, "shuffle (1).png");
            // 
            // btnPause
            // 
            btnPause.BackColor = Color.Cyan;
            btnPause.ImageKey = "pause.png";
            btnPause.ImageList = imageList1;
            btnPause.Location = new Point(634, 90);
            btnPause.Name = "btnPause";
            btnPause.Size = new Size(50, 29);
            btnPause.TabIndex = 3;
            btnPause.UseVisualStyleBackColor = false;
            btnPause.Click += btnPause_Click;
            // 
            // lblNowPlaying
            // 
            lblNowPlaying.AutoSize = true;
            lblNowPlaying.Location = new Point(931, 189);
            lblNowPlaying.Name = "lblNowPlaying";
            lblNowPlaying.Size = new Size(66, 20);
            lblNowPlaying.TabIndex = 8;
            lblNowPlaying.Text = "Stopped";
            lblNowPlaying.Click += lblNowPlaying_Click;
            // 
            // panel1
            // 
            panel1.AutoSize = true;
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(button5);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(button2);
            panel1.Location = new Point(0, 1);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(10);
            panel1.Size = new Size(230, 348);
            panel1.TabIndex = 9;
            // 
            // button5
            // 
            button5.Dock = DockStyle.Top;
            button5.ImageIndex = 6;
            button5.ImageList = imageList1;
            button5.Location = new Point(10, 145);
            button5.Name = "button5";
            button5.Size = new Size(210, 45);
            button5.TabIndex = 4;
            button5.Text = "Playlists";
            button5.TextImageRelation = TextImageRelation.ImageBeforeText;
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button4
            // 
            button4.Dock = DockStyle.Top;
            button4.ImageIndex = 2;
            button4.ImageList = imageList1;
            button4.Location = new Point(10, 100);
            button4.Name = "button4";
            button4.Size = new Size(210, 45);
            button4.TabIndex = 3;
            button4.Text = "Favorites";
            button4.TextImageRelation = TextImageRelation.ImageBeforeText;
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.Dock = DockStyle.Top;
            button3.ImageIndex = 1;
            button3.ImageList = imageList1;
            button3.Location = new Point(10, 55);
            button3.Name = "button3";
            button3.Size = new Size(210, 45);
            button3.TabIndex = 2;
            button3.Text = "Artists";
            button3.TextImageRelation = TextImageRelation.ImageBeforeText;
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.Dock = DockStyle.Top;
            button2.ImageIndex = 0;
            button2.ImageList = imageList1;
            button2.Location = new Point(10, 10);
            button2.Margin = new Padding(33);
            button2.Name = "button2";
            button2.Size = new Size(210, 45);
            button2.TabIndex = 1;
            button2.Text = "Musics";
            button2.TextImageRelation = TextImageRelation.ImageBeforeText;
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(textBox1);
            panel2.Controls.Add(flowLayoutPanel1);
            panel2.Controls.Add(btnLoadFolder);
            panel2.Location = new Point(232, 1);
            panel2.Name = "panel2";
            panel2.Size = new Size(1112, 348);
            panel2.TabIndex = 10;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(34, 5);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Search";
            textBox1.Size = new Size(182, 27);
            textBox1.TabIndex = 0;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Location = new Point(24, 40);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(1080, 295);
            flowLayoutPanel1.TabIndex = 8;
            flowLayoutPanel1.Paint += flowLayoutPanel1_Paint;
            // 
            // panel3
            // 
            panel3.Controls.Add(button9);
            panel3.Controls.Add(button8);
            panel3.Controls.Add(label1);
            panel3.Controls.Add(panel8);
            panel3.Controls.Add(lstSongs);
            panel3.Controls.Add(panel6);
            panel3.Controls.Add(button6);
            panel3.Controls.Add(button1);
            panel3.Controls.Add(button7);
            panel3.Controls.Add(panel4);
            panel3.Controls.Add(btnPlay);
            panel3.Controls.Add(lblNowPlaying);
            panel3.Controls.Add(btnPause);
            panel3.Location = new Point(12, 355);
            panel3.Name = "panel3";
            panel3.Size = new Size(1324, 261);
            panel3.TabIndex = 11;
            panel3.Paint += panel3_Paint;
            // 
            // button9
            // 
            button9.BackColor = Color.Cyan;
            button9.ImageKey = "shuffle (1).png";
            button9.ImageList = imageList1;
            button9.Location = new Point(311, 96);
            button9.Name = "button9";
            button9.Size = new Size(50, 29);
            button9.TabIndex = 20;
            button9.UseVisualStyleBackColor = false;
            button9.Click += button9_Click;
            // 
            // button8
            // 
            button8.BackColor = Color.Cyan;
            button8.ImageKey = "shuffle.png";
            button8.ImageList = imageList1;
            button8.Location = new Point(311, 96);
            button8.Name = "button8";
            button8.Size = new Size(50, 29);
            button8.TabIndex = 19;
            button8.UseVisualStyleBackColor = false;
            button8.Click += button8_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Cyan;
            label1.ForeColor = Color.DimGray;
            label1.Location = new Point(14, 26);
            label1.Name = "label1";
            label1.Size = new Size(0, 20);
            label1.TabIndex = 18;
            // 
            // panel8
            // 
            panel8.Location = new Point(3, 64);
            panel8.Name = "panel8";
            panel8.Size = new Size(290, 181);
            panel8.TabIndex = 17;
            panel8.Paint += panel8_Paint;
            // 
            // panel6
            // 
            panel6.Controls.Add(panel7);
            panel6.Location = new Point(1108, 95);
            panel6.Name = "panel6";
            panel6.Size = new Size(193, 30);
            panel6.TabIndex = 16;
            // 
            // panel7
            // 
            panel7.BackColor = Color.FromArgb(128, 255, 255);
            panel7.Controls.Add(trackBar2);
            panel7.Dock = DockStyle.Fill;
            panel7.Location = new Point(0, 0);
            panel7.Name = "panel7";
            panel7.Size = new Size(193, 30);
            panel7.TabIndex = 17;
            // 
            // button6
            // 
            button6.BackColor = Color.Cyan;
            button6.ImageIndex = 8;
            button6.ImageList = imageList1;
            button6.Location = new Point(1052, 95);
            button6.Name = "button6";
            button6.Size = new Size(50, 29);
            button6.TabIndex = 15;
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.Cyan;
            button1.ImageIndex = 3;
            button1.ImageList = imageList1;
            button1.Location = new Point(715, 90);
            button1.Name = "button1";
            button1.Size = new Size(50, 29);
            button1.TabIndex = 14;
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click_1;
            // 
            // button7
            // 
            button7.BackColor = Color.Cyan;
            button7.ImageIndex = 7;
            button7.ImageList = imageList1;
            button7.Location = new Point(557, 90);
            button7.Name = "button7";
            button7.Size = new Size(50, 29);
            button7.TabIndex = 13;
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(60, 60, 60);
            panel4.Controls.Add(trackBar1);
            panel4.Controls.Add(panel5);
            panel4.Dock = DockStyle.Top;
            panel4.Location = new Point(0, 0);
            panel4.Name = "panel4";
            panel4.Size = new Size(1324, 23);
            panel4.TabIndex = 10;
            panel4.Paint += panel4_Paint;
            // 
            // trackBar1
            // 
            trackBar1.Location = new Point(-2, -20);
            trackBar1.Name = "trackBar1";
            trackBar1.Size = new Size(1323, 56);
            trackBar1.TabIndex = 21;
            trackBar1.Scroll += trackBar1_Scroll;
            // 
            // panel5
            // 
            panel5.AutoSize = true;
            panel5.BackColor = Color.Cyan;
            panel5.Location = new Point(3, 3);
            panel5.Name = "panel5";
            panel5.Size = new Size(10, 17);
            panel5.TabIndex = 0;
            // 
            // trackBar2
            // 
            trackBar2.Location = new Point(-8, -5);
            trackBar2.Name = "trackBar2";
            trackBar2.Size = new Size(211, 56);
            trackBar2.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.FromArgb(34, 34, 34);
            ClientSize = new Size(1348, 612);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            MinimizeBox = false;
            Name = "Form1";
            RightToLeft = RightToLeft.No;
            RightToLeftLayout = true;
            Text = "Form1";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel6.ResumeLayout(false);
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trackBar1).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBar2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstSongs;
        private Button btnLoadFolder;
        private Button btnPlay;
        private Button btnPause;
        private Label lblNowPlaying;
        private Panel panel1;
        private ImageList imageList1;
        private Button button3;
        private Button button2;
        private Button button5;
        private Button button4;
        private Panel panel2;
        private Panel panel3;
        private FlowLayoutPanel flowLayoutPanel1;
        private Panel panel4;
        private Panel panel5;
        private Button button6;
        private Button button1;
        private Button button7;
        private Panel panel6;
        private Panel panel7;
        private Panel panel8;
        private Label label1;
        private TextBox textBox1;
        private Button button8;
        private Button button9;
        private TrackBar trackBar1;
        private TrackBar trackBar2;
    }
}
