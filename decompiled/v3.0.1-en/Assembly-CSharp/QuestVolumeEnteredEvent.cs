using System;
using System.Reflection;

// Token: 0x020003FB RID: 1019
[VisibleAtDesignLevel]
public class QuestVolumeEnteredEvent : QuestEvent
{
	// Token: 0x06002174 RID: 8564 RVA: 0x000D0ACC File Offset: 0x000CECCC
	public QuestVolumeEnteredEvent(string volumeName)
	{
		this.volumeName = volumeName;
	}

	// Token: 0x06002175 RID: 8565 RVA: 0x000D0AE8 File Offset: 0x000CECE8
	public QuestVolumeEnteredEvent()
	{
	}

	// Token: 0x06002177 RID: 8567 RVA: 0x000D0B00 File Offset: 0x000CED00
	public override FieldInfo[] GetFieldInfo()
	{
		base.GetFieldInfo(ref QuestVolumeEnteredEvent._reflectionInfo);
		return QuestVolumeEnteredEvent._reflectionInfo;
	}

	// Token: 0x06002178 RID: 8568 RVA: 0x000D0B14 File Offset: 0x000CED14
	public static string GetTypeAsString()
	{
		if (QuestVolumeEnteredEvent._typeString == null)
		{
			QuestVolumeEnteredEvent._typeString = typeof(QuestVolumeEnteredEvent).ToString();
		}
		return QuestVolumeEnteredEvent._typeString;
	}

	// Token: 0x04001962 RID: 6498
	public string volumeName = string.Empty;

	// Token: 0x04001963 RID: 6499
	private static FieldInfo[] _reflectionInfo;

	// Token: 0x04001964 RID: 6500
	private static string _typeString;
}
