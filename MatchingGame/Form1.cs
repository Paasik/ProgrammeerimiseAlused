namespace MatchingGame;

public partial class Form1 : Form
{
    private const int BoardSize = 4;
    private const int PairCount = BoardSize * BoardSize / 2;

    private static readonly string[] Symbols = ["●", "■", "▲", "◆", "★", "♥", "☀", "☾"];
    private static readonly Color HiddenColor = Color.FromArgb(43, 62, 89);
    private static readonly Color RevealedColor = Color.FromArgb(221, 231, 248);
    private static readonly Color MatchedColor = Color.FromArgb(188, 232, 209);

    private readonly List<Button> cards = [];
    private readonly System.Windows.Forms.Timer hideTimer;
    private readonly Label status = new() { AutoSize = true, Anchor = AnchorStyles.Left };
    private Button? firstCard;
    private Button? secondCard;
    private int matchedPairs;

    public Form1()
    {
        InitializeComponent();
        hideTimer = new System.Windows.Forms.Timer(components!) { Interval = 750 };
        hideTimer.Tick += HideUnmatchedCards;
        CreateBoard();
        StartGame();
    }

    private void CreateBoard()
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2,
            Padding = new Padding(12)
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(layout);

        var restart = new Button { Text = "Uus mäng", AutoSize = true };
        restart.Click += (_, _) => StartGame();
        layout.Controls.Add(status, 0, 0);
        layout.Controls.Add(restart, 1, 0);

        var board = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = BoardSize,
            RowCount = BoardSize,
            Margin = new Padding(0, 8, 0, 0),
            GrowStyle = TableLayoutPanelGrowStyle.FixedSize
        };
        layout.Controls.Add(board, 0, 1);
        layout.SetColumnSpan(board, 2);

        for (int i = 0; i < BoardSize; i++)
        {
            board.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / BoardSize));
            board.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / BoardSize));
        }

        for (int i = 0; i < BoardSize * BoardSize; i++)
        {
            var card = new Button
            {
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.FromArgb(22, 38, 62),
                UseVisualStyleBackColor = false
            };
            card.FlatAppearance.BorderSize = 0;
            card.Click += CardClicked;
            cards.Add(card);
            board.Controls.Add(card, i % BoardSize, i / BoardSize);
        }
    }

    private void StartGame()
    {
        hideTimer.Stop();
        firstCard = null;
        secondCard = null;
        matchedPairs = 0;

        string[] shuffled = [.. Symbols, .. Symbols];
        Random.Shared.Shuffle(shuffled);
        for (int i = 0; i < cards.Count; i++)
        {
            cards[i].Tag = shuffled[i];
            HideCard(cards[i]);
        }

        UpdateStatus();
    }

    private void CardClicked(object? sender, EventArgs e)
    {
        if (sender is not Button card || secondCard is not null || card.Text.Length != 0)
        {
            return;
        }

        card.Text = (string)card.Tag!;
        card.BackColor = RevealedColor;
        if (firstCard is null)
        {
            firstCard = card;
            return;
        }

        if (firstCard.Text == card.Text)
        {
            firstCard.BackColor = MatchedColor;
            card.BackColor = MatchedColor;
            firstCard = null;
            matchedPairs++;
            UpdateStatus();
            return;
        }

        secondCard = card;
        hideTimer.Start();
    }

    private void HideUnmatchedCards(object? sender, EventArgs e)
    {
        hideTimer.Stop();
        HideCard(firstCard!);
        HideCard(secondCard!);
        firstCard = null;
        secondCard = null;
    }

    private static void HideCard(Button card)
    {
        card.Text = string.Empty;
        card.BackColor = HiddenColor;
    }

    private void UpdateStatus()
    {
        status.Text = matchedPairs == PairCount
            ? "Võitsid! Kõik 8 paari on leitud."
            : $"Leitud paarid: {matchedPairs} / {PairCount}";
    }
}
