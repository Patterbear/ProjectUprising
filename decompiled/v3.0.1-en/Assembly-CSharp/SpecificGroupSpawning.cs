using System;
using System.Collections.Generic;

// Token: 0x020004AF RID: 1199
public class SpecificGroupSpawning : ISpawningLogic
{
	// Token: 0x17000578 RID: 1400
	// (get) Token: 0x06002701 RID: 9985 RVA: 0x000E8B10 File Offset: 0x000E6D10
	public int TotalWaves
	{
		get
		{
			return 1;
		}
	}

	// Token: 0x17000579 RID: 1401
	// (get) Token: 0x06002702 RID: 9986 RVA: 0x000E8B14 File Offset: 0x000E6D14
	public bool HasMoreToSpawn
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06002703 RID: 9987 RVA: 0x000E8B18 File Offset: 0x000E6D18
	public void SetWave(int wave)
	{
	}

	// Token: 0x06002704 RID: 9988 RVA: 0x000E8B1C File Offset: 0x000E6D1C
	public CharacterModel GetModelToSpawn()
	{
		CharacterModel result = this._spawnCombination[this._currentModel];
		this._currentModel++;
		if (this._currentModel >= this._spawnCombination.Length)
		{
			this._currentModel = 0;
		}
		return result;
	}

	// Token: 0x06002705 RID: 9989 RVA: 0x000E8B68 File Offset: 0x000E6D68
	public void CreateCombination()
	{
	}

	// Token: 0x06002706 RID: 9990 RVA: 0x000E8B6C File Offset: 0x000E6D6C
	public SpawnCombination GetCombination()
	{
		return this._spawnCombination;
	}

	// Token: 0x06002707 RID: 9991 RVA: 0x000E8B74 File Offset: 0x000E6D74
	public void SetCombination(SpawnCombination combination)
	{
		this._spawnCombination = combination;
	}

	// Token: 0x06002708 RID: 9992 RVA: 0x000E8B80 File Offset: 0x000E6D80
	public List<List<CharacterModel>> GetCombinationsAvailable()
	{
		List<List<CharacterModel>> list = new List<List<CharacterModel>>();
		List<CharacterModel> models = new List<CharacterModel>();
		this._spawnCombination.ForEach(delegate(CharacterModel cm)
		{
			models.Add(cm);
		});
		list.Add(models);
		return list;
	}

	// Token: 0x06002709 RID: 9993 RVA: 0x000E8BC8 File Offset: 0x000E6DC8
	public void SetData(SpawningData data)
	{
		this._spawnCombination = new SpawnCombination();
		this._currentModel = 0;
		SpecificGroupSpawning.SpecificGroupSpawningData specificGroupSpawningData = (SpecificGroupSpawning.SpecificGroupSpawningData)data;
		for (int i = 0; i < specificGroupSpawningData.characters.Length; i++)
		{
			this._spawnCombination.AddCharacter(specificGroupSpawningData.characters[i], null);
		}
	}

	// Token: 0x04003167 RID: 12647
	private SpawnCombination _spawnCombination;

	// Token: 0x04003168 RID: 12648
	private int _currentModel;

	// Token: 0x020004B0 RID: 1200
	public class SpecificGroupSpawningData : SpawningData
	{
		// Token: 0x04003169 RID: 12649
		public CharacterModel[] characters;
	}
}
