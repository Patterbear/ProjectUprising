using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020004A9 RID: 1193
public class DRSpawning : ISpawningLogic
{
	// Token: 0x17000570 RID: 1392
	// (get) Token: 0x060026D2 RID: 9938 RVA: 0x000E7F78 File Offset: 0x000E6178
	public int TotalWaves
	{
		get
		{
			return 0;
		}
	}

	// Token: 0x17000571 RID: 1393
	// (get) Token: 0x060026D3 RID: 9939 RVA: 0x000E7F7C File Offset: 0x000E617C
	public bool HasMoreToSpawn
	{
		get
		{
			return this._currentModelIndex < this._selectedCombination.Length;
		}
	}

	// Token: 0x060026D4 RID: 9940 RVA: 0x000E7F94 File Offset: 0x000E6194
	public int GetBestDR()
	{
		return this._currentDR;
	}

	// Token: 0x060026D5 RID: 9941 RVA: 0x000E7F9C File Offset: 0x000E619C
	public List<List<CharacterModel>> GetCombinationsAvailable()
	{
		return this._combinationTable;
	}

	// Token: 0x060026D6 RID: 9942 RVA: 0x000E7FA4 File Offset: 0x000E61A4
	public void GetData(ref int minCount, ref int maxCount, ref int minDR, ref int maxDR)
	{
		minCount = this._data.maxCount;
		maxCount = this._data.minCount;
		minDR = this._data.maxSingleDR;
		maxDR = this._data.minSingleDR;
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

	// Token: 0x060026D7 RID: 9943 RVA: 0x000E80CC File Offset: 0x000E62CC
	public void CreateCombination()
	{
		this.SelectCombination();
	}

	// Token: 0x060026D8 RID: 9944 RVA: 0x000E80D4 File Offset: 0x000E62D4
	public SpawnCombination GetCombination()
	{
		return this._selectedCombination;
	}

	// Token: 0x060026D9 RID: 9945 RVA: 0x000E80DC File Offset: 0x000E62DC
	public void SetCombination(SpawnCombination combination)
	{
		this._selectedCombination = combination;
	}

	// Token: 0x060026DA RID: 9946 RVA: 0x000E80E8 File Offset: 0x000E62E8
	public CharacterModel GetModelToSpawn()
	{
		CharacterModel result = (this._currentModelIndex >= this._selectedCombination.Length) ? null : this._selectedCombination[this._currentModelIndex];
		this._currentModelIndex++;
		return result;
	}

	// Token: 0x060026DB RID: 9947 RVA: 0x000E8134 File Offset: 0x000E6334
	public void SetWave(int wave)
	{
	}

	// Token: 0x060026DC RID: 9948 RVA: 0x000E8138 File Offset: 0x000E6338
	public void SetData(SpawningData spawningData)
	{
		this._data = (DRSpawning.DRSpawningData)spawningData;
		this._currentDR = 0;
		this.SelectValidMonsters();
		this.CreateTable();
	}

	// Token: 0x060026DD RID: 9949 RVA: 0x000E815C File Offset: 0x000E635C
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
	}

	// Token: 0x060026DE RID: 9950 RVA: 0x000E81D4 File Offset: 0x000E63D4
	private void CreateTable()
	{
		Queue<List<CharacterModel>> queue = new Queue<List<CharacterModel>>();
		foreach (CharacterModel item in this._spawnableMonsters)
		{
			queue.Enqueue(new List<CharacterModel>
			{
				item
			});
		}
		int num = 0;
		while (queue.Count > 0)
		{
			if (num > 10000)
			{
				Debug.LogWarning(string.Concat(new object[]
				{
					"Too many interations on DR spawning for ",
					this._data.monsterSetModel.setName,
					" at DR ",
					this._data.DR
				}));
				break;
			}
			List<CharacterModel> list = queue.Dequeue();
			if (list.Count >= this._data.minCount && list.Count <= this._data.maxCount)
			{
				int num2 = 0;
				foreach (CharacterModel characterModel in list)
				{
					num2 += characterModel.difficultyRating;
				}
				if (this._currentDR == 0)
				{
					this._currentDR = num2;
					this._combinationTable = new List<List<CharacterModel>>();
					list.Reverse();
					this._combinationTable.Add(list);
				}
				else if (Mathf.Abs(num2 - this._data.DR) <= Mathf.Abs(this._currentDR - this._data.DR))
				{
					if (num2 != this._currentDR)
					{
						this._currentDR = num2;
						this._combinationTable.Clear();
					}
					list.Reverse();
					this._combinationTable.Add(list);
				}
				else if (Mathf.Abs(num2 - this._data.DR) <= Mathf.Abs(this._currentDR - this._data.DR) && num2 > this._currentDR)
				{
					continue;
				}
			}
			if (list.Count != this._data.maxCount)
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
				num++;
			}
		}
		if (this._combinationTable.Count == 0)
		{
		}
	}

	// Token: 0x060026DF RID: 9951 RVA: 0x000E8530 File Offset: 0x000E6730
	private void SelectValidMonsters()
	{
		this._spawnableMonsters = new List<CharacterModel>();
		if (this._data.monsterSetModel == null)
		{
			Debug.LogError("Monster set model is null. Cannot spawn.");
			return;
		}
		foreach (MonsterSetModel.MonsterInfo monsterInfo in this._data.monsterSetModel.monsters)
		{
			CharacterModel model = monsterInfo.model;
			if (!(model == null))
			{
				if (model.difficultyRating <= 0)
				{
					Debug.LogWarning(string.Concat(new object[]
					{
						model.name,
						" has a DR <= 0 (",
						model.difficultyRating,
						"). Cannot spawn."
					}));
				}
				else if (model.difficultyRating >= this._data.minSingleDR && model.difficultyRating <= this._data.maxSingleDR && model.difficultyRating <= this._data.DR)
				{
					this._spawnableMonsters.Add(model);
				}
			}
		}
		this._spawnableMonsters.Sort((CharacterModel x, CharacterModel y) => x.difficultyRating - y.difficultyRating);
	}

	// Token: 0x04003154 RID: 12628
	private DRSpawning.DRSpawningData _data;

	// Token: 0x04003155 RID: 12629
	private List<CharacterModel> _spawnableMonsters = new List<CharacterModel>();

	// Token: 0x04003156 RID: 12630
	private int _currentDR;

	// Token: 0x04003157 RID: 12631
	private List<List<CharacterModel>> _combinationTable = new List<List<CharacterModel>>();

	// Token: 0x04003158 RID: 12632
	private SpawnCombination _selectedCombination;

	// Token: 0x04003159 RID: 12633
	private int _currentModelIndex;

	// Token: 0x020004AA RID: 1194
	public class DRSpawningData : SpawningData
	{
		// Token: 0x0400315B RID: 12635
		public MonsterSetModel monsterSetModel;

		// Token: 0x0400315C RID: 12636
		public int DR;

		// Token: 0x0400315D RID: 12637
		public int minCount;

		// Token: 0x0400315E RID: 12638
		public int maxCount;

		// Token: 0x0400315F RID: 12639
		public int minSingleDR;

		// Token: 0x04003160 RID: 12640
		public int maxSingleDR;
	}
}
