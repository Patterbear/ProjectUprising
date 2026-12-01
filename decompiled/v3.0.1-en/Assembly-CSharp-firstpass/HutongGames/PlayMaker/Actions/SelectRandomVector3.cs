using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200085C RID: 2140
	[ActionCategory(ActionCategory.Vector3)]
	[Tooltip("Select a Random Vector3 from a Vector3 array.")]
	public class SelectRandomVector3 : FsmStateAction
	{
		// Token: 0x06003815 RID: 14357 RVA: 0x000ED50C File Offset: 0x000EB70C
		public override void Reset()
		{
			this.vector3Array = new FsmVector3[3];
			this.weights = new FsmFloat[]
			{
				1f,
				1f,
				1f
			};
			this.storeVector3 = null;
		}

		// Token: 0x06003816 RID: 14358 RVA: 0x000ED560 File Offset: 0x000EB760
		public override void OnEnter()
		{
			this.DoSelectRandomColor();
			base.Finish();
		}

		// Token: 0x06003817 RID: 14359 RVA: 0x000ED570 File Offset: 0x000EB770
		private void DoSelectRandomColor()
		{
			if (this.vector3Array == null)
			{
				return;
			}
			if (this.vector3Array.Length == 0)
			{
				return;
			}
			if (this.storeVector3 == null)
			{
				return;
			}
			int randomWeightedIndex = ActionHelpers.GetRandomWeightedIndex(this.weights);
			if (randomWeightedIndex != -1)
			{
				this.storeVector3.Value = this.vector3Array[randomWeightedIndex].Value;
			}
		}

		// Token: 0x040026A3 RID: 9891
		[CompoundArray("Vectors", "Vector", "Weight")]
		public FsmVector3[] vector3Array;

		// Token: 0x040026A4 RID: 9892
		[HasFloatSlider(0f, 1f)]
		public FsmFloat[] weights;

		// Token: 0x040026A5 RID: 9893
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmVector3 storeVector3;
	}
}
