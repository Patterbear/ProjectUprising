using System;
using System.Collections.Generic;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x02000655 RID: 1621
[ActionCategory("Fusion AI")]
public class FUSION_SelectCharacterToSpawn : FsmStateAction
{
	// Token: 0x06003352 RID: 13138 RVA: 0x00124304 File Offset: 0x00122504
	public override void OnEnter()
	{
		base.OnEnter();
		Controller component = base.Owner.GetComponent<Controller>();
		if (component == null)
		{
			base.Finish();
			return;
		}
		List<CharacterModel> list = new List<CharacterModel>();
		for (int i = 0; i < this.characterIDs.Length; i++)
		{
			list.Add(CharacterCatalog.Instance.GetModel(this.characterIDs[i]));
		}
		HashSet<CharacterModel> hashSet = new HashSet<CharacterModel>();
		for (int j = 0; j < component.SpawnedCharacters.Count; j++)
		{
			if (component.SpawnedCharacters[j] != null)
			{
				hashSet.Add(component.SpawnedCharacters[j].CharacterModel);
			}
		}
		if (this.oneOfEach.Value)
		{
			CharacterModel model;
			foreach (CharacterModel model2 in hashSet)
			{
				model = model2;
				list.RemoveAll((CharacterModel match) => match == model);
			}
		}
		if (list.Count == 0)
		{
			this.storeResult.Value = -1;
		}
		else
		{
			int id = list[UnityEngine.Random.Range(0, list.Count)].GetId();
			this.storeResult.Value = Array.IndexOf<int>(this.characterIDs, id);
		}
		base.Finish();
	}

	// Token: 0x04003B48 RID: 15176
	public int[] characterIDs = new int[0];

	// Token: 0x04003B49 RID: 15177
	public FsmBool oneOfEach;

	// Token: 0x04003B4A RID: 15178
	public FsmInt storeResult;
}
