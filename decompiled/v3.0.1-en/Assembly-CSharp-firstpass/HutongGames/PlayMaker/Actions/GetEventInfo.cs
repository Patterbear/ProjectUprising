using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007A7 RID: 1959
	[Tooltip("Gets info on the last event that caused a state change. See also Set Event Data action.")]
	[ActionCategory(ActionCategory.StateMachine)]
	public class GetEventInfo : FsmStateAction
	{
		// Token: 0x06003516 RID: 13590 RVA: 0x000E3984 File Offset: 0x000E1B84
		public override void Reset()
		{
			this.sentByGameObject = null;
			this.fsmName = null;
			this.getBoolData = null;
			this.getIntData = null;
			this.getFloatData = null;
			this.getVector2Data = null;
			this.getVector3Data = null;
			this.getStringData = null;
			this.getGameObjectData = null;
			this.getRectData = null;
			this.getQuaternionData = null;
			this.getMaterialData = null;
			this.getTextureData = null;
			this.getColorData = null;
			this.getObjectData = null;
		}

		// Token: 0x06003517 RID: 13591 RVA: 0x000E39FC File Offset: 0x000E1BFC
		public override void OnEnter()
		{
			if (Fsm.EventData.SentByFsm != null)
			{
				this.sentByGameObject.Value = Fsm.EventData.SentByFsm.GameObject;
				this.fsmName.Value = Fsm.EventData.SentByFsm.Name;
			}
			else
			{
				this.sentByGameObject.Value = null;
				this.fsmName.Value = string.Empty;
			}
			this.getBoolData.Value = Fsm.EventData.BoolData;
			this.getIntData.Value = Fsm.EventData.IntData;
			this.getFloatData.Value = Fsm.EventData.FloatData;
			this.getVector2Data.Value = Fsm.EventData.Vector2Data;
			this.getVector3Data.Value = Fsm.EventData.Vector3Data;
			this.getStringData.Value = Fsm.EventData.StringData;
			this.getGameObjectData.Value = Fsm.EventData.GameObjectData;
			this.getRectData.Value = Fsm.EventData.RectData;
			this.getQuaternionData.Value = Fsm.EventData.QuaternionData;
			this.getMaterialData.Value = Fsm.EventData.MaterialData;
			this.getTextureData.Value = Fsm.EventData.TextureData;
			this.getColorData.Value = Fsm.EventData.ColorData;
			this.getObjectData.Value = Fsm.EventData.ObjectData;
			base.Finish();
		}

		// Token: 0x04002364 RID: 9060
		[UIHint(UIHint.Variable)]
		public FsmGameObject sentByGameObject;

		// Token: 0x04002365 RID: 9061
		[UIHint(UIHint.Variable)]
		public FsmString fsmName;

		// Token: 0x04002366 RID: 9062
		[UIHint(UIHint.Variable)]
		public FsmBool getBoolData;

		// Token: 0x04002367 RID: 9063
		[UIHint(UIHint.Variable)]
		public FsmInt getIntData;

		// Token: 0x04002368 RID: 9064
		[UIHint(UIHint.Variable)]
		public FsmFloat getFloatData;

		// Token: 0x04002369 RID: 9065
		[UIHint(UIHint.Variable)]
		public FsmVector2 getVector2Data;

		// Token: 0x0400236A RID: 9066
		[UIHint(UIHint.Variable)]
		public FsmVector3 getVector3Data;

		// Token: 0x0400236B RID: 9067
		[UIHint(UIHint.Variable)]
		public FsmString getStringData;

		// Token: 0x0400236C RID: 9068
		[UIHint(UIHint.Variable)]
		public FsmGameObject getGameObjectData;

		// Token: 0x0400236D RID: 9069
		[UIHint(UIHint.Variable)]
		public FsmRect getRectData;

		// Token: 0x0400236E RID: 9070
		[UIHint(UIHint.Variable)]
		public FsmQuaternion getQuaternionData;

		// Token: 0x0400236F RID: 9071
		[UIHint(UIHint.Variable)]
		public FsmMaterial getMaterialData;

		// Token: 0x04002370 RID: 9072
		[UIHint(UIHint.Variable)]
		public FsmTexture getTextureData;

		// Token: 0x04002371 RID: 9073
		[UIHint(UIHint.Variable)]
		public FsmColor getColorData;

		// Token: 0x04002372 RID: 9074
		[UIHint(UIHint.Variable)]
		public FsmObject getObjectData;
	}
}
