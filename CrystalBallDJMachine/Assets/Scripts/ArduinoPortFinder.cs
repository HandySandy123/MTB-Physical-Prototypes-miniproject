using System;
using System.IO.Ports;
using System.Threading;
using UnityEngine;

public class ArduinoPortFinder : MonoBehaviour
{
    public int baudRate = 115200;
    public SerialReader serialReader;

    void Start()
    {
        FindArduino();
    }

    void FindArduino()
    {
        string[] ports = SerialPort.GetPortNames();

        Debug.Log("Detected ports:");

        foreach (string port in ports)
        {
            Debug.Log(port);
        }

        foreach (string portName in ports)
        {
            SerialPort sp = null;

            try
            {
                sp = new SerialPort(portName, baudRate);

                sp.ReadTimeout = 1500;
                sp.WriteTimeout = 1500;

                sp.Open();

                Debug.Log(portName + " opened successfully.");

                // Arduino resets when serial opens
                Thread.Sleep(2000);

                sp.DiscardInBuffer();
                sp.DiscardOutBuffer();


                string response = sp.ReadLine().Trim();

                Debug.Log(portName + " replied: " + response);
                
                if (response.Contains("ARDUINO"))
                {
                    Debug.Log("Arduino FOUND on " + portName);
                    sp.Close();
                    serialReader.OpenPort(portName, baudRate);
                    return;
                }
            }
            catch (UnauthorizedAccessException)
            {
                Debug.LogWarning(portName + " is BUSY (Access denied).");
            }
            catch (TimeoutException)
            {
                Debug.LogWarning(portName + " timed out.");
            }
            catch (Exception e)
            {
                Debug.LogWarning(portName + " error: " + e.Message);
            }
            finally
            {
                if (sp != null && sp.IsOpen)
                {
                    sp.Close();
                }
            }
        }

        Debug.Log("No Arduino found.");
    }
}