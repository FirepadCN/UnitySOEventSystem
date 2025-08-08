using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class UI_ScoreView : MonoBehaviour
{
    public Text Scorelabel;
    public IntEventListener listener;

    public void SetScore(int score)=> Scorelabel.text = score.ToString();
    public void LogName(string name)=> Debug.Log(name);
}