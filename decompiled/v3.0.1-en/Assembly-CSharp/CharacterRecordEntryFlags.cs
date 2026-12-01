using System;
using System.Collections;
using System.Collections.Generic;
using EB;

// Token: 0x020005ED RID: 1517
public class CharacterRecordEntryFlags : ICharacterRecordEntry
{
	// Token: 0x06003029 RID: 12329 RVA: 0x001146B0 File Offset: 0x001128B0
	public void FlagSet(int guid, bool val)
	{
		if (guid != 0 && (!this.flags.ContainsKey(guid) || this.flags[guid] != val))
		{
			this.flags[guid] = val;
			CharacterManager.Instance.UpdateCharacter(CharacterManager.Instance.CurrentCharacter, UIWindowingSystem.Instance.IsFullScreenUp, null, true, false);
		}
	}

	// Token: 0x0600302A RID: 12330 RVA: 0x00114714 File Offset: 0x00112914
	public bool FlagCheck(int guid)
	{
		return this.flags.ContainsKey(guid) && this.flags[guid];
	}

	// Token: 0x0600302B RID: 12331 RVA: 0x00114738 File Offset: 0x00112938
	public void SaveUniqueData(Hashtable record)
	{
		record["FlagsNum"] = this.flags.Count;
		int num = 0;
		foreach (KeyValuePair<int, bool> keyValuePair in this.flags)
		{
			record["FlagsGuid_" + num] = keyValuePair.Key;
			record["FlagsValue_" + num] = keyValuePair.Value;
			num++;
		}
	}

	// Token: 0x0600302C RID: 12332 RVA: 0x001147FC File Offset: 0x001129FC
	public void LoadUniqueData(Hashtable record)
	{
		this.flags = new Dictionary<int, bool>();
		int num = Dot.Integer("FlagsNum", record, 0);
		for (int i = 0; i < num; i++)
		{
			int num2 = Dot.Integer("FlagsGuid_" + i, record, -1);
			bool value = Dot.Bool("FlagsValue_" + i, record, false);
			if (num2 != -1)
			{
				this.flags[num2] = value;
			}
		}
	}

	// Token: 0x0600302D RID: 12333 RVA: 0x00114878 File Offset: 0x00112A78
	public void Initialize()
	{
	}

	// Token: 0x0600302E RID: 12334 RVA: 0x0011487C File Offset: 0x00112A7C
	public void PrepareData()
	{
	}

	// Token: 0x040038E7 RID: 14567
	private Dictionary<int, bool> flags = new Dictionary<int, bool>();
}
