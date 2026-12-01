using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000860 RID: 2144
	[Tooltip("Sends a Message to a Game Object. See Unity docs for SendMessage.")]
	[ActionCategory(ActionCategory.ScriptControl)]
	public class SendMessage : FsmStateAction
	{
		// Token: 0x06003825 RID: 14373 RVA: 0x000ED8A0 File Offset: 0x000EBAA0
		public override void Reset()
		{
			this.gameObject = null;
			this.delivery = SendMessage.MessageType.SendMessage;
			this.options = SendMessageOptions.DontRequireReceiver;
			this.functionCall = null;
		}

		// Token: 0x06003826 RID: 14374 RVA: 0x000ED8C0 File Offset: 0x000EBAC0
		public override void OnEnter()
		{
			this.DoSendMessage();
			base.Finish();
		}

		// Token: 0x06003827 RID: 14375 RVA: 0x000ED8D0 File Offset: 0x000EBAD0
		private void DoSendMessage()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			object obj = null;
			string parameterType = this.functionCall.ParameterType;
			switch (parameterType)
			{
			case "bool":
				obj = this.functionCall.BoolParameter.Value;
				break;
			case "int":
				obj = this.functionCall.IntParameter.Value;
				break;
			case "float":
				obj = this.functionCall.FloatParameter.Value;
				break;
			case "string":
				obj = this.functionCall.StringParameter.Value;
				break;
			case "Vector2":
				obj = this.functionCall.Vector2Parameter.Value;
				break;
			case "Vector3":
				obj = this.functionCall.Vector3Parameter.Value;
				break;
			case "Rect":
				obj = this.functionCall.RectParamater.Value;
				break;
			case "GameObject":
				obj = this.functionCall.GameObjectParameter.Value;
				break;
			case "Material":
				obj = this.functionCall.MaterialParameter.Value;
				break;
			case "Texture":
				obj = this.functionCall.TextureParameter.Value;
				break;
			case "Color":
				obj = this.functionCall.ColorParameter.Value;
				break;
			case "Quaternion":
				obj = this.functionCall.QuaternionParameter.Value;
				break;
			case "Object":
				obj = this.functionCall.ObjectParameter.Value;
				break;
			}
			switch (this.delivery)
			{
			case SendMessage.MessageType.SendMessage:
				ownerDefaultTarget.SendMessage(this.functionCall.FunctionName, obj, this.options);
				return;
			case SendMessage.MessageType.SendMessageUpwards:
				ownerDefaultTarget.SendMessageUpwards(this.functionCall.FunctionName, obj, this.options);
				return;
			case SendMessage.MessageType.BroadcastMessage:
				ownerDefaultTarget.BroadcastMessage(this.functionCall.FunctionName, obj, this.options);
				return;
			default:
				return;
			}
		}

		// Token: 0x040026B7 RID: 9911
		[Tooltip("GameObject that sends the message.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040026B8 RID: 9912
		[Tooltip("Where to send the message.\nSee Unity docs.")]
		public SendMessage.MessageType delivery;

		// Token: 0x040026B9 RID: 9913
		[Tooltip("Send options.\nSee Unity docs.")]
		public SendMessageOptions options;

		// Token: 0x040026BA RID: 9914
		[RequiredField]
		public FunctionCall functionCall;

		// Token: 0x02000861 RID: 2145
		public enum MessageType
		{
			// Token: 0x040026BD RID: 9917
			SendMessage,
			// Token: 0x040026BE RID: 9918
			SendMessageUpwards,
			// Token: 0x040026BF RID: 9919
			BroadcastMessage
		}
	}
}
