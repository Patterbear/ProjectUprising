using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000769 RID: 1897
	[ActionCategory(ActionCategory.GUI)]
	[Tooltip("GUI Horizontal Slider connected to a Float Variable.")]
	public class GUIHorizontalSlider : GUIAction
	{
		// Token: 0x0600343C RID: 13372 RVA: 0x000E0664 File Offset: 0x000DE864
		public override void Reset()
		{
			base.Reset();
			this.floatVariable = null;
			this.leftValue = 0f;
			this.rightValue = 100f;
			this.sliderStyle = "horizontalslider";
			this.thumbStyle = "horizontalsliderthumb";
		}

		// Token: 0x0600343D RID: 13373 RVA: 0x000E06C0 File Offset: 0x000DE8C0
		public override void OnGUI()
		{
			base.OnGUI();
			if (this.floatVariable != null)
			{
				this.floatVariable.Value = GUI.HorizontalSlider(this.rect, this.floatVariable.Value, this.leftValue.Value, this.rightValue.Value, (!(this.sliderStyle.Value != string.Empty)) ? "horizontalslider" : this.sliderStyle.Value, (!(this.thumbStyle.Value != string.Empty)) ? "horizontalsliderthumb" : this.thumbStyle.Value);
			}
		}

		// Token: 0x0400226B RID: 8811
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmFloat floatVariable;

		// Token: 0x0400226C RID: 8812
		[RequiredField]
		public FsmFloat leftValue;

		// Token: 0x0400226D RID: 8813
		[RequiredField]
		public FsmFloat rightValue;

		// Token: 0x0400226E RID: 8814
		public FsmString sliderStyle;

		// Token: 0x0400226F RID: 8815
		public FsmString thumbStyle;
	}
}
