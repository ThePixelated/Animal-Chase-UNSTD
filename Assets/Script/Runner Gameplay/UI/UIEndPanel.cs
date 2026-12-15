using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIEndPanel : MonoBehaviour
{

    [SerializeField] private GameplayManager m_gameplayManager;
    [SerializeField] private Button rewardButton;

    [Header("End Game Section")]
    [SerializeField] private TextMeshProUGUI distanceEndTxt;
    [SerializeField] private TextMeshProUGUI milesEndTxt;
    [SerializeField] private TextMeshProUGUI collectibleEndTxt;
    [SerializeField] private TextMeshProUGUI mainCurrencyEndTxt;

    [SerializeField] private float renderTextDur;

    public Button RewardButton { get {  return rewardButton; } set { rewardButton = value; } }

    IEnumerator CounterConversion(float startValueMiles = 0, float startValueMc = 0, bool isStartValZero = true) // ad reward dimulai dari value terakhir, jangan jadi 0
    {
        float elapsedTime = 0f;

        float duration = renderTextDur;
        float targetValue = m_gameplayManager.Miles;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.unscaledDeltaTime;

            // Normalize time from 0 to 1
            float t = Mathf.Clamp01(elapsedTime / duration);

            // Ease In-Out
            float easedT = Mathf.SmoothStep(0f, 1f, t);

            // Interpolate value
            int displayedValue = Mathf.RoundToInt(Mathf.Lerp((isStartValZero ? 0f : startValueMiles), targetValue, easedT));

            milesEndTxt.text = $"Miles {displayedValue.ToString()}";

            yield return null;
        }

        // Ensure final value is exact
        milesEndTxt.text = $"Miles {targetValue.ToString()}";


        elapsedTime = 0f;
        //duration = renderTextDur;
        targetValue = m_gameplayManager.MainCurrency;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.unscaledDeltaTime;

            // Normalize time from 0 to 1
            float t = Mathf.Clamp01(elapsedTime / duration);

            // Ease In-Out
            float easedT = Mathf.SmoothStep(0f, 1f, t);

            // Interpolate value
            int displayedValue = Mathf.RoundToInt(Mathf.Lerp((isStartValZero ? 0f : startValueMc), targetValue, easedT));

            mainCurrencyEndTxt.text = $"Mc {displayedValue.ToString()}";

            yield return null;
        }

        // Ensure final value is exact
        mainCurrencyEndTxt.text = $"Mc {targetValue.ToString()}";

    }


    private Coroutine counterCoroutine;

    public void ShowPanel(float startValueMiles = 0, float startValueMc = 0, bool isStartValZero = true)
    {
        distanceEndTxt.text = $"Distance {m_gameplayManager.Distance.ToString()}";
        collectibleEndTxt.text = $"Collectible {m_gameplayManager.Collectible.ToString()}";

        if (counterCoroutine != null)
            StopCoroutine(counterCoroutine);

        counterCoroutine = StartCoroutine(CounterConversion(startValueMiles, startValueMc, isStartValZero));
    }
}
