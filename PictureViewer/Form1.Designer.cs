using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace PictureViewer
{
    partial class Form1
    {
        private TableLayoutPanel tableLayoutPanel1;
        private PictureBox pictureBox1;
        private CheckBox checkBox1;
        private FlowLayoutPanel flowLayoutPanel1;
        private Button showButton;
        private Button clearButton;
        private Button backgroundButton;
        private Button closeButton;
        private OpenFileDialog openFileDialog1;
        private ColorDialog colorDialog1;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                SetPicture(null);
                openFileDialog1.Dispose();
                colorDialog1.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tableLayoutPanel1 = new TableLayoutPanel();
            this.pictureBox1 = new PictureBox();
            this.checkBox1 = new CheckBox();
            this.flowLayoutPanel1 = new FlowLayoutPanel();
            this.showButton = new Button();
            this.clearButton = new Button();
            this.backgroundButton = new Button();
            this.closeButton = new Button();
            this.openFileDialog1 = new OpenFileDialog();
            this.colorDialog1 = new ColorDialog();
            ((ISupportInitialize)this.pictureBox1).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.SuspendLayout();

            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.Dock = DockStyle.Fill;
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 85F));
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 90F));
            this.tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            this.tableLayoutPanel1.Controls.Add(this.pictureBox1, 0, 0);
            this.tableLayoutPanel1.SetColumnSpan(this.pictureBox1, 2);
            this.tableLayoutPanel1.Controls.Add(this.checkBox1, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.flowLayoutPanel1, 1, 1);

            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Dock = DockStyle.Fill;
            this.pictureBox1.BorderStyle = BorderStyle.Fixed3D;
            this.pictureBox1.TabStop = false;

            this.checkBox1.Name = "checkBox1";
            this.checkBox1.AutoSize = true;
            this.checkBox1.Text = "Stretch";
            this.checkBox1.TabIndex = 0;
            this.checkBox1.CheckedChanged += this.checkBox1_CheckedChanged;

            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Dock = DockStyle.Fill;
            this.flowLayoutPanel1.FlowDirection = FlowDirection.RightToLeft;
            this.flowLayoutPanel1.TabIndex = 1;
            this.flowLayoutPanel1.Controls.Add(this.showButton);
            this.flowLayoutPanel1.Controls.Add(this.clearButton);
            this.flowLayoutPanel1.Controls.Add(this.backgroundButton);
            this.flowLayoutPanel1.Controls.Add(this.closeButton);

            this.showButton.Name = "showButton";
            this.showButton.Text = "Show a picture";
            this.showButton.AutoSize = true;
            this.showButton.TabIndex = 0;
            this.showButton.Click += this.showButton_Click;

            this.clearButton.Name = "clearButton";
            this.clearButton.Text = "Clear the picture";
            this.clearButton.AutoSize = true;
            this.clearButton.TabIndex = 1;
            this.clearButton.Click += this.clearButton_Click;

            this.backgroundButton.Name = "backgroundButton";
            this.backgroundButton.Text = "Set the background color";
            this.backgroundButton.AutoSize = true;
            this.backgroundButton.TabIndex = 2;
            this.backgroundButton.Click += this.backgroundButton_Click;

            this.closeButton.Name = "closeButton";
            this.closeButton.Text = "Close";
            this.closeButton.AutoSize = true;
            this.closeButton.TabIndex = 3;
            this.closeButton.Click += this.closeButton_Click;

            this.openFileDialog1.Title = "Select a picture file";
            this.openFileDialog1.Filter = "Image files (*.jpg;*.jpeg;*.png;*.bmp;*.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All files (*.*)|*.*";
            this.openFileDialog1.RestoreDirectory = true;

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(640, 420);
            this.MinimumSize = new Size(600, 400);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "Form1";
            this.Text = "Picture Viewer";
            ((ISupportInitialize)this.pictureBox1).EndInit();
            this.flowLayoutPanel1.ResumeLayout(false);
            this.flowLayoutPanel1.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
