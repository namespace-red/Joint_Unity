using System;
using UnityEngine;

public class UserInput : MonoBehaviour
{
    private const int LeftMouse = 0;
    private const int RightMouse = 1;
    
    public event Action LeftMouseClicked;
    public event Action RightMouseClicked;
    public event Action SpaceClicked;

    private void Update()
    {
        if (Input.GetMouseButtonDown(LeftMouse))
            LeftMouseClicked?.Invoke();
        
        if (Input.GetMouseButtonDown(RightMouse))
            RightMouseClicked?.Invoke();
        
        if (Input.GetKey(KeyCode.Space))
            SpaceClicked?.Invoke();
    }
}
