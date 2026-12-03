#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
namespace CampusGlitch.Editor {
public static class CGV2Build {
 static bool queued;
 const string Version="2.0.0-preview.2";
 static EditorApplication.CallbackFunction pending;
 static void Schedule(BuildTarget target,string path){pending=()=>{EditorApplication.update-=pending;pending=null;Build(target,path);};EditorApplication.update+=pending;}
 public static string QueueWindows(){
  if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||queued)throw new InvalidOperationException("Detén Play y espera la compilación.");
  queued=true;Schedule(BuildTarget.StandaloneWindows64,"Builds/V2/"+Version+"/Windows/CampusGlitchV2.exe");return "Compilación Windows en cola.";
 }
 public static string QueueAndroid(){
  if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||queued)throw new InvalidOperationException("Detén Play y espera la compilación.");
  queued=true;Schedule(BuildTarget.Android,"Builds/V2/"+Version+"/Android/CampusGlitchV2.apk");return "Compilación Android en cola.";
 }
 static void Build(BuildTarget target,string path){
  string originalVersion=PlayerSettings.bundleVersion;int originalCode=PlayerSettings.Android.bundleVersionCode;
  try{PlayerSettings.bundleVersion=Version;if(target==BuildTarget.Android)PlayerSettings.Android.bundleVersionCode=originalCode+2;
   Directory.CreateDirectory(Path.GetDirectoryName(path));var scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray();
   var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=scenes,target=target,locationPathName=path,options=BuildOptions.None});
   Directory.CreateDirectory("Docs/QA/V2");var s=report.summary;
   File.WriteAllText("Docs/QA/V2/build_"+target+".json",JsonUtility.ToJson(new BuildResult{target=target.ToString(),result=s.result.ToString(),errors=s.totalErrors,warnings=s.totalWarnings,path=s.outputPath,seconds=s.totalTime.TotalSeconds,bytes=s.totalSize},true));
  }catch(Exception error){Directory.CreateDirectory("Docs/QA/V2");File.WriteAllText("Docs/QA/V2/build_"+target+"_error.txt",error.ToString());Debug.LogException(error);}
  finally{PlayerSettings.bundleVersion=originalVersion;PlayerSettings.Android.bundleVersionCode=originalCode;queued=false;}
 }
 [Serializable] class BuildResult {public string target,result,path;public int errors,warnings;public double seconds;public ulong bytes;}
 public static string ImportArt(){
  int count=0;
  foreach(string guid in AssetDatabase.FindAssets("t:Texture2D",new[]{"Assets/CampusGlitch/Resources/CG/ArtV2"})){
   var path=AssetDatabase.GUIDToAssetPath(guid);var importer=(TextureImporter)AssetImporter.GetAtPath(path);
   importer.textureType=path.Contains("/Shared/")?TextureImporterType.Sprite:TextureImporterType.Default;if(path.Contains("/Shared/")){importer.spriteImportMode=SpriteImportMode.Single;importer.spritePixelsPerUnit=64;}importer.filterMode=FilterMode.Point;importer.wrapMode=TextureWrapMode.Clamp;importer.mipmapEnabled=false;importer.isReadable=false;importer.alphaIsTransparency=true;importer.maxTextureSize=4096;
   var android=importer.GetPlatformTextureSettings("Android");android.overridden=true;android.maxTextureSize=2048;android.format=TextureImporterFormat.ETC2_RGBA8;importer.SetPlatformTextureSettings(android);importer.SaveAndReimport();count++;
  }
  return count+" fondos configurados. Windows max4096 / Android max2048 ETC2; sin cambiar escala de físicas.";
 }
}
}
#endif
