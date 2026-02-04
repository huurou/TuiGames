using Terminal.Gui;
using Attribute = Terminal.Gui.Attribute;

Application.Init();

var menu = new MenuBar([
    new MenuBarItem("_Game", [
        new MenuItem("_Snake", "", () => StartSnakeGame()),
        new MenuItem("_Quit", "", () => Application.RequestStop())
    ])
]);

var statusBar = new StatusBar([
    new StatusItem(Key.Q | Key.CtrlMask, "~Ctrl+Q~ Quit", () => Application.RequestStop())
]);

var window = new Window("TUI Games") {
    X = 0,
    Y = 1,
    Width = Dim.Fill(),
    Height = Dim.Fill() - 1
};

var label = new Label("Welcome to TUI Games!\n\nPress Game menu to start.") {
    X = Pos.Center(),
    Y = Pos.Center(),
    TextAlignment = TextAlignment.Centered
};

window.Add(label);

Application.Top.Add(menu, window, statusBar);
Application.Run();
Application.Shutdown();

void StartSnakeGame()
{
    var gameWindow = new Window("Snake Game - Arrow keys to move, Q to quit") {
        X = 0,
        Y = 0,
        Width = Dim.Fill(),
        Height = Dim.Fill()
    };

    var gameView = new SnakeGameView() {
        X = 0,
        Y = 0,
        Width = Dim.Fill(),
        Height = Dim.Fill()
    };

    gameWindow.Add(gameView);
    Application.Run(gameWindow);
}

class SnakeGameView : View
{
    private List<(int x, int y)> snake = [(10, 10)];
    private (int x, int y) food = (15, 10);
    private (int dx, int dy) direction = (1, 0);
    private bool gameOver = false;
    private int score = 0;
    private System.Timers.Timer? timer;

    public SnakeGameView()
    {
        CanFocus = true;
    }

    public override void OnDrawContent(Rect contentArea)
    {
        base.OnDrawContent(contentArea);
        
        Driver.SetAttribute(new Attribute(Color.White, Color.Black));
        
        // Draw border
        for (int x = 0; x < contentArea.Width; x++)
        {
            AddRune(x, 0, '─');
            AddRune(x, contentArea.Height - 1, '─');
        }
        for (int y = 0; y < contentArea.Height; y++)
        {
            AddRune(0, y, '│');
            AddRune(contentArea.Width - 1, y, '│');
        }
        AddRune(0, 0, '┌');
        AddRune(contentArea.Width - 1, 0, '┐');
        AddRune(0, contentArea.Height - 1, '└');
        AddRune(contentArea.Width - 1, contentArea.Height - 1, '┘');

        // Draw snake
        Driver.SetAttribute(new Attribute(Color.Green, Color.Black));
        foreach (var (x, y) in snake)
        {
            if (x > 0 && x < contentArea.Width - 1 && y > 0 && y < contentArea.Height - 1)
                AddRune(x, y, '█');
        }

        // Draw food
        Driver.SetAttribute(new Attribute(Color.Red, Color.Black));
        if (food.x > 0 && food.x < contentArea.Width - 1 && food.y > 0 && food.y < contentArea.Height - 1)
            AddRune(food.x, food.y, '●');

        // Draw score
        Driver.SetAttribute(new Attribute(Color.White, Color.Black));
        var scoreText = $" Score: {score} ";
        Move(2, 0);
        Driver.AddStr(scoreText);

        if (gameOver)
        {
            Driver.SetAttribute(new Attribute(Color.White, Color.Red));
            var msg = " GAME OVER - Press R to restart ";
            Move((contentArea.Width - msg.Length) / 2, contentArea.Height / 2);
            Driver.AddStr(msg);
        }
    }

    public override bool OnEnter(View view)
    {
        StartGame();
        return base.OnEnter(view);
    }

    private void StartGame()
    {
        snake = [(10, 10)];
        direction = (1, 0);
        score = 0;
        gameOver = false;
        SpawnFood();
        
        timer?.Stop();
        timer = new System.Timers.Timer(150);
        timer.Elapsed += (s, e) => {
            if (!gameOver)
            {
                Application.MainLoop.Invoke(() => {
                    Update();
                    SetNeedsDisplay();
                });
            }
        };
        timer.Start();
    }

    private void SpawnFood()
    {
        var rand = new Random();
        var bounds = Bounds;
        do
        {
            food = (rand.Next(2, bounds.Width - 2), rand.Next(2, bounds.Height - 2));
        } while (snake.Contains(food));
    }

    private void Update()
    {
        var head = snake[0];
        var newHead = (head.x + direction.dx, head.y + direction.dy);
        
        var bounds = Bounds;
        if (newHead.Item1 <= 0 || newHead.Item1 >= bounds.Width - 1 ||
            newHead.Item2 <= 0 || newHead.Item2 >= bounds.Height - 1 ||
            snake.Contains(newHead))
        {
            gameOver = true;
            timer?.Stop();
            return;
        }

        snake.Insert(0, newHead);

        if (newHead == food)
        {
            score += 10;
            SpawnFood();
        }
        else
        {
            snake.RemoveAt(snake.Count - 1);
        }
    }

    public override bool ProcessKey(KeyEvent keyEvent)
    {
        switch (keyEvent.Key)
        {
            case Key.CursorUp when direction != (0, 1):
                direction = (0, -1);
                return true;
            case Key.CursorDown when direction != (0, -1):
                direction = (0, 1);
                return true;
            case Key.CursorLeft when direction != (1, 0):
                direction = (-1, 0);
                return true;
            case Key.CursorRight when direction != (-1, 0):
                direction = (1, 0);
                return true;
            case Key.r:
            case Key.R:
                StartGame();
                return true;
            case Key.q:
            case Key.Q:
                timer?.Stop();
                Application.RequestStop();
                return true;
        }
        return base.ProcessKey(keyEvent);
    }
}
