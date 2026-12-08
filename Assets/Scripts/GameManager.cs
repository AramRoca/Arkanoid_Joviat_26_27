using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public const string MenuSceneName = "MainMenu";
    public const string GameSceneName = "GameScene";

    private enum State { WaitingLaunch, Playing, LevelComplete, GameOver }

    public static GameManager Instance { get; private set; }

    [Header("Escena")]
    public GameObject ball;
    public Player player;
    public BrickManager brickManager;

    [Header("Marcador")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI numLifesText;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI infoText;
    public GameObject messageLabel;

    [Header("Panells")]
    public GameObject panelWin;
    public TextMeshProUGUI winText;
    public GameObject panelLose;
    public TextMeshProUGUI loseText;

    private State state;
    private int remainingBricks;
    private Vector3 ballSpawnPosition;
    private Ball mainBall;
    private PowerUpController powerUps;

    private static bool ConfirmPressed =>
        Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return);

    private bool IsEnded => state == State.LevelComplete || state == State.GameOver;

    #region Cicle de vida

    private void Awake()
    {
        Instance = this;

        // Permet provar l'escena de joc directament des de l'editor.
        if (!GameSession.IsRunning) GameSession.StartNewGame();

        mainBall = ball.GetComponent<Ball>();
        ballSpawnPosition = ball.transform.position;

        // Nota: no s'usa ?? / ??= amb objectes d'Unity, perquè saltaria la comprovació de null d'Unity.
        if (player == null) player = FindFirstObjectByType<Player>();

        powerUps = GetComponent<PowerUpController>();
        if (powerUps == null) powerUps = gameObject.AddComponent<PowerUpController>();
        powerUps.Init(player, brickManager);

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        gameObject.AddComponent<DebugCheats>();
#endif
    }

    private void Start()
    {
        panelWin.SetActive(false);
        panelLose.SetActive(false);

        remainingBricks = brickManager.BuildLevel(GameSession.Level);
        PrepareLaunch();
        UpdateHud();
    }

    private void Update()
    {
        if (ConfirmPressed) HandleConfirm();

        if (infoText != null) infoText.text = BuildInfoText();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    #endregion

    #region Entrada

    private void HandleConfirm()
    {
        switch (state)
        {
            case State.WaitingLaunch: LaunchBall(); break;
            case State.LevelComplete: NextLevel(); break;
            case State.GameOver: GoToMenu(); break;
        }
    }

    #endregion

    #region Pilota

    private void PrepareLaunch()
    {
        state = State.WaitingLaunch;
        mainBall.PlaceAt(ballSpawnPosition);
        ShowMessage($"Nivell {GameSession.Level}\nPrem Espai per començar");
    }

    private void LaunchBall()
    {
        state = State.Playing;
        ShowMessage(null);
        mainBall.Launch(mainBall.RandomLaunchDirection());
        AudioManager.Play(Sfx.Launch);
    }

    /// <summary>Una pilota ha entrat a la DeathZone. Només es perd vida si era l'última.</summary>
    public void OnBallLost(Ball lostBall)
    {
        if (Ball.Active.Count > 1)
        {
            RemoveExtraBall(lostBall);
            return;
        }

        mainBall = lostBall;
        mainBall.Stop();

        if (state == State.Playing) LoseLife();
    }

    private void RemoveExtraBall(Ball lostBall)
    {
        // La treu de Ball.Active immediatament.
        lostBall.gameObject.SetActive(false);

        // Si la pilota principal cau, una de les altres passa a ser la principal.
        if (lostBall == mainBall) mainBall = Ball.Active[0];

        Destroy(lostBall.gameObject);
    }

    private void LoseLife()
    {
        GameSession.LoseLife();
        powerUps.ClearAll();
        UpdateHud();

        if (GameSession.Lives <= 0)
        {
            GameOver();
            return;
        }

        AudioManager.Play(Sfx.LifeLost);
        PrepareLaunch();
    }

    #endregion

    #region Bricks, power-ups i puntuació

    public void OnBrickDamaged(Brick brick) => AddScore(ScoreRules.ImpactPoints);

    public void OnBrickDestroyed(Brick brick)
    {
        if (IsEnded) return;

        AddScore(ScoreRules.BrickDestroyed(brick.Resistance, GameSession.Level));
        remainingBricks--;

        if (remainingBricks > 0)
        {
            Sprite sprite = brick.GetComponent<SpriteRenderer>().sprite;
            powerUps.TryDrop(brick.transform.position, sprite);
        }
        else
        {
            LevelComplete();
        }
    }

    public void OnPowerUpCollected(PowerUpType type)
    {
        // També es poden recollir mentre la pilota espera per sortir, però no amb el panell obert.
        if (IsEnded) return;

        AddScore(ScoreRules.PowerUpPoints);
        AudioManager.Play(type == PowerUpType.ExtraLife ? Sfx.ExtraLife : Sfx.PowerUp);
        powerUps.Apply(type);
    }

    public void AddLife()
    {
        GameSession.AddLife();
        UpdateHud();
    }

    private void AddScore(int points)
    {
        GameSession.AddScore(points);
        UpdateHud();
    }

    #endregion

    #region Final de nivell i de partida

    private void LevelComplete()
    {
        state = State.LevelComplete;

        int bonus = ScoreRules.LevelCleared(GameSession.Level);
        AddScore(bonus);

        StopGameplay();
        AudioManager.Play(Sfx.LevelComplete);

        winText.text = $"Nivell {GameSession.Level} superat!\nBonus +{bonus}\n<size=70%>Espai / botó per continuar</size>";
        panelWin.SetActive(true);
    }

    private void GameOver()
    {
        state = State.GameOver;

        StopGameplay();
        GameSession.EndGame();
        AudioManager.Play(Sfx.GameOver);

        string record = GameSession.NewRecord
            ? "<color=#FFD700>NOU RÈCORD!</color>"
            : $"Rècord: {GameSession.BestScore}";

        loseText.text = $"GAME OVER\nPuntuació: {GameSession.Score}\n{record}";
        panelLose.SetActive(true);
    }

    /// <summary>Atura pilotes, power-ups i efectes perquè res no canviï l'estat amb el panell obert.</summary>
    private void StopGameplay()
    {
        powerUps.ClearAll();
        PowerUp.DestroyAll();
        player.InputEnabled = false;
        ShowMessage(null);

        for (int i = Ball.Active.Count - 1; i >= 0; i--)
        {
            Ball b = Ball.Active[i];
            if (b == mainBall) b.Stop();
            else Destroy(b.gameObject);
        }

        mainBall.gameObject.SetActive(false);
    }

    // Botó "Next level" del panell de victòria
    public void NextLevel()
    {
        AudioManager.Play(Sfx.Click);
        GameSession.AdvanceLevel();
        SceneManager.LoadScene(GameSceneName);
    }

    public void GoToMenu()
    {
        AudioManager.Play(Sfx.Click);
        GameSession.EndGame();
        SceneManager.LoadScene(MenuSceneName);
    }

    #endregion

    #region HUD

    private void UpdateHud()
    {
        scoreText.text = $"Punts: {GameSession.Score}";
        numLifesText.text = $"Vides: {GameSession.Lives}";
        if (levelText != null) levelText.text = $"Nivell: {GameSession.Level}";
    }

    private string BuildInfoText()
    {
        int best = Mathf.Max(GameSession.BestScore, GameSession.Score);
        return $"Rècord: {best}\n{powerUps.DescribeActiveEffects()}";
    }

    private void ShowMessage(string message)
    {
        if (messageLabel == null) return;

        messageLabel.SetActive(!string.IsNullOrEmpty(message));

        TextMeshProUGUI text = messageLabel.GetComponent<TextMeshProUGUI>();
        if (text != null && message != null) text.text = message;
    }

    #endregion
}