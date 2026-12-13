using TMPro;
using UnityEngine;

public class GameplayManager : MonoBehaviour
{
    //public int Distance { get { }; private set; } = 0;
    //public int Collectible { get; private set; }


    [SerializeField] private int distance;
    [SerializeField] private float disntanceMultiplier = 1f;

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


    private void Start()
    {
        Distance = 0;
        Collectible = 0;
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
        gameplayViewport.SetActive(true);
        pauseViewport.SetActive(false);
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
        Miles = (int)(Distance * _milesConvertionConstant * 1 * 1); // Mileas = Distance * C * buff * item;
        MainCurrency = (int)(MainCurrency * _mainCurrencyConvertionConstant * 1 * 1); // MainCurrencty = COllectible * C * buff * item;

        PlayerData.SetMiles(Miles);
        PlayerData.SetMainCurrency(MainCurrency);

        m_UIEndPanel.ShowPanel();
    }

    public void RewardAdButton()
    {
        int diffMiles = Miles;
        int diffMainCurrency = MainCurrency;

        Miles *= (int)Mathf.Ceil(maxRewardAd);
        MainCurrency *= (int)Mathf.Ceil(maxRewardAd);

        PlayerData.SetMiles(Miles - diffMiles);
        PlayerData.SetMainCurrency(MainCurrency - diffMainCurrency);

        m_UIEndPanel.ShowPanel();
    }

    private void Update()
    {
        if (GameManager.CurrentGameState == GameState.PLAYING)
        {
            _elapseTime += Time.deltaTime;
            Distance = Mathf.RoundToInt(_elapseTime * disntanceMultiplier);

            m_UIGameplayPanel.RenderGameplayText();
        }
    }
}
