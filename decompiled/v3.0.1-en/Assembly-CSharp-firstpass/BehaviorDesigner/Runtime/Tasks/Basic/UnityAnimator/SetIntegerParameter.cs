using System;
using System.Collections;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAnimator
{
	// Token: 0x0200006C RID: 108
	[TaskDescription("Sets the int parameter on an animator. Returns Success.")]
	[TaskCategory("Basic/Animator")]
	public class SetIntegerParameter : Action
	{
		// Token: 0x060002E1 RID: 737 RVA: 0x0000B518 File Offset: 0x00009718
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x0000B55C File Offset: 0x0000975C
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning("Animator is null");
				return TaskStatus.Failure;
			}
			this.hashID = Animator.StringToHash(this.paramaterName.Value);
			int integer = this.animator.GetInteger(this.hashID);
			this.animator.SetInteger(this.hashID, this.intValue.Value);
			if (this.setOnce)
			{
				base.StartCoroutine(this.ResetValue(integer));
			}
			return TaskStatus.Success;
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x0000B5E4 File Offset: 0x000097E4
		public IEnumerator ResetValue(int origVale)
		{
			yield return null;
			this.animator.SetInteger(this.hashID, origVale);
			yield break;
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x0000B610 File Offset: 0x00009810
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.paramaterName = string.Empty;
			this.intValue = 0;
		}

		// Token: 0x04000184 RID: 388
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000185 RID: 389
		[Tooltip("The name of the parameter")]
		public SharedString paramaterName;

		// Token: 0x04000186 RID: 390
		[Tooltip("The value of the int parameter")]
		public SharedInt intValue;

		// Token: 0x04000187 RID: 391
		[Tooltip("Should the value be reverted back to its original value after it has been set?")]
		public bool setOnce;

		// Token: 0x04000188 RID: 392
		private int hashID;

		// Token: 0x04000189 RID: 393
		private Animator animator;

		// Token: 0x0400018A RID: 394
		private GameObject prevGameObject;
	}
}
