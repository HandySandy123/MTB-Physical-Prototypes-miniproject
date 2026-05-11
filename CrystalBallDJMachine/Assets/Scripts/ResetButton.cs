using UnityEngine;
using UnityEngine.SceneManagement;

public class ResetButton : MonoBehaviour
{
    SerialController serialController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        serialController = Transform.FindAnyObjectByType<SerialController>();
    }

    public void reset()
    {
        serialController.SendSerialMessage("R");
    }
}
