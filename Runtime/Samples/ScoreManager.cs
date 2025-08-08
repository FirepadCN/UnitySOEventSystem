using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public string Name
    {
        get => _name;
        set
        {
            _name = value;
            nameChanged.Raise(_name);
        }
    }
    
    public IntEvent scoreChanged;
    public StringEvent nameChanged;
    
    private int _score;
    private string _name;

    private void Start()
    {
        Name = "Player 1";
    }

    [ContextMenu("Set Name")]
    public void SetName()
    {
        Name = "Player " + Random.Range(1, 100);
    }

    [ContextMenu("Add 100")]
    public async void AddScore100()
    {
        _score += 100;
        scoreChanged.Raise(_score);
        await scoreChanged.RaiseAsync(_score);
    }
}