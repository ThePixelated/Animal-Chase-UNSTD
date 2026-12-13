using TMPro;
using UnityEngine;

public class UIGameplay : MonoBehaviour
{
    [SerializeField] private GameplayManager m_gameplayManager;
    [SerializeField] private TextMeshProUGUI distanceTxt;
    [SerializeField] private TextMeshProUGUI collectibleTxt;

    public void RenderGameplayText()
    {
        distanceTxt.text = m_gameplayManager.Distance.ToString();
        collectibleTxt.text = m_gameplayManager.Collectible.ToString();
    }
}
