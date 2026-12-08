using UnityEngine;
using System.Diagnostics;

public class CanvasDebug : MonoBehaviour
{
    private void OnDisable()
    {
        var stackTrace = new StackTrace(true);

        UnityEngine.Debug.LogError(
            $"CANVAS DISABLED\n{stackTrace}");
    }
}