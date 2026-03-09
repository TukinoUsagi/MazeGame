using UnityEngine;

public class MobileInput : MonoBehaviour
{
    public static float horizontal;
    public static float vertical;

    public void PressUp()
    {
        vertical = 1;
    }

    public void PressDown()
    {
        vertical = -1;
    }

    public void PressLeft()
    {
        horizontal = -1;
    }

    public void PressRight()
    {
        horizontal = 1;
    }

    public void Release()
    {
        horizontal = 0;
        vertical = 0;
    }
}