using System;
using System.Reflection;

// Token: 0x020003FA RID: 1018
[VisibleAtDesignLevel]
public class QuestPlayerAbilityCastEvent : QuestEvent
{
	// Token: 0x06002172 RID: 8562 RVA: 0x000D0A74 File Offset: 0x000CEC74
	public QuestPlayerAbilityCastEvent(AbilityModel model)
	{
		this.abilityName = model.abilityName;
		this.slot = model.slotNumber;
		this.line = model.line;
		this.gesture = model.gesture;
	}

	// Token: 0x06002173 RID: 8563 RVA: 0x000D0AB8 File Offset: 0x000CECB8
	public override FieldInfo[] GetFieldInfo()
	{
		base.GetFieldInfo(ref QuestPlayerAbilityCastEvent._reflectionInfo);
		return QuestPlayerAbilityCastEvent._reflectionInfo;
	}

	// Token: 0x0400195D RID: 6493
	public string abilityName;

	// Token: 0x0400195E RID: 6494
	public eSlotNumber slot;

	// Token: 0x0400195F RID: 6495
	public string line;

	// Token: 0x04001960 RID: 6496
	public AbilityModel.eGesture gesture;

	// Token: 0x04001961 RID: 6497
	private static FieldInfo[] _reflectionInfo;
}
