using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace PictureViewer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void showButton_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                LoadPicture(openFileDialog1.FileName);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException ||
                                       ex is ArgumentException || ex is OutOfMemoryException)
            {
                MessageBox.Show(this, "The selected file could not be opened as an image.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPicture(string fileName)
        {
            using (Image image = Image.FromFile(fileName))
            {
                SetPicture(new Bitmap(image));
            }
        }

        private void SetPicture(Image image)
        {
            Image previousImage = pictureBox1.Image;
            pictureBox1.Image = image;
            previousImage?.Dispose();
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            SetPicture(null);
        }

        private void backgroundButton_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = pictureBox1.BackColor;
            if (colorDialog1.ShowDialog(this) == DialogResult.OK)
            {
                pictureBox1.BackColor = colorDialog1.Color;
            }
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox1.SizeMode = checkBox1.Checked
                ? PictureBoxSizeMode.StretchImage
                : PictureBoxSizeMode.Normal;
        }
    }
}
