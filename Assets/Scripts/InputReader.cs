using UnityEngine;
using System;


public class InputReader : MonoBehaviour
{
    private const int MouseLeftClickIndex = 0;

    private bool playerClick = false;
    private bool _isRun = false;

    public event Action ButtonClicked;

    private void Update()
    {
        playerClick = Input.GetMouseButtonDown(MouseLeftClickIndex);

        if (playerClick)
            ButtonClicked?.Invoke();
    }
}
