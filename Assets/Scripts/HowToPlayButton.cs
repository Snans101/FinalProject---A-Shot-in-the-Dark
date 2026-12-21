using UnityEngine;

public class HowToPlayButton : MonoBehaviour
{
    public bool rotate;
    public void Rotate()
    {
        transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        rotate = true;
    }
    public void RotateBack()
    {
        transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        rotate = false;
    }
}
