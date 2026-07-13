using System;
using UnityEngine;

/// <summary>
/// Some Android plugins (including com.velorexe.unityandroidble) create a
/// Handler on first use. Handler() requires the calling thread to already
/// have called Looper.prepare() — which Android's real UI/Activity thread
/// does automatically, but Unity's own C# main thread does NOT.
///
/// This causes: "java.lang.RuntimeException: Can't create handler inside
/// thread that has not called Looper.prepare()"
///
/// Fix: route the plugin's first call (Initialize / getInstance) through
/// Android's Activity.runOnUiThread(), which guarantees execution on the
/// thread that already has a prepared Looper.
/// </summary>
public static class AndroidUIThreadDispatcher
{
    public static void RunOnUiThread(Action action)
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (AndroidJavaObject activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
            {
                activity.Call("runOnUiThread", new AndroidJavaRunnable(() =>
                {
                    try
                    {
                        action?.Invoke();
                    }
                    catch (Exception e)
                    {
                        Debug.LogError("[AndroidUIThreadDispatcher] Exception on UI thread: " + e);
                    }
                }));
            }
        }
        catch (Exception e)
        {
            Debug.LogError("[AndroidUIThreadDispatcher] Failed to dispatch to UI thread: " + e);
            // Fall back to direct call so we at least see the original error in Logcat
            action?.Invoke();
        }
#else
        // Editor / non-Android platforms: just run directly
        action?.Invoke();
#endif
    }
}