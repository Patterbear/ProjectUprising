using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityString
{
	// Token: 0x020001AC RID: 428
	[TaskCategory("Basic/String")]
	[TaskDescription("Stores a string with the specified format.")]
	public class Format : Action
	{
		// Token: 0x06000752 RID: 1874 RVA: 0x00016B3C File Offset: 0x00014D3C
		public override void OnAwake()
		{
			this.variableValues = new object[this.variables.Length];
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x00016B54 File Offset: 0x00014D54
		public override TaskStatus OnUpdate()
		{
			for (int i = 0; i < this.variableValues.Length; i++)
			{
				this.variableValues[i] = this.variables[i].Value.value.GetValue();
			}
			try
			{
				this.storeResult.Value = string.Format(this.format.Value, this.variableValues);
			}
			catch (Exception ex)
			{
				Debug.LogError(ex.Message);
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x00016BF8 File Offset: 0x00014DF8
		public override void OnReset()
		{
			this.format = string.Empty;
			this.variables = null;
			this.storeResult = null;
		}

		// Token: 0x040005C4 RID: 1476
		[Tooltip("The format of the string")]
		public SharedString format;

		// Token: 0x040005C5 RID: 1477
		[Tooltip("Any variables to appear in the string")]
		public SharedGenericVariable[] variables;

		// Token: 0x040005C6 RID: 1478
		[RequiredField]
		[Tooltip("The result of the format")]
		public SharedString storeResult;

		// Token: 0x040005C7 RID: 1479
		private object[] variableValues;
	}
}
