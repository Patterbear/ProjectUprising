using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008AF RID: 2223
	[Tooltip("Sets the individual fields of a Rect Variable. To leave any field unchanged, set variable to 'None'.")]
	[ActionCategory(ActionCategory.Rect)]
	public class SetRectFields : FsmStateAction
	{
		// Token: 0x06003979 RID: 14713 RVA: 0x000F1A54 File Offset: 0x000EFC54
		public override void Reset()
		{
			this.rectVariable = null;
			this.x = new FsmFloat
			{
				UseVariable = true
			};
			this.y = new FsmFloat
			{
				UseVariable = true
			};
			this.width = new FsmFloat
			{
				UseVariable = true
			};
			this.height = new FsmFloat
			{
				UseVariable = true
			};
			this.everyFrame = false;
		}

		// Token: 0x0600397A RID: 14714 RVA: 0x000F1AC0 File Offset: 0x000EFCC0
		public override void OnEnter()
		{
			this.DoSetRectFields();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600397B RID: 14715 RVA: 0x000F1ADC File Offset: 0x000EFCDC
		public override void OnUpdate()
		{
			this.DoSetRectFields();
		}

		// Token: 0x0600397C RID: 14716 RVA: 0x000F1AE4 File Offset: 0x000EFCE4
		private void DoSetRectFields()
		{
			if (this.rectVariable.IsNone)
			{
				return;
			}
			Rect value = this.rectVariable.Value;
			if (!this.x.IsNone)
			{
				value.x = this.x.Value;
			}
			if (!this.y.IsNone)
			{
				value.y = this.y.Value;
			}
			if (!this.width.IsNone)
			{
				value.width = this.width.Value;
			}
			if (!this.height.IsNone)
			{
				value.height = this.height.Value;
			}
			this.rectVariable.Value = value;
		}

		// Token: 0x040027E8 RID: 10216
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmRect rectVariable;

		// Token: 0x040027E9 RID: 10217
		public FsmFloat x;

		// Token: 0x040027EA RID: 10218
		public FsmFloat y;

		// Token: 0x040027EB RID: 10219
		public FsmFloat width;

		// Token: 0x040027EC RID: 10220
		public FsmFloat height;

		// Token: 0x040027ED RID: 10221
		public bool everyFrame;
	}
}
