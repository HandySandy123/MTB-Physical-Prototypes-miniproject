using System.IO.Ports;
using UnityEngine;

public class MessageTransmitter : MonoBehaviour
{
    public SerialController serialController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        serialController.SendSerialMessage("C");
    }
}
