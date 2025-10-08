using UnityEditor;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;
using UnityEngine;
using System.Linq;
using System.Collections.Generic;

[InitializeOnLoad]
public static class PackageSymbolsManager
{
    private static readonly Dictionary<string, string> PACKAGE_DEFINES = new Dictionary<string, string>()
    {
        { "com.inimart.sessionlogger", "SESSION_LOGGER" }
    };
    
    static ListRequest listRequest;
    
    static PackageSymbolsManager()
    {
        Debug.Log($"[PackageSymbolsManager] Initializing for {PACKAGE_DEFINES.Count} packages...");
        
        CheckForPackages();
        EditorApplication.delayCall += CheckForPackages;
    }
    
    [MenuItem("Tools/Package Symbols/Check packages")]
    static void CheckForPackages()
    {
        Debug.Log($"[PackageSymbolsManager] Checking presence of {PACKAGE_DEFINES.Count} packages...");
        listRequest = Client.List();
        EditorApplication.update += OnListRequestComplete;
    }
    
    static void OnListRequestComplete()
    {
        if (!listRequest.IsCompleted) return;
        
        EditorApplication.update -= OnListRequestComplete;
        
        if (listRequest.Status == StatusCode.Success)
        {
            foreach (var packageDefine in PACKAGE_DEFINES)
            {
                bool packageExists = listRequest.Result.Any(p => p.name == packageDefine.Key);
                Debug.Log($"[PackageSymbolsManager] Package {packageDefine.Key} found: {packageExists}");
                
                UpdateDefineSymbol(packageDefine.Value, packageExists);
            }
            
            Debug.Log($"[PackageSymbolsManager] Check completed for all packages");
        }
        else
        {
            Debug.LogError($"[PackageSymbolsManager] Error listing packages: {listRequest.Error.message}");
        }
    }
    
    static void UpdateDefineSymbol(string symbol, bool shouldDefine)
    {
        if (shouldDefine)
        {
            AddDefineSymbol(symbol);
        }
        else
        {
            RemoveDefineSymbol(symbol);
        }
    }
    
    static void AddDefineSymbol(string symbol)
    {
        #if UNITY_2021_2_OR_NEWER
        var buildTarget = EditorUserBuildSettings.activeBuildTarget;
        var group = BuildPipeline.GetBuildTargetGroup(buildTarget);
        var defines = PlayerSettings.GetScriptingDefineSymbols(UnityEditor.Build.NamedBuildTarget.FromBuildTargetGroup(group));
        #else
        var group = EditorUserBuildSettings.selectedBuildTargetGroup;
        var defines = PlayerSettings.GetScriptingDefineSymbolsForGroup(group);
        #endif
        
        var definesList = new HashSet<string>(defines.Split(';'));
        
        if (!definesList.Contains(symbol))
        {
            definesList.Add(symbol);
            var newDefines = string.Join(";", definesList);
            
            #if UNITY_2021_2_OR_NEWER
            PlayerSettings.SetScriptingDefineSymbols(UnityEditor.Build.NamedBuildTarget.FromBuildTargetGroup(group), newDefines);
            #else
            PlayerSettings.SetScriptingDefineSymbolsForGroup(group, newDefines);
            #endif
            
            Debug.Log($"[PackageSymbolsManager] Added symbol: {symbol}");
            
            AssetDatabase.Refresh();
            EditorUtility.RequestScriptReload();
        }
        else
        {
            Debug.Log($"[PackageSymbolsManager] Symbol {symbol} already present");
        }
    }
    
    static void RemoveDefineSymbol(string symbol)
    {
        #if UNITY_2021_2_OR_NEWER
        var buildTarget = EditorUserBuildSettings.activeBuildTarget;
        var group = BuildPipeline.GetBuildTargetGroup(buildTarget);
        var defines = PlayerSettings.GetScriptingDefineSymbols(UnityEditor.Build.NamedBuildTarget.FromBuildTargetGroup(group));
        #else
        var group = EditorUserBuildSettings.selectedBuildTargetGroup;
        var defines = PlayerSettings.GetScriptingDefineSymbolsForGroup(group);
        #endif
        
        var definesList = new HashSet<string>(defines.Split(';'));
        
        if (definesList.Contains(symbol))
        {
            definesList.Remove(symbol);
            var newDefines = string.Join(";", definesList);
            
            #if UNITY_2021_2_OR_NEWER
            PlayerSettings.SetScriptingDefineSymbols(UnityEditor.Build.NamedBuildTarget.FromBuildTargetGroup(group), newDefines);
            #else
            PlayerSettings.SetScriptingDefineSymbolsForGroup(group, newDefines);
            #endif
            
            Debug.Log($"[PackageSymbolsManager] Removed symbol: {symbol}");
            
            AssetDatabase.Refresh();
            EditorUtility.RequestScriptReload();
        }
    }
}