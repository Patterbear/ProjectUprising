using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200071A RID: 1818
	[Tooltip("Samples a Color on a continuous Colors gradient.")]
	[ActionCategory(ActionCategory.Color)]
	public class ColorRamp : FsmStateAction
	{
		// Token: 0x06003305 RID: 13061 RVA: 0x000DCA28 File Offset: 0x000DAC28
		public override void Reset()
		{
			this.colors = new FsmColor[3];
			this.sampleAt = 0f;
			this.storeColor = null;
			this.everyFrame = false;
		}

		// Token: 0x06003306 RID: 13062 RVA: 0x000DCA60 File Offset: 0x000DAC60
		public override void OnEnter()
		{
			this.DoColorRamp();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003307 RID: 13063 RVA: 0x000DCA7C File Offset: 0x000DAC7C
		public override void OnUpdate()
		{
			this.DoColorRamp();
		}

		// Token: 0x06003308 RID: 13064 RVA: 0x000DCA84 File Offset: 0x000DAC84
		private void DoColorRamp()
		{
			if (this.colors == null)
			{
				return;
			}
			if (this.colors.Length == 0)
			{
				return;
			}
			if (this.sampleAt == null)
			{
				return;
			}
			if (this.storeColor == null)
			{
				return;
			}
			float num = Mathf.Clamp(this.sampleAt.Value, 0f, (float)(this.colors.Length - 1));
			Color value;
			if (num == 0f)
			{
				value = this.colors[0].Value;
			}
			else if (num == (float)this.colors.Length)
			{
				value = this.colors[this.colors.Length - 1].Value;
			}
			else
			{
				Color value2 = this.colors[Mathf.FloorToInt(num)].Value;
				Color value3 = this.colors[Mathf.CeilToInt(num)].Value;
				num -= Mathf.Floor(num);
				value = Color.Lerp(value2, value3, num);
			}
			this.storeColor.Value = value;
		}

		// Token: 0x06003309 RID: 13065 RVA: 0x000DCB74 File Offset: 0x000DAD74
		public override string ErrorCheck()
		{
			if (this.colors.Length < 2)
			{
				return "Define at least 2 colors to make a gradient.";
			}
			return null;
		}

		// Token: 0x04002129 RID: 8489
		[Tooltip("Array of colors to defining the gradient.")]
		[RequiredField]
		public FsmColor[] colors;

		// Token: 0x0400212A RID: 8490
		[RequiredField]
		[Tooltip("Point on the gradient to sample. Should be between 0 and the number of colors in the gradient.")]
		public FsmFloat sampleAt;

		// Token: 0x0400212B RID: 8491
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the sampled color in a Color variable.")]
		public FsmColor storeColor;

		// Token: 0x0400212C RID: 8492
		[Tooltip("Repeat every frame while the state is active.")]
		public bool everyFrame;
	}
}
