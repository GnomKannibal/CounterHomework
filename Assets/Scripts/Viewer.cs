using System.Collections;
using TMPro;
using UnityEngine;

public class Viewer : MonoBehaviour
{
    [SerializeField] private TextMeshPro _text;
    [SerializeField] private Counter _counter;

    private Coroutine _coroutine;

    private void OnEnable()
    {
        _counter.countChanged += DisplayCountUp;
    }

    private void OnDisable()
    {
        _counter.countChanged -= DisplayCountUp;
    }

    public void DisplayCountUp(int count)
    {
        _text.text = count.ToString();
    }
}
