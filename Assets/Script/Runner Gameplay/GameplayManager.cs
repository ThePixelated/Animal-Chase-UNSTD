using TMPro;
using UnityEngine;

public class GameplayManager : MonoBehaviour
{
    //public int Distance { get { }; private set; } = 0;
    //public int Collectible { get; private set; }


    [SerializeField] private int distance;
    [SerializeField] private float disntanceMultiplier = 1f; // itung"an no context biar nambahnya cepet aja ketika gameplay, ga direct ke kalkulasi akhir

    [SerializeField] private float maxRewardAd = 3;

    [Header("Panels")]
    [SerializeField] private UIEndPanel m_UIEndPanel;
    [SerializeField] private UIGameplay m_UIGameplayPanel;

    [Header("UI")]
    [SerializeField] private GameObject parentGameplayVieweport;
    [SerializeField] private GameObject gameplayViewport;
    [SerializeField] private GameObject pauseViewport;
    [SerializeField] private GameObject endGameViewport;
    [SerializeField] private TextMeshProUGUI maxRewardAdTxt;
    [SerializeField] private TextMeshProUGUI itemUsageTxt; // fetch value dari PlayerData

    //[Header("Gameplay Section")]
    //[SerializeField] private TextMeshProUGUI distanceTxt;
    //[SerializeField] private TextMeshProUGUI collectibleTxt;

    private float _elapseTime;
    private const float _milesConvertionConstant = 1.2f; 
    private const float _mainCurrencyConvertionConstant = 1.1f;

    public int Distance { get { return distance; } private set { distance =  value; }  }
    public int Miles { get; private set; }
    public int Collectible { get; private set; }
    public int MainCurrency { get; private set; }

    private int _prevMiles = 0;
    private int _prevMainCurrency = 0;


    private void Start()
    {
        Distance = 0;
        Collectible = 0;
        _prevMiles = 0;
        _prevMainCurrency = 0;
        m_UIGameplayPanel.RenderGameplayText();
    }

    private void OnEnable()
    {
        GameManager.onGameStart += Initialization;
        GameManager.onGameEnd += EndShowcase;
    }

    private void OnDisable()
    {
        GameManager.onGameStart -= Initialization;
        GameManager.onGameEnd -= EndShowcase;
    }

    private void Initialization()
    {
        parentGameplayVieweport.SetActive(true);
        gameplayViewport.SetActive(true);
        pauseViewport.SetActive(false);
        endGameViewport.SetActive(false);
    }


    private void ContinueGamePanel()
    {
        endGameViewport.SetActive(false);
    }

    private void EndShowcase()
    {
        endGameViewport.SetActive(true);

        maxRewardAdTxt.text = $"Watch Ad for {maxRewardAd}x rewards"; 
        itemUsageTxt.text = $"Use your totem: {PlayerData.Data.ItemPlayer.Totem.ToString()}x";
        EndConvertionAndRendering();
    }

    private void EndConvertionAndRendering()
    {
        // cek dulu sama prev value, ada ga, kalo ada itung bedanya
        Miles = (int)(Distance * _milesConvertionConstant * 1 * 1); // Mileas = Distance * C * buff * item;
        MainCurrency = (int)(MainCurrency * _mainCurrencyConvertionConstant * 1 * 1); // MainCurrencty = COllectible * C * buff * item;

        PlayerData.SetInfoPlayer((PlayerData.Data.InfoPlayer.Miles - _prevMiles) + Miles, ref PlayerData.Data.InfoPlayer.Miles);
        PlayerData.SetInfoPlayer((PlayerData.Data.InfoPlayer.MainCurrency - _prevMainCurrency) + MainCurrency, ref PlayerData.Data.InfoPlayer.MainCurrency);
        //PlayerData.SetMainCurrency(MainCurrency);

        _prevMiles = Miles;
        _prevMainCurrency = MainCurrency;

        m_UIEndPanel.ShowPanel();
    }

    public void RewardAdButton() // nanti pas instantiate, cek dulu avaiblility ad, ada ga, kalo ada instantiate
    {
        m_UIEndPanel.RewardButton.interactable = false;

        int diffMiles = Miles;
        int diffMainCurrency = MainCurrency;

        Miles = (int)Mathf.Ceil(maxRewardAd * Miles);
        MainCurrency = (int)Mathf.Ceil(maxRewardAd * MainCurrency);

        PlayerData.SetInfoPlayer(Miles - (Miles - diffMiles), ref PlayerData.Data.InfoPlayer.MainCurrency);
        PlayerData.SetInfoPlayer(MainCurrency - (MainCurrency - diffMainCurrency), ref PlayerData.Data.InfoPlayer.MainCurrency);

        _prevMiles = Miles;
        _prevMainCurrency = MainCurrency;

        m_UIEndPanel.ShowPanel(diffMiles, diffMainCurrency, false);
    }

    public void TotemUsageButton()
    {
        int manyTotem = PlayerData.Data.ItemPlayer.Totem;
        if (manyTotem > 0)
        {
            ContinueGamePanel();
            // activate player immunity
            // wowo we wok de tok antek" aseng
            manyTotem--;
            PlayerData.SetItemPlayer(manyTotem, ref PlayerData.Data.ItemPlayer.Totem);
            GameManager.ContinueGame();
        }
    }

    private void Update()
    {
        if (GameManager.CurrentGameState == GameState.PLAYING)
        {
            _elapseTime += Time.deltaTime;
            Distance = Mathf.RoundToInt(_elapseTime * disntanceMultiplier);
            Collectible = Mathf.RoundToInt(_elapseTime * disntanceMultiplier);

            m_UIGameplayPanel.RenderGameplayText();
        }
    }
}
