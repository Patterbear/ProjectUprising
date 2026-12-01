using System;
using System.Collections;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAnimator
{
	// Token: 0x0200006A RID: 106
	[TaskDescription("Sets the bool parameter on an animator. Returns Success.")]
	[TaskCategory("Basic/Animator")]
	public class SetBoolParameter : Action
	{
		// Token: 0x060002D7 RID: 727 RVA: 0x0000B2C4 File Offset: 0x000094C4
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x0000B308 File Offset: 0x00009508
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning("Animator is null");
				return TaskStatus.Failure;
			}
			this.hashID = Animator.StringToHash(this.paramaterName.Value);
			bool @bool = this.animator.GetBool(this.hashID);
			this.animator.SetBool(this.hashID, this.boolValue.Value);
			if (this.setOnce)
			{
				base.StartCoroutine(this.ResetValue(@bool));
			}
			return TaskStatus.Success;
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x0000B390 File Offset: 0x00009590
		public IEnumerator ResetValue(bool origVale)
		{
			yield return null;
			this.animator.SetBool(this.hashID, origVale);
			yield break;
		}

		// Token: 0x060002DA RID: 730 RVA: 0x0000B3BC File Offset: 0x000095BC
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.paramaterName = string.Empty;
			this.boolValue = false;
		}

		// Token: 0x04000176 RID: 374
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000177 RID: 375
		[Tooltip("The name of the parameter")]
		public SharedString paramaterName;

		// Token: 0x04000178 RID: 376
		[Tooltip("The value of the bool parameter")]
		public SharedBool boolValue;

		// Token: 0x04000179 RID: 377
		[Tooltip("Should the value be reverted back to its original value after it has been set?")]
		public bool setOnce;

		// Token: 0x0400017A RID: 378
		private int hashID;

		// Token: 0x0400017B RID: 379
		private Animator animator;

		// Token: 0x0400017C RID: 380
		private GameObject prevGameObject;
	}
}
