using System;
using System.Collections;
using EB.Sparx;

// Token: 0x020005F7 RID: 1527
public abstract class SecureCharacterRecordEntry : ICharacterRecordEntry
{
	// Token: 0x06003091 RID: 12433 RVA: 0x00116C18 File Offset: 0x00114E18
	public SecureCharacterRecordEntry(CharacterRecord characterRecord)
	{
		this._characterRecord = characterRecord;
	}

	// Token: 0x17000703 RID: 1795
	// (get) Token: 0x06003092 RID: 12434 RVA: 0x00116C28 File Offset: 0x00114E28
	// (set) Token: 0x06003093 RID: 12435 RVA: 0x00116C30 File Offset: 0x00114E30
	public bool IsDirty { get; protected set; }

	// Token: 0x06003094 RID: 12436 RVA: 0x00116C3C File Offset: 0x00114E3C
	public virtual void Update(Action<eResponseCode> callback = null, bool alwaysUpdate = false)
	{
	}

	// Token: 0x06003095 RID: 12437 RVA: 0x00116C40 File Offset: 0x00114E40
	public virtual void Load(Hashtable newData)
	{
	}

	// Token: 0x06003096 RID: 12438 RVA: 0x00116C44 File Offset: 0x00114E44
	public static int GetNextUID()
	{
		return Guid.NewGuid().GetHashCode();
	}

	// Token: 0x06003097 RID: 12439
	public abstract void Initialize();

	// Token: 0x06003098 RID: 12440
	public abstract void PrepareData();

	// Token: 0x06003099 RID: 12441
	public abstract void SaveUniqueData(Hashtable record);

	// Token: 0x0600309A RID: 12442
	public abstract void LoadUniqueData(Hashtable record);

	// Token: 0x04003937 RID: 14647
	protected CharacterRecord _characterRecord;
}
