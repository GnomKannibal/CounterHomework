using TMPro;
using UnityEngine;

public class Viewer : MonoBehaviour
{
    [SerializeField] private TextMeshPro _text;

    public void DisplayCountUp(int count)
    {
        _text.text = count.ToString();
    }
}
