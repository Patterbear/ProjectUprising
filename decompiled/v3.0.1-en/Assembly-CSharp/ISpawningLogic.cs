using System;
using System.Collections.Generic;

// Token: 0x020004AB RID: 1195
public interface ISpawningLogic
{
	// Token: 0x17000572 RID: 1394
	// (get) Token: 0x060026E2 RID: 9954
	int TotalWaves { get; }

	// Token: 0x17000573 RID: 1395
	// (get) Token: 0x060026E3 RID: 9955
	bool HasMoreToSpawn { get; }

	// Token: 0x060026E4 RID: 9956
	CharacterModel GetModelToSpawn();

	// Token: 0x060026E5 RID: 9957
	void CreateCombination();

	// Token: 0x060026E6 RID: 9958
	SpawnCombination GetCombination();

	// Token: 0x060026E7 RID: 9959
	void SetCombination(SpawnCombination combination);

	// Token: 0x060026E8 RID: 9960
	void SetData(SpawningData data);

	// Token: 0x060026E9 RID: 9961
	List<List<CharacterModel>> GetCombinationsAvailable();

	// Token: 0x060026EA RID: 9962
	void SetWave(int wave);
}
