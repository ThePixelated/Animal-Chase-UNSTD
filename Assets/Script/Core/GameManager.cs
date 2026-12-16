using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameState CurrentGameState { get; private set; } = GameState.MAINMENU;
    public static LevelMap CurrentLevelMap { get; private set; } = LevelMap.PLAIN;
    public static Action onGameStart;
    public static Action onGameContinue;
    public static Action onGameEnd;
    //public static void GameStart() => onGameStart?.Invoke();

    public static void EndGame()
    {
        onGameEnd?.Invoke();
        SetGameState(GameState.ENDGAME);
    }

    public static void StartGame()
    {
        onGameStart?.Invoke();
        SetGameState(GameState.PLAYING);
    }

    public static void ContinueGame()
    {
        onGameContinue?.Invoke();
        SetGameState(GameState.PLAYING);
    }

    //public void PauseState() { CurrentGameState = GameState.PAUSE; } // For button purposes
    //public void PlayState() { StartGame(); } // For button purposes
    public static void SetGameState(GameState targetState) { CurrentGameState = targetState; }

    public void GoToScene(string targetScene) => SceneManager.LoadScene(targetScene);
    public void QuitApp() => Application.Quit();

    private void Update()
    {
        Playtime.UpdatePlaytime();
    }
}

public enum GameState
{
    MAINMENU,
    PLAYING,
    ENDGAME,
    PAUSE
}

public enum LevelMap
{
    PLAIN,
    MUSHROOM
}