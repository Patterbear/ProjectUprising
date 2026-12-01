using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x020004AD RID: 1197
public class ServerSpawning : ISpawningLogic
{
	// Token: 0x17000574 RID: 1396
	// (get) Token: 0x060026ED RID: 9965 RVA: 0x000E86C8 File Offset: 0x000E68C8
	// (set) Token: 0x060026EE RID: 9966 RVA: 0x000E86D0 File Offset: 0x000E68D0
	public int TotalWaves { get; private set; }

	// Token: 0x17000575 RID: 1397
	// (get) Token: 0x060026EF RID: 9967 RVA: 0x000E86DC File Offset: 0x000E68DC
	public bool HasMoreToSpawn
	{
		get
		{
			return this._spawnCombinations.Count - 1 >= this._currentWave && this._currentModel < this._spawnCombinations[this._currentWave].Length;
		}
	}

	// Token: 0x060026F0 RID: 9968 RVA: 0x000E8728 File Offset: 0x000E6928
	public SocketData.CharacterData GetCharacterDataToSpawn()
	{
		if (this._currentWave >= this._spawnCombinations.Count)
		{
			return null;
		}
		if (this._currentModel >= this._spawnCombinations[this._currentWave].Length)
		{
			return null;
		}
		SocketData.CharacterData characterData = this._spawnCombinations[this._currentWave].GetCharacterData(this._currentModel);
		this._currentModel++;
		return characterData;
	}

	// Token: 0x060026F1 RID: 9969 RVA: 0x000E879C File Offset: 0x000E699C
	public CharacterModel GetModelToSpawn()
	{
		Debug.LogWarning("Server spawning should not be directly asked for a character model.");
		return null;
	}

	// Token: 0x060026F2 RID: 9970 RVA: 0x000E87AC File Offset: 0x000E69AC
	public void CreateCombination()
	{
	}

	// Token: 0x060026F3 RID: 9971 RVA: 0x000E87B0 File Offset: 0x000E69B0
	public SpawnCombination GetCombination()
	{
		if (this._currentWave >= this._spawnCombinations.Count)
		{
			return null;
		}
		return this._spawnCombinations[this._currentWave];
	}

	// Token: 0x060026F4 RID: 9972 RVA: 0x000E87DC File Offset: 0x000E69DC
	public void SetCombination(SpawnCombination combination)
	{
	}

	// Token: 0x060026F5 RID: 9973 RVA: 0x000E87E0 File Offset: 0x000E69E0
	public List<List<CharacterModel>> GetCombinationsAvailable()
	{
		return null;
	}

	// Token: 0x060026F6 RID: 9974 RVA: 0x000E87E4 File Offset: 0x000E69E4
	public void SetData(SpawningData data)
	{
	}

	// Token: 0x060026F7 RID: 9975 RVA: 0x000E87E8 File Offset: 0x000E69E8
	public void SetWave(int wave)
	{
		this._currentWave = wave;
		this._currentModel = 0;
	}

	// Token: 0x060026F8 RID: 9976 RVA: 0x000E87F8 File Offset: 0x000E69F8
	public void LoadFromServer(SocketData.SpawnerData spawnerData)
	{
		this._spawnCombinations = new List<SpawnCombination>();
		this._currentModel = 0;
		foreach (SocketData.CharacterData characterData in spawnerData.SpawnedCharacters)
		{
			while (this._spawnCombinations.Count <= characterData.Wave)
			{
				this._spawnCombinations.Add(new SpawnCombination());
			}
			CharacterModel model = CharacterCatalog.Instance.GetModel(characterData.CharacterId);
			this._spawnCombinations[characterData.Wave].AddCharacter(model, characterData);
			model.Preload();
			this.TotalWaves = Mathf.Max(this.TotalWaves, characterData.Wave + 1);
			foreach (List<SocketData.DropData> list in characterData.DropGroup.Drops.Values)
			{
				foreach (SocketData.DropData drop in list)
				{
					TreasureDropComponent.PreloadDrop(drop);
				}
			}
		}
		if (this._spawnCombinations.Count == 0)
		{
			DebugSystem.Log("Failed to spawn at: " + spawnerData.SpawnerIndex, LogType.Log);
		}
	}

	// Token: 0x04003161 RID: 12641
	private List<SpawnCombination> _spawnCombinations;

	// Token: 0x04003162 RID: 12642
	private int _currentModel;

	// Token: 0x04003163 RID: 12643
	private int _currentWave;
}
