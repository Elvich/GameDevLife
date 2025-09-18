using UnityEngine;

[CreateAssetMenu(fileName = "New card", menuName = "Data/New Card")]
public class Card : ScriptableObject
{
    [SerializeField] private string _name;
    [SerializeField] private string _description;
    [SerializeField] private int _cost;
    [SerializeField] private int _power;
    
    public string Name => _name;
    public string Description => _description;
    public int Cost => _cost;
    public int Power => _power;
}
