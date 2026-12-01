using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200085A RID: 2138
	[Tooltip("Selects a Random Game Object from an array of Game Objects.")]
	[ActionCategory(ActionCategory.GameObject)]
	public class SelectRandomGameObject : FsmStateAction
	{
		// Token: 0x0600380D RID: 14349 RVA: 0x000ED374 File Offset: 0x000EB574
		public override void Reset()
		{
			this.gameObjects = new FsmGameObject[3];
			this.weights = new FsmFloat[]
			{
				1f,
				1f,
				1f
			};
			this.storeGameObject = null;
		}

		// Token: 0x0600380E RID: 14350 RVA: 0x000ED3C8 File Offset: 0x000EB5C8
		public override void OnEnter()
		{
			this.DoSelectRandomGameObject();
			base.Finish();
		}

		// Token: 0x0600380F RID: 14351 RVA: 0x000ED3D8 File Offset: 0x000EB5D8
		private void DoSelectRandomGameObject()
		{
			if (this.gameObjects == null)
			{
				return;
			}
			if (this.gameObjects.Length == 0)
			{
				return;
			}
			if (this.storeGameObject == null)
			{
				return;
			}
			int randomWeightedIndex = ActionHelpers.GetRandomWeightedIndex(this.weights);
			if (randomWeightedIndex != -1)
			{
				this.storeGameObject.Value = this.gameObjects[randomWeightedIndex].Value;
			}
		}

		// Token: 0x0400269D RID: 9885
		[CompoundArray("Game Objects", "Game Object", "Weight")]
		public FsmGameObject[] gameObjects;

		// Token: 0x0400269E RID: 9886
		[HasFloatSlider(0f, 1f)]
		public FsmFloat[] weights;

		// Token: 0x0400269F RID: 9887
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmGameObject storeGameObject;
	}
}
