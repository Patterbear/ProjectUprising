using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000873 RID: 2163
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Sets Event Data before sending an event. Get the Event Data, along with sender information, using Get Event Info action.")]
	public class SetEventData : FsmStateAction
	{
		// Token: 0x06003876 RID: 14454 RVA: 0x000EE948 File Offset: 0x000ECB48
		public override void Reset()
		{
			this.setGameObjectData = new FsmGameObject
			{
				UseVariable = true
			};
			this.setIntData = new FsmInt
			{
				UseVariable = true
			};
			this.setFloatData = new FsmFloat
			{
				UseVariable = true
			};
			this.setStringData = new FsmString
			{
				UseVariable = true
			};
			this.setBoolData = new FsmBool
			{
				UseVariable = true
			};
			this.setVector2Data = new FsmVector2
			{
				UseVariable = true
			};
			this.setVector3Data = new FsmVector3
			{
				UseVariable = true
			};
			this.setRectData = new FsmRect
			{
				UseVariable = true
			};
			this.setQuaternionData = new FsmQuaternion
			{
				UseVariable = true
			};
			this.setColorData = new FsmColor
			{
				UseVariable = true
			};
			this.setMaterialData = new FsmMaterial
			{
				UseVariable = true
			};
			this.setTextureData = new FsmTexture
			{
				UseVariable = true
			};
			this.setObjectData = new FsmObject
			{
				UseVariable = true
			};
		}

		// Token: 0x06003877 RID: 14455 RVA: 0x000EEA74 File Offset: 0x000ECC74
		public override void OnEnter()
		{
			Fsm.EventData.BoolData = this.setBoolData.Value;
			Fsm.EventData.IntData = this.setIntData.Value;
			Fsm.EventData.FloatData = this.setFloatData.Value;
			Fsm.EventData.Vector2Data = this.setVector2Data.Value;
			Fsm.EventData.Vector3Data = this.setVector3Data.Value;
			Fsm.EventData.StringData = this.setStringData.Value;
			Fsm.EventData.GameObjectData = this.setGameObjectData.Value;
			Fsm.EventData.RectData = this.setRectData.Value;
			Fsm.EventData.QuaternionData = this.setQuaternionData.Value;
			Fsm.EventData.ColorData = this.setColorData.Value;
			Fsm.EventData.MaterialData = this.setMaterialData.Value;
			Fsm.EventData.TextureData = this.setTextureData.Value;
			Fsm.EventData.ObjectData = this.setObjectData.Value;
			base.Finish();
		}

		// Token: 0x040026F8 RID: 9976
		public FsmGameObject setGameObjectData;

		// Token: 0x040026F9 RID: 9977
		public FsmInt setIntData;

		// Token: 0x040026FA RID: 9978
		public FsmFloat setFloatData;

		// Token: 0x040026FB RID: 9979
		public FsmString setStringData;

		// Token: 0x040026FC RID: 9980
		public FsmBool setBoolData;

		// Token: 0x040026FD RID: 9981
		public FsmVector2 setVector2Data;

		// Token: 0x040026FE RID: 9982
		public FsmVector3 setVector3Data;

		// Token: 0x040026FF RID: 9983
		public FsmRect setRectData;

		// Token: 0x04002700 RID: 9984
		public FsmQuaternion setQuaternionData;

		// Token: 0x04002701 RID: 9985
		public FsmColor setColorData;

		// Token: 0x04002702 RID: 9986
		public FsmMaterial setMaterialData;

		// Token: 0x04002703 RID: 9987
		public FsmTexture setTextureData;

		// Token: 0x04002704 RID: 9988
		public FsmObject setObjectData;
	}
}
