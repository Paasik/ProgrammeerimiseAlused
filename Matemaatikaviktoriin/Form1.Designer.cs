#nullable enable

namespace Matemaatikaviktoriin;

partial class Form1
{
    private System.ComponentModel.IContainer? components;
    private Label timeLabel = null!;
    private Label additionLabel = null!;
    private TextBox sumBox = null!;
    private Label subtractionLabel = null!;
    private TextBox differenceBox = null!;
    private Label multiplicationLabel = null!;
    private TextBox productBox = null!;
    private Label divisionLabel = null!;
    private TextBox quotientBox = null!;
    private Label statusLabel = null!;
    private Button startButton = null!;
    private System.Windows.Forms.Timer quizTimer = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            components?.Dispose();

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        timeLabel = new Label();
        additionLabel = new Label();
        sumBox = new TextBox();
        subtractionLabel = new Label();
        differenceBox = new TextBox();
        multiplicationLabel = new Label();
        productBox = new TextBox();
        divisionLabel = new Label();
        quotientBox = new TextBox();
        statusLabel = new Label();
        startButton = new Button();
        quizTimer = new System.Windows.Forms.Timer(components);
        SuspendLayout();

        timeLabel.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        timeLabel.Location = new Point(32, 24);
        timeLabel.Size = new Size(348, 36);
        timeLabel.Text = "Aega jäänud: 30 s";

        additionLabel.Location = new Point(32, 76);
        additionLabel.Size = new Size(200, 30);
        additionLabel.Text = "? + ? =";
        additionLabel.TextAlign = ContentAlignment.MiddleRight;
        sumBox.AccessibleName = "Liitmise vastus";
        sumBox.Enabled = false;
        sumBox.Location = new Point(246, 76);
        sumBox.MaxLength = 3;
        sumBox.Size = new Size(134, 30);
        sumBox.TabIndex = 1;
        sumBox.TextAlign = HorizontalAlignment.Right;

        subtractionLabel.Location = new Point(32, 123);
        subtractionLabel.Size = new Size(200, 30);
        subtractionLabel.Text = "? − ? =";
        subtractionLabel.TextAlign = ContentAlignment.MiddleRight;
        differenceBox.AccessibleName = "Lahutamise vastus";
        differenceBox.Enabled = false;
        differenceBox.Location = new Point(246, 123);
        differenceBox.MaxLength = 3;
        differenceBox.Size = new Size(134, 30);
        differenceBox.TabIndex = 2;
        differenceBox.TextAlign = HorizontalAlignment.Right;

        multiplicationLabel.Location = new Point(32, 170);
        multiplicationLabel.Size = new Size(200, 30);
        multiplicationLabel.Text = "? × ? =";
        multiplicationLabel.TextAlign = ContentAlignment.MiddleRight;
        productBox.AccessibleName = "Korrutamise vastus";
        productBox.Enabled = false;
        productBox.Location = new Point(246, 170);
        productBox.MaxLength = 3;
        productBox.Size = new Size(134, 30);
        productBox.TabIndex = 3;
        productBox.TextAlign = HorizontalAlignment.Right;

        divisionLabel.Location = new Point(32, 217);
        divisionLabel.Size = new Size(200, 30);
        divisionLabel.Text = "? ÷ ? =";
        divisionLabel.TextAlign = ContentAlignment.MiddleRight;
        quotientBox.AccessibleName = "Jagamise vastus";
        quotientBox.Enabled = false;
        quotientBox.Location = new Point(246, 217);
        quotientBox.MaxLength = 3;
        quotientBox.Size = new Size(134, 30);
        quotientBox.TabIndex = 4;
        quotientBox.TextAlign = HorizontalAlignment.Right;

        statusLabel.Location = new Point(32, 271);
        statusLabel.Size = new Size(348, 51);
        statusLabel.Text = "Nelja ülesande lahendamiseks on 30 sekundit.";

        startButton.Location = new Point(32, 331);
        startButton.Size = new Size(348, 40);
        startButton.TabIndex = 0;
        startButton.Text = "Alusta viktoriini";
        startButton.UseVisualStyleBackColor = true;
        quizTimer.Interval = 100;

        AutoScaleDimensions = new SizeF(8F, 21F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(412, 393);
        Font = new Font("Segoe UI", 11F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Matemaatikaviktoriin";
        Controls.Add(timeLabel);
        Controls.Add(additionLabel);
        Controls.Add(sumBox);
        Controls.Add(subtractionLabel);
        Controls.Add(differenceBox);
        Controls.Add(multiplicationLabel);
        Controls.Add(productBox);
        Controls.Add(divisionLabel);
        Controls.Add(quotientBox);
        Controls.Add(statusLabel);
        Controls.Add(startButton);
        ResumeLayout(false);
        PerformLayout();
    }
}
