using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static UserData;

namespace HarmonyMusicPlayer
{
    public partial class songItem : UserControl
    {
        public songItem()
        {
            InitializeComponent();
            panel1.Visible = false;
        }
        private void songItem_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (panel1.Visible)
            {
                panel1.Visible = false;
            }
            else
            {
                panel1.Visible = true;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            HandleClick();
        }

        // Add ? to make FilePath nullable
        public string? FilePath { get; private set; }

        public void LoadMusicData(string filePath)
        {
            FilePath = filePath;
            var file = TagLib.File.Create(filePath);
            label1.Text = file.Tag.Title ?? Path.GetFileNameWithoutExtension(filePath);
            TimeSpan duration = file.Properties.Duration;
            label3.Text = string.Format("{0:D2}:{1:D2}", duration.Minutes, duration.Seconds);

            string artist = file.Tag.FirstAlbumArtist ?? "Unknown Artist";
            label2.Text = artist;


            if (file.Tag.Pictures.Length > 0)
            {
                var bin = file.Tag.Pictures[0].Data.Data;
                using (MemoryStream ms = new MemoryStream(bin))
                {
                    pictureBox1.Image = Image.FromStream(ms);
                }
            }
            else
            {
                // Set a default "No Image" icon if none is found
                pictureBox1.Image = Properties.Resources.musical_note;
            }
        }



        public event EventHandler? ItemClicked;
        private void HandleClick()
        {
            var mainForm = this.FindForm() as Form1;
            if (mainForm != null && !string.IsNullOrEmpty(FilePath))
            {
                mainForm.UpdateCurrentSong(this.FilePath);
            }
        }
        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            ItemClicked?.Invoke(this, e);
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            var favs = FileService.LoadFavorites();
            if (!favs.Contains(FilePath))
            {
                favs.Add(FilePath);
                FileService.SaveFavorites(favs);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

            ContextMenuStrip menu = new ContextMenuStrip();
            var allPlaylists = FileService.LoadPlaylists();
            List<string> favorites = FileService.LoadFavorites();

            // 1. Handle Favorites Toggle
            bool isFavorite = favorites.Contains(this.FilePath);
            var favItem = menu.Items.Add(isFavorite ? "Remove from Favorites" : "Add to Favorites");
            favItem.Click += (s, ev) =>
            {
                if (isFavorite) favorites.Remove(this.FilePath);
                else favorites.Add(this.FilePath);

                FileService.SaveFavorites(favorites);
                MessageBox.Show(isFavorite ? "Removed from Favorites" : "Added to Favorites");
            };

            menu.Items.Add("-"); // Separator

            // 2. Handle Playlist Toggle
            foreach (string name in allPlaylists.Keys)
            {
                bool inPlaylist = allPlaylists[name].Contains(this.FilePath);
                string actionText = inPlaylist ? $"Remove from {name}" : $"Add to {name}";

                var pItem = menu.Items.Add(actionText);
                pItem.Click += (s, ev) =>
                {
                    if (inPlaylist) allPlaylists[name].Remove(this.FilePath);
                    else allPlaylists[name].Add(this.FilePath);

                    FileService.SavePlaylists(allPlaylists);
                    MessageBox.Show(inPlaylist ? $"Removed from {name}" : $"Added to {name}");
                };
            }

            menu.Show(Cursor.Position);
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void songItem_Load_1(object sender, EventArgs e)
        {

        }

        // If you want the event to fire when any child control is clicked, you can wire up their Click events in the constructor or in InitializeComponent, e.g.:
        // this.Click += (s, e) => ItemClicked?.Invoke(this, e);
        // pictureBox1.Click += (s, e) => ItemClicked?.Invoke(this, e);
        // label1.Click += (s, e) => ItemClicked?.Invoke(this, e);
    }

}
