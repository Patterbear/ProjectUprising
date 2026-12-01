using System;
using System.Collections.Generic;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x02000235 RID: 565
	public class GlobalVariables : ScriptableObject, IVariableSource
	{
		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000A36 RID: 2614 RVA: 0x00022B3C File Offset: 0x00020D3C
		public static GlobalVariables Instance
		{
			get
			{
				if (GlobalVariables.instance == null)
				{
					GlobalVariables.instance = (Resources.Load("BehaviorDesignerGlobalVariables", typeof(GlobalVariables)) as GlobalVariables);
					if (GlobalVariables.instance != null)
					{
						GlobalVariables.instance.CheckForSerialization(false);
					}
				}
				return GlobalVariables.instance;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000A37 RID: 2615 RVA: 0x00022B98 File Offset: 0x00020D98
		// (set) Token: 0x06000A38 RID: 2616 RVA: 0x00022BA0 File Offset: 0x00020DA0
		public List<SharedVariable> Variables
		{
			get
			{
				return this.mVariables;
			}
			set
			{
				this.mVariables = value;
				this.UpdateVariablesIndex();
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000A39 RID: 2617 RVA: 0x00022BB0 File Offset: 0x00020DB0
		// (set) Token: 0x06000A3A RID: 2618 RVA: 0x00022BB8 File Offset: 0x00020DB8
		public VariableSerializationData VariableData
		{
			get
			{
				return this.mVariableData;
			}
			set
			{
				this.mVariableData = value;
			}
		}

		// Token: 0x06000A3B RID: 2619 RVA: 0x00022BC4 File Offset: 0x00020DC4
		public void CheckForSerialization(bool force)
		{
			if (force || this.mVariables == null || (this.mVariables.Count > 0 && this.mVariables[0] == null))
			{
				if (this.VariableData != null && !string.IsNullOrEmpty(this.VariableData.JSONSerialization))
				{
					DeserializeJSON.Load(this.VariableData.JSONSerialization, this);
				}
				else
				{
					BinaryDeserialization.Load(this);
				}
			}
		}

		// Token: 0x06000A3C RID: 2620 RVA: 0x00022C40 File Offset: 0x00020E40
		public SharedVariable GetVariable(string name)
		{
			if (name == null)
			{
				return null;
			}
			this.CheckForSerialization(false);
			if (this.mVariables != null)
			{
				if (this.mSharedVariableIndex == null || this.mSharedVariableIndex.Count != this.mVariables.Count)
				{
					this.UpdateVariablesIndex();
				}
				int index;
				if (this.mSharedVariableIndex.TryGetValue(name, out index))
				{
					return this.mVariables[index];
				}
			}
			return null;
		}

		// Token: 0x06000A3D RID: 2621 RVA: 0x00022CB4 File Offset: 0x00020EB4
		public List<SharedVariable> GetAllVariables()
		{
			this.CheckForSerialization(false);
			return this.mVariables;
		}

		// Token: 0x06000A3E RID: 2622 RVA: 0x00022CC4 File Offset: 0x00020EC4
		public void SetVariable(string name, SharedVariable sharedVariable)
		{
			this.CheckForSerialization(false);
			if (this.mVariables == null)
			{
				this.mVariables = new List<SharedVariable>();
			}
			else if (this.mSharedVariableIndex == null)
			{
				this.UpdateVariablesIndex();
			}
			sharedVariable.Name = name;
			int index;
			if (this.mSharedVariableIndex != null && this.mSharedVariableIndex.TryGetValue(name, out index))
			{
				SharedVariable sharedVariable2 = this.mVariables[index];
				if (!sharedVariable2.GetType().Equals(typeof(SharedVariable)) && !sharedVariable2.GetType().Equals(sharedVariable.GetType()))
				{
					Debug.LogError(string.Format("Error: Unable to set SharedVariable {0} - the variable type {1} does not match the existing type {2}", name, sharedVariable2.GetType(), sharedVariable.GetType()));
				}
				else
				{
					sharedVariable2.SetValue(sharedVariable.GetValue());
				}
			}
			else
			{
				this.mVariables.Add(sharedVariable);
				this.UpdateVariablesIndex();
			}
		}

		// Token: 0x06000A3F RID: 2623 RVA: 0x00022DAC File Offset: 0x00020FAC
		public void SetVariableValue(string name, object value)
		{
			SharedVariable variable = this.GetVariable(name);
			if (variable != null)
			{
				variable.SetValue(value);
				variable.ValueChanged();
			}
		}

		// Token: 0x06000A40 RID: 2624 RVA: 0x00022DD4 File Offset: 0x00020FD4
		public void UpdateVariableName(SharedVariable sharedVariable, string name)
		{
			this.CheckForSerialization(false);
			sharedVariable.Name = name;
			this.UpdateVariablesIndex();
		}

		// Token: 0x06000A41 RID: 2625 RVA: 0x00022DEC File Offset: 0x00020FEC
		public void SetAllVariables(List<SharedVariable> variables)
		{
			this.mVariables = variables;
		}

		// Token: 0x06000A42 RID: 2626 RVA: 0x00022DF8 File Offset: 0x00020FF8
		private void UpdateVariablesIndex()
		{
			if (this.mVariables == null)
			{
				if (this.mSharedVariableIndex != null)
				{
					this.mSharedVariableIndex = null;
				}
				return;
			}
			if (this.mSharedVariableIndex == null)
			{
				this.mSharedVariableIndex = new Dictionary<string, int>(this.mVariables.Count);
			}
			else
			{
				this.mSharedVariableIndex.Clear();
			}
			for (int i = 0; i < this.mVariables.Count; i++)
			{
				if (this.mVariables[i] != null)
				{
					this.mSharedVariableIndex.Add(this.mVariables[i].Name, i);
				}
			}
		}

		// Token: 0x040007A5 RID: 1957
		private static GlobalVariables instance;

		// Token: 0x040007A6 RID: 1958
		[SerializeField]
		private List<SharedVariable> mVariables;

		// Token: 0x040007A7 RID: 1959
		private Dictionary<string, int> mSharedVariableIndex;

		// Token: 0x040007A8 RID: 1960
		[SerializeField]
		private VariableSerializationData mVariableData;
	}
}
