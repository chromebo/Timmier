using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Timmier.Globals;
using Timmier.Models;
using Timmier.Models.Enums;
using FileAccess = Godot.FileAccess;

public static class SaveController
{
	public const int MAX_SAVE_COUNT = 3;
	public static event Action SaveLoaded;
	public static event Action SettingsLoaded;
	public static string PathToSave = "user://saves/";
	public static string PathToSettingsSave = "user://settings.json";

	public static SaveData Data = new();
	public static SettingsData Settings = new();

	public static void LoadSave()
	{
		if (!DirAccess.DirExistsAbsolute(PathToSave) || DirAccess.GetFilesAt(PathToSave).Length == 0)
		{
			DirAccess.MakeDirAbsolute(PathToSave);
			string saveName = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString() + ".json";
			using var new_file = FileAccess.Open(PathToSave + saveName, FileAccess.ModeFlags.Write);
			new_file.StoreString("{}");
			return;
		}


		var lastSaveName = GetSaveNames().OrderByDescending(n => n).FirstOrDefault();
		using var file = FileAccess.Open(PathToSave + lastSaveName, FileAccess.ModeFlags.Read);
		var parsedData = JsonSerializer.Deserialize(file.GetAsText(), SaveDataJsonContext.Default.SaveData);
		if (parsedData != null)
		{
			Data = parsedData;
			SaveLoaded?.Invoke();
		}
	}

	public static void WriteSave()
	{
		string saveName = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString() + ".json";
		using var file = FileAccess.Open(PathToSave + saveName, FileAccess.ModeFlags.Write);
		file.StoreString(JsonSerializer.Serialize(Data, SaveDataJsonContext.Default.SaveData));

		if (DirAccess.GetFilesAt(PathToSave).Length > MAX_SAVE_COUNT)
		{
			var oldestSaveNames = GetSaveNames().Order().ToArray();
			for (int i = 0; i < oldestSaveNames.Length - MAX_SAVE_COUNT; i++)
			{
				DirAccess.RemoveAbsolute(PathToSave + oldestSaveNames[i]);
			}
		}
	}

	public static void InitiateSave(Node anyNode)
    {
        SaveController.Data.TimerDatas.Clear();
        foreach (ISaveable saveable in anyNode.GetTree().GetNodesInGroup(GDGroups.Saveable.ToString()))
        {
            saveable.Save();
        }
        SaveController.WriteSave();
    }


	private static List<string> GetSaveNames()
	{
		List<string> correctFileNames = [];
		foreach (var fileName in DirAccess.GetFilesAt(PathToSave))
		{
			if (!long.TryParse(fileName.Split(".")[0], out var _))
			{
				GD.PrintErr("Cannot convert to long. Incorrect save file name:" + fileName);
				continue;
			}
			correctFileNames.Add(fileName);
		}

		return correctFileNames;

	}

	public static void LoadSettingsSave()
	{
		if (!FileAccess.FileExists(PathToSettingsSave))
		{
			using var new_file = FileAccess.Open(PathToSettingsSave, FileAccess.ModeFlags.Write);
			GD.Print(FileAccess.GetOpenError());
			new_file.StoreString("{}");
			return;
		}

		using var file = FileAccess.Open(PathToSettingsSave, FileAccess.ModeFlags.Read);
		var parsedData = JsonSerializer.Deserialize(file.GetAsText(), SaveDataJsonContext.Default.SettingsData);
		if (parsedData != null)
		{
			Settings = parsedData;
			SettingsLoaded?.Invoke();
		}
	}

	public static void WriteSettingsSave()
	{
		using var file = FileAccess.Open(PathToSettingsSave, FileAccess.ModeFlags.Write);
		file.StoreString(JsonSerializer.Serialize(Settings, SaveDataJsonContext.Default.SettingsData));
	}

	public static void EmitSettingsLoaded()
	{
		SettingsLoaded?.Invoke();
	}

}
