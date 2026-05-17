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
    private bool _isRun = false;

    public event Action<int> countChanged;

    private void OnEnable()
    {
        _inputReader.ButtonClicked += ToggleCounting;
    }

    private void OnDisable()
    {
        _inputReader.ButtonClicked -= ToggleCounting;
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

    private void ToggleCounting()
    {
        _isRun = !_isRun;

        if (_isRun)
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
}
