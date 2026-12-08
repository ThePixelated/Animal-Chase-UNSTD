using TMPro;
using UnityEngine;

public class GameplayManager : MonoBehaviour
{
    public int Distance { get; private set; } = 0;
    public int Collectible { get; private set; }


    [SerializeField] private float distancePoint = 1f;

    [Header("UI")]
    [SerializeField] private GameObject parentGameplayVieweport;
    [SerializeField] private GameObject gameplayViewport;
    [SerializeField] private GameObject pauseViewport;
    [SerializeField] private GameObject endGameViewport;

    [Header("Gameplay Section")]
    [SerializeField] private TextMeshProUGUI distanceTxt;
    [SerializeField] private TextMeshProUGUI collectibleTxt;

    [Header("End Game Section")]
    [SerializeField] private TextMeshProUGUI distanceEndTxt;
    [SerializeField] private TextMeshProUGUI collectibleEndTxt;

    private float _elapseTime;

    private void OnEnable()
    {
        GameManager.onGameStart += Initialization;
        GameManager.onGameStart += CalculateConvertion;
        GameManager.onGameEnd += EndShowcase;
    }

    private void OnDisable()
    {
        GameManager.onGameStart -= Initialization;
        GameManager.onGameStart -= CalculateConvertion;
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
        distanceEndTxt.text = Distance.ToString();
        //collectibleEndTxt.text = ;
    }

    private void CalculateConvertion()
    {

    }

    private void Update()
    {
        if (GameManager.CurrentGameState == GameState.PLAYING)
        {
            _elapseTime = distancePoint * Time.time;
            Distance = (int)_elapseTime;

            distanceTxt.text = Distance.ToString();
        }
    }
}
