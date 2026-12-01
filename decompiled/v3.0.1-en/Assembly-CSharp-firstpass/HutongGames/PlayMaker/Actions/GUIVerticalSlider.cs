using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200078B RID: 1931
	[Tooltip("GUI Vertical Slider connected to a Float Variable.")]
	[ActionCategory(ActionCategory.GUI)]
	public class GUIVerticalSlider : GUIAction
	{
		// Token: 0x060034A4 RID: 13476 RVA: 0x000E20BC File Offset: 0x000E02BC
		public override void Reset()
		{
			base.Reset();
			this.floatVariable = null;
			this.topValue = 100f;
			this.bottomValue = 0f;
			this.sliderStyle = "verticalslider";
			this.thumbStyle = "verticalsliderthumb";
			this.width = 0.1f;
		}

		// Token: 0x060034A5 RID: 13477 RVA: 0x000E2128 File Offset: 0x000E0328
		public override void OnGUI()
		{
			base.OnGUI();
			if (this.floatVariable != null)
			{
				this.floatVariable.Value = GUI.VerticalSlider(this.rect, this.floatVariable.Value, this.topValue.Value, this.bottomValue.Value, (!(this.sliderStyle.Value != string.Empty)) ? "verticalslider" : this.sliderStyle.Value, (!(this.thumbStyle.Value != string.Empty)) ? "verticalsliderthumb" : this.thumbStyle.Value);
			}
		}

		// Token: 0x040022DF RID: 8927
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmFloat floatVariable;

		// Token: 0x040022E0 RID: 8928
		[RequiredField]
		public FsmFloat topValue;

		// Token: 0x040022E1 RID: 8929
		[RequiredField]
		public FsmFloat bottomValue;

		// Token: 0x040022E2 RID: 8930
		public FsmString sliderStyle;

		// Token: 0x040022E3 RID: 8931
		public FsmString thumbStyle;
	}
}
