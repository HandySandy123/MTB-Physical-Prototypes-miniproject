using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using System.IO.Ports;
using System.Text;
using System.Threading;

public class SerialReader : MonoBehaviour
{
    SerialPort sp;
    

    public void OpenPort(string portName, int baudRate)
    {
        sp = new SerialPort(portName, baudRate)
        {
            Encoding = System.Text.Encoding.UTF8,
            DtrEnable = true
        };
        
        sp.Open();
        sp.BaseStream.Flush();
        Ping();
    }

    public void Ping()
    {
        byte[] outBuffer = new byte[]{80, 73, 78, 71};
        sp.Write(outBuffer, 0, 4);
    }
    
    // Update is called once per frame
    void Update()
    {
        if (sp != null && sp.IsOpen)
        {
            try
            {
                int bytesToRead = sp.BytesToRead;
                if (bytesToRead > 0)
                {
                    Debug.Log($"Bytes to read: {bytesToRead}");
                    
                    // Create our buffer to store the data
                    byte[] buff = new byte[bytesToRead];

                    // Read the available data into our buffer
                    int read = sp.Read(buff, 0, bytesToRead);

                    // Check if we were able to read anything
                    if (read > 0)
                    {
                        Debug.Log($"Read {read} bytes");
                        PrintBytes(ref buff);
                        sp.BaseStream.Flush();
                    }
                    else
                    {
                        Debug.Log("Didn't read anything.");
                    }
                }
            }
            catch (Exception e)
            {
                Debug.Log(e.Message);
            }
        }
    }
    private void PrintBytes(ref byte[] bytes)
    {
        StringBuilder sb = new StringBuilder();
        foreach (byte b in bytes)
        {
            sb.Append($"{b} ");
        }
        Debug.Log(sb.ToString());
    }

    void OnDestroy()
    {
        sp.Close();
        sp.Dispose();
        sp = null;
    }
}
