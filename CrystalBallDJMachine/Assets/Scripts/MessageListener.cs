using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Unity.VisualScripting;
using UnityEngine;
public class MyMessageListener : MonoBehaviour {
    bool connected = false;
    public MusicPin musicPin;
    public SerialController serialController;
    private string lastMessage = "";
// Use this for initialization
    void Start () 
    {
        serialController.ClearQueue();
    }
// Invoked when a connect/disconnect event occurs. The parameter 'success'
// will be 'true' upon connection, and 'false' upon disconnection or
// failure to connect.
    void OnConnectionEvent(bool success)
    {
        Debug.Log(success ? "Device connected" : "Device disconnected");
        if (success)
        {
            serialController.SendSerialMessage("C");
        }
        else
        {
            musicPin.ResetRT();
        }
    }
// Invoked when a line of data is received from the serial device.
    void OnMessageArrived(string msg)
    {
        //Debug.Log("Arrived: " + msg);
        if (msg.Contains("ready: 1"))
        {
            connected = true;
        }

        if (connected)
        {
            startMeasuringDelta(msg);
        }
        serialController.ClearQueue();
    }


    public void startMeasuringDelta(string msg)
    {
        if (confirmMsg(msg))
        {
            var splitMsg = msg.Split(' ');
            var theta = float.Parse(splitMsg[1]);
            var R = float.Parse(splitMsg[3]);
            musicPin.setTheta(theta);
            musicPin.setR(R);
        }
    }

    private bool confirmMsg(string text)
    {
        if (text == lastMessage)
        {
            return false;
        }
        string pat = @"X: -?[0-9]*..[0-9]* Y: -?[0-9]*.[0-9]*";
        var regex = new Regex(pat);
        lastMessage = text;
        return regex.Match(text).Success;
    }

  
}