using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200085B RID: 2139
	[Tooltip("Select a Random String from an array of Strings.")]
	[ActionCategory(ActionCategory.String)]
	public class SelectRandomString : FsmStateAction
	{
		// Token: 0x06003811 RID: 14353 RVA: 0x000ED440 File Offset: 0x000EB640
		public override void Reset()
		{
			this.strings = new FsmString[3];
			this.weights = new FsmFloat[]
			{
				1f,
				1f,
				1f
			};
			this.storeString = null;
		}

		// Token: 0x06003812 RID: 14354 RVA: 0x000ED494 File Offset: 0x000EB694
		public override void OnEnter()
		{
			this.DoSelectRandomString();
			base.Finish();
		}

		// Token: 0x06003813 RID: 14355 RVA: 0x000ED4A4 File Offset: 0x000EB6A4
		private void DoSelectRandomString()
		{
			if (this.strings == null)
			{
				return;
			}
			if (this.strings.Length == 0)
			{
				return;
			}
			if (this.storeString == null)
			{
				return;
			}
			int randomWeightedIndex = ActionHelpers.GetRandomWeightedIndex(this.weights);
			if (randomWeightedIndex != -1)
			{
				this.storeString.Value = this.strings[randomWeightedIndex].Value;
			}
		}

		// Token: 0x040026A0 RID: 9888
		[CompoundArray("Strings", "String", "Weight")]
		public FsmString[] strings;

		// Token: 0x040026A1 RID: 9889
		[HasFloatSlider(0f, 1f)]
		public FsmFloat[] weights;

		// Token: 0x040026A2 RID: 9890
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmString storeString;
	}
}
