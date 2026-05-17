using UnityEngine;
using System;


public class InputReader : MonoBehaviour
{
    private bool playerClick = false;
    private bool _isRun = false;

    public event Action<bool> ButtonClicked;

    void Update()
    {
        playerClick = Input.GetMouseButtonDown(0);

        if (playerClick)
        {
            _isRun = !_isRun;

            ButtonClicked?.Invoke(_isRun);
        }
    }

    
}
