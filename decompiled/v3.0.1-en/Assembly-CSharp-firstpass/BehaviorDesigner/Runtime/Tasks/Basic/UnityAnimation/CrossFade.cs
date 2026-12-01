using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAnimation
{
	// Token: 0x0200004E RID: 78
	[TaskCategory("Basic/Animation")]
	[TaskDescription("Fades the animation over a period of time and fades other animations out. Returns Success.")]
	public class CrossFade : Action
	{
		// Token: 0x06000268 RID: 616 RVA: 0x00009E3C File Offset: 0x0000803C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animation = defaultGameObject.GetComponent<Animation>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00009E80 File Offset: 0x00008080
		public override TaskStatus OnUpdate()
		{
			if (this.animation == null)
			{
				Debug.LogWarning("Animation is null");
				return TaskStatus.Failure;
			}
			this.animation.CrossFade(this.animationName.Value, this.fadeLength, this.playMode);
			return TaskStatus.Success;
		}

		// Token: 0x0600026A RID: 618 RVA: 0x00009ED0 File Offset: 0x000080D0
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.animationName.Value = string.Empty;
			this.fadeLength = 0.3f;
			this.playMode = PlayMode.StopSameLayer;
		}

		// Token: 0x040000F2 RID: 242
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040000F3 RID: 243
		[Tooltip("The name of the animation")]
		public SharedString animationName;

		// Token: 0x040000F4 RID: 244
		[Tooltip("The amount of time it takes to blend")]
		public float fadeLength = 0.3f;

		// Token: 0x040000F5 RID: 245
		[Tooltip("The play mode of the animation")]
		public PlayMode playMode;

		// Token: 0x040000F6 RID: 246
		private Animation animation;

		// Token: 0x040000F7 RID: 247
		private GameObject prevGameObject;
	}
}
