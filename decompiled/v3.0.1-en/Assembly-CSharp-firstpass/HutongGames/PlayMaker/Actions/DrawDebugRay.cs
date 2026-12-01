using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000742 RID: 1858
	[ActionCategory(ActionCategory.Debug)]
	[Tooltip("Draws a line from a Start point in a direction. Specify the start point as Game Objects or Vector3 world positions. If both are specified, position is used as a local offset from the Object's position.")]
	public class DrawDebugRay : FsmStateAction
	{
		// Token: 0x0600339D RID: 13213 RVA: 0x000DE400 File Offset: 0x000DC600
		public override void Reset()
		{
			this.fromObject = new FsmGameObject
			{
				UseVariable = true
			};
			this.fromPosition = new FsmVector3
			{
				UseVariable = true
			};
			this.direction = new FsmVector3
			{
				UseVariable = true
			};
			this.color = Color.white;
		}

		// Token: 0x0600339E RID: 13214 RVA: 0x000DE45C File Offset: 0x000DC65C
		public override void OnUpdate()
		{
			Vector3 position = ActionHelpers.GetPosition(this.fromObject, this.fromPosition);
			Debug.DrawRay(position, this.direction.Value, this.color.Value);
		}

		// Token: 0x040021B5 RID: 8629
		[Tooltip("Draw ray from a GameObject.")]
		public FsmGameObject fromObject;

		// Token: 0x040021B6 RID: 8630
		[Tooltip("Draw ray from a world position, or local offset from GameObject if provided.")]
		public FsmVector3 fromPosition;

		// Token: 0x040021B7 RID: 8631
		[Tooltip("Direction vector of ray.")]
		public FsmVector3 direction;

		// Token: 0x040021B8 RID: 8632
		[Tooltip("The color of the ray.")]
		public FsmColor color;
	}
}
