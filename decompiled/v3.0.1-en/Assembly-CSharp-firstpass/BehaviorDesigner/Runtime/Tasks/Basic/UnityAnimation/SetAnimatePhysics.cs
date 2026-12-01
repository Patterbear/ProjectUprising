using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAnimation
{
	// Token: 0x02000056 RID: 86
	[TaskCategory("Basic/Animation")]
	[TaskDescription("Sets animate physics to the specified value. Returns Success.")]
	public class SetAnimatePhysics : Action
	{
		// Token: 0x06000288 RID: 648 RVA: 0x0000A470 File Offset: 0x00008670
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animation = defaultGameObject.GetComponent<Animation>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000289 RID: 649 RVA: 0x0000A4B4 File Offset: 0x000086B4
		public override TaskStatus OnUpdate()
		{
			if (this.animation == null)
			{
				Debug.LogWarning("Animation is null");
				return TaskStatus.Failure;
			}
			this.animation.animatePhysics = this.animatePhysics.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0000A4F8 File Offset: 0x000086F8
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.animatePhysics.Value = false;
		}

		// Token: 0x04000119 RID: 281
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400011A RID: 282
		[Tooltip("Are animations executed in the physics loop?")]
		public SharedBool animatePhysics;

		// Token: 0x0400011B RID: 283
		private Animation animation;

		// Token: 0x0400011C RID: 284
		private GameObject prevGameObject;
	}
}
