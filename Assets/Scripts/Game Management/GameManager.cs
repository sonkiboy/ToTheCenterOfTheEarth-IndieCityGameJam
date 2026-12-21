using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    public static GameManager Instance;

    public OptionsSettings GameOptions;
    public InputManager InputManager;
    public PeristentSoundPlayer SoundManager;
    public PaletteManager PaletteManager;
    public BossManager BossManager;
    public OverlayUI Overlay;
    public GameOver GameOver;
    public PopUpManager PopUpManager;
    public PowerUpManager PowerManager;
    public Camera LowResCamera;
    public Camera MainCamera;

    //public ArcadeLightManager ArcadeLEDs;




    public bool DEBUGMASTERTOGGLE = false;

    // GUN MANAGMENET
    [SerializeField] private GunSettings gun;
    public GunSettings CurrentGun
    {
        get { return gun; }
        set
        {
            gun = value;
            if (OnGunChanged != null)
            {
                OnGunChanged.Invoke(this, value);
            }

        }
    }
    public EventHandler<GunSettings> OnGunChanged;

    public GameObject CenterScreen;

    // ------------ SCENE REFS ------------

    // NEED TO REFRENCE IN EVERY SCENE
    public PlayerController Player;

    // ONLY REFRENCED IN DEFAULT GAMES
    [HideInInspector] public PlatformBehavior Platform;
    [HideInInspector] public Transform ScoreAnchor;
    [HideInInspector] public StatTracker StatTracker;
    [HideInInspector] public HealthTracker HealthTracker;

    [HideInInspector] public BlockGenerator BlockGenerator;

    // ------------ DEPTH LEVEL ------------

    // tracks the level the player is on, USE "CurrentDepth" INSTEAD TO ACCESS
    [SerializeField] private int level = 0;
    public bool IsGameOver = false;

    // used to refrence the depth the player is on
    public int CurrentDepth
    {
        get { return level; }
        set
        {
            // save the passed in value to "level"
            level = value;

            if (OnDepthChanged != null)
            {
                OnDepthChanged.Invoke(this, level);
            }

            // set the UI Level counter to the current Level
            StatTracker.SetLevelScore(level);

            //if(level%100 == 0 && level > 10)
            //{
            //    BossManager.StartBossFight(BossManager.Bosses.InsectQueen);
            //}

        }
    }

    public int ActuallDepth = 0;

    public EventHandler<int> OnDepthChanged;


    // ------------ TREASURE ------------

    // tracks the current treasure collected by the player 
    [SerializeField] private int treasure = 0;
    public int CurrentTreasure
    {
        get { return treasure; }
        set
        {
            if (CurrentState != GameStates.MainMenu)
            {
                // save the value to _treasure
                treasure = value;

                // set the Treasure UI counter to the current score
                if (StatTracker != null)
                {
                    StatTracker.SetTreasureScore(treasure);
                    

                    if (treasure >= nextGemHeal && treasure > 0)
                    {
                        if (CurrentHealth < 3) CurrentHealth++;
                        previousGemHeal = nextGemHeal;
                        nextGemHeal = Mathf.RoundToInt(Mathf.Pow((float)GemHealRate, 1 + (float)gemHealCount * GemHealIncreaseRate));
                        gemHealCount++;
                        //StatTracker.SetGemHealScore(nextGemHeal);

                        PopUpManager.DisplayGemHeal(Player.transform.position);
                    }
                    StatTracker.SetGemHealBar((float)(treasure - previousGemHeal) / (float)(nextGemHeal - previousGemHeal));
                }
            }
        }
    }

    // ------------ HEALTH ------------

    public bool IsInvinible = false;

    // current health of the player
    [SerializeField] private int health = 3;
    public int CurrentHealth
    {
        get { return health; }
        set
        {
            if (IsInvinible == false)
            {


                // if the game isn't already over, we can change the health of the player
                if (!IsGameOver)
                {
                    // if the health is decreasing (player took damage) then give them invincibility
                    if (health > value)
                    {
                        StartCoroutine(Player.Invincibility(Player.InvincibilityDurration));
                        if (OnPlayerDamaged != null)
                        {
                            OnPlayerDamaged.Invoke(this, value);
                        }
                    }

                    // save the value to _health
                    health = value;

                    // if health is 0 or below, call for a game over
                    if (health <= 0)
                    {
                        EndGame();
                    }




                    // set the health UI to the current health
                    if (HealthTracker != null)
                    {
                        HealthTracker.SetHealthUi(health);
                    }
                }
            }
        }
    }

    public int GemHealRate = 15000;
    private int previousGemHeal = 0;
    private int nextGemHeal = 0;
    private int gemHealCount = 0;
    public float GemHealIncreaseRate = .2f;

    public EventHandler<int> OnPlayerDamaged;

    // ------------ HATS ------------ 

    public HatSerializedObj[] Hats;

    [SerializeField] private HatSerializedObj _hat;
    [HideInInspector] public int hatIndex = 0;
    public HatSerializedObj CurrentHat
    {
        get { return _hat; }
        set
        {
            _hat = value;

            if (HatChanged != null)
            {
                Debug.Log($"DEBUG HIt Settomg new hat to: {_hat}");

                HatChanged.Invoke(this, _hat);
            }

        }
    }
    public event EventHandler<HatSerializedObj> HatChanged;

    // ------------ GAME STATE ------------ 

    public enum GameStates
    {
        MainMenu,
        RegularGame,
        GameOver,
        Boss

    }

    [SerializeField] private GameStates _state;
    public GameStates CurrentState
    {
        get { return _state; }
        set
        {
            if (_state != value)
            {
                _state = value;

                switch (_state)
                {
                    case GameStates.MainMenu:
                        GameManager.Instance.SoundManager.PlayNonDiageticSound("MainThemeStop");
                        GameManager.Instance.SoundManager.PlayNonDiageticSound("BossThemeStop");


                        break;

                    case GameStates.RegularGame:
                        GameManager.Instance.SoundManager.PlayNonDiageticSound("BossThemeStop");
                        break;

                    case GameStates.GameOver:
                        EndGame();
                        break;

                    case GameStates.Boss:
                        GameManager.Instance.SoundManager.PlayNonDiageticSound(GameManager.Instance.BlockGenerator.Layers[GameManager.Instance.BlockGenerator.CurrentLayerIndex].ThemeMusic + "Stop");
                        GameManager.Instance.SoundManager.PlayNonDiageticSound("BossThemeStart");
                        break;
                }


                if (StateChanged != null)
                {
                    StateChanged.Invoke(this, _state);
                }
            }
        }
    }

    public event EventHandler<GameStates> StateChanged;

    private void Awake()
    {
        // if there isn't a game manager already saved as the Instance, save this as the Gamemanager of the session
        if (GameManager.Instance == null)
        {
            GameManager.Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }

        // if there already is a game manager found, then this is a duplicate that needs to be destroyed
        else
        {
            Debug.Log("Previous GameManager found, deleting scene duplicate");
            Destroy(this.gameObject);

            return;
        }

        SceneManager.activeSceneChanged += OnSceneChanged;
        
    }



    void Start()
    {
        OnSceneChanged(SceneManager.GetActiveScene(), SceneManager.GetActiveScene());


        //// TO DO: make this change based on the starting Game State

        //switch(CurrentState)
        //{
        //    case GameStates.RegularGame:
        //        //GameManager.Instance.SoundManager.PlayNonDiageticSound("MainThemeStart");

        //        OnSceneChanged(SceneManager.GetActiveScene(), SceneManager.GetActiveScene());
        //        break;

        //    case GameStates.Menu:

        //        OnSceneChanged(SceneManager.GetActiveScene(), SceneManager.GetActiveScene());
        //        break;
        //}

    }

    // Update is called once per frame
    void Update()
    {

    }

    // Starts the GameOver sequence 
    private void EndGame()
    {
        CurrentState = GameStates.GameOver;


        // set the Game State to Game Over
        IsGameOver = true;

        // stop the main game music
        GameManager.Instance.SoundManager.PlayNonDiageticSound("MainThemeStop");
        GameManager.Instance.SoundManager.PlayNonDiageticSound("JungleThemeStop");


        GameManager.Instance.SoundManager.PlayNonDiageticSound("BossThemeStop");


        GameOver.StartGameOver(CurrentTreasure);

        Player.CurrentState = PlayerController.PlayerState.Dead;

        ////ArcadeLEDs.SetCabinetLights(ArcadeLightManager.LightModes.off, 0);


    }

    public void OnSceneChanged(Scene Current, Scene Next)
    {
        StopAllCoroutines();
        LowResCamera = GameObject.Find("LowResCamera").GetComponent<Camera>();
        MainCamera = GameObject.Find("Main Camera").GetComponent<Camera>();
        switch (Next.name)
        {
            case ("RegularGame"):
                CurrentState = GameStates.RegularGame;

                Player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();

                Platform = GameObject.FindGameObjectWithTag("Platform").GetComponent<PlatformBehavior>();
                StatTracker = GameObject.FindAnyObjectByType<StatTracker>();
                HealthTracker = GameObject.FindAnyObjectByType<HealthTracker>();
                BlockGenerator = GameObject.FindAnyObjectByType<BlockGenerator>();

                //ScoreAnchor = StatTracker.gameObject.transform.Find("ScoreAnchor");
                ScoreAnchor = Platform.transform.Find("CameraFocus");
                Overlay = GameObject.FindAnyObjectByType<OverlayUI>();

                BossManager = GameObject.Find("Cavern").GetComponent<BossManager>();

                CurrentTreasure = 0;
                CurrentDepth = 0;
                ActuallDepth = 0;
                IsGameOver = false;
                CurrentHealth = 3;


                StatTracker.SetGemHealScore(nextGemHeal);
                previousGemHeal = 0;
                nextGemHeal = GemHealRate/2;
                gemHealCount = 0;
                StartNormalGame();

                break;

            case ("TestScene"):
                Player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();

                Platform = GameObject.FindGameObjectWithTag("Platform").GetComponent<PlatformBehavior>();
                StatTracker = GameObject.FindAnyObjectByType<StatTracker>();
                HealthTracker = GameObject.FindAnyObjectByType<HealthTracker>();
                BlockGenerator = GameObject.FindAnyObjectByType<BlockGenerator>();


                ScoreAnchor = StatTracker.gameObject.transform.Find("ScoreAnchor");
                Overlay = GameObject.FindAnyObjectByType<OverlayUI>();
                break;

            case ("MainMenu"):
                CurrentState = GameStates.MainMenu;
                GameManager.Instance.SoundManager.PlayNonDiageticSound("EndThemeStart");
                Player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
                ScoreAnchor = Player.transform;
                ScoreAnchor = Player.transform;


                nextGemHeal = GemHealRate;
                gemHealCount = 0;


                break;

            default:

                CurrentState = GameStates.RegularGame;
                Player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
                ScoreAnchor = Player.transform;
                ScoreAnchor = Player.transform;

                break;





        }
    }

    public void StartBossFight(GameObject boss)
    {
        CurrentState = GameStates.Boss;


    }

    public void StartNormalGame()
    {
        CurrentState = GameStates.RegularGame;


        StartCoroutine(StartGameSequence());

    }

    IEnumerator StartGameSequence()
    {
        yield return null;
        Player.enabled = false;



        Overlay.StartCountdown();
        yield return new WaitForSeconds(3);
        Player.enabled = true;

        Platform.StartDrilling();


        yield return new WaitForSeconds(3);
        Debug.Log($"Setting title to {BlockGenerator.Layers[BlockGenerator.CurrentLayerIndex].Name}");
        StatTracker.DisplayTitleCard(BlockGenerator.Layers[BlockGenerator.CurrentLayerIndex].Name);

    }
}
