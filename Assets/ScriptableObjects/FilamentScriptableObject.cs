using UnityEngine;

[CreateAssetMenu(fileName = "FilamentScriptableObject", menuName = "Scriptable Objects/FilamentScriptableObject")]
public class FilamentScriptableObject : ScriptableObject
{
    public string filamentName;
    public string color;
    public GameObject filamentPrefab;
    public float demand;
    public int price;
}
