using System;
using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x0200020A RID: 522
	[Serializable]
	public class BehaviorSource : IVariableSource
	{
		// Token: 0x0600091A RID: 2330 RVA: 0x0001E094 File Offset: 0x0001C294
		public BehaviorSource()
		{
		}

		// Token: 0x0600091B RID: 2331 RVA: 0x0001E0BC File Offset: 0x0001C2BC
		public BehaviorSource(IBehavior owner)
		{
			this.Initialize(owner);
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x0600091C RID: 2332 RVA: 0x0001E0F4 File Offset: 0x0001C2F4
		// (set) Token: 0x0600091D RID: 2333 RVA: 0x0001E0FC File Offset: 0x0001C2FC
		public int BehaviorID
		{
			get
			{
				return this.behaviorID;
			}
			set
			{
				this.behaviorID = value;
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x0600091E RID: 2334 RVA: 0x0001E108 File Offset: 0x0001C308
		// (set) Token: 0x0600091F RID: 2335 RVA: 0x0001E110 File Offset: 0x0001C310
		public Task EntryTask
		{
			get
			{
				return this.mEntryTask;
			}
			set
			{
				this.mEntryTask = value;
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000920 RID: 2336 RVA: 0x0001E11C File Offset: 0x0001C31C
		// (set) Token: 0x06000921 RID: 2337 RVA: 0x0001E124 File Offset: 0x0001C324
		public Task RootTask
		{
			get
			{
				return this.mRootTask;
			}
			set
			{
				this.mRootTask = value;
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000922 RID: 2338 RVA: 0x0001E130 File Offset: 0x0001C330
		// (set) Token: 0x06000923 RID: 2339 RVA: 0x0001E138 File Offset: 0x0001C338
		public List<Task> DetachedTasks
		{
			get
			{
				return this.mDetachedTasks;
			}
			set
			{
				this.mDetachedTasks = value;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000924 RID: 2340 RVA: 0x0001E144 File Offset: 0x0001C344
		// (set) Token: 0x06000925 RID: 2341 RVA: 0x0001E158 File Offset: 0x0001C358
		public List<SharedVariable> Variables
		{
			get
			{
				this.CheckForSerialization(false, null);
				return this.mVariables;
			}
			set
			{
				this.mVariables = value;
				this.UpdateVariablesIndex();
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000926 RID: 2342 RVA: 0x0001E168 File Offset: 0x0001C368
		// (set) Token: 0x06000927 RID: 2343 RVA: 0x0001E170 File Offset: 0x0001C370
		public bool HasSerialized
		{
			get
			{
				return this.mHasSerialized;
			}
			set
			{
				this.mHasSerialized = value;
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000928 RID: 2344 RVA: 0x0001E17C File Offset: 0x0001C37C
		// (set) Token: 0x06000929 RID: 2345 RVA: 0x0001E184 File Offset: 0x0001C384
		public TaskSerializationData TaskData
		{
			get
			{
				return this.mTaskData;
			}
			set
			{
				this.mTaskData = value;
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600092A RID: 2346 RVA: 0x0001E190 File Offset: 0x0001C390
		// (set) Token: 0x0600092B RID: 2347 RVA: 0x0001E198 File Offset: 0x0001C398
		public IBehavior Owner
		{
			get
			{
				return this.mOwner;
			}
			set
			{
				this.mOwner = value;
			}
		}

		// Token: 0x0600092C RID: 2348 RVA: 0x0001E1A4 File Offset: 0x0001C3A4
		public void Initialize(IBehavior owner)
		{
			this.mOwner = owner;
		}

		// Token: 0x0600092D RID: 2349 RVA: 0x0001E1B0 File Offset: 0x0001C3B0
		public void Save(Task entryTask, Task rootTask, List<Task> detachedTasks)
		{
			this.mEntryTask = entryTask;
			this.mRootTask = rootTask;
			this.mDetachedTasks = detachedTasks;
		}

		// Token: 0x0600092E RID: 2350 RVA: 0x0001E1C8 File Offset: 0x0001C3C8
		public void Load(out Task entryTask, out Task rootTask, out List<Task> detachedTasks)
		{
			entryTask = this.mEntryTask;
			rootTask = this.mRootTask;
			detachedTasks = this.mDetachedTasks;
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x0001E1E4 File Offset: 0x0001C3E4
		public bool CheckForSerialization(bool force, BehaviorSource behaviorSource = null)
		{
			bool flag = (behaviorSource == null) ? this.HasSerialized : behaviorSource.HasSerialized;
			if (!flag || force)
			{
				if (behaviorSource != null)
				{
					behaviorSource.HasSerialized = true;
				}
				else
				{
					this.HasSerialized = true;
				}
				if (this.mTaskData != null && !string.IsNullOrEmpty(this.mTaskData.JSONSerialization))
				{
					DeserializeJSON.Load(this.mTaskData, (behaviorSource != null) ? behaviorSource : this);
				}
				else
				{
					BinaryDeserialization.Load(this.mTaskData, (behaviorSource != null) ? behaviorSource : this);
				}
				return true;
			}
			return false;
		}

		// Token: 0x06000930 RID: 2352 RVA: 0x0001E288 File Offset: 0x0001C488
		public SharedVariable GetVariable(string name)
		{
			if (name == null)
			{
				return null;
			}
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

		// Token: 0x06000931 RID: 2353 RVA: 0x0001E2F8 File Offset: 0x0001C4F8
		public List<SharedVariable> GetAllVariables()
		{
			return this.mVariables;
		}

		// Token: 0x06000932 RID: 2354 RVA: 0x0001E300 File Offset: 0x0001C500
		public void SetVariable(string name, SharedVariable sharedVariable)
		{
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

		// Token: 0x06000933 RID: 2355 RVA: 0x0001E3E0 File Offset: 0x0001C5E0
		public void UpdateVariableName(SharedVariable sharedVariable, string name)
		{
			this.CheckForSerialization(false, null);
			sharedVariable.Name = name;
			this.UpdateVariablesIndex();
		}

		// Token: 0x06000934 RID: 2356 RVA: 0x0001E3F8 File Offset: 0x0001C5F8
		public void SetAllVariables(List<SharedVariable> variables)
		{
			this.mVariables = variables;
		}

		// Token: 0x06000935 RID: 2357 RVA: 0x0001E404 File Offset: 0x0001C604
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

		// Token: 0x06000936 RID: 2358 RVA: 0x0001E4B0 File Offset: 0x0001C6B0
		public override string ToString()
		{
			if (this.mOwner == null)
			{
				return this.behaviorName;
			}
			return string.Format("{0} - {1}", this.Owner.GetOwnerName(), this.behaviorName);
		}

		// Token: 0x04000733 RID: 1843
		public string behaviorName = "Behavior";

		// Token: 0x04000734 RID: 1844
		public string behaviorDescription = string.Empty;

		// Token: 0x04000735 RID: 1845
		private int behaviorID = -1;

		// Token: 0x04000736 RID: 1846
		private Task mEntryTask;

		// Token: 0x04000737 RID: 1847
		private Task mRootTask;

		// Token: 0x04000738 RID: 1848
		private List<Task> mDetachedTasks;

		// Token: 0x04000739 RID: 1849
		private List<SharedVariable> mVariables;

		// Token: 0x0400073A RID: 1850
		private Dictionary<string, int> mSharedVariableIndex;

		// Token: 0x0400073B RID: 1851
		[NonSerialized]
		private bool mHasSerialized;

		// Token: 0x0400073C RID: 1852
		[SerializeField]
		private TaskSerializationData mTaskData;

		// Token: 0x0400073D RID: 1853
		[SerializeField]
		private IBehavior mOwner;
	}
}
