#if HG_MOBILE
using System;
using UnityEngine;

[AttributeUsage(AttributeTargets.Method)]
internal sealed class HGCallSiteRedirectAttribute : Attribute
{
    public HGCallSiteRedirectAttribute(string declaringType, string method, string parameters)
    {
        DeclaringType = declaringType;
        Method = method;
        Parameters = parameters;
    }

    public string DeclaringType { get; }
    public string Method { get; }
    public string Parameters { get; }
}

internal static class HGEngineHooks
{
    [HGCallSiteRedirect("UnityEngine.GameObject", ".ctor", "System.String,System.Type[]")]
    public static GameObject NewGameObject(string name, Type[] components)
    {
        var go = new GameObject(name, components);
        try { BloodPropCreationPatch.Postfix(go); }
        catch (Exception ex) { Debug.LogWarning("[GunsawMP] blood prop hook: " + ex.Message); }
        return go;
    }

    [HGCallSiteRedirect("UnityEngine.GameObject", "FindGameObjectWithTag", "System.String")]
    public static GameObject FindGameObjectWithTag(string tag)
    {
        GameObject result = GameObject.FindGameObjectWithTag(tag);
        try { MultiplayerCustomLevelSpawnLookupPatch.Postfix(tag, ref result); }
        catch (Exception ex) { Debug.LogWarning("[GunsawMP] spawn lookup hook: " + ex.Message); }
        return result;
    }

    [HGCallSiteRedirect("UnityEngine.Application", "Quit", "")]
    public static void ApplicationQuit()
    {
        bool run = true;
        try { run = ObserverQuitPatch.Prefix(); }
        catch (Exception) { }
        if (run) Application.Quit();
    }

    [HGCallSiteRedirect("UnityEngine.Debug", "LogError", "System.Object")]
    public static void DebugLogError(object message)
    {
        bool run = true;
        try { run = ObserverErrorLogPatch.Prefix(message); }
        catch (Exception) { }
        if (run) Debug.LogError(message);
    }
}
#endif
