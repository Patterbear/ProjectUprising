using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000976 RID: 2422
public class DungeonMonstersHUDLogic : MonoBehaviour
{
	// Token: 0x0600490E RID: 18702 RVA: 0x00178EC4 File Offset: 0x001770C4
	public void DisplayMonsters(DungeonModel dungeon)
	{
		this.monsterText.text = string.Empty;
		bool flag = true;
		HashSet<string> hashSet = new HashSet<string>();
		this.DisplayMonsters(dungeon.GetDungeonLevelForParty(null), dungeon.monsterPackages, ref hashSet, ref flag);
	}

	// Token: 0x0600490F RID: 18703 RVA: 0x00178F00 File Offset: 0x00177100
	private void DisplayMonsters(int level, List<MonsterPackageModel> monsterPackages, ref HashSet<string> monsterNames, ref bool trySetMonsterImage)
	{
		if (monsterPackages == null)
		{
			return;
		}
		for (int i = 0; i < monsterPackages.Count; i++)
		{
			this.DisplaySet(level, monsterPackages[i].monsterSetsA, ref monsterNames, ref trySetMonsterImage);
			this.DisplaySet(level, monsterPackages[i].monsterSetsB, ref monsterNames, ref trySetMonsterImage);
		}
	}

	// Token: 0x06004910 RID: 18704 RVA: 0x00178F58 File Offset: 0x00177158
	private void DisplaySet(int level, List<MonsterPackageModel.MonsterSetInfo> monsterSets, ref HashSet<string> monsterNames, ref bool trySetMonsterImage)
	{
		for (int i = 0; i < monsterSets.Count; i++)
		{
			MonsterSetModel model = monsterSets[i].model;
			if (null != model)
			{
				for (int j = 0; j < model.monsters.Count; j++)
				{
					MonsterSetModel.MonsterInfo monsterInfo = model.monsters[j];
					if (monsterInfo != null && null != monsterInfo.model)
					{
						string displayName = monsterInfo.model.displayNamesLevelSpecific.GetForLevel(level).displayName;
						string localizedString = GlobalStringData.GetLocalizedString(displayName, true);
						if (monsterNames.Add(localizedString))
						{
							this.monsterText.LiteralText = ((!string.IsNullOrEmpty(this.monsterText.text)) ? (this.monsterText.text + "\n" + localizedString) : localizedString);
							if (trySetMonsterImage && null != this.monsterImage)
							{
								trySetMonsterImage = false;
								this.monsterImage.LoadMainTexture(monsterInfo.model.ResourcePortraitPath);
							}
						}
					}
				}
			}
		}
	}

	// Token: 0x04004E47 RID: 20039
	public UITextureAsync monsterImage;

	// Token: 0x04004E48 RID: 20040
	public UILabel monsterText;
}
