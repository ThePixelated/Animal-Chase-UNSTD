using TMPro;
using UnityEngine;

public class DataPersistent_Testlab : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI McTxt;
    [SerializeField] private TextMeshProUGUI MilesTxt;
    [SerializeField] private TextMeshProUGUI StepperMcTxt;
    [SerializeField] private TextMeshProUGUI StepperMilesTxt;

    private int _Mc;
    private int _Miles;
    private int _stepperMc;
    private int _stepperMiles;

    private string _headerMc = "Main Currency: ";
    private string _headerMiles = "Miles: ";

    public void ClearMc()
    {
        _Mc = 0;
        StepperMcTxt.text = "0";
        RenderText(McTxt, _headerMc, "0", "c");
    }
    public void ClearMiles()
    {
        _Miles = 0;
        StepperMilesTxt.text = "0";
        RenderText(MilesTxt, _headerMiles, "0", " m");
    }
    public void ClearAll() { ClearMc(); ClearMiles(); }

    public void SaveMC()
    {
        PlayerPrefs.SetInt("MainCurrency", _Mc);
        _stepperMc = 0;
        StepperMcTxt.text = "0";
    }

    public void SaveMiles()
    {
        PlayerPrefs.SetInt("Distance", _Miles);
        _stepperMiles = 0;
        StepperMilesTxt.text = "0";
    }

    public void SaveAll()
    {
        SaveMC();
        SaveMiles();
    }

    public void DeleteMc()
    {
        PlayerPrefs.SetInt("MainCurrency", 0);
        _Mc = 0;
        _stepperMc = 0;
        StepperMcTxt.text = "0";
        RenderText(McTxt, _headerMc, _Mc.ToString(), "c");
    }

    public void DeleteMiles()
    {
        PlayerPrefs.SetInt("Distance", 0);
        _Miles = 0;
        _stepperMiles = 0;
        StepperMilesTxt.text = "0";
        RenderText(MilesTxt, _headerMiles, _Miles.ToString(), " m");
    }

    public void DeleteAll()
    {
        DeleteMc();
        DeleteMiles();
    }

    public void LoadMc()
    {
        _Mc = PlayerPrefs.GetInt("MainCurrency", 0);
        RenderText(McTxt, _headerMc, _Mc.ToString(), "c");
    }
    public void LoadMiles()
    {
        _Miles = PlayerPrefs.GetInt("Distance", 0);
        RenderText(MilesTxt, _headerMiles, _Miles.ToString(), " m");
    }

    public void LoadAll()
    {
        LoadMc();
        LoadMiles();
    }

    public void AddToMc()
    {
        _Mc += _stepperMc;
        RenderText(McTxt, _headerMc, _Mc.ToString(), "c");
    }

    public void AddToMiles()
    {
        _Miles += _stepperMiles;
        RenderText(MilesTxt, _headerMiles, _Miles.ToString(), " m");
    }

    public void RenderText(TextMeshProUGUI TMP, string header = "", string value = "0", string unit = "") => TMP.text = header + value + unit;

    public void Add(string key)
    {
        if (key == "Mc")
        {
            _stepperMc++;
            StepperMcTxt.text = _stepperMc.ToString();
        }
        else if (key == "Miles")
        {
            _stepperMiles++;
            StepperMilesTxt.text = _stepperMiles.ToString();
        }
    }

    public void Subst(string key)
    {
        if (key == "Mc")
        {
            _stepperMc--;
            StepperMcTxt.text = _stepperMc.ToString();
        }
        else if (key == "Miles")
        {
            _stepperMiles--;
            StepperMilesTxt.text = _stepperMiles.ToString();
        }
    }
}
