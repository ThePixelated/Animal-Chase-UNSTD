using UnityEngine;

public class GameplayManager : MonoBehaviour
{
    public int Distance { get; private set; }
    public int Collectible { get; private set; }


    [SerializeField] private float distancePoint = 1f;

    [Header("UI")]
    [SerializeField] private GameObject parentGameplayVieweport;
    [SerializeField] private GameObject gameplayViewport;
    [SerializeField] private GameObject pauseViewport;
    [SerializeField] private GameObject endGameViewport;

    private float _elapseTime;

    private void OnEnable()
    {
        GameManager.onGameStart += Initialization;
        GameManager.onGameStart += CalculateConvertion;
    }

    private void OnDisable()
    {
        GameManager.onGameStart -= Initialization;
        GameManager.onGameStart -= CalculateConvertion;
    }

    private void Initialization()
    {
        gameplayViewport.SetActive(true);
        pauseViewport.SetActive(false);
        endGameViewport.SetActive(false);
    }

    private void CalculateConvertion()
    {

    }

    private void Update()
    {
        if (GameManager.CurrentGameState == GameState.PLAYING)
            return;
        
        _elapseTime = distancePoint * Time.time;
        Distance = (int)_elapseTime;
    }
}
