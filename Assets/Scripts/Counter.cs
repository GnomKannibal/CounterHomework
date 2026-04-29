using System.Collections;
using UnityEngine;

public class Counter : MonoBehaviour
{
    [SerializeField] private Viewer _viewer;

    private bool _isRun = false;
    private Coroutine _coroutine;
    private int _count = 0;

    private void Start()
    {
        ContinueExecution();
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (_isRun == false)
            {
                _isRun = true;

                Stop();
            }
            else
            {
                _isRun = false;

                ContinueExecution();
            }
        }
    }

    private void Stop()
    {
        if (_coroutine != null)
            StopCoroutine(_coroutine);
    }

    private void ContinueExecution()
    {
        _coroutine = StartCoroutine(CountUp());
    }

    private IEnumerator CountUp()
    {
        float delay = 0.5f;
        bool isRun = false;
        var wait = new WaitForSeconds(delay);

        while (isRun == false)
        {
            _count++;

            _viewer.DisplayCountUp(_count);

            yield return wait;
        }
    }

 
}
