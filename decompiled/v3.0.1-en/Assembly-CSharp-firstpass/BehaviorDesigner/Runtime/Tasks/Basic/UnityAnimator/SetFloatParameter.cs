using System;
using System.Collections;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAnimator
{
	// Token: 0x0200006B RID: 107
	[TaskCategory("Basic/Animator")]
	[TaskDescription("Sets the float parameter on an animator. Returns Success.")]
	public class SetFloatParameter : Action
	{
		// Token: 0x060002DC RID: 732 RVA: 0x0000B3EC File Offset: 0x000095EC
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060002DD RID: 733 RVA: 0x0000B430 File Offset: 0x00009630
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning("Animator is null");
				return TaskStatus.Failure;
			}
			this.hashID = Animator.StringToHash(this.paramaterName.Value);
			float @float = this.animator.GetFloat(this.hashID);
			this.animator.SetFloat(this.hashID, this.floatValue.Value);
			if (this.setOnce)
			{
				base.StartCoroutine(this.ResetValue(@float));
			}
			return TaskStatus.Success;
		}

		// Token: 0x060002DE RID: 734 RVA: 0x0000B4B8 File Offset: 0x000096B8
		public IEnumerator ResetValue(float origVale)
		{
			yield return null;
			this.animator.SetFloat(this.hashID, origVale);
			yield break;
		}

		// Token: 0x060002DF RID: 735 RVA: 0x0000B4E4 File Offset: 0x000096E4
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.paramaterName = string.Empty;
			this.floatValue = 0f;
		}

		// Token: 0x0400017D RID: 381
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400017E RID: 382
		[Tooltip("The name of the parameter")]
		public SharedString paramaterName;

		// Token: 0x0400017F RID: 383
		[Tooltip("The value of the float parameter")]
		public SharedFloat floatValue;

		// Token: 0x04000180 RID: 384
		[Tooltip("Should the value be reverted back to its original value after it has been set?")]
		public bool setOnce;

		// Token: 0x04000181 RID: 385
		private int hashID;

		// Token: 0x04000182 RID: 386
		private Animator animator;

		// Token: 0x04000183 RID: 387
		private GameObject prevGameObject;
	}
}
