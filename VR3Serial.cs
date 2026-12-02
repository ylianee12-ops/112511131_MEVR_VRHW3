using UnityEngine;
using TMPro;

#if UNITY_STANDALONE_WIN
using System;
using System.IO.Ports;
#endif

public class VR3Serial : MonoBehaviour
{
#if UNITY_STANDALONE_WIN
    [SerializeField] private string portName = "COM6";
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private RectTransform potNeedle;

    private SerialPort port;
    private string pending = "";
    private float needleAngle;
    private float targetNeedleAngle;

    private void OnEnable()
    {
        try
        {
            port = new SerialPort(portName, 9600) { WriteTimeout = 100 };
            port.Open();
            Debug.Log($"[VR3] Opened {portName} at 9600 baud", this);
        }
        catch (Exception error)
        {
            ReportError(error);
        }
    }

    private void Update()
    {
        try
        {
            pending += port.ReadExisting();
            int newline;
            while ((newline = pending.IndexOf('\n')) >= 0)
            {
                string line = pending.Substring(0, newline).TrimEnd('\r');
                pending = pending.Substring(newline + 1);
                HandleLine(line);
            }
        }
        catch (Exception error)
        {
            ReportError(error);
            return;
        }

        if (potNeedle != null)
        {
            needleAngle = Mathf.MoveTowards(
                needleAngle, targetNeedleAngle, 540f * Time.unscaledDeltaTime);
            potNeedle.localRotation = Quaternion.Euler(0f, 0f, needleAngle);
        }
    }

    private void HandleLine(string line)
    {
        const string potPrefix = "POT:";
        if (line.StartsWith(potPrefix, StringComparison.Ordinal))
        {
            if (int.TryParse(line.Substring(potPrefix.Length), out int value) &&
                value >= 0 && value <= 1023)
            {
                targetNeedleAngle = Mathf.Lerp(75f, -75f, value / 1023f);
            }

            return;
        }

        Debug.Log($"[VR3 RX] {line}", this);
        UpdateStatus(line);
    }

    private void UpdateStatus(string line)
    {
        if (statusText == null)
            return;

        const string uptimePrefix = "UPTIME_MS=";
        string[] parts = line.Split(',');

        if (parts.Length != 2 ||
            !parts[1].StartsWith(uptimePrefix, StringComparison.Ordinal) ||
            !uint.TryParse(parts[1].Substring(uptimePrefix.Length), out uint uptimeMs))
            return;

        string led;
        switch (parts[0])
        {
            case "STATE:LED=1":
                led = "ON";
                break;
            case "STATE:LED=0":
                led = "OFF";
                break;
            default:
                return;
        }

        statusText.text = $"Arduino LED: {led}\nUptime: {uptimeMs / 1000} s";
    }

    [ContextMenu("Test LED On")]
    public void LedOn() => Send("1");

    [ContextMenu("Test LED Off")]
    public void LedOff() => Send("0");

    private void Send(string command)
    {
        if (!Application.isPlaying || port?.IsOpen != true)
            return;

        try
        {
            port.Write(command);
            Debug.Log($"[VR3 TX] {command}", this);
        }
        catch (Exception error)
        {
            ReportError(error);
        }
    }

    private void ReportError(Exception error)
    {
        Debug.LogError($"[VR3] {portName}: {error.Message}", this);
        enabled = false;
    }

    private void OnDisable()
    {
        try
        {
            port?.Dispose();
        }
        catch (Exception error)
        {
            Debug.LogWarning($"[VR3] Closing {portName}: {error.Message}", this);
        }
        finally
        {
            port = null;
            pending = "";
        }
    }
#endif
}