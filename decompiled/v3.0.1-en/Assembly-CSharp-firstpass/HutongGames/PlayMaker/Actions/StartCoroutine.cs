using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008C1 RID: 2241
	[Tooltip("Start a Coroutine in a Behaviour on a Game Object. See Unity StartCoroutine docs.")]
	[ActionCategory(ActionCategory.ScriptControl)]
	public class StartCoroutine : FsmStateAction
	{
		// Token: 0x060039D0 RID: 14800 RVA: 0x000F30D4 File Offset: 0x000F12D4
		public override void Reset()
		{
			this.gameObject = null;
			this.behaviour = null;
			this.functionCall = null;
			this.stopOnExit = false;
		}

		// Token: 0x060039D1 RID: 14801 RVA: 0x000F30F4 File Offset: 0x000F12F4
		public override void OnEnter()
		{
			this.DoStartCoroutine();
			base.Finish();
		}

		// Token: 0x060039D2 RID: 14802 RVA: 0x000F3104 File Offset: 0x000F1304
		private void DoStartCoroutine()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			this.component = (ownerDefaultTarget.GetComponent(this.behaviour.Value) as MonoBehaviour);
			if (this.component == null)
			{
				this.LogWarning("StartCoroutine: " + ownerDefaultTarget.name + " missing behaviour: " + this.behaviour.Value);
				return;
			}
			string parameterType = this.functionCall.ParameterType;
			switch (parameterType)
			{
			case "None":
				this.component.StartCoroutine(this.functionCall.FunctionName);
				return;
			case "int":
				this.component.StartCoroutine(this.functionCall.FunctionName, this.functionCall.IntParameter.Value);
				return;
			case "float":
				this.component.StartCoroutine(this.functionCall.FunctionName, this.functionCall.FloatParameter.Value);
				return;
			case "string":
				this.component.StartCoroutine(this.functionCall.FunctionName, this.functionCall.StringParameter.Value);
				return;
			case "bool":
				this.component.StartCoroutine(this.functionCall.FunctionName, this.functionCall.BoolParameter.Value);
				return;
			case "Vector2":
				this.component.StartCoroutine(this.functionCall.FunctionName, this.functionCall.Vector2Parameter.Value);
				return;
			case "Vector3":
				this.component.StartCoroutine(this.functionCall.FunctionName, this.functionCall.Vector3Parameter.Value);
				return;
			case "Rect":
				this.component.StartCoroutine(this.functionCall.FunctionName, this.functionCall.RectParamater.Value);
				return;
			case "GameObject":
				this.component.StartCoroutine(this.functionCall.FunctionName, this.functionCall.GameObjectParameter.Value);
				return;
			case "Material":
				this.component.StartCoroutine(this.functionCall.FunctionName, this.functionCall.MaterialParameter.Value);
				break;
			case "Texture":
				this.component.StartCoroutine(this.functionCall.FunctionName, this.functionCall.TextureParameter.Value);
				break;
			case "Quaternion":
				this.component.StartCoroutine(this.functionCall.FunctionName, this.functionCall.QuaternionParameter.Value);
				break;
			case "Object":
				this.component.StartCoroutine(this.functionCall.FunctionName, this.functionCall.ObjectParameter.Value);
				return;
			}
		}

		// Token: 0x060039D3 RID: 14803 RVA: 0x000F34C8 File Offset: 0x000F16C8
		public override void OnExit()
		{
			if (this.component == null)
			{
				return;
			}
			if (this.stopOnExit)
			{
				this.component.StopCoroutine(this.functionCall.FunctionName);
			}
		}

		// Token: 0x0400284C RID: 10316
		[Tooltip("The game object that owns the Behaviour.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x0400284D RID: 10317
		[RequiredField]
		[UIHint(UIHint.Behaviour)]
		[Tooltip("The Behaviour that contains the method to start as a coroutine.")]
		public FsmString behaviour;

		// Token: 0x0400284E RID: 10318
		[RequiredField]
		[UIHint(UIHint.Coroutine)]
		[Tooltip("The name of the coroutine method.")]
		public FunctionCall functionCall;

		// Token: 0x0400284F RID: 10319
		[Tooltip("Stop the coroutine when the state is exited.")]
		public bool stopOnExit;

		// Token: 0x04002850 RID: 10320
		private MonoBehaviour component;
	}
}
