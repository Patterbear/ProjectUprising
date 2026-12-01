using System;
using System.Collections.Generic;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x0200023F RID: 575
	public abstract class ParentTask : Task
	{
		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000A6F RID: 2671 RVA: 0x00023E24 File Offset: 0x00022024
		// (set) Token: 0x06000A70 RID: 2672 RVA: 0x00023E2C File Offset: 0x0002202C
		public List<Task> Children
		{
			get
			{
				return this.children;
			}
			private set
			{
				this.children = value;
			}
		}

		// Token: 0x06000A71 RID: 2673 RVA: 0x00023E38 File Offset: 0x00022038
		public virtual int MaxChildren()
		{
			return int.MaxValue;
		}

		// Token: 0x06000A72 RID: 2674 RVA: 0x00023E40 File Offset: 0x00022040
		public virtual bool CanRunParallelChildren()
		{
			return false;
		}

		// Token: 0x06000A73 RID: 2675 RVA: 0x00023E44 File Offset: 0x00022044
		public virtual int CurrentChildIndex()
		{
			return 0;
		}

		// Token: 0x06000A74 RID: 2676 RVA: 0x00023E48 File Offset: 0x00022048
		public virtual bool CanExecute()
		{
			return true;
		}

		// Token: 0x06000A75 RID: 2677 RVA: 0x00023E4C File Offset: 0x0002204C
		public virtual TaskStatus Decorate(TaskStatus status)
		{
			return status;
		}

		// Token: 0x06000A76 RID: 2678 RVA: 0x00023E50 File Offset: 0x00022050
		public virtual bool CanReevaluate()
		{
			return false;
		}

		// Token: 0x06000A77 RID: 2679 RVA: 0x00023E54 File Offset: 0x00022054
		public virtual bool OnReevaluationStarted()
		{
			return false;
		}

		// Token: 0x06000A78 RID: 2680 RVA: 0x00023E58 File Offset: 0x00022058
		public virtual void OnReevaluationEnded(TaskStatus status)
		{
		}

		// Token: 0x06000A79 RID: 2681 RVA: 0x00023E5C File Offset: 0x0002205C
		public virtual void OnChildExecuted(TaskStatus childStatus)
		{
		}

		// Token: 0x06000A7A RID: 2682 RVA: 0x00023E60 File Offset: 0x00022060
		public virtual void OnChildExecuted(int childIndex, TaskStatus childStatus)
		{
		}

		// Token: 0x06000A7B RID: 2683 RVA: 0x00023E64 File Offset: 0x00022064
		public virtual void OnChildStarted()
		{
		}

		// Token: 0x06000A7C RID: 2684 RVA: 0x00023E68 File Offset: 0x00022068
		public virtual void OnChildStarted(int childIndex)
		{
		}

		// Token: 0x06000A7D RID: 2685 RVA: 0x00023E6C File Offset: 0x0002206C
		public virtual TaskStatus OverrideStatus(TaskStatus status)
		{
			return status;
		}

		// Token: 0x06000A7E RID: 2686 RVA: 0x00023E70 File Offset: 0x00022070
		public virtual TaskStatus OverrideStatus()
		{
			return TaskStatus.Running;
		}

		// Token: 0x06000A7F RID: 2687 RVA: 0x00023E74 File Offset: 0x00022074
		public virtual void OnConditionalAbort(int childIndex)
		{
		}

		// Token: 0x06000A80 RID: 2688 RVA: 0x00023E78 File Offset: 0x00022078
		public override void OnDrawGizmos()
		{
			if (this.children != null)
			{
				for (int i = 0; i < this.children.Count; i++)
				{
					if (this.children[i] != null)
					{
						this.children[i].OnDrawGizmos();
					}
				}
			}
		}

		// Token: 0x06000A81 RID: 2689 RVA: 0x00023ED0 File Offset: 0x000220D0
		public void AddChild(Task child, int index)
		{
			if (this.children == null)
			{
				this.children = new List<Task>();
			}
			this.children.Insert(index, child);
		}

		// Token: 0x06000A82 RID: 2690 RVA: 0x00023EF8 File Offset: 0x000220F8
		public void ReplaceAddChild(Task child, int index)
		{
			if (this.children != null && index < this.children.Count)
			{
				this.children[index] = child;
			}
			else
			{
				this.AddChild(child, index);
			}
		}

		// Token: 0x040007BF RID: 1983
		[SerializeField]
		protected List<Task> children;
	}
}
