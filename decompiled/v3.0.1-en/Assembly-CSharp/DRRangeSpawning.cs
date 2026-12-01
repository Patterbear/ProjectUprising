using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020004A7 RID: 1191
public class DRRangeSpawning : ISpawningLogic
{
	// Token: 0x1700056E RID: 1390
	// (get) Token: 0x060026C1 RID: 9921 RVA: 0x000E78E0 File Offset: 0x000E5AE0
	public int TotalWaves
	{
		get
		{
			return 0;
		}
	}

	// Token: 0x1700056F RID: 1391
	// (get) Token: 0x060026C2 RID: 9922 RVA: 0x000E78E4 File Offset: 0x000E5AE4
	public bool HasMoreToSpawn
	{
		get
		{
			return this._currentModelIndex < this._selectedCombination.Length;
		}
	}

	// Token: 0x060026C3 RID: 9923 RVA: 0x000E78FC File Offset: 0x000E5AFC
	public void GetBestDRRange(ref int maxDR, ref int minDR)
	{
		maxDR = this._currentMaxDR;
		minDR = this._currentMinDR;
	}

	// Token: 0x060026C4 RID: 9924 RVA: 0x000E7910 File Offset: 0x000E5B10
	public List<List<CharacterModel>> GetCombinationsAvailable()
	{
		return this._combinationTable;
	}

	// Token: 0x060026C5 RID: 9925 RVA: 0x000E7918 File Offset: 0x000E5B18
	public void GetData(ref int minCount, ref int maxCount, ref int minDR, ref int maxDR)
	{
		minCount = this._maxCount;
		maxCount = this._minCount;
		minDR = this._maxDR;
		maxDR = this._minDR;
		foreach (List<CharacterModel> list in this._combinationTable)
		{
			int num = 0;
			foreach (CharacterModel characterModel in list)
			{
				if (characterModel.difficultyRating < minDR)
				{
					minDR = characterModel.difficultyRating;
				}
				if (characterModel.difficultyRating > maxDR)
				{
					maxDR = characterModel.difficultyRating;
				}
				num++;
			}
			if (num < minCount)
			{
				minCount = num;
			}
			if (num > maxCount)
			{
				maxCount = num;
			}
		}
	}

	// Token: 0x060026C6 RID: 9926 RVA: 0x000E7A2C File Offset: 0x000E5C2C
	public void CreateCombination()
	{
		this.SelectCombination();
	}

	// Token: 0x060026C7 RID: 9927 RVA: 0x000E7A34 File Offset: 0x000E5C34
	public SpawnCombination GetCombination()
	{
		return this._selectedCombination;
	}

	// Token: 0x060026C8 RID: 9928 RVA: 0x000E7A3C File Offset: 0x000E5C3C
	public void SetCombination(SpawnCombination combination)
	{
		this._selectedCombination = combination;
	}

	// Token: 0x060026C9 RID: 9929 RVA: 0x000E7A48 File Offset: 0x000E5C48
	public CharacterModel GetModelToSpawn()
	{
		if (this._spawnableMonsters.Count == 0 || this._selectedCombination == null)
		{
			DebugSystem.Log("Data in spawner invalid! Impossible to spawn.", LogType.Log);
			return null;
		}
		CharacterModel result = (this._currentModelIndex >= this._selectedCombination.Length) ? null : this._selectedCombination[this._currentModelIndex];
		this._currentModelIndex++;
		return result;
	}

	// Token: 0x060026CA RID: 9930 RVA: 0x000E7ABC File Offset: 0x000E5CBC
	public void SetData(SpawningData spawningData)
	{
		DRRangeSpawning.DRRangeSpawningData drrangeSpawningData = (DRRangeSpawning.DRRangeSpawningData)spawningData;
		this._monsterSetModel = drrangeSpawningData.monsterSet;
		this._minTotalDifficultyRating = drrangeSpawningData.minTotalDR;
		this._maxTotalDifficultyRating = drrangeSpawningData.maxTotalDR;
		this._currentMinDR = 0;
		this._currentMaxDR = int.MaxValue;
		this._minCount = drrangeSpawningData.minCount;
		this._maxCount = drrangeSpawningData.maxCount;
		this._minDR = drrangeSpawningData.minSingleDR;
		this._maxDR = drrangeSpawningData.maxSingleDR;
		this.SelectValidMonsters();
		this.CreateTable();
	}

	// Token: 0x060026CB RID: 9931 RVA: 0x000E7B44 File Offset: 0x000E5D44
	public void SetWave(int wave)
	{
	}

	// Token: 0x060026CC RID: 9932 RVA: 0x000E7B48 File Offset: 0x000E5D48
	private void SelectCombination()
	{
		if (this._combinationTable.Count > 0)
		{
			this._currentModelIndex = 0;
			this._selectedCombination = new SpawnCombination();
			List<CharacterModel> list = this._combinationTable[UnityEngine.Random.Range(0, this._combinationTable.Count)];
			for (int i = 0; i < list.Count; i++)
			{
				this._selectedCombination.AddCharacter(list[i], null);
			}
		}
		else
		{
			this._selectedCombination = null;
		}
	}

	// Token: 0x060026CD RID: 9933 RVA: 0x000E7BCC File Offset: 0x000E5DCC
	private void CreateTable()
	{
		Queue<List<CharacterModel>> queue = new Queue<List<CharacterModel>>();
		this._combinationTable = new List<List<CharacterModel>>();
		this._currentMaxDR = 0;
		this._currentMinDR = int.MaxValue;
		foreach (CharacterModel item in this._spawnableMonsters)
		{
			queue.Enqueue(new List<CharacterModel>
			{
				item
			});
		}
		while (queue.Count > 0)
		{
			List<CharacterModel> list = queue.Dequeue();
			if (list.Count >= this._minCount && list.Count <= this._maxCount)
			{
				int num = 0;
				foreach (CharacterModel characterModel in list)
				{
					num += characterModel.difficultyRating;
				}
				if (num >= this._minTotalDifficultyRating && num <= this._maxTotalDifficultyRating)
				{
					if (num < this._currentMinDR)
					{
						this._currentMinDR = num;
					}
					if (num > this._currentMaxDR)
					{
						this._currentMaxDR = num;
					}
					list.Reverse();
					this._combinationTable.Add(list);
				}
				if (num >= this._maxTotalDifficultyRating)
				{
					continue;
				}
			}
			if (list.Count != this._maxCount)
			{
				foreach (CharacterModel characterModel2 in this._spawnableMonsters)
				{
					if (list[list.Count - 1].difficultyRating < characterModel2.difficultyRating || (list[list.Count - 1].difficultyRating == characterModel2.difficultyRating && string.Compare(list[list.Count - 1].name, characterModel2.name) <= 0))
					{
						queue.Enqueue(new List<CharacterModel>(list)
						{
							characterModel2
						});
					}
				}
			}
		}
	}

	// Token: 0x060026CE RID: 9934 RVA: 0x000E7E50 File Offset: 0x000E6050
	private void SelectValidMonsters()
	{
		this._spawnableMonsters = new List<CharacterModel>();
		if (this._monsterSetModel == null)
		{
			Debug.LogError("Monster set model is null. Cannot spawn.");
			return;
		}
		foreach (MonsterSetModel.MonsterInfo monsterInfo in this._monsterSetModel.monsters)
		{
			CharacterModel model = monsterInfo.model;
			if (model.difficultyRating >= this._minDR && model.difficultyRating <= this._maxDR)
			{
				this._spawnableMonsters.Add(model);
			}
		}
		this._spawnableMonsters.Sort((CharacterModel x, CharacterModel y) => x.difficultyRating - y.difficultyRating);
	}

	// Token: 0x0400313F RID: 12607
	private int _minTotalDifficultyRating;

	// Token: 0x04003140 RID: 12608
	private int _maxTotalDifficultyRating;

	// Token: 0x04003141 RID: 12609
	private int _minCount;

	// Token: 0x04003142 RID: 12610
	private int _maxCount;

	// Token: 0x04003143 RID: 12611
	private int _minDR;

	// Token: 0x04003144 RID: 12612
	private int _maxDR;

	// Token: 0x04003145 RID: 12613
	private List<CharacterModel> _spawnableMonsters = new List<CharacterModel>();

	// Token: 0x04003146 RID: 12614
	private MonsterSetModel _monsterSetModel;

	// Token: 0x04003147 RID: 12615
	private int _currentMinDR;

	// Token: 0x04003148 RID: 12616
	private int _currentMaxDR = int.MaxValue;

	// Token: 0x04003149 RID: 12617
	private List<List<CharacterModel>> _combinationTable = new List<List<CharacterModel>>();

	// Token: 0x0400314A RID: 12618
	private SpawnCombination _selectedCombination;

	// Token: 0x0400314B RID: 12619
	private int _currentModelIndex;

	// Token: 0x020004A8 RID: 1192
	public class DRRangeSpawningData : SpawningData
	{
		// Token: 0x0400314D RID: 12621
		public MonsterSetModel monsterSet;

		// Token: 0x0400314E RID: 12622
		public int minTotalDR;

		// Token: 0x0400314F RID: 12623
		public int maxTotalDR;

		// Token: 0x04003150 RID: 12624
		public int minCount;

		// Token: 0x04003151 RID: 12625
		public int maxCount;

		// Token: 0x04003152 RID: 12626
		public int minSingleDR;

		// Token: 0x04003153 RID: 12627
		public int maxSingleDR;
	}
}
