using System;
using System.Collections.Generic;
using EB;
using EB.Replication;
using EB.Sparx;

// Token: 0x020004AE RID: 1198
public class SpawnCombination : EB.Replication.ISerializable
{
	// Token: 0x060026F9 RID: 9977 RVA: 0x000E89B4 File Offset: 0x000E6BB4
	public SpawnCombination()
	{
		this._characters = new List<CharacterModel>();
		this._serverData = new List<SocketData.CharacterData>();
	}

	// Token: 0x17000576 RID: 1398
	// (get) Token: 0x060026FA RID: 9978 RVA: 0x000E89D4 File Offset: 0x000E6BD4
	public int Length
	{
		get
		{
			return this._characters.Count;
		}
	}

	// Token: 0x17000577 RID: 1399
	public CharacterModel this[int index]
	{
		get
		{
			return this._characters[index];
		}
	}

	// Token: 0x060026FC RID: 9980 RVA: 0x000E89F4 File Offset: 0x000E6BF4
	public void AddCharacter(CharacterModel character, SocketData.CharacterData serverCharacter = null)
	{
		this._characters.Add(character);
		this._serverData.Add(serverCharacter);
	}

	// Token: 0x060026FD RID: 9981 RVA: 0x000E8A10 File Offset: 0x000E6C10
	public SocketData.CharacterData GetCharacterData(int index)
	{
		return this._serverData[index];
	}

	// Token: 0x060026FE RID: 9982 RVA: 0x000E8A20 File Offset: 0x000E6C20
	public void ForEach(System.Action<CharacterModel> action)
	{
		for (int i = 0; i < this._characters.Count; i++)
		{
			action(this._characters[i]);
		}
	}

	// Token: 0x060026FF RID: 9983 RVA: 0x000E8A5C File Offset: 0x000E6C5C
	public void Serialize(BitStream bs)
	{
		if (bs.isReading)
		{
			int num = 0;
			bs.Serialize(ref num);
			this._characters.Capacity = num;
			for (int i = 0; i < num; i++)
			{
				int id = 0;
				bs.Serialize(ref id);
				this._characters.Add(CharacterCatalog.Instance.GetModel(id));
			}
		}
		else
		{
			int count = this._characters.Count;
			bs.Serialize(ref count);
			for (int j = 0; j < count; j++)
			{
				int id2 = this._characters[j].GetId();
				bs.Serialize(ref id2);
			}
		}
	}

	// Token: 0x04003165 RID: 12645
	private List<CharacterModel> _characters;

	// Token: 0x04003166 RID: 12646
	private List<SocketData.CharacterData> _serverData;
}
