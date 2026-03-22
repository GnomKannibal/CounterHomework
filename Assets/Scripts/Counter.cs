using System.Collections;
using TMPro;
using UnityEngine;

public class Counter : MonoBehaviour
{
    [SerializeField] private TextMeshPro _text;
    private bool _isRun = true;

    private void Start()
    {
        _text.text = 0.ToString();
        StartCoroutine(CountUp());
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
            _isRun = !_isRun;
    }

    private IEnumerator CountUp()
    {
        float delay = 0.5f;
        bool isRun = false;
        var wait = new WaitForSeconds(delay);
        int count = 0;

        while (isRun == false)
        {
            if (_isRun == true)
            {
                count++;
                DisplayCountup(count);
            }

            yield return wait;
        }
    }

    private void DisplayCountup(int count)
    {
        _text.text = count.ToString();
    }
}
