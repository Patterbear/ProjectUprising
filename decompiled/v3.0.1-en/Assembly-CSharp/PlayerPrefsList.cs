using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200039E RID: 926
public class PlayerPrefsList
{
	// Token: 0x0600205E RID: 8286 RVA: 0x000CF09C File Offset: 0x000CD29C
	public PlayerPrefsList(string playerPrefsKey)
	{
		this._playerPrefsKey = playerPrefsKey;
	}

	// Token: 0x0600205F RID: 8287 RVA: 0x000CF0B8 File Offset: 0x000CD2B8
	public void Draw(Action<string> OnDrawItem)
	{
		if (this._entries == null)
		{
			this._entries = new List<string>();
			if (PlayerPrefs.HasKey(this._playerPrefsKey))
			{
				string @string = PlayerPrefs.GetString(this._playerPrefsKey);
				string[] array = @string.Split(new char[]
				{
					','
				});
				for (int i = 0; i < array.Length; i++)
				{
					if (!string.IsNullOrEmpty(array[i]))
					{
						this._entries.Add(array[i]);
					}
				}
			}
		}
		for (int j = 0; j < this._entries.Count; j++)
		{
			OnDrawItem(this._entries[j]);
		}
		if (GUILayout.Button("ClearHistory", new GUILayoutOption[0]))
		{
			this._entries.Clear();
			PlayerPrefs.SetString(this._playerPrefsKey, string.Empty);
			PlayerPrefs.Save();
		}
		GUILayout.Space(20f);
	}

	// Token: 0x06002060 RID: 8288 RVA: 0x000CF1A8 File Offset: 0x000CD3A8
	public void Add(string itemName)
	{
		if (!this._entries.Contains(itemName))
		{
			this._entries.Add(itemName);
			PlayerPrefs.SetString(this._playerPrefsKey, string.Join(",", this._entries.ToArray()));
			PlayerPrefs.Save();
		}
	}

	// Token: 0x040018A3 RID: 6307
	private List<string> _entries;

	// Token: 0x040018A4 RID: 6308
	private string _playerPrefsKey = "playerPrefsKey";
}
