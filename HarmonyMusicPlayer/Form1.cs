using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Windows.Forms;
using static UserData;
using Timer = System.Windows.Forms.Timer;


namespace HarmonyMusicPlayer
{
    public partial class Form1 : Form
    {
        private AudioService _audioService;
        private LibraryManager _libraryManager;
        private Timer _playbackTimer;
        public Song _currentSong;



        public Form1()
        {
            InitializeComponent();

            // Initialize
            _currentSong = new Song
            {
                FilePath = "",
                Title = "Unknown Title",
                Artist = "Unknown Artist",
                Album = "Unknown Album",
                Genre = "Unknown Genre"
            };

            this.Text = "Harmony Music Player";

            lstSongs.Visible = false;
            btnPlay.Visible = false;
            btnPause.Visible = true;
            lblNowPlaying.Visible = false;

            lblNowPlaying.Visible = false;

            // Initialize Services
            _audioService = new AudioService();
            _libraryManager = new LibraryManager();


            // Setup Timer for updating the seek bar
            _playbackTimer = new Timer();
            _playbackTimer.Interval = 1000;
            _playbackTimer.Tick += PlaybackTimer_Tick;




            // Hook up audio events
            _audioService.PlaybackStopped += OnPlaybackStopped;
            button2.BackColor = Color.FromArgb(0, 255, 255);
        }



        private void btnLoadFolder_Click(object sender, EventArgs e)
        {
            using (var fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    _libraryManager.ScanDirectory(fbd.SelectedPath);
                    RefreshSongList(_libraryManager.AllSongs);
                    MessageBox.Show($"Loaded {_libraryManager.AllSongs.Count} songs!");
                }
            }
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            if (_audioService.CurrentState == NAudio.Wave.PlaybackState.Paused)
            {


                _audioService.Play();
                _playbackTimer.Start();
            }


            // UI Toggle: Hide Play, Show Pause
            btnPlay.Visible = false;
            btnPause.Visible = true;
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            if (_audioService.CurrentState == NAudio.Wave.PlaybackState.Playing)
            {
                _audioService.Pause();
                _playbackTimer.Stop();
            }

            btnPlay.Visible = true;
            btnPause.Visible = false;
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            _audioService.Stop();
            _playbackTimer.Stop();
            lblNowPlaying.Text = "Stopped";
        }





        private void PlaybackTimer_Tick(object? sender, EventArgs e)
        {
            if (_currentSong != null && _audioService.CurrentState == NAudio.Wave.PlaybackState.Playing)
            {
                var current = _audioService.GetCurrentTime();
                var total = _currentSong.Duration;

                this.Invoke(new Action(() =>
                {
                    label1.Text = $"{current:mm\\:ss} / {total:mm\\:ss}";

                    if (total.TotalSeconds > 0)
                    {
                        double percentage = Math.Min(current.TotalSeconds / total.TotalSeconds, 1.0);
                        panel5.Width = (int)(panel4.Width * percentage);
                        trackBar1.Value = (int)Math.Min(current.TotalSeconds, trackBar1.Maximum);
                    }

                    // Auto-advance logic: check if we are within 1 second of the end
                    if (current.TotalSeconds >= total.TotalSeconds - 1.0)
                    {
                        _playbackTimer.Stop(); // Prevent double-firing
                        button1_Click_1(null, null); // Trigger your "Next" button logic
                    }
                }));
            }
        }

        private void OnPlaybackStopped()
        {
            // Auto-play next song
            _playbackTimer.Stop();

            // To update UI from a non-UI thread (NAudio event), use Invoke
            this.Invoke(new Action(() =>
            {
                lblNowPlaying.Text = "Stopped";


            }));
        }


        public void ReturnItem(songItem item)
        {
            flowLayoutPanel1.Controls.Add(item);
        }

        private void RefreshSongList(List<Song> songs)
        {
            // Update the ListBox data source
            lstSongs.DataSource = null;
            lstSongs.DataSource = songs;

            // Clear previous UI items 
            flowLayoutPanel1.Controls.Clear();

            foreach (var song in songs)
            {
                try
                {
                    var item = new songItem();
                    item.LoadMusicData(song.FilePath);

                    // When the songItem is clicked, select & play the matching Song
                    item.ItemClicked += (s, e) =>
                    {
                        if (s is songItem clicked)
                        {
                            var filePath = clicked.FilePath;
                            // item.Width = flowLayoutPanel1.Width - 25;

                            var matched = _libraryManager.AllSongs.FirstOrDefault(x => x.FilePath == filePath);
                            if (matched != null)
                            {
                                // Select in the ListBox
                                lstSongs.SelectedItem = matched;

                                // Start playback
                                if (_currentSong != matched)
                                {
                                    _currentSong = matched;
                                    _audioService.LoadFile(_currentSong.FilePath);
                                    lblNowPlaying.Text = $"Playing: {_currentSong.Title}";

                                }

                                _audioService.Play();
                                _playbackTimer.Start();
                                btnPlay.Visible = false;
                                btnPause.Visible = true;
                            }
                        }
                    };

                    flowLayoutPanel1.Controls.Add(item);

                }
                catch
                {

                }

            }
        }

        private void lstSongs_Click(object sender, EventArgs e)
        {

        }

        private void lblNowPlaying_Click(object sender, EventArgs e)
        {

        }

        private void lstSongs_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Format: Color.FromArgb(Red, Green, Blue)
            this.BackColor = Color.FromArgb(45, 45, 48);
            _libraryManager.LoadLibrary();
            RefreshSongList(_libraryManager.AllSongs);

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            flowLayoutPanel1.Controls.Clear();


            var allPlaylists = FileService.LoadPlaylists();

            // 2. Loop through the Names (Keys) of the playlists
            foreach (string playlistName in allPlaylists.Keys)
            {
                Label lblPlaylist = new Label();
                lblPlaylist.Text = playlistName; // Shows "Gym Mix", "Chill", etc.
                lblPlaylist.AutoSize = false;
                lblPlaylist.Size = new Size(flowLayoutPanel1.Width - 30, 50);
                lblPlaylist.TextAlign = ContentAlignment.MiddleLeft;
                lblPlaylist.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                lblPlaylist.Cursor = Cursors.Hand;
                lblPlaylist.BackColor = Color.White;
                lblPlaylist.BorderStyle = BorderStyle.FixedSingle;
                lblPlaylist.Margin = new Padding(5);

                // 3. When clicked, find the songs that belong to this specific name
                lblPlaylist.Click += (s, ev) =>
                {

                    List<string> songPaths = allPlaylists[playlistName];

                    // Filter your master library to find only these songs
                    var filteredSongs = _libraryManager.AllSongs
                        .Where(song => songPaths.Contains(song.FilePath))
                        .ToList();

                    RefreshSongList(filteredSongs);
                };

                flowLayoutPanel1.Controls.Add(lblPlaylist);
            }
            button5.BackColor = Color.FromArgb(0, 255, 255);
            button3.BackColor = Color.Transparent; button4.BackColor = Color.Transparent; button2.BackColor = Color.Transparent;
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void songItem1_Load(object sender, EventArgs e)
        {

        }

        private void songItem2_Load(object sender, EventArgs e)
        {

        }

        private void songItem2_Load_1(object sender, EventArgs e)
        {

        }

        private void progressBar1_Click(object sender, EventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void trackBar2_Scroll(object sender, EventArgs e)
        {
            float vol = (float)trackBar2.Value / 100f;

            // Safety check to keep volume between 0.0 and 1.0
            vol = Math.Clamp(vol, 0f, 1f);

            _audioService.SetVolume(vol);
        }
        private void Panel4_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && _currentSong != null)
            {
                // Force calculation relative to the background panel (panel4)
                Point clientPoint = panel4.PointToClient(Control.MousePosition);
                int absoluteX = Math.Max(0, Math.Min(clientPoint.X, panel4.Width));

                // Calculate time based on panel4's total width
                float clickRatio = (float)absoluteX / panel4.Width;
                double newTime = clickRatio * _currentSong.Duration.TotalSeconds;

                _audioService.Seek(newTime);

                // Immediate UI update
                panel5.Width = absoluteX;
                textBox1.Visible = false;
            }
        }
        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void txtSearch_TextChanged_1(object sender, EventArgs e)
        {

        }
        public void UpdateCurrentSong(string filePath)
        {
            var matchedSong = _libraryManager.AllSongs.FirstOrDefault(x => x.FilePath == filePath);

            if (matchedSong != null)
            {

                _currentSong = matchedSong;


                _audioService.LoadFile(_currentSong.FilePath);

                // 3. Use Invoke to ensure UI updates
                this.Invoke(new Action(() =>
                {

                    panel5.Width = 0;

                    // Update Labels
                    lblNowPlaying.Text = $"Playing: {_currentSong.Title}";
                    label1.Text = $"00:00 / {_currentSong.Duration:mm\\:ss}";

                    // Refresh Now Playing Panel
                    panel8.Controls.Clear();
                    var item = new songItem();
                    item.LoadMusicData(_currentSong.FilePath);
                    item.Enabled = false;
                    panel8.Controls.Add(item);
                    trackBar1.Minimum = 0;
                    trackBar1.Maximum = (int)_currentSong.Duration.TotalSeconds;
                    trackBar1.Value = 0;
                }));


                _audioService.Play();
                _playbackTimer.Enabled = true;


            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (lstSongs.Items.Count == 0) return;

            // Calculate next index (loops back to 0 if at the end)
            int nextIndex = (lstSongs.SelectedIndex + 1) % lstSongs.Items.Count;
            lstSongs.SelectedIndex = nextIndex;

            if (lstSongs.SelectedItem is Song nextSong)
            {
                UpdateCurrentSong(nextSong.FilePath);


                btnPlay.Visible = false;
                btnPause.Visible = true;
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (lstSongs.Items.Count == 0) return;

            // Calculate previous index (loops to last item if at index 0)
            int prevIndex = (lstSongs.SelectedIndex - 1 < 0) ? lstSongs.Items.Count - 1 : lstSongs.SelectedIndex - 1;
            lstSongs.SelectedIndex = prevIndex;

            if (lstSongs.SelectedItem is Song prevSong)
            {
                UpdateCurrentSong(prevSong.FilePath);

                btnPlay.Visible = false;
                btnPause.Visible = true;
            }
        }

        private void panel8_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            var results = _libraryManager.Search(textBox1.Text);
            RefreshSongList(results);
        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            flowLayoutPanel1.Controls.Clear();
            textBox1.Text = "";
            RefreshSongList(_libraryManager.AllSongs);
            button2.BackColor = Color.FromArgb(0, 255, 255);
            button3.BackColor = Color.Transparent; button4.BackColor = Color.Transparent;button5.BackColor = Color.Transparent;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            flowLayoutPanel1.Controls.Clear();


            var artistNames = _libraryManager.AllSongs
                .Select(s => s.Artist)
                .Distinct()
                .OrderBy(a => a)
                .ToList();

            foreach (string name in artistNames)
            {

                Label lblArtist = new Label();
                lblArtist.Text = name;
                lblArtist.AutoSize = false;
                lblArtist.Size = new Size(flowLayoutPanel1.Width - 30, 50); // Fixed size for list look
                lblArtist.TextAlign = ContentAlignment.MiddleLeft;
                lblArtist.Font = new Font("Segoe UI", 11, FontStyle.Regular);
                lblArtist.Cursor = Cursors.Hand;
                lblArtist.Margin = new Padding(5);


                lblArtist.BackColor = Color.White;
                lblArtist.ForeColor = Color.Black;
                lblArtist.BorderStyle = BorderStyle.FixedSingle;

                // When the name is clicked, show their songs
                lblArtist.Click += (s, ev) =>
                {
                    var filteredSongs = _libraryManager.AllSongs
                        .Where(x => x.Artist == name)
                        .ToList();

                    RefreshSongList(filteredSongs);
                };

                flowLayoutPanel1.Controls.Add(lblArtist);
            }
            button3.BackColor = Color.FromArgb(0, 255, 255);
            button2.BackColor = Color.Transparent; button4.BackColor = Color.Transparent; button5.BackColor = Color.Transparent;
        }
        private void RefreshArtistList(List<Song> artists)
        {
            flowLayoutPanel1.Controls.Clear();

            foreach (var artistInfo in artists)
            {
                var item = new songItem();
                item.LoadMusicData(artistInfo.FilePath);


                item.ItemClicked += (s, e) =>
                {
                    var selectedArtist = artistInfo.Artist;


                    var songsByArtist = _libraryManager.AllSongs
                        .Where(x => x.Artist == selectedArtist)
                        .ToList();

                    // Go back to your original song view with this filtered list
                    RefreshSongList(songsByArtist);
                };

                flowLayoutPanel1.Controls.Add(item);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            List<string> favPaths = FileService.LoadFavorites();


            var favSongs = _libraryManager.AllSongs
                .Where(s => favPaths.Contains(s.FilePath))
                .ToList();


            RefreshSongList(favSongs);
            button4.BackColor = Color.FromArgb(0, 255, 255);
            button3.BackColor = Color.Transparent; button2.BackColor = Color.Transparent; button5.BackColor = Color.Transparent;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (_libraryManager.AllSongs.Count == 0) return;

            // 1. Shuffle Logic
            Random rng = new Random();
            var shuffledList = _libraryManager.AllSongs.OrderBy(s => rng.Next()).ToList();
            RefreshSongList(shuffledList);

            // 2. UI Toggle
            button8.Visible = false;
            button9.Visible = true;
        }

        private void button9_Click(object sender, EventArgs e)
        {

            var originalOrder = _libraryManager.AllSongs.OrderBy(s => s.Title).ToList();
            RefreshSongList(originalOrder);

            // 2. UI Toggle
            button9.Visible = false;
            button8.Visible = true;
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            _audioService.Seek(trackBar1.Value);
        }
    }
}