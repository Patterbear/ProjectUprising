using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000859 RID: 2137
	[Tooltip("Select a random Color from an array of Colors.")]
	[ActionCategory(ActionCategory.Color)]
	public class SelectRandomColor : FsmStateAction
	{
		// Token: 0x06003809 RID: 14345 RVA: 0x000ED2A8 File Offset: 0x000EB4A8
		public override void Reset()
		{
			this.colors = new FsmColor[3];
			this.weights = new FsmFloat[]
			{
				1f,
				1f,
				1f
			};
			this.storeColor = null;
		}

		// Token: 0x0600380A RID: 14346 RVA: 0x000ED2FC File Offset: 0x000EB4FC
		public override void OnEnter()
		{
			this.DoSelectRandomColor();
			base.Finish();
		}

		// Token: 0x0600380B RID: 14347 RVA: 0x000ED30C File Offset: 0x000EB50C
		private void DoSelectRandomColor()
		{
			if (this.colors == null)
			{
				return;
			}
			if (this.colors.Length == 0)
			{
				return;
			}
			if (this.storeColor == null)
			{
				return;
			}
			int randomWeightedIndex = ActionHelpers.GetRandomWeightedIndex(this.weights);
			if (randomWeightedIndex != -1)
			{
				this.storeColor.Value = this.colors[randomWeightedIndex].Value;
			}
		}

		// Token: 0x0400269A RID: 9882
		[CompoundArray("Colors", "Color", "Weight")]
		public FsmColor[] colors;

		// Token: 0x0400269B RID: 9883
		[HasFloatSlider(0f, 1f)]
		public FsmFloat[] weights;

		// Token: 0x0400269C RID: 9884
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmColor storeColor;
	}
}
