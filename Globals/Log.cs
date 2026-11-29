// 
//  Нужды особо в этом классе нет и он мешает компиляции NativeAOT из-за JsonSerializer.
//  Не удален, на случай если понадобиться в будущем 
// 
// using System;
// using System.Linq;
// using System.Text.Json;
// using Godot;
// using FileAccess = Godot.FileAccess;

// public static class Log
// {
//     public enum Modes
//     {
//         Info = 0,
//         Warning = 1,
//         Error = 2,
//         None = 999,
//     }

//     private const string PathToLogs = "user://logs/custom";

//     private const string LogName = "record_";

//     private static readonly string pathToCurrentRecord = string.Empty;

//     private static Modes currentMode = Modes.Error;

//     static Log()
//     {
//         var dirs = DirAccess.GetDirectoriesAt("user://logs").ToList();

//         if (!dirs.Contains("custom"))
//         {
//             DirAccess.MakeDirAbsolute(PathToLogs);
//         }

//         pathToCurrentRecord =
//             PathToLogs
//             + "/"
//             + LogName
//             + DateTime.UtcNow.ToString().Replace(" ", "T").Replace(":", "_")
//             + ".txt";
//         var file = FileAccess.Open(pathToCurrentRecord, FileAccess.ModeFlags.Write);
//         file.Close();
//     }

//     public static void SetLevel(Modes mod)
//     {
//         currentMode = mod;
//     }

//     public static void Print(object data)
//     {
//         GD.Print(JsonSerializer.Serialize(data));
//     }

//     public static void Info(string text, object obj = null)
//     {
//         if (currentMode > Modes.Info)
//         {
//             return;
//         }

//         FormatLine($"[INFO] : [{DateTime.UtcNow}] " + text, obj);
//     }

//     public static void Warning(string text, object obj = null)
//     {
//         if (currentMode > Modes.Warning)
//         {
//             return;
//         }

//         FormatLine($"[WARN] : [{DateTime.UtcNow}] " + text, obj);
//     }

//     public static void Error(string text, object obj = null)
//     {
//         if (currentMode > Modes.Error)
//         {
//             return;
//         }

//         FormatLine($"[ERROR] : [{DateTime.UtcNow}] " + text, obj);
//     }

//     private static void FormatLine(string text, object obj = null)
//     {
//         string obj_data = obj != null ? " \n\t Object data: " + SerializeObject(obj) : string.Empty;
//         StoreToFile(text + obj_data + "\n");
//     }

//     private static string? SerializeObject(object obj)
//     {
//         string res = string.Empty;
//         try
//         {
//             res = JsonSerializer.Serialize(obj);
//         }
//         catch (Exception ex)
//         {
//             Error(ex.ToString());
//             res = null;
//         }

//         return res;
//     }

    
//     private static void StoreToFile(string text)
//     {
//         using var file = FileAccess.Open(pathToCurrentRecord, FileAccess.ModeFlags.ReadWrite);
//         file.SeekEnd();
//         file.StoreString(text);
//     }
// }
