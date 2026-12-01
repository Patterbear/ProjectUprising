using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x02000201 RID: 513
	[AddComponentMenu("Behavior Designer/Behavior Manager")]
	public class BehaviorManager : MonoBehaviour
	{
		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060008C8 RID: 2248 RVA: 0x0001AAD4 File Offset: 0x00018CD4
		// (set) Token: 0x060008C9 RID: 2249 RVA: 0x0001AADC File Offset: 0x00018CDC
		public UpdateIntervalType UpdateInterval
		{
			get
			{
				return this.updateInterval;
			}
			set
			{
				this.updateInterval = value;
				this.UpdateIntervalChanged();
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060008CA RID: 2250 RVA: 0x0001AAEC File Offset: 0x00018CEC
		// (set) Token: 0x060008CB RID: 2251 RVA: 0x0001AAF4 File Offset: 0x00018CF4
		public float UpdateIntervalSeconds
		{
			get
			{
				return this.updateIntervalSeconds;
			}
			set
			{
				this.updateIntervalSeconds = value;
				this.UpdateIntervalChanged();
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060008CC RID: 2252 RVA: 0x0001AB04 File Offset: 0x00018D04
		// (set) Token: 0x060008CD RID: 2253 RVA: 0x0001AB0C File Offset: 0x00018D0C
		public BehaviorManager.ExecutionsPerTickType ExecutionsPerTick
		{
			get
			{
				return this.executionsPerTick;
			}
			set
			{
				this.executionsPerTick = value;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060008CE RID: 2254 RVA: 0x0001AB18 File Offset: 0x00018D18
		// (set) Token: 0x060008CF RID: 2255 RVA: 0x0001AB20 File Offset: 0x00018D20
		public int MaxTaskExecutionsPerTick
		{
			get
			{
				return this.maxTaskExecutionsPerTick;
			}
			set
			{
				this.maxTaskExecutionsPerTick = value;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060008D0 RID: 2256 RVA: 0x0001AB2C File Offset: 0x00018D2C
		public List<BehaviorManager.BehaviorTree> BehaviorTrees
		{
			get
			{
				return this.behaviorTrees;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060008D1 RID: 2257 RVA: 0x0001AB34 File Offset: 0x00018D34
		private static MethodInfo PlayMakerStopMethod
		{
			get
			{
				if (BehaviorManager.playMakerStopMethod == null)
				{
					BehaviorManager.playMakerStopMethod = TaskUtility.GetTypeWithinAssembly("BehaviorDesigner.Runtime.BehaviorManager_PlayMaker").GetMethod("StopPlayMaker");
				}
				return BehaviorManager.playMakerStopMethod;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060008D2 RID: 2258 RVA: 0x0001AB6C File Offset: 0x00018D6C
		private static MethodInfo UScriptStopMethod
		{
			get
			{
				if (BehaviorManager.uScriptStopMethod == null)
				{
					BehaviorManager.uScriptStopMethod = TaskUtility.GetTypeWithinAssembly("BehaviorDesigner.Runtime.BehaviorManager_uScript").GetMethod("StopuScript");
				}
				return BehaviorManager.uScriptStopMethod;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060008D3 RID: 2259 RVA: 0x0001ABA4 File Offset: 0x00018DA4
		private static MethodInfo DialogueSystemStopMethod
		{
			get
			{
				if (BehaviorManager.dialogueSystemStopMethod == null)
				{
					BehaviorManager.dialogueSystemStopMethod = TaskUtility.GetTypeWithinAssembly("BehaviorDesigner.Runtime.BehaviorManager_DialogueSystem").GetMethod("StopDialogueSystem");
				}
				return BehaviorManager.dialogueSystemStopMethod;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060008D4 RID: 2260 RVA: 0x0001ABDC File Offset: 0x00018DDC
		private static MethodInfo USequencerStopMethod
		{
			get
			{
				if (BehaviorManager.uSequencerStopMethod == null)
				{
					BehaviorManager.uSequencerStopMethod = TaskUtility.GetTypeWithinAssembly("BehaviorDesigner.Runtime.BehaviorManager_uSequencer").GetMethod("StopuSequencer");
				}
				return BehaviorManager.uSequencerStopMethod;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060008D5 RID: 2261 RVA: 0x0001AC14 File Offset: 0x00018E14
		private static MethodInfo ICodeStopMethod
		{
			get
			{
				if (BehaviorManager.iCodeStopMethod == null)
				{
					BehaviorManager.iCodeStopMethod = TaskUtility.GetTypeWithinAssembly("BehaviorDesigner.Runtime.BehaviorManager_ICode").GetMethod("StopICode");
				}
				return BehaviorManager.iCodeStopMethod;
			}
		}

		// Token: 0x060008D6 RID: 2262 RVA: 0x0001AC4C File Offset: 0x00018E4C
		public void Awake()
		{
			BehaviorManager.instance = this;
			this.UpdateIntervalChanged();
		}

		// Token: 0x060008D7 RID: 2263 RVA: 0x0001AC5C File Offset: 0x00018E5C
		private void UpdateIntervalChanged()
		{
			base.StopCoroutine("CoroutineUpdate");
			if (this.updateInterval == UpdateIntervalType.EveryFrame)
			{
				base.enabled = true;
			}
			else if (this.updateInterval == UpdateIntervalType.SpecifySeconds)
			{
				if (Application.isPlaying)
				{
					this.updateWait = new WaitForSeconds(this.updateIntervalSeconds);
					base.StartCoroutine("CoroutineUpdate");
				}
				base.enabled = false;
			}
			else
			{
				base.enabled = false;
			}
		}

		// Token: 0x060008D8 RID: 2264 RVA: 0x0001ACD4 File Offset: 0x00018ED4
		public void OnDestroy()
		{
			for (int i = this.behaviorTrees.Count - 1; i > -1; i--)
			{
				this.DisableBehavior(this.behaviorTrees[i].behavior);
			}
			this.thirdPartyTaskCompare = null;
			ObjectPool.Clear();
		}

		// Token: 0x060008D9 RID: 2265 RVA: 0x0001AD24 File Offset: 0x00018F24
		public void OnApplicationQuit()
		{
			for (int i = this.behaviorTrees.Count - 1; i > -1; i--)
			{
				this.DisableBehavior(this.behaviorTrees[i].behavior);
			}
		}

		// Token: 0x060008DA RID: 2266 RVA: 0x0001AD68 File Offset: 0x00018F68
		public void EnableBehavior(Behavior behavior)
		{
			if (this.IsBehaviorEnabled(behavior))
			{
				return;
			}
			BehaviorManager.BehaviorTree behaviorTree;
			if (this.pausedBehaviorTrees.TryGetValue(behavior, out behaviorTree))
			{
				this.behaviorTrees.Add(behaviorTree);
				this.pausedBehaviorTrees.Remove(behavior);
				behavior.ExecutionStatus = TaskStatus.Running;
				for (int i = 0; i < behaviorTree.taskList.Count; i++)
				{
					behaviorTree.taskList[i].OnPause(false);
				}
				return;
			}
			BehaviorManager.TaskAddData taskAddData = ObjectPool.Get<BehaviorManager.TaskAddData>();
			taskAddData.Initialize();
			if (behavior.ExternalBehavior != null)
			{
				List<SharedVariable> list = null;
				bool force = false;
				if (!behavior.HasInheritedVariables)
				{
					behavior.GetBehaviorSource().CheckForSerialization(false, null);
					list = behavior.GetAllVariables();
					behavior.HasInheritedVariables = true;
					force = true;
				}
				behavior.ExternalBehavior.BehaviorSource.Owner = behavior.ExternalBehavior;
				behavior.ExternalBehavior.BehaviorSource.CheckForSerialization(force, behavior.GetBehaviorSource());
				if (list != null)
				{
					for (int j = 0; j < list.Count; j++)
					{
						behavior.SetVariable(list[j].Name, list[j]);
					}
				}
			}
			else
			{
				behavior.GetBehaviorSource().CheckForSerialization(false, null);
			}
			Task rootTask = behavior.GetBehaviorSource().RootTask;
			if (rootTask == null)
			{
				Debug.LogError(string.Format("The behavior \"{0}\" on GameObject \"{1}\" contains no root task. This behavior will be disabled.", behavior.GetBehaviorSource().behaviorName, behavior.gameObject.name));
				return;
			}
			behaviorTree = ObjectPool.Get<BehaviorManager.BehaviorTree>();
			behaviorTree.Initialize(behavior);
			behaviorTree.parentIndex.Add(-1);
			behaviorTree.relativeChildIndex.Add(-1);
			behaviorTree.parentCompositeIndex.Add(-1);
			bool flag = behavior.ExternalBehavior != null;
			int num = this.AddToTaskList(behaviorTree, rootTask, ref flag, taskAddData);
			if (num < 0)
			{
				behaviorTree = null;
				int num2 = num;
				switch (num2 + 6)
				{
				case 0:
					Debug.LogError(string.Format("The behavior \"{0}\" on GameObject \"{1}\" contains a root task which is disabled. This behavior will be disabled.", new object[]
					{
						behavior.GetBehaviorSource().behaviorName,
						behavior.gameObject.name,
						taskAddData.errorTaskName,
						taskAddData.errorTask
					}));
					break;
				case 1:
					Debug.LogError(string.Format("The behavior \"{0}\" on GameObject \"{1}\" contains a Behavior Tree Reference task ({2} (index {3})) that which has an element with a null value in the externalBehaviors array. This behavior will be disabled.", new object[]
					{
						behavior.GetBehaviorSource().behaviorName,
						behavior.gameObject.name,
						taskAddData.errorTaskName,
						taskAddData.errorTask
					}));
					break;
				case 2:
					Debug.LogError(string.Format("The behavior \"{0}\" on GameObject \"{1}\" contains multiple external behavior trees at the root task or as a child of a parent task which cannot contain so many children (such as a decorator task). This behavior will be disabled.", behavior.GetBehaviorSource().behaviorName, behavior.gameObject.name));
					break;
				case 3:
					Debug.LogError(string.Format("The behavior \"{0}\" on GameObject \"{1}\" contains a null task (referenced from parent task {2} (index {3})). This behavior will be disabled.", new object[]
					{
						behavior.GetBehaviorSource().behaviorName,
						behavior.gameObject.name,
						taskAddData.errorTaskName,
						taskAddData.errorTask
					}));
					break;
				case 4:
					Debug.LogError(string.Format("The behavior \"{0}\" on GameObject \"{1}\" cannot find the referenced external task. This behavior will be disabled.", behavior.GetBehaviorSource().behaviorName, behavior.gameObject.name));
					break;
				case 5:
					Debug.LogError(string.Format("The behavior \"{0}\" on GameObject \"{1}\" contains a parent task ({2} (index {3})) with no children. This behavior will be disabled.", new object[]
					{
						behavior.GetBehaviorSource().behaviorName,
						behavior.gameObject.name,
						taskAddData.errorTaskName,
						taskAddData.errorTask
					}));
					break;
				}
				return;
			}
			if (behavior.ResetValuesOnRestart)
			{
				behavior.SaveResetValues();
			}
			Stack<int> stack = ObjectPool.Get<Stack<int>>();
			stack.Clear();
			behaviorTree.activeStack.Add(stack);
			behaviorTree.interruptionIndex.Add(-1);
			behaviorTree.nonInstantTaskStatus.Add(TaskStatus.Inactive);
			for (int k = 0; k < behaviorTree.taskList.Count; k++)
			{
				behaviorTree.taskList[k].OnAwake();
			}
			this.behaviorTrees.Add(behaviorTree);
			this.behaviorTreeMap.Add(behavior, behaviorTree);
			behaviorTree.behavior.OnBehaviorStarted();
			behavior.ExecutionStatus = TaskStatus.Running;
			this.PushTask(behaviorTree, 0, 0);
		}

		// Token: 0x060008DB RID: 2267 RVA: 0x0001B19C File Offset: 0x0001939C
		private int AddToTaskList(BehaviorManager.BehaviorTree behaviorTree, Task task, ref bool hasExternalBehavior, BehaviorManager.TaskAddData data)
		{
			if (task == null)
			{
				return -3;
			}
			task.GameObject = behaviorTree.behavior.gameObject;
			task.Transform = behaviorTree.behavior.transform;
			task.Owner = behaviorTree.behavior;
			if (task is BehaviorReference)
			{
				BehaviorReference behaviorReference = task as BehaviorReference;
				if (behaviorReference == null)
				{
					return -2;
				}
				ExternalBehavior[] externalBehaviors;
				if ((externalBehaviors = behaviorReference.GetExternalBehaviors()) == null)
				{
					return -2;
				}
				BehaviorSource[] array = new BehaviorSource[externalBehaviors.Length];
				for (int i = 0; i < externalBehaviors.Length; i++)
				{
					if (externalBehaviors[i] == null)
					{
						data.errorTask = behaviorTree.taskList.Count;
						data.errorTaskName = (string.IsNullOrEmpty(task.FriendlyName) ? task.GetType().ToString() : task.FriendlyName);
						return -5;
					}
					array[i] = externalBehaviors[i].BehaviorSource;
					array[i].Owner = externalBehaviors[i];
				}
				if (array == null)
				{
					return -2;
				}
				ParentTask parentTask = data.parentTask;
				int parentIndex = data.parentIndex;
				int compositeParentIndex = data.compositeParentIndex;
				data.depth++;
				for (int j = 0; j < array.Length; j++)
				{
					BehaviorSource behaviorSource = ObjectPool.Get<BehaviorSource>();
					behaviorSource.Initialize(array[j].Owner);
					array[j].CheckForSerialization(true, behaviorSource);
					Task rootTask = behaviorSource.RootTask;
					if (rootTask == null)
					{
						return -2;
					}
					if (behaviorSource.Variables != null)
					{
						for (int k = 0; k < behaviorSource.Variables.Count; k++)
						{
							SharedVariable sharedVariable;
							if ((sharedVariable = behaviorTree.behavior.GetVariable(behaviorSource.Variables[k].Name)) == null)
							{
								sharedVariable = behaviorSource.Variables[k];
								behaviorTree.behavior.SetVariable(sharedVariable.Name, sharedVariable);
							}
							if (data.inheritedFields == null)
							{
								data.inheritedFields = ObjectPool.Get<Dictionary<string, BehaviorManager.TaskAddData.InheritedFieldValue>>();
								data.inheritedFields.Clear();
							}
							if (!data.inheritedFields.ContainsKey(sharedVariable.Name))
							{
								BehaviorManager.TaskAddData.InheritedFieldValue inheritedFieldValue = ObjectPool.Get<BehaviorManager.TaskAddData.InheritedFieldValue>();
								inheritedFieldValue.Initialize(sharedVariable, data.depth);
								data.inheritedFields.Add(sharedVariable.Name, inheritedFieldValue);
							}
						}
					}
					ObjectPool.Return<BehaviorSource>(behaviorSource);
					FieldInfo[] allFields = TaskUtility.GetAllFields(task.GetType());
					for (int l = 0; l < allFields.Length; l++)
					{
						if (TaskUtility.HasAttribute(allFields[l], typeof(InheritedFieldAttribute)))
						{
							if (data.inheritedFields == null)
							{
								data.inheritedFields = ObjectPool.Get<Dictionary<string, BehaviorManager.TaskAddData.InheritedFieldValue>>();
								data.inheritedFields.Clear();
							}
							if (!data.inheritedFields.ContainsKey(allFields[l].Name))
							{
								BehaviorManager.TaskAddData.InheritedFieldValue inheritedFieldValue2 = ObjectPool.Get<BehaviorManager.TaskAddData.InheritedFieldValue>();
								if (allFields[j].FieldType.IsSubclassOf(typeof(SharedVariable)))
								{
									SharedVariable sharedVariable2 = allFields[l].GetValue(task) as SharedVariable;
									if (sharedVariable2.IsShared)
									{
										SharedVariable variable = behaviorTree.behavior.GetVariable(sharedVariable2.Name);
										inheritedFieldValue2.Initialize(variable, data.depth);
										data.inheritedFields.Add(allFields[l].Name, inheritedFieldValue2);
									}
									else
									{
										inheritedFieldValue2.Initialize(sharedVariable2, data.depth);
										data.inheritedFields.Add(allFields[l].Name, inheritedFieldValue2);
									}
								}
								else
								{
									inheritedFieldValue2.Initialize(allFields[l].GetValue(task), data.depth);
									data.inheritedFields.Add(allFields[l].Name, inheritedFieldValue2);
								}
							}
						}
					}
					if (j > 0)
					{
						data.parentTask = parentTask;
						data.parentIndex = parentIndex;
						data.compositeParentIndex = compositeParentIndex;
						if (data.parentTask == null || j >= data.parentTask.MaxChildren())
						{
							return -4;
						}
						behaviorTree.parentIndex.Add(data.parentIndex);
						behaviorTree.relativeChildIndex.Add(data.parentTask.Children.Count);
						behaviorTree.parentCompositeIndex.Add(data.compositeParentIndex);
						behaviorTree.childrenIndex[data.parentIndex].Add(behaviorTree.taskList.Count);
						data.parentTask.AddChild(rootTask, data.parentTask.Children.Count);
					}
					hasExternalBehavior = true;
					bool fromExternalTask = data.fromExternalTask;
					data.fromExternalTask = true;
					int result;
					if ((result = this.AddToTaskList(behaviorTree, rootTask, ref hasExternalBehavior, data)) < 0)
					{
						return result;
					}
					data.fromExternalTask = fromExternalTask;
				}
				if (data.inheritedFields != null)
				{
					Dictionary<string, BehaviorManager.TaskAddData.InheritedFieldValue> dictionary = ObjectPool.Get<Dictionary<string, BehaviorManager.TaskAddData.InheritedFieldValue>>();
					dictionary.Clear();
					foreach (KeyValuePair<string, BehaviorManager.TaskAddData.InheritedFieldValue> keyValuePair in data.inheritedFields)
					{
						if (keyValuePair.Value.Depth != data.depth)
						{
							dictionary.Add(keyValuePair.Key, keyValuePair.Value);
						}
					}
					ObjectPool.Return<Dictionary<string, BehaviorManager.TaskAddData.InheritedFieldValue>>(data.inheritedFields);
					data.inheritedFields = dictionary;
				}
				data.depth--;
			}
			else
			{
				task.ReferenceID = behaviorTree.taskList.Count;
				behaviorTree.taskList.Add(task);
				if (data.inheritedFields != null)
				{
					FieldInfo[] allFields2 = TaskUtility.GetAllFields(task.GetType());
					for (int m = 0; m < allFields2.Length; m++)
					{
						object value = allFields2[m].GetValue(task);
						BehaviorManager.TaskAddData.InheritedFieldValue inheritedFieldValue3;
						if (data.inheritedFields.TryGetValue(allFields2[m].Name, out inheritedFieldValue3) && TaskUtility.HasAttribute(allFields2[m], typeof(InheritedFieldAttribute)))
						{
							allFields2[m].SetValue(task, inheritedFieldValue3.Value);
						}
						else if (value is SharedVariable)
						{
							SharedVariable sharedVariable3 = value as SharedVariable;
							if (!string.IsNullOrEmpty(sharedVariable3.Name) && data.inheritedFields.TryGetValue(sharedVariable3.Name, out inheritedFieldValue3))
							{
								object value2 = inheritedFieldValue3.Value;
								if (allFields2[m].FieldType.Equals(typeof(SharedVariable)) || value2.GetType().Equals(allFields2[m].FieldType))
								{
									allFields2[m].SetValue(task, value2);
								}
							}
						}
					}
				}
				if (data.fromExternalTask)
				{
					int index = behaviorTree.relativeChildIndex[behaviorTree.relativeChildIndex.Count - 1];
					data.parentTask.ReplaceAddChild(task, index);
				}
				if (task is ParentTask)
				{
					ParentTask parentTask2 = task as ParentTask;
					if (parentTask2.Children == null || parentTask2.Children.Count == 0)
					{
						data.errorTask = behaviorTree.taskList.Count - 1;
						data.errorTaskName = (string.IsNullOrEmpty(behaviorTree.taskList[data.errorTask].FriendlyName) ? behaviorTree.taskList[data.errorTask].GetType().ToString() : behaviorTree.taskList[data.errorTask].FriendlyName);
						return -1;
					}
					int num = behaviorTree.taskList.Count - 1;
					List<int> list = ObjectPool.Get<List<int>>();
					list.Clear();
					behaviorTree.childrenIndex.Add(list);
					list = ObjectPool.Get<List<int>>();
					list.Clear();
					behaviorTree.childConditionalIndex.Add(list);
					int count = parentTask2.Children.Count;
					for (int n = 0; n < count; n++)
					{
						behaviorTree.parentIndex.Add(num);
						behaviorTree.relativeChildIndex.Add(n);
						behaviorTree.childrenIndex[num].Add(behaviorTree.taskList.Count);
						data.parentTask = (task as ParentTask);
						data.parentIndex = num;
						if (task is Composite)
						{
							data.compositeParentIndex = num;
						}
						behaviorTree.parentCompositeIndex.Add(data.compositeParentIndex);
						int num2;
						if ((num2 = this.AddToTaskList(behaviorTree, parentTask2.Children[n], ref hasExternalBehavior, data)) < 0)
						{
							if (num2 == -3)
							{
								data.errorTask = num;
								data.errorTaskName = (string.IsNullOrEmpty(behaviorTree.taskList[data.errorTask].FriendlyName) ? behaviorTree.taskList[data.errorTask].GetType().ToString() : behaviorTree.taskList[data.errorTask].FriendlyName);
							}
							return num2;
						}
					}
				}
				else
				{
					behaviorTree.childrenIndex.Add(null);
					behaviorTree.childConditionalIndex.Add(null);
					if (task is Conditional)
					{
						int num3 = behaviorTree.taskList.Count - 1;
						int num4 = behaviorTree.parentCompositeIndex[num3];
						if (num4 != -1)
						{
							behaviorTree.childConditionalIndex[num4].Add(num3);
						}
					}
				}
			}
			return 0;
		}

		// Token: 0x060008DC RID: 2268 RVA: 0x0001BB20 File Offset: 0x00019D20
		public void DisableBehavior(Behavior behavior)
		{
			this.DisableBehavior(behavior, false);
		}

		// Token: 0x060008DD RID: 2269 RVA: 0x0001BB2C File Offset: 0x00019D2C
		public void DisableBehavior(Behavior behavior, bool paused)
		{
			if (!this.IsBehaviorEnabled(behavior) || !this.behaviorTreeMap.ContainsKey(behavior))
			{
				return;
			}
			BehaviorManager.BehaviorTree behaviorTree = this.behaviorTreeMap[behavior];
			if (paused)
			{
				if (!this.pausedBehaviorTrees.ContainsKey(behavior))
				{
					this.pausedBehaviorTrees.Add(behavior, behaviorTree);
					behavior.ExecutionStatus = TaskStatus.Inactive;
					for (int i = 0; i < behaviorTree.taskList.Count; i++)
					{
						behaviorTree.taskList[i].OnPause(true);
					}
					this.behaviorTrees.Remove(behaviorTree);
				}
			}
			else
			{
				TaskStatus executionStatus = TaskStatus.Success;
				for (int j = behaviorTree.activeStack.Count - 1; j > -1; j--)
				{
					while (behaviorTree.activeStack[j].Count > 0)
					{
						int count = behaviorTree.activeStack[j].Count;
						this.PopTask(behaviorTree, behaviorTree.activeStack[j].Peek(), j, ref executionStatus, true, false);
						if (count == 1)
						{
							break;
						}
					}
				}
				this.RemoveChildConditionalReevaluate(behaviorTree, -1);
				for (int k = 0; k < behaviorTree.taskList.Count; k++)
				{
					behaviorTree.taskList[k].OnBehaviorComplete();
				}
				behavior.ExecutionStatus = executionStatus;
				behavior.OnBehaviorEnded();
				this.behaviorTreeMap.Remove(behavior);
				this.behaviorTrees.Remove(behaviorTree);
				ObjectPool.Return<BehaviorManager.BehaviorTree>(behaviorTree);
			}
		}

		// Token: 0x060008DE RID: 2270 RVA: 0x0001BCB0 File Offset: 0x00019EB0
		public void RestartBehavior(Behavior behavior)
		{
			if (!this.IsBehaviorEnabled(behavior))
			{
				return;
			}
			BehaviorManager.BehaviorTree behaviorTree = this.behaviorTreeMap[behavior];
			TaskStatus taskStatus = TaskStatus.Success;
			for (int i = behaviorTree.activeStack.Count - 1; i > -1; i--)
			{
				while (behaviorTree.activeStack[i].Count > 0)
				{
					int count = behaviorTree.activeStack[i].Count;
					this.PopTask(behaviorTree, behaviorTree.activeStack[i].Peek(), i, ref taskStatus, true, false);
					if (count == 1)
					{
						break;
					}
				}
			}
			for (int j = 0; j < behaviorTree.taskList.Count; j++)
			{
				behaviorTree.taskList[j].OnBehaviorComplete();
			}
			behavior.OnBehaviorRestarted();
			this.Restart(behaviorTree);
		}

		// Token: 0x060008DF RID: 2271 RVA: 0x0001BD90 File Offset: 0x00019F90
		public bool IsBehaviorEnabled(Behavior behavior)
		{
			return this.behaviorTreeMap != null && this.behaviorTreeMap.Count > 0 && behavior != null && behavior.ExecutionStatus == TaskStatus.Running;
		}

		// Token: 0x060008E0 RID: 2272 RVA: 0x0001BDD4 File Offset: 0x00019FD4
		public void Update()
		{
			this.Tick();
		}

		// Token: 0x060008E1 RID: 2273 RVA: 0x0001BDDC File Offset: 0x00019FDC
		public void LateUpdate()
		{
			for (int i = 0; i < this.behaviorTrees.Count; i++)
			{
				if (this.behaviorTrees[i].behavior.HasEvent[13])
				{
					for (int j = this.behaviorTrees[i].activeStack.Count - 1; j > -1; j--)
					{
						int index = this.behaviorTrees[i].activeStack[j].Peek();
						this.behaviorTrees[i].taskList[index].OnLateUpdate();
					}
				}
			}
		}

		// Token: 0x060008E2 RID: 2274 RVA: 0x0001BE88 File Offset: 0x0001A088
		public void FixedUpdate()
		{
			for (int i = 0; i < this.behaviorTrees.Count; i++)
			{
				if (this.behaviorTrees[i].behavior.HasEvent[14])
				{
					for (int j = this.behaviorTrees[i].activeStack.Count - 1; j > -1; j--)
					{
						int index = this.behaviorTrees[i].activeStack[j].Peek();
						this.behaviorTrees[i].taskList[index].OnFixedUpdate();
					}
				}
			}
		}

		// Token: 0x060008E3 RID: 2275 RVA: 0x0001BF34 File Offset: 0x0001A134
		private IEnumerator CoroutineUpdate()
		{
			for (;;)
			{
				this.Tick();
				yield return this.updateWait;
			}
			yield break;
		}

		// Token: 0x060008E4 RID: 2276 RVA: 0x0001BF50 File Offset: 0x0001A150
		public void Tick()
		{
			for (int i = 0; i < this.behaviorTrees.Count; i++)
			{
				this.Tick(this.behaviorTrees[i]);
			}
		}

		// Token: 0x060008E5 RID: 2277 RVA: 0x0001BF8C File Offset: 0x0001A18C
		public void Tick(Behavior behavior)
		{
			if (behavior == null || !this.IsBehaviorEnabled(behavior))
			{
				return;
			}
			this.Tick(this.behaviorTreeMap[behavior]);
		}

		// Token: 0x060008E6 RID: 2278 RVA: 0x0001BFBC File Offset: 0x0001A1BC
		private void Tick(BehaviorManager.BehaviorTree behaviorTree)
		{
			behaviorTree.executionCount = 0;
			this.ReevaluateParentTasks(behaviorTree);
			this.ReevaluateConditionalTasks(behaviorTree);
			for (int i = behaviorTree.activeStack.Count - 1; i > -1; i--)
			{
				TaskStatus taskStatus = TaskStatus.Inactive;
				int num;
				if (i < behaviorTree.interruptionIndex.Count && (num = behaviorTree.interruptionIndex[i]) != -1)
				{
					behaviorTree.interruptionIndex[i] = -1;
					while (behaviorTree.activeStack[i].Peek() != num)
					{
						int count = behaviorTree.activeStack[i].Count;
						this.PopTask(behaviorTree, behaviorTree.activeStack[i].Peek(), i, ref taskStatus, true);
						if (count == 1)
						{
							break;
						}
					}
					if (i < behaviorTree.activeStack.Count && behaviorTree.activeStack[i].Count > 0 && behaviorTree.taskList[num] == behaviorTree.taskList[behaviorTree.activeStack[i].Peek()])
					{
						if (behaviorTree.taskList[num] is ParentTask)
						{
							taskStatus = (behaviorTree.taskList[num] as ParentTask).OverrideStatus();
						}
						this.PopTask(behaviorTree, num, i, ref taskStatus, true);
					}
				}
				int num2 = -1;
				while (taskStatus != TaskStatus.Running && i < behaviorTree.activeStack.Count && behaviorTree.activeStack[i].Count > 0)
				{
					int num3 = behaviorTree.activeStack[i].Peek();
					if ((i < behaviorTree.activeStack.Count && behaviorTree.activeStack[i].Count > 0 && num2 == behaviorTree.activeStack[i].Peek()) || !this.IsBehaviorEnabled(behaviorTree.behavior))
					{
						break;
					}
					num2 = num3;
					taskStatus = this.RunTask(behaviorTree, num3, i, taskStatus);
				}
			}
		}

		// Token: 0x060008E7 RID: 2279 RVA: 0x0001C1C4 File Offset: 0x0001A3C4
		private void ReevaluateConditionalTasks(BehaviorManager.BehaviorTree behaviorTree)
		{
			for (int i = behaviorTree.conditionalReevaluate.Count - 1; i > -1; i--)
			{
				if (behaviorTree.conditionalReevaluate[i].compositeIndex != -1)
				{
					int index = behaviorTree.conditionalReevaluate[i].index;
					TaskStatus taskStatus = behaviorTree.taskList[index].OnUpdate();
					if (taskStatus != behaviorTree.conditionalReevaluate[i].taskStatus)
					{
						int compositeIndex = behaviorTree.conditionalReevaluate[i].compositeIndex;
						for (int j = behaviorTree.activeStack.Count - 1; j > -1; j--)
						{
							if (behaviorTree.activeStack[j].Count > 0)
							{
								int num = behaviorTree.activeStack[j].Peek();
								int num2 = this.FindLCA(behaviorTree, index, num);
								if (num2 == compositeIndex)
								{
									int count = behaviorTree.activeStack.Count;
									while (num != -1 && num != num2 && behaviorTree.activeStack.Count == count)
									{
										TaskStatus taskStatus2 = TaskStatus.Failure;
										this.PopTask(behaviorTree, num, j, ref taskStatus2, false);
										num = behaviorTree.parentIndex[num];
									}
								}
							}
						}
						for (int k = behaviorTree.conditionalReevaluate.Count - 1; k > i - 1; k--)
						{
							BehaviorManager.BehaviorTree.ConditionalReevaluate conditionalReevaluate = behaviorTree.conditionalReevaluate[k];
							if (this.FindLCA(behaviorTree, compositeIndex, conditionalReevaluate.index) == compositeIndex)
							{
								ObjectPool.Return<BehaviorManager.BehaviorTree.ConditionalReevaluate>(behaviorTree.conditionalReevaluate[k]);
								behaviorTree.conditionalReevaluateMap.Remove(behaviorTree.conditionalReevaluate[k].index);
								behaviorTree.conditionalReevaluate.RemoveAt(k);
							}
						}
						for (int l = i - 1; l > -1; l--)
						{
							BehaviorManager.BehaviorTree.ConditionalReevaluate conditionalReevaluate2 = behaviorTree.conditionalReevaluate[l];
							if (behaviorTree.parentCompositeIndex[conditionalReevaluate2.index] == behaviorTree.parentCompositeIndex[index])
							{
								for (int m = 0; m < behaviorTree.childrenIndex[compositeIndex].Count; m++)
								{
									if (this.IsParentTask(behaviorTree, behaviorTree.childrenIndex[compositeIndex][m], conditionalReevaluate2.index))
									{
										int num3 = behaviorTree.childrenIndex[compositeIndex][m];
										while (!(behaviorTree.taskList[num3] is Composite))
										{
											if (behaviorTree.childrenIndex[num3] == null)
											{
												break;
											}
											num3 = behaviorTree.childrenIndex[num3][0];
										}
										if (behaviorTree.taskList[num3] is Composite)
										{
											conditionalReevaluate2.compositeIndex = num3;
										}
										break;
									}
								}
							}
						}
						this.conditionalParentIndexes.Clear();
						for (int num4 = behaviorTree.parentIndex[index]; num4 != compositeIndex; num4 = behaviorTree.parentIndex[num4])
						{
							this.conditionalParentIndexes.Add(num4);
						}
						if (this.conditionalParentIndexes.Count == 0)
						{
							this.conditionalParentIndexes.Add(behaviorTree.parentIndex[index]);
						}
						ParentTask parentTask = behaviorTree.taskList[compositeIndex] as ParentTask;
						parentTask.OnConditionalAbort(behaviorTree.relativeChildIndex[this.conditionalParentIndexes[this.conditionalParentIndexes.Count - 1]]);
						for (int n = this.conditionalParentIndexes.Count - 1; n > -1; n--)
						{
							parentTask = (behaviorTree.taskList[this.conditionalParentIndexes[n]] as ParentTask);
							if (n == 0)
							{
								parentTask.OnConditionalAbort(behaviorTree.relativeChildIndex[index]);
							}
							else
							{
								parentTask.OnConditionalAbort(behaviorTree.relativeChildIndex[this.conditionalParentIndexes[n - 1]]);
							}
						}
					}
				}
			}
		}

		// Token: 0x060008E8 RID: 2280 RVA: 0x0001C5E0 File Offset: 0x0001A7E0
		private void ReevaluateParentTasks(BehaviorManager.BehaviorTree behaviorTree)
		{
			for (int i = behaviorTree.parentReevaluate.Count - 1; i > -1; i--)
			{
				int num = behaviorTree.parentReevaluate[i];
				if (behaviorTree.taskList[num] is Decorator)
				{
					if (behaviorTree.taskList[num].OnUpdate() == TaskStatus.Failure)
					{
						this.Interrupt(behaviorTree.behavior, behaviorTree.taskList[num]);
					}
				}
				else if (behaviorTree.taskList[num] is Composite)
				{
					ParentTask parentTask = behaviorTree.taskList[num] as ParentTask;
					if (parentTask.OnReevaluationStarted())
					{
						int num2 = 0;
						TaskStatus status = this.RunParentTask(behaviorTree, num, ref num2, TaskStatus.Inactive);
						parentTask.OnReevaluationEnded(status);
					}
				}
			}
		}

		// Token: 0x060008E9 RID: 2281 RVA: 0x0001C6AC File Offset: 0x0001A8AC
		private TaskStatus RunTask(BehaviorManager.BehaviorTree behaviorTree, int taskIndex, int stackIndex, TaskStatus previousStatus)
		{
			Task task = behaviorTree.taskList[taskIndex];
			if (task == null)
			{
				return previousStatus;
			}
			TaskStatus taskStatus = previousStatus;
			if (!task.IsInstant && (behaviorTree.nonInstantTaskStatus[stackIndex] == TaskStatus.Failure || behaviorTree.nonInstantTaskStatus[stackIndex] == TaskStatus.Success))
			{
				taskStatus = behaviorTree.nonInstantTaskStatus[stackIndex];
				this.PopTask(behaviorTree, taskIndex, stackIndex, ref taskStatus, true);
				return taskStatus;
			}
			this.PushTask(behaviorTree, taskIndex, stackIndex);
			if (task is ParentTask)
			{
				ParentTask parentTask = task as ParentTask;
				taskStatus = this.RunParentTask(behaviorTree, taskIndex, ref stackIndex, taskStatus);
				taskStatus = parentTask.OverrideStatus(taskStatus);
			}
			else
			{
				taskStatus = task.OnUpdate();
			}
			if (taskStatus != TaskStatus.Running)
			{
				if (task.IsInstant)
				{
					this.PopTask(behaviorTree, taskIndex, stackIndex, ref taskStatus, true);
				}
				else
				{
					behaviorTree.nonInstantTaskStatus[stackIndex] = taskStatus;
				}
			}
			return taskStatus;
		}

		// Token: 0x060008EA RID: 2282 RVA: 0x0001C788 File Offset: 0x0001A988
		private TaskStatus RunParentTask(BehaviorManager.BehaviorTree behaviorTree, int taskIndex, ref int stackIndex, TaskStatus status)
		{
			ParentTask parentTask = behaviorTree.taskList[taskIndex] as ParentTask;
			if (!parentTask.CanRunParallelChildren() || parentTask.OverrideStatus(TaskStatus.Running) != TaskStatus.Running)
			{
				TaskStatus taskStatus = TaskStatus.Inactive;
				int num = stackIndex;
				int num2 = -1;
				while (parentTask.CanExecute() && (taskStatus != TaskStatus.Running || parentTask.CanRunParallelChildren()) && this.IsBehaviorEnabled(behaviorTree.behavior))
				{
					List<int> list = behaviorTree.childrenIndex[taskIndex];
					int num3 = parentTask.CurrentChildIndex();
					if ((this.executionsPerTick == BehaviorManager.ExecutionsPerTickType.NoDuplicates && num3 == num2) || (this.executionsPerTick == BehaviorManager.ExecutionsPerTickType.Count && behaviorTree.executionCount >= this.maxTaskExecutionsPerTick))
					{
						status = TaskStatus.Running;
						break;
					}
					num2 = num3;
					if (parentTask.CanRunParallelChildren())
					{
						behaviorTree.activeStack.Add(ObjectPool.Get<Stack<int>>());
						behaviorTree.interruptionIndex.Add(-1);
						behaviorTree.nonInstantTaskStatus.Add(TaskStatus.Inactive);
						stackIndex = behaviorTree.activeStack.Count - 1;
						parentTask.OnChildStarted(num3);
					}
					else
					{
						parentTask.OnChildStarted();
					}
					taskStatus = (status = this.RunTask(behaviorTree, list[num3], stackIndex, status));
				}
				stackIndex = num;
			}
			return status;
		}

		// Token: 0x060008EB RID: 2283 RVA: 0x0001C8BC File Offset: 0x0001AABC
		private void PushTask(BehaviorManager.BehaviorTree behaviorTree, int taskIndex, int stackIndex)
		{
			if (!this.IsBehaviorEnabled(behaviorTree.behavior) || stackIndex >= behaviorTree.activeStack.Count)
			{
				return;
			}
			Stack<int> stack = behaviorTree.activeStack[stackIndex];
			if (stack.Count == 0 || stack.Peek() != taskIndex)
			{
				stack.Push(taskIndex);
				behaviorTree.nonInstantTaskStatus[stackIndex] = TaskStatus.Running;
				behaviorTree.executionCount++;
				Task task = behaviorTree.taskList[taskIndex];
				task.OnStart();
				if (task is ParentTask)
				{
					ParentTask parentTask = task as ParentTask;
					if (parentTask.CanReevaluate())
					{
						behaviorTree.parentReevaluate.Add(taskIndex);
					}
				}
			}
		}

		// Token: 0x060008EC RID: 2284 RVA: 0x0001C970 File Offset: 0x0001AB70
		private void PopTask(BehaviorManager.BehaviorTree behaviorTree, int taskIndex, int stackIndex, ref TaskStatus status, bool popChildren)
		{
			this.PopTask(behaviorTree, taskIndex, stackIndex, ref status, popChildren, true);
		}

		// Token: 0x060008ED RID: 2285 RVA: 0x0001C980 File Offset: 0x0001AB80
		private void PopTask(BehaviorManager.BehaviorTree behaviorTree, int taskIndex, int stackIndex, ref TaskStatus status, bool popChildren, bool notifyOnEmptyStack)
		{
			if (!this.IsBehaviorEnabled(behaviorTree.behavior) || stackIndex >= behaviorTree.activeStack.Count || behaviorTree.activeStack[stackIndex].Count == 0 || taskIndex != behaviorTree.activeStack[stackIndex].Peek())
			{
				return;
			}
			behaviorTree.activeStack[stackIndex].Pop();
			behaviorTree.nonInstantTaskStatus[stackIndex] = TaskStatus.Inactive;
			this.StopThirdPartyTask(behaviorTree, taskIndex);
			Task task = behaviorTree.taskList[taskIndex];
			task.OnEnd();
			int num = behaviorTree.parentIndex[taskIndex];
			if (num != -1)
			{
				if (task is Conditional)
				{
					int num2 = behaviorTree.parentCompositeIndex[taskIndex];
					if (num2 != -1)
					{
						Composite composite = behaviorTree.taskList[num2] as Composite;
						if (composite.AbortType != AbortType.None)
						{
							BehaviorManager.BehaviorTree.ConditionalReevaluate conditionalReevaluate;
							if (behaviorTree.conditionalReevaluateMap.TryGetValue(taskIndex, out conditionalReevaluate))
							{
								conditionalReevaluate.compositeIndex = -1;
							}
							else
							{
								BehaviorManager.BehaviorTree.ConditionalReevaluate conditionalReevaluate2 = ObjectPool.Get<BehaviorManager.BehaviorTree.ConditionalReevaluate>();
								conditionalReevaluate2.Initialize(taskIndex, status, stackIndex, (composite.AbortType == AbortType.LowerPriority) ? -1 : num2);
								behaviorTree.conditionalReevaluate.Add(conditionalReevaluate2);
								behaviorTree.conditionalReevaluateMap.Add(taskIndex, conditionalReevaluate2);
							}
						}
					}
				}
				ParentTask parentTask = behaviorTree.taskList[num] as ParentTask;
				if (!parentTask.CanRunParallelChildren())
				{
					parentTask.OnChildExecuted(status);
					status = parentTask.Decorate(status);
				}
				else
				{
					parentTask.OnChildExecuted(behaviorTree.relativeChildIndex[taskIndex], status);
				}
			}
			if (task is ParentTask)
			{
				ParentTask parentTask2 = task as ParentTask;
				if (parentTask2.CanReevaluate())
				{
					for (int i = behaviorTree.parentReevaluate.Count - 1; i > -1; i--)
					{
						if (behaviorTree.parentReevaluate[i] == taskIndex)
						{
							behaviorTree.parentReevaluate.RemoveAt(i);
							break;
						}
					}
				}
				if (parentTask2 is Composite)
				{
					Composite composite2 = parentTask2 as Composite;
					if (composite2.AbortType == AbortType.Self || composite2.AbortType == AbortType.None || behaviorTree.activeStack[stackIndex].Count == 0)
					{
						this.RemoveChildConditionalReevaluate(behaviorTree, taskIndex);
					}
					else if (composite2.AbortType == AbortType.LowerPriority || composite2.AbortType == AbortType.Both)
					{
						for (int j = 0; j < behaviorTree.childConditionalIndex[taskIndex].Count; j++)
						{
							int key = behaviorTree.childConditionalIndex[taskIndex][j];
							BehaviorManager.BehaviorTree.ConditionalReevaluate conditionalReevaluate3;
							if (behaviorTree.conditionalReevaluateMap.TryGetValue(key, out conditionalReevaluate3))
							{
								conditionalReevaluate3.compositeIndex = behaviorTree.parentCompositeIndex[taskIndex];
							}
						}
						for (int k = 0; k < behaviorTree.conditionalReevaluate.Count; k++)
						{
							if (behaviorTree.conditionalReevaluate[k].compositeIndex == taskIndex)
							{
								behaviorTree.conditionalReevaluate[k].compositeIndex = behaviorTree.parentCompositeIndex[taskIndex];
							}
						}
					}
				}
			}
			if (popChildren)
			{
				for (int l = behaviorTree.activeStack.Count - 1; l > stackIndex; l--)
				{
					if (behaviorTree.activeStack[l].Count > 0 && this.IsParentTask(behaviorTree, taskIndex, behaviorTree.activeStack[l].Peek()))
					{
						TaskStatus taskStatus = TaskStatus.Failure;
						for (int m = behaviorTree.activeStack[l].Count; m > 0; m--)
						{
							this.PopTask(behaviorTree, behaviorTree.activeStack[l].Peek(), l, ref taskStatus, false, notifyOnEmptyStack);
						}
					}
				}
			}
			if (behaviorTree.activeStack[stackIndex].Count == 0)
			{
				if (stackIndex == 0)
				{
					if (notifyOnEmptyStack)
					{
						if (behaviorTree.behavior.RestartWhenComplete)
						{
							this.Restart(behaviorTree);
						}
						else
						{
							this.DisableBehavior(behaviorTree.behavior);
							behaviorTree.behavior.ExecutionStatus = status;
						}
					}
					status = TaskStatus.Inactive;
				}
				else
				{
					this.RemoveStack(behaviorTree, stackIndex);
					status = TaskStatus.Running;
				}
			}
		}

		// Token: 0x060008EE RID: 2286 RVA: 0x0001CDBC File Offset: 0x0001AFBC
		private void RemoveChildConditionalReevaluate(BehaviorManager.BehaviorTree behaviorTree, int compositeIndex)
		{
			for (int i = behaviorTree.conditionalReevaluate.Count - 1; i > -1; i--)
			{
				if (behaviorTree.conditionalReevaluate[i].compositeIndex == compositeIndex)
				{
					ObjectPool.Return<BehaviorManager.BehaviorTree.ConditionalReevaluate>(behaviorTree.conditionalReevaluate[i]);
					int index = behaviorTree.conditionalReevaluate[i].index;
					behaviorTree.conditionalReevaluateMap.Remove(index);
					behaviorTree.conditionalReevaluate.RemoveAt(i);
				}
			}
		}

		// Token: 0x060008EF RID: 2287 RVA: 0x0001CE3C File Offset: 0x0001B03C
		private void Restart(BehaviorManager.BehaviorTree behaviorTree)
		{
			this.RemoveChildConditionalReevaluate(behaviorTree, -1);
			if (behaviorTree.behavior.ResetValuesOnRestart)
			{
				behaviorTree.behavior.SaveResetValues();
			}
			behaviorTree.behavior.OnBehaviorStarted();
			this.PushTask(behaviorTree, 0, 0);
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x0001CE80 File Offset: 0x0001B080
		private bool IsParentTask(BehaviorManager.BehaviorTree behaviorTree, int possibleParent, int possibleChild)
		{
			int num2;
			for (int num = possibleChild; num != -1; num = num2)
			{
				num2 = behaviorTree.parentIndex[num];
				if (num2 == possibleParent)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060008F1 RID: 2289 RVA: 0x0001CEB8 File Offset: 0x0001B0B8
		public void Interrupt(Behavior behavior, Task task)
		{
			this.Interrupt(behavior, task, task);
		}

		// Token: 0x060008F2 RID: 2290 RVA: 0x0001CEC4 File Offset: 0x0001B0C4
		public void Interrupt(Behavior behavior, Task task, Task interruptionTask)
		{
			if (!this.IsBehaviorEnabled(behavior))
			{
				return;
			}
			int num = -1;
			BehaviorManager.BehaviorTree behaviorTree = this.behaviorTreeMap[behavior];
			for (int i = 0; i < behaviorTree.taskList.Count; i++)
			{
				if (behaviorTree.taskList[i].ReferenceID == task.ReferenceID)
				{
					num = i;
					break;
				}
			}
			if (num > -1)
			{
				for (int j = 0; j < behaviorTree.activeStack.Count; j++)
				{
					if (behaviorTree.activeStack[j].Count > 0)
					{
						for (int num2 = behaviorTree.activeStack[j].Peek(); num2 != -1; num2 = behaviorTree.parentIndex[num2])
						{
							if (num2 == num)
							{
								behaviorTree.interruptionIndex[j] = num;
								break;
							}
						}
					}
				}
			}
		}

		// Token: 0x060008F3 RID: 2291 RVA: 0x0001CFB4 File Offset: 0x0001B1B4
		public void StopThirdPartyTask(BehaviorManager.BehaviorTree behaviorTree, int taskIndex)
		{
			this.thirdPartyTaskCompare.Task = behaviorTree.taskList[taskIndex];
			object key;
			if (this.taskObjectMap.TryGetValue(this.thirdPartyTaskCompare, out key))
			{
				BehaviorManager.ThirdPartyObjectType thirdPartyObjectType = this.objectTaskMap[key].ThirdPartyObjectType;
				if (BehaviorManager.invokeParameters == null)
				{
					BehaviorManager.invokeParameters = new object[1];
				}
				BehaviorManager.invokeParameters[0] = behaviorTree.taskList[taskIndex];
				switch (thirdPartyObjectType)
				{
				case BehaviorManager.ThirdPartyObjectType.PlayMaker:
					BehaviorManager.PlayMakerStopMethod.Invoke(null, BehaviorManager.invokeParameters);
					break;
				case BehaviorManager.ThirdPartyObjectType.uScript:
					BehaviorManager.UScriptStopMethod.Invoke(null, BehaviorManager.invokeParameters);
					break;
				case BehaviorManager.ThirdPartyObjectType.DialogueSystem:
					BehaviorManager.DialogueSystemStopMethod.Invoke(null, BehaviorManager.invokeParameters);
					break;
				case BehaviorManager.ThirdPartyObjectType.uSequencer:
					BehaviorManager.USequencerStopMethod.Invoke(null, BehaviorManager.invokeParameters);
					break;
				case BehaviorManager.ThirdPartyObjectType.ICode:
					BehaviorManager.ICodeStopMethod.Invoke(null, BehaviorManager.invokeParameters);
					break;
				}
				this.RemoveActiveThirdPartyTask(behaviorTree.taskList[taskIndex]);
			}
		}

		// Token: 0x060008F4 RID: 2292 RVA: 0x0001D0CC File Offset: 0x0001B2CC
		public void RemoveActiveThirdPartyTask(Task task)
		{
			this.thirdPartyTaskCompare.Task = task;
			object obj;
			if (this.taskObjectMap.TryGetValue(this.thirdPartyTaskCompare, out obj))
			{
				ObjectPool.Return<object>(obj);
				this.taskObjectMap.Remove(this.thirdPartyTaskCompare);
				this.objectTaskMap.Remove(obj);
			}
		}

		// Token: 0x060008F5 RID: 2293 RVA: 0x0001D124 File Offset: 0x0001B324
		private void RemoveStack(BehaviorManager.BehaviorTree behaviorTree, int stackIndex)
		{
			Stack<int> stack = behaviorTree.activeStack[stackIndex];
			stack.Clear();
			ObjectPool.Return<Stack<int>>(stack);
			behaviorTree.activeStack.RemoveAt(stackIndex);
			behaviorTree.interruptionIndex.RemoveAt(stackIndex);
			behaviorTree.nonInstantTaskStatus.RemoveAt(stackIndex);
		}

		// Token: 0x060008F6 RID: 2294 RVA: 0x0001D170 File Offset: 0x0001B370
		private int FindLCA(BehaviorManager.BehaviorTree behaviorTree, int taskIndex1, int taskIndex2)
		{
			HashSet<int> hashSet = ObjectPool.Get<HashSet<int>>();
			hashSet.Clear();
			int num;
			for (num = taskIndex1; num != -1; num = behaviorTree.parentIndex[num])
			{
				hashSet.Add(num);
			}
			num = taskIndex2;
			while (!hashSet.Contains(num))
			{
				num = behaviorTree.parentIndex[num];
			}
			return num;
		}

		// Token: 0x060008F7 RID: 2295 RVA: 0x0001D1D0 File Offset: 0x0001B3D0
		public List<Task> GetActiveTasks(Behavior behavior)
		{
			if (!this.IsBehaviorEnabled(behavior))
			{
				return null;
			}
			List<Task> list = new List<Task>();
			BehaviorManager.BehaviorTree behaviorTree = this.behaviorTreeMap[behavior];
			for (int i = 0; i < behaviorTree.activeStack.Count; i++)
			{
				Task task = behaviorTree.taskList[behaviorTree.activeStack[i].Peek()];
				if (task is BehaviorDesigner.Runtime.Tasks.Action)
				{
					list.Add(task);
				}
			}
			return list;
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x0001D250 File Offset: 0x0001B450
		public void BehaviorOnCollisionEnter(Collision collision, Behavior behavior)
		{
			if (!this.IsBehaviorEnabled(behavior))
			{
				return;
			}
			BehaviorManager.BehaviorTree behaviorTree = this.behaviorTreeMap[behavior];
			for (int i = 0; i < behaviorTree.activeStack.Count; i++)
			{
				for (int num = behaviorTree.activeStack[i].Peek(); num != -1; num = behaviorTree.parentIndex[num])
				{
					behaviorTree.taskList[num].OnCollisionEnter(collision);
				}
			}
			for (int j = 0; j < behaviorTree.conditionalReevaluate.Count; j++)
			{
				int num = behaviorTree.conditionalReevaluate[j].index;
				behaviorTree.taskList[num].OnCollisionEnter(collision);
			}
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x0001D310 File Offset: 0x0001B510
		public void BehaviorOnCollisionExit(Collision collision, Behavior behavior)
		{
			if (!this.IsBehaviorEnabled(behavior))
			{
				return;
			}
			BehaviorManager.BehaviorTree behaviorTree = this.behaviorTreeMap[behavior];
			for (int i = 0; i < behaviorTree.activeStack.Count; i++)
			{
				for (int num = behaviorTree.activeStack[i].Peek(); num != -1; num = behaviorTree.parentIndex[num])
				{
					behaviorTree.taskList[num].OnCollisionExit(collision);
				}
			}
			for (int j = 0; j < behaviorTree.conditionalReevaluate.Count; j++)
			{
				int num = behaviorTree.conditionalReevaluate[j].index;
				behaviorTree.taskList[num].OnCollisionExit(collision);
			}
		}

		// Token: 0x060008FA RID: 2298 RVA: 0x0001D3D0 File Offset: 0x0001B5D0
		public void BehaviorOnCollisionStay(Collision collision, Behavior behavior)
		{
			if (!this.IsBehaviorEnabled(behavior))
			{
				return;
			}
			BehaviorManager.BehaviorTree behaviorTree = this.behaviorTreeMap[behavior];
			for (int i = 0; i < behaviorTree.activeStack.Count; i++)
			{
				for (int num = behaviorTree.activeStack[i].Peek(); num != -1; num = behaviorTree.parentIndex[num])
				{
					behaviorTree.taskList[num].OnCollisionStay(collision);
				}
			}
			for (int j = 0; j < behaviorTree.conditionalReevaluate.Count; j++)
			{
				int num = behaviorTree.conditionalReevaluate[j].index;
				behaviorTree.taskList[num].OnCollisionStay(collision);
			}
		}

		// Token: 0x060008FB RID: 2299 RVA: 0x0001D490 File Offset: 0x0001B690
		public void BehaviorOnTriggerEnter(Collider other, Behavior behavior)
		{
			if (!this.IsBehaviorEnabled(behavior))
			{
				return;
			}
			BehaviorManager.BehaviorTree behaviorTree = this.behaviorTreeMap[behavior];
			for (int i = 0; i < behaviorTree.activeStack.Count; i++)
			{
				for (int num = behaviorTree.activeStack[i].Peek(); num != -1; num = behaviorTree.parentIndex[num])
				{
					behaviorTree.taskList[num].OnTriggerEnter(other);
				}
			}
			for (int j = 0; j < behaviorTree.conditionalReevaluate.Count; j++)
			{
				int num = behaviorTree.conditionalReevaluate[j].index;
				behaviorTree.taskList[num].OnTriggerEnter(other);
			}
		}

		// Token: 0x060008FC RID: 2300 RVA: 0x0001D550 File Offset: 0x0001B750
		public void BehaviorOnTriggerExit(Collider other, Behavior behavior)
		{
			if (!this.IsBehaviorEnabled(behavior))
			{
				return;
			}
			BehaviorManager.BehaviorTree behaviorTree = this.behaviorTreeMap[behavior];
			for (int i = 0; i < behaviorTree.activeStack.Count; i++)
			{
				for (int num = behaviorTree.activeStack[i].Peek(); num != -1; num = behaviorTree.parentIndex[num])
				{
					behaviorTree.taskList[num].OnTriggerExit(other);
				}
			}
			for (int j = 0; j < behaviorTree.conditionalReevaluate.Count; j++)
			{
				int num = behaviorTree.conditionalReevaluate[j].index;
				behaviorTree.taskList[num].OnTriggerExit(other);
			}
		}

		// Token: 0x060008FD RID: 2301 RVA: 0x0001D610 File Offset: 0x0001B810
		public void BehaviorOnTriggerStay(Collider other, Behavior behavior)
		{
			if (!this.IsBehaviorEnabled(behavior))
			{
				return;
			}
			BehaviorManager.BehaviorTree behaviorTree = this.behaviorTreeMap[behavior];
			for (int i = 0; i < behaviorTree.activeStack.Count; i++)
			{
				for (int num = behaviorTree.activeStack[i].Peek(); num != -1; num = behaviorTree.parentIndex[num])
				{
					behaviorTree.taskList[num].OnTriggerStay(other);
				}
			}
			for (int j = 0; j < behaviorTree.conditionalReevaluate.Count; j++)
			{
				int num = behaviorTree.conditionalReevaluate[j].index;
				behaviorTree.taskList[num].OnTriggerStay(other);
			}
		}

		// Token: 0x060008FE RID: 2302 RVA: 0x0001D6D0 File Offset: 0x0001B8D0
		public void BehaviorOnCollisionEnter2D(Collision2D collision, Behavior behavior)
		{
			if (!this.IsBehaviorEnabled(behavior))
			{
				return;
			}
			BehaviorManager.BehaviorTree behaviorTree = this.behaviorTreeMap[behavior];
			for (int i = 0; i < behaviorTree.activeStack.Count; i++)
			{
				for (int num = behaviorTree.activeStack[i].Peek(); num != -1; num = behaviorTree.parentIndex[num])
				{
					behaviorTree.taskList[num].OnCollisionEnter2D(collision);
				}
			}
			for (int j = 0; j < behaviorTree.conditionalReevaluate.Count; j++)
			{
				int num = behaviorTree.conditionalReevaluate[j].index;
				behaviorTree.taskList[num].OnCollisionEnter2D(collision);
			}
		}

		// Token: 0x060008FF RID: 2303 RVA: 0x0001D790 File Offset: 0x0001B990
		public void BehaviorOnCollisionExit2D(Collision2D collision, Behavior behavior)
		{
			if (!this.IsBehaviorEnabled(behavior))
			{
				return;
			}
			BehaviorManager.BehaviorTree behaviorTree = this.behaviorTreeMap[behavior];
			for (int i = 0; i < behaviorTree.activeStack.Count; i++)
			{
				for (int num = behaviorTree.activeStack[i].Peek(); num != -1; num = behaviorTree.parentIndex[num])
				{
					behaviorTree.taskList[num].OnCollisionExit2D(collision);
				}
			}
			for (int j = 0; j < behaviorTree.conditionalReevaluate.Count; j++)
			{
				int num = behaviorTree.conditionalReevaluate[j].index;
				behaviorTree.taskList[num].OnCollisionExit2D(collision);
			}
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x0001D850 File Offset: 0x0001BA50
		public void BehaviorOnCollisionStay2D(Collision2D collision, Behavior behavior)
		{
			if (!this.IsBehaviorEnabled(behavior))
			{
				return;
			}
			BehaviorManager.BehaviorTree behaviorTree = this.behaviorTreeMap[behavior];
			for (int i = 0; i < behaviorTree.activeStack.Count; i++)
			{
				for (int num = behaviorTree.activeStack[i].Peek(); num != -1; num = behaviorTree.parentIndex[num])
				{
					behaviorTree.taskList[num].OnCollisionStay2D(collision);
				}
			}
			for (int j = 0; j < behaviorTree.conditionalReevaluate.Count; j++)
			{
				int num = behaviorTree.conditionalReevaluate[j].index;
				behaviorTree.taskList[num].OnCollisionStay2D(collision);
			}
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x0001D910 File Offset: 0x0001BB10
		public void BehaviorOnTriggerEnter2D(Collider2D other, Behavior behavior)
		{
			if (!this.IsBehaviorEnabled(behavior))
			{
				return;
			}
			BehaviorManager.BehaviorTree behaviorTree = this.behaviorTreeMap[behavior];
			for (int i = 0; i < behaviorTree.activeStack.Count; i++)
			{
				for (int num = behaviorTree.activeStack[i].Peek(); num != -1; num = behaviorTree.parentIndex[num])
				{
					behaviorTree.taskList[num].OnTriggerEnter2D(other);
				}
			}
			for (int j = 0; j < behaviorTree.conditionalReevaluate.Count; j++)
			{
				int num = behaviorTree.conditionalReevaluate[j].index;
				behaviorTree.taskList[num].OnTriggerEnter2D(other);
			}
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x0001D9D0 File Offset: 0x0001BBD0
		public void BehaviorOnTriggerExit2D(Collider2D other, Behavior behavior)
		{
			if (!this.IsBehaviorEnabled(behavior))
			{
				return;
			}
			BehaviorManager.BehaviorTree behaviorTree = this.behaviorTreeMap[behavior];
			for (int i = 0; i < behaviorTree.activeStack.Count; i++)
			{
				for (int num = behaviorTree.activeStack[i].Peek(); num != -1; num = behaviorTree.parentIndex[num])
				{
					behaviorTree.taskList[num].OnTriggerExit2D(other);
				}
			}
			for (int j = 0; j < behaviorTree.conditionalReevaluate.Count; j++)
			{
				int num = behaviorTree.conditionalReevaluate[j].index;
				behaviorTree.taskList[num].OnTriggerExit2D(other);
			}
		}

		// Token: 0x06000903 RID: 2307 RVA: 0x0001DA90 File Offset: 0x0001BC90
		public void BehaviorOnTriggerStay2D(Collider2D other, Behavior behavior)
		{
			if (!this.IsBehaviorEnabled(behavior))
			{
				return;
			}
			BehaviorManager.BehaviorTree behaviorTree = this.behaviorTreeMap[behavior];
			for (int i = 0; i < behaviorTree.activeStack.Count; i++)
			{
				for (int num = behaviorTree.activeStack[i].Peek(); num != -1; num = behaviorTree.parentIndex[num])
				{
					behaviorTree.taskList[num].OnTriggerStay2D(other);
				}
			}
			for (int j = 0; j < behaviorTree.conditionalReevaluate.Count; j++)
			{
				int num = behaviorTree.conditionalReevaluate[j].index;
				behaviorTree.taskList[num].OnTriggerStay2D(other);
			}
		}

		// Token: 0x06000904 RID: 2308 RVA: 0x0001DB50 File Offset: 0x0001BD50
		public void BehaviorOnControllerColliderHit(ControllerColliderHit hit, Behavior behavior)
		{
			if (!this.IsBehaviorEnabled(behavior))
			{
				return;
			}
			BehaviorManager.BehaviorTree behaviorTree = this.behaviorTreeMap[behavior];
			for (int i = 0; i < behaviorTree.activeStack.Count; i++)
			{
				for (int num = behaviorTree.activeStack[i].Peek(); num != -1; num = behaviorTree.parentIndex[num])
				{
					behaviorTree.taskList[num].OnControllerColliderHit(hit);
				}
			}
			for (int j = 0; j < behaviorTree.conditionalReevaluate.Count; j++)
			{
				int num = behaviorTree.conditionalReevaluate[j].index;
				behaviorTree.taskList[num].OnControllerColliderHit(hit);
			}
		}

		// Token: 0x06000905 RID: 2309 RVA: 0x0001DC10 File Offset: 0x0001BE10
		public bool MapObjectToTask(object objectKey, Task task, BehaviorManager.ThirdPartyObjectType objectType)
		{
			if (this.objectTaskMap.ContainsKey(objectKey))
			{
				string arg = string.Empty;
				switch (objectType)
				{
				case BehaviorManager.ThirdPartyObjectType.PlayMaker:
					arg = "PlayMaker FSM";
					break;
				case BehaviorManager.ThirdPartyObjectType.uScript:
					arg = "uScript Graph";
					break;
				case BehaviorManager.ThirdPartyObjectType.DialogueSystem:
					arg = "Dialogue System";
					break;
				case BehaviorManager.ThirdPartyObjectType.uSequencer:
					arg = "uSequencer sequence";
					break;
				case BehaviorManager.ThirdPartyObjectType.ICode:
					arg = "ICode state machine";
					break;
				}
				Debug.LogError(string.Format("Only one behavior can be mapped to the same instance of the {0}.", arg));
				return false;
			}
			BehaviorManager.ThirdPartyTask thirdPartyTask = ObjectPool.Get<BehaviorManager.ThirdPartyTask>();
			thirdPartyTask.Initialize(task, objectType);
			this.objectTaskMap.Add(objectKey, thirdPartyTask);
			this.taskObjectMap.Add(thirdPartyTask, objectKey);
			return true;
		}

		// Token: 0x06000906 RID: 2310 RVA: 0x0001DCC8 File Offset: 0x0001BEC8
		public Task TaskForObject(object objectKey)
		{
			BehaviorManager.ThirdPartyTask thirdPartyTask;
			if (!this.objectTaskMap.TryGetValue(objectKey, out thirdPartyTask))
			{
				return null;
			}
			return thirdPartyTask.Task;
		}

		// Token: 0x06000907 RID: 2311 RVA: 0x0001DCF0 File Offset: 0x0001BEF0
		private decimal RoundedTime()
		{
			return Math.Round((decimal)Time.time, 5, MidpointRounding.AwayFromZero);
		}

		// Token: 0x040006F9 RID: 1785
		public static BehaviorManager instance;

		// Token: 0x040006FA RID: 1786
		[SerializeField]
		private UpdateIntervalType updateInterval;

		// Token: 0x040006FB RID: 1787
		[SerializeField]
		private float updateIntervalSeconds;

		// Token: 0x040006FC RID: 1788
		[SerializeField]
		private BehaviorManager.ExecutionsPerTickType executionsPerTick;

		// Token: 0x040006FD RID: 1789
		[SerializeField]
		private int maxTaskExecutionsPerTick = 100;

		// Token: 0x040006FE RID: 1790
		private WaitForSeconds updateWait;

		// Token: 0x040006FF RID: 1791
		private List<BehaviorManager.BehaviorTree> behaviorTrees = new List<BehaviorManager.BehaviorTree>();

		// Token: 0x04000700 RID: 1792
		private Dictionary<Behavior, BehaviorManager.BehaviorTree> pausedBehaviorTrees = new Dictionary<Behavior, BehaviorManager.BehaviorTree>();

		// Token: 0x04000701 RID: 1793
		private Dictionary<Behavior, BehaviorManager.BehaviorTree> behaviorTreeMap = new Dictionary<Behavior, BehaviorManager.BehaviorTree>();

		// Token: 0x04000702 RID: 1794
		private List<int> conditionalParentIndexes = new List<int>();

		// Token: 0x04000703 RID: 1795
		private Dictionary<object, BehaviorManager.ThirdPartyTask> objectTaskMap = new Dictionary<object, BehaviorManager.ThirdPartyTask>();

		// Token: 0x04000704 RID: 1796
		private Dictionary<BehaviorManager.ThirdPartyTask, object> taskObjectMap = new Dictionary<BehaviorManager.ThirdPartyTask, object>(new BehaviorManager.ThirdPartyTaskComparer());

		// Token: 0x04000705 RID: 1797
		private BehaviorManager.ThirdPartyTask thirdPartyTaskCompare = new BehaviorManager.ThirdPartyTask();

		// Token: 0x04000706 RID: 1798
		private static MethodInfo playMakerStopMethod;

		// Token: 0x04000707 RID: 1799
		private static MethodInfo uScriptStopMethod;

		// Token: 0x04000708 RID: 1800
		private static MethodInfo dialogueSystemStopMethod;

		// Token: 0x04000709 RID: 1801
		private static MethodInfo uSequencerStopMethod;

		// Token: 0x0400070A RID: 1802
		private static MethodInfo iCodeStopMethod;

		// Token: 0x0400070B RID: 1803
		private static object[] invokeParameters;

		// Token: 0x02000202 RID: 514
		public enum ExecutionsPerTickType
		{
			// Token: 0x0400070D RID: 1805
			NoDuplicates,
			// Token: 0x0400070E RID: 1806
			Count
		}

		// Token: 0x02000203 RID: 515
		public class BehaviorTree
		{
			// Token: 0x06000909 RID: 2313 RVA: 0x0001DD9C File Offset: 0x0001BF9C
			public void Initialize(Behavior b)
			{
				this.behavior = b;
				for (int i = this.childrenIndex.Count - 1; i > -1; i--)
				{
					ObjectPool.Return<List<int>>(this.childrenIndex[i]);
				}
				for (int j = this.activeStack.Count - 1; j > -1; j--)
				{
					ObjectPool.Return<Stack<int>>(this.activeStack[j]);
				}
				for (int k = this.childConditionalIndex.Count - 1; k > -1; k--)
				{
					ObjectPool.Return<List<int>>(this.childConditionalIndex[k]);
				}
				this.taskList.Clear();
				this.parentIndex.Clear();
				this.childrenIndex.Clear();
				this.relativeChildIndex.Clear();
				this.activeStack.Clear();
				this.nonInstantTaskStatus.Clear();
				this.interruptionIndex.Clear();
				this.conditionalReevaluate.Clear();
				this.conditionalReevaluateMap.Clear();
				this.parentReevaluate.Clear();
				this.parentCompositeIndex.Clear();
				this.childConditionalIndex.Clear();
			}

			// Token: 0x0400070F RID: 1807
			public List<Task> taskList = new List<Task>();

			// Token: 0x04000710 RID: 1808
			public List<int> parentIndex = new List<int>();

			// Token: 0x04000711 RID: 1809
			public List<List<int>> childrenIndex = new List<List<int>>();

			// Token: 0x04000712 RID: 1810
			public List<int> relativeChildIndex = new List<int>();

			// Token: 0x04000713 RID: 1811
			public List<Stack<int>> activeStack = new List<Stack<int>>();

			// Token: 0x04000714 RID: 1812
			public List<TaskStatus> nonInstantTaskStatus = new List<TaskStatus>();

			// Token: 0x04000715 RID: 1813
			public List<int> interruptionIndex = new List<int>();

			// Token: 0x04000716 RID: 1814
			public List<BehaviorManager.BehaviorTree.ConditionalReevaluate> conditionalReevaluate = new List<BehaviorManager.BehaviorTree.ConditionalReevaluate>();

			// Token: 0x04000717 RID: 1815
			public Dictionary<int, BehaviorManager.BehaviorTree.ConditionalReevaluate> conditionalReevaluateMap = new Dictionary<int, BehaviorManager.BehaviorTree.ConditionalReevaluate>();

			// Token: 0x04000718 RID: 1816
			public List<int> parentReevaluate = new List<int>();

			// Token: 0x04000719 RID: 1817
			public List<int> parentCompositeIndex = new List<int>();

			// Token: 0x0400071A RID: 1818
			public List<List<int>> childConditionalIndex = new List<List<int>>();

			// Token: 0x0400071B RID: 1819
			public int executionCount;

			// Token: 0x0400071C RID: 1820
			public Behavior behavior;

			// Token: 0x02000204 RID: 516
			public class ConditionalReevaluate
			{
				// Token: 0x0600090B RID: 2315 RVA: 0x0001DEDC File Offset: 0x0001C0DC
				public void Initialize(int i, TaskStatus status, int stack, int composite)
				{
					this.index = i;
					this.taskStatus = status;
					this.stackIndex = stack;
					this.compositeIndex = composite;
				}

				// Token: 0x0400071D RID: 1821
				public int index;

				// Token: 0x0400071E RID: 1822
				public TaskStatus taskStatus;

				// Token: 0x0400071F RID: 1823
				public int compositeIndex = -1;

				// Token: 0x04000720 RID: 1824
				public int stackIndex = -1;
			}
		}

		// Token: 0x02000205 RID: 517
		public enum ThirdPartyObjectType
		{
			// Token: 0x04000722 RID: 1826
			PlayMaker,
			// Token: 0x04000723 RID: 1827
			uScript,
			// Token: 0x04000724 RID: 1828
			DialogueSystem,
			// Token: 0x04000725 RID: 1829
			uSequencer,
			// Token: 0x04000726 RID: 1830
			ICode
		}

		// Token: 0x02000206 RID: 518
		public class ThirdPartyTask
		{
			// Token: 0x17000072 RID: 114
			// (get) Token: 0x0600090D RID: 2317 RVA: 0x0001DF04 File Offset: 0x0001C104
			// (set) Token: 0x0600090E RID: 2318 RVA: 0x0001DF0C File Offset: 0x0001C10C
			public Task Task
			{
				get
				{
					return this.task;
				}
				set
				{
					this.task = value;
				}
			}

			// Token: 0x17000073 RID: 115
			// (get) Token: 0x0600090F RID: 2319 RVA: 0x0001DF18 File Offset: 0x0001C118
			public BehaviorManager.ThirdPartyObjectType ThirdPartyObjectType
			{
				get
				{
					return this.thirdPartyObjectType;
				}
			}

			// Token: 0x06000910 RID: 2320 RVA: 0x0001DF20 File Offset: 0x0001C120
			public void Initialize(Task t, BehaviorManager.ThirdPartyObjectType objectType)
			{
				this.task = t;
				this.thirdPartyObjectType = objectType;
			}

			// Token: 0x04000727 RID: 1831
			private Task task;

			// Token: 0x04000728 RID: 1832
			private BehaviorManager.ThirdPartyObjectType thirdPartyObjectType;
		}

		// Token: 0x02000207 RID: 519
		public class ThirdPartyTaskComparer : IEqualityComparer<BehaviorManager.ThirdPartyTask>
		{
			// Token: 0x06000912 RID: 2322 RVA: 0x0001DF38 File Offset: 0x0001C138
			public bool Equals(BehaviorManager.ThirdPartyTask a, BehaviorManager.ThirdPartyTask b)
			{
				return !object.ReferenceEquals(a, null) && !object.ReferenceEquals(b, null) && a.Task.Equals(b.Task);
			}

			// Token: 0x06000913 RID: 2323 RVA: 0x0001DF74 File Offset: 0x0001C174
			public int GetHashCode(BehaviorManager.ThirdPartyTask obj)
			{
				return (obj == null) ? 0 : obj.Task.GetHashCode();
			}
		}

		// Token: 0x02000208 RID: 520
		public class TaskAddData
		{
			// Token: 0x06000915 RID: 2325 RVA: 0x0001DFC4 File Offset: 0x0001C1C4
			public void Initialize()
			{
				if (this.inheritedFields != null)
				{
					foreach (KeyValuePair<string, BehaviorManager.TaskAddData.InheritedFieldValue> obj in this.inheritedFields)
					{
						ObjectPool.Return<KeyValuePair<string, BehaviorManager.TaskAddData.InheritedFieldValue>>(obj);
					}
				}
				ObjectPool.Return<Dictionary<string, BehaviorManager.TaskAddData.InheritedFieldValue>>(this.inheritedFields);
				this.fromExternalTask = false;
				this.parentTask = null;
				this.parentIndex = -1;
				this.depth = 0;
				this.compositeParentIndex = 0;
				this.inheritedFields = null;
			}

			// Token: 0x04000729 RID: 1833
			public bool fromExternalTask;

			// Token: 0x0400072A RID: 1834
			public ParentTask parentTask;

			// Token: 0x0400072B RID: 1835
			public int parentIndex = -1;

			// Token: 0x0400072C RID: 1836
			public int depth;

			// Token: 0x0400072D RID: 1837
			public int compositeParentIndex = -1;

			// Token: 0x0400072E RID: 1838
			public Dictionary<string, BehaviorManager.TaskAddData.InheritedFieldValue> inheritedFields;

			// Token: 0x0400072F RID: 1839
			public int errorTask = -1;

			// Token: 0x04000730 RID: 1840
			public string errorTaskName = string.Empty;

			// Token: 0x02000209 RID: 521
			public class InheritedFieldValue
			{
				// Token: 0x17000074 RID: 116
				// (get) Token: 0x06000917 RID: 2327 RVA: 0x0001E074 File Offset: 0x0001C274
				public object Value
				{
					get
					{
						return this.value;
					}
				}

				// Token: 0x17000075 RID: 117
				// (get) Token: 0x06000918 RID: 2328 RVA: 0x0001E07C File Offset: 0x0001C27C
				public int Depth
				{
					get
					{
						return this.depth;
					}
				}

				// Token: 0x06000919 RID: 2329 RVA: 0x0001E084 File Offset: 0x0001C284
				public void Initialize(object v, int d)
				{
					this.value = v;
					this.depth = d;
				}

				// Token: 0x04000731 RID: 1841
				private object value;

				// Token: 0x04000732 RID: 1842
				private int depth;
			}
		}
	}
}
