using System;
using System.Collections;
using UnityEngine;
using static UnityEditor.Experimental.AssetDatabaseExperimental.AssetDatabaseCounters;

public class Counter : MonoBehaviour
{
    [SerializeField] private Viewer _viewer;
    [SerializeField] private InputReader _inputReader;

    private Coroutine _coroutine;
    private int _count = 0;

    public event Action<int> countChanged;

    //public IEnumerator CountUp()
    //{
    //    float delay = 0.5f;
    //    bool isRun = false;
    //    var wait = new WaitForSeconds(delay);

    //    while (isRun == false)
    //    {
    //        _count++;

    //        _viewer.DisplayCountUp(_count);

    //        yield return wait;
    //    }
    //}

    private void OnEnable()
    {
        _inputReader.ButtonClicked += ToggleCounting;
    }

    private void OnDisable()
    {
        _inputReader.ButtonClicked -= ToggleCounting;
    }

    private void ToggleCounting(bool poop)
    {
        if (poop)
            ContinueExecution();
        else
            Stop();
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

    public IEnumerator CountUp()
    {
        float delay = 0.5f;
        bool isRun = false;
        var wait = new WaitForSeconds(delay);

        while (isRun == false)
        {
            _count++;

            countChanged?.Invoke(_count);

            yield return wait;
        }
    }
    //public void CountUp() 
    //{
    //    _count++;
    //}

    //public int GetCount() 
    //{
    //    return _count;
    //}
}
