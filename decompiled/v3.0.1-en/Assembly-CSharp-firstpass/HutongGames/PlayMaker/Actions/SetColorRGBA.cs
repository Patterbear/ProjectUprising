using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000871 RID: 2161
	[ActionCategory(ActionCategory.Color)]
	[Tooltip("Sets the RGBA channels of a Color Variable. To leave any channel unchanged, set variable to 'None'.")]
	public class SetColorRGBA : FsmStateAction
	{
		// Token: 0x0600386C RID: 14444 RVA: 0x000EE79C File Offset: 0x000EC99C
		public override void Reset()
		{
			this.colorVariable = null;
			this.red = 0f;
			this.green = 0f;
			this.blue = 0f;
			this.alpha = 1f;
			this.everyFrame = false;
		}

		// Token: 0x0600386D RID: 14445 RVA: 0x000EE7F8 File Offset: 0x000EC9F8
		public override void OnEnter()
		{
			this.DoSetColorRGBA();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600386E RID: 14446 RVA: 0x000EE814 File Offset: 0x000ECA14
		public override void OnUpdate()
		{
			this.DoSetColorRGBA();
		}

		// Token: 0x0600386F RID: 14447 RVA: 0x000EE81C File Offset: 0x000ECA1C
		private void DoSetColorRGBA()
		{
			if (this.colorVariable == null)
			{
				return;
			}
			Color value = this.colorVariable.Value;
			if (!this.red.IsNone)
			{
				value.r = this.red.Value;
			}
			if (!this.green.IsNone)
			{
				value.g = this.green.Value;
			}
			if (!this.blue.IsNone)
			{
				value.b = this.blue.Value;
			}
			if (!this.alpha.IsNone)
			{
				value.a = this.alpha.Value;
			}
			this.colorVariable.Value = value;
		}

		// Token: 0x040026EF RID: 9967
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmColor colorVariable;

		// Token: 0x040026F0 RID: 9968
		[HasFloatSlider(0f, 1f)]
		public FsmFloat red;

		// Token: 0x040026F1 RID: 9969
		[HasFloatSlider(0f, 1f)]
		public FsmFloat green;

		// Token: 0x040026F2 RID: 9970
		[HasFloatSlider(0f, 1f)]
		public FsmFloat blue;

		// Token: 0x040026F3 RID: 9971
		[HasFloatSlider(0f, 1f)]
		public FsmFloat alpha;

		// Token: 0x040026F4 RID: 9972
		public bool everyFrame;
	}
}
