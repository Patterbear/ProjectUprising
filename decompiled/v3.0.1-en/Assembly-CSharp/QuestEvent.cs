using System;
using System.Reflection;

// Token: 0x020003F8 RID: 1016
[VisibleAtDesignLevel]
public abstract class QuestEvent : GameEvent
{
	// Token: 0x06002168 RID: 8552 RVA: 0x000D09F8 File Offset: 0x000CEBF8
	public QuestEvent(bool isLocal)
	{
		this._isLocal = isLocal;
	}

	// Token: 0x06002169 RID: 8553 RVA: 0x000D0A08 File Offset: 0x000CEC08
	public QuestEvent()
	{
	}

	// Token: 0x0600216A RID: 8554 RVA: 0x000D0A10 File Offset: 0x000CEC10
	public bool GetIsLocal()
	{
		return this._isLocal;
	}

	// Token: 0x0600216B RID: 8555
	public abstract FieldInfo[] GetFieldInfo();

	// Token: 0x0600216C RID: 8556 RVA: 0x000D0A18 File Offset: 0x000CEC18
	protected void GetFieldInfo(ref FieldInfo[] reflectionInfo)
	{
		if (reflectionInfo == null)
		{
			Type type = base.GetType();
			reflectionInfo = type.GetFields(BindingFlags.Instance | BindingFlags.Public);
		}
	}

	// Token: 0x0400195B RID: 6491
	private bool _isLocal;
}
