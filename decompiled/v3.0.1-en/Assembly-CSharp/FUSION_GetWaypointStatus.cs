using System;
using HutongGames.PlayMaker;

// Token: 0x02000685 RID: 1669
[ActionCategory("Fusion Tutorial")]
public class FUSION_GetWaypointStatus : FsmStateAction
{
	// Token: 0x060033CE RID: 13262 RVA: 0x00125EC8 File Offset: 0x001240C8
	public override void OnEnter()
	{
		base.OnEnter();
		WaypointModel model = WaypointCatalog.Instance.GetModel(this.waypointID);
		if (model != null)
		{
			this.storeWasDiscovered.Value = CharacterManager.Instance.CurrentCharacter.ProgressFlagsRecord.WaypointIsDiscovered(model.region.id, model.id);
			this.storeWasUsed.Value = CharacterManager.Instance.CurrentCharacter.ProgressFlagsRecord.WaypointIsUsed(model.region.id, model.id);
		}
		base.Finish();
	}

	// Token: 0x04003BCB RID: 15307
	public int waypointID;

	// Token: 0x04003BCC RID: 15308
	public FsmBool storeWasDiscovered;

	// Token: 0x04003BCD RID: 15309
	public FsmBool storeWasUsed;
}
