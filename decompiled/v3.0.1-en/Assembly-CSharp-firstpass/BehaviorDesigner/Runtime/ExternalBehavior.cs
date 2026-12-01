using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x02000233 RID: 563
	[Serializable]
	public abstract class ExternalBehavior : ScriptableObject, IBehavior
	{
		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000A29 RID: 2601 RVA: 0x00022A88 File Offset: 0x00020C88
		// (set) Token: 0x06000A2A RID: 2602 RVA: 0x00022A90 File Offset: 0x00020C90
		public BehaviorSource BehaviorSource
		{
			get
			{
				return this.mBehaviorSource;
			}
			set
			{
				this.mBehaviorSource = value;
			}
		}

		// Token: 0x06000A2B RID: 2603 RVA: 0x00022A9C File Offset: 0x00020C9C
		public BehaviorSource GetBehaviorSource()
		{
			return this.mBehaviorSource;
		}

		// Token: 0x06000A2C RID: 2604 RVA: 0x00022AA4 File Offset: 0x00020CA4
		public void SetBehaviorSource(BehaviorSource behaviorSource)
		{
			this.mBehaviorSource = behaviorSource;
		}

		// Token: 0x06000A2D RID: 2605 RVA: 0x00022AB0 File Offset: 0x00020CB0
		public UnityEngine.Object GetObject()
		{
			return this;
		}

		// Token: 0x06000A2E RID: 2606 RVA: 0x00022AB4 File Offset: 0x00020CB4
		public string GetOwnerName()
		{
			return base.name;
		}

		// Token: 0x06000A2F RID: 2607 RVA: 0x00022ABC File Offset: 0x00020CBC
		public SharedVariable GetVariable(string name)
		{
			this.mBehaviorSource.CheckForSerialization(false, null);
			return this.mBehaviorSource.GetVariable(name);
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x00022AD8 File Offset: 0x00020CD8
		public void SetVariable(string name, SharedVariable item)
		{
			this.mBehaviorSource.CheckForSerialization(false, null);
			this.mBehaviorSource.SetVariable(name, item);
		}

		// Token: 0x06000A31 RID: 2609 RVA: 0x00022AF8 File Offset: 0x00020CF8
		public void SetVariableValue(string name, object value)
		{
			SharedVariable variable = this.GetVariable(name);
			if (variable != null)
			{
				variable.SetValue(value);
				variable.ValueChanged();
			}
		}

		// Token: 0x06000A32 RID: 2610 RVA: 0x00022B20 File Offset: 0x00020D20
		virtual int GetInstanceID()
		{
			return base.GetInstanceID();
		}

		// Token: 0x040007A4 RID: 1956
		[SerializeField]
		private BehaviorSource mBehaviorSource;
	}
}
