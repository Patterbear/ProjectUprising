using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x02000230 RID: 560
	public class DeserializeJSON : UnityEngine.Object
	{
		// Token: 0x06000A14 RID: 2580 RVA: 0x00021634 File Offset: 0x0001F834
		public static void Load(TaskSerializationData taskData, BehaviorSource behaviorSource)
		{
			behaviorSource.EntryTask = null;
			behaviorSource.RootTask = null;
			behaviorSource.DetachedTasks = null;
			behaviorSource.Variables = null;
			Dictionary<int, Task> dictionary = new Dictionary<int, Task>();
			Dictionary<string, object> dictionary2 = MiniJSON.Deserialize(taskData.JSONSerialization) as Dictionary<string, object>;
			if (dictionary2 == null)
			{
				Debug.Log("Failed to deserialize");
				return;
			}
			DeserializeJSON.taskIDs = new Dictionary<DeserializeJSON.TaskField, List<int>>();
			DeserializeJSON.DeserializeVariables(behaviorSource, dictionary2, taskData.fieldSerializationData.unityObjects);
			if (dictionary2.ContainsKey("EntryTask"))
			{
				behaviorSource.EntryTask = DeserializeJSON.DeserializeTask(behaviorSource, dictionary2["EntryTask"] as Dictionary<string, object>, ref dictionary, taskData.fieldSerializationData.unityObjects);
			}
			if (dictionary2.ContainsKey("RootTask"))
			{
				behaviorSource.RootTask = DeserializeJSON.DeserializeTask(behaviorSource, dictionary2["RootTask"] as Dictionary<string, object>, ref dictionary, taskData.fieldSerializationData.unityObjects);
			}
			if (dictionary2.ContainsKey("DetachedTasks"))
			{
				List<Task> list = new List<Task>();
				foreach (object obj in (dictionary2["DetachedTasks"] as IEnumerable))
				{
					Dictionary<string, object> dict = (Dictionary<string, object>)obj;
					list.Add(DeserializeJSON.DeserializeTask(behaviorSource, dict, ref dictionary, taskData.fieldSerializationData.unityObjects));
				}
				behaviorSource.DetachedTasks = list;
			}
			if (DeserializeJSON.taskIDs != null && DeserializeJSON.taskIDs.Count > 0)
			{
				foreach (DeserializeJSON.TaskField key in DeserializeJSON.taskIDs.Keys)
				{
					List<int> list2 = DeserializeJSON.taskIDs[key];
					Type fieldType = key.fieldInfo.FieldType;
					if (key.fieldInfo.FieldType.IsArray)
					{
						int num = 0;
						for (int i = 0; i < list2.Count; i++)
						{
							Task task = dictionary[list2[i]];
							if (task.GetType().Equals(fieldType.GetElementType()) || task.GetType().IsSubclassOf(fieldType.GetElementType()))
							{
								num++;
							}
						}
						Array array = Array.CreateInstance(fieldType.GetElementType(), num);
						int num2 = 0;
						for (int j = 0; j < list2.Count; j++)
						{
							Task task2 = dictionary[list2[j]];
							if (task2.GetType().Equals(fieldType.GetElementType()) || task2.GetType().IsSubclassOf(fieldType.GetElementType()))
							{
								array.SetValue(task2, num2);
								num2++;
							}
						}
						key.fieldInfo.SetValue(key.task, array);
					}
					else
					{
						Task task3 = dictionary[list2[0]];
						if (task3.GetType().Equals(key.fieldInfo.FieldType) || task3.GetType().IsSubclassOf(key.fieldInfo.FieldType))
						{
							key.fieldInfo.SetValue(key.task, task3);
						}
					}
				}
				DeserializeJSON.taskIDs = null;
			}
		}

		// Token: 0x06000A15 RID: 2581 RVA: 0x000219C0 File Offset: 0x0001FBC0
		public static void Load(string serialization, GlobalVariables globalVariables)
		{
			if (globalVariables == null)
			{
				return;
			}
			Dictionary<string, object> dictionary = MiniJSON.Deserialize(serialization) as Dictionary<string, object>;
			if (dictionary == null)
			{
				Debug.Log("Failed to deserialize");
				return;
			}
			if (globalVariables.VariableData == null)
			{
				globalVariables.VariableData = new VariableSerializationData();
			}
			DeserializeJSON.DeserializeVariables(globalVariables, dictionary, globalVariables.VariableData.fieldSerializationData.unityObjects);
		}

		// Token: 0x06000A16 RID: 2582 RVA: 0x00021A24 File Offset: 0x0001FC24
		private static void DeserializeVariables(IVariableSource variableSource, Dictionary<string, object> dict, List<UnityEngine.Object> unityObjects)
		{
			if (dict.ContainsKey("Variables"))
			{
				List<SharedVariable> list = new List<SharedVariable>();
				IList list2 = dict["Variables"] as IList;
				for (int i = 0; i < list2.Count; i++)
				{
					SharedVariable item = DeserializeJSON.DeserializeSharedVariable(list2[i] as Dictionary<string, object>, variableSource, true, unityObjects);
					list.Add(item);
				}
				variableSource.SetAllVariables(list);
			}
		}

		// Token: 0x06000A17 RID: 2583 RVA: 0x00021A94 File Offset: 0x0001FC94
		private static Task DeserializeTask(BehaviorSource behaviorSource, Dictionary<string, object> dict, ref Dictionary<int, Task> IDtoTask, List<UnityEngine.Object> unityObjects)
		{
			Task task = null;
			try
			{
				Type type = TaskUtility.GetTypeWithinAssembly(dict["ObjectType"] as string);
				if (type == null)
				{
					if (dict.ContainsKey("Children"))
					{
						type = typeof(UnknownParentTask);
					}
					else
					{
						type = typeof(UnknownTask);
					}
				}
				task = (TaskUtility.CreateInstance(type) as Task);
			}
			catch (Exception)
			{
			}
			if (task == null)
			{
				Debug.Log("Error: task is null of type " + dict["ObjectType"]);
				return null;
			}
			task.Owner = (behaviorSource.Owner.GetObject() as Behavior);
			task.ID = Convert.ToInt32(dict["ID"]);
			if (task.ID == -1)
			{
				task.ID = IDtoTask.Count;
			}
			if (dict.ContainsKey("Name"))
			{
				task.FriendlyName = (string)dict["Name"];
			}
			if (dict.ContainsKey("Instant"))
			{
				task.IsInstant = (bool)Convert.ChangeType(dict["Instant"], typeof(bool));
			}
			IDtoTask.Add(task.ID, task);
			DeserializeJSON.DeserializeObject(task, task, dict, behaviorSource, unityObjects);
			if (task is ParentTask && dict.ContainsKey("Children"))
			{
				ParentTask parentTask = task as ParentTask;
				if (parentTask != null)
				{
					foreach (object obj in (dict["Children"] as IEnumerable))
					{
						Dictionary<string, object> dict2 = (Dictionary<string, object>)obj;
						Task child = DeserializeJSON.DeserializeTask(behaviorSource, dict2, ref IDtoTask, unityObjects);
						int index = (parentTask.Children != null) ? parentTask.Children.Count : 0;
						parentTask.AddChild(child, index);
					}
				}
			}
			return task;
		}

		// Token: 0x06000A18 RID: 2584 RVA: 0x00021CBC File Offset: 0x0001FEBC
		private static SharedVariable DeserializeSharedVariable(Dictionary<string, object> dict, IVariableSource variableSource, bool fromSource, List<UnityEngine.Object> unityObjects)
		{
			if (dict == null)
			{
				return null;
			}
			SharedVariable sharedVariable = null;
			if (!fromSource && variableSource != null && dict.ContainsKey("Name"))
			{
				if (!dict.ContainsKey("IsGlobal") || !(bool)Convert.ChangeType(dict["IsGlobal"], typeof(bool)))
				{
					sharedVariable = variableSource.GetVariable(dict["Name"] as string);
				}
				else
				{
					if (DeserializeJSON.globalVariables == null)
					{
						DeserializeJSON.globalVariables = GlobalVariables.Instance;
					}
					if (DeserializeJSON.globalVariables != null)
					{
						sharedVariable = DeserializeJSON.globalVariables.GetVariable(dict["Name"] as string);
					}
				}
			}
			Type typeWithinAssembly = TaskUtility.GetTypeWithinAssembly(dict["Type"] as string);
			if (typeWithinAssembly == null)
			{
				return null;
			}
			bool flag = true;
			if (sharedVariable == null || !(flag = sharedVariable.GetType().Equals(typeWithinAssembly)))
			{
				sharedVariable = (TaskUtility.CreateInstance(typeWithinAssembly) as SharedVariable);
				sharedVariable.Name = (dict["Name"] as string);
				sharedVariable.IsShared = (dict.ContainsKey("IsShared") && (bool)Convert.ChangeType(dict["IsShared"], typeof(bool)));
				sharedVariable.IsGlobal = (dict.ContainsKey("IsGlobal") && (bool)Convert.ChangeType(dict["IsGlobal"], typeof(bool)));
				sharedVariable.NetworkSync = (dict.ContainsKey("NetworkSync") && (bool)Convert.ChangeType(dict["NetworkSync"], typeof(bool)));
				if (!flag)
				{
					sharedVariable.IsShared = true;
				}
				DeserializeJSON.DeserializeObject(null, sharedVariable, dict, variableSource, unityObjects);
			}
			return sharedVariable;
		}

		// Token: 0x06000A19 RID: 2585 RVA: 0x00021EA0 File Offset: 0x000200A0
		private static void DeserializeObject(Task task, object obj, Dictionary<string, object> dict, IVariableSource variableSource, List<UnityEngine.Object> unityObjects)
		{
			if (dict == null)
			{
				return;
			}
			FieldInfo[] allFields = TaskUtility.GetAllFields(obj.GetType());
			for (int i = 0; i < allFields.Length; i++)
			{
				string key = string.Empty;
				if (dict.ContainsKey(key = allFields[i].FieldType + "," + allFields[i].Name) || dict.ContainsKey(key = allFields[i].Name))
				{
					if (typeof(IList).IsAssignableFrom(allFields[i].FieldType))
					{
						IList list = dict[key] as IList;
						if (list != null)
						{
							Type type;
							if (allFields[i].FieldType.IsArray)
							{
								type = allFields[i].FieldType.GetElementType();
							}
							else
							{
								Type type2 = allFields[i].FieldType;
								while (!type2.IsGenericType)
								{
									type2 = type2.BaseType;
								}
								type = type2.GetGenericArguments()[0];
							}
							bool flag = type.Equals(typeof(Task)) || type.IsSubclassOf(typeof(Task));
							if (flag)
							{
								if (DeserializeJSON.taskIDs != null)
								{
									List<int> list2 = new List<int>();
									for (int j = 0; j < list.Count; j++)
									{
										list2.Add(Convert.ToInt32(list[j]));
									}
									DeserializeJSON.taskIDs.Add(new DeserializeJSON.TaskField(task, allFields[i]), list2);
								}
							}
							else if (allFields[i].FieldType.IsArray)
							{
								Array array = Array.CreateInstance(type, list.Count);
								for (int k = 0; k < list.Count; k++)
								{
									array.SetValue(DeserializeJSON.ValueToObject(task, type, list[k], variableSource, unityObjects), k);
								}
								allFields[i].SetValue(obj, array);
							}
							else
							{
								IList list3;
								if (allFields[i].FieldType.IsGenericType)
								{
									list3 = (TaskUtility.CreateInstance(typeof(List<>).MakeGenericType(new Type[]
									{
										type
									})) as IList);
								}
								else
								{
									list3 = (TaskUtility.CreateInstance(allFields[i].FieldType) as IList);
								}
								for (int l = 0; l < list.Count; l++)
								{
									list3.Add(DeserializeJSON.ValueToObject(task, type, list[l], variableSource, unityObjects));
								}
								allFields[i].SetValue(obj, list3);
							}
						}
					}
					else
					{
						Type fieldType = allFields[i].FieldType;
						if (fieldType.Equals(typeof(Task)) || fieldType.IsSubclassOf(typeof(Task)))
						{
							if (TaskUtility.HasAttribute(allFields[i], typeof(InspectTaskAttribute)))
							{
								Dictionary<string, object> dictionary = dict[allFields[i].Name] as Dictionary<string, object>;
								Type typeWithinAssembly = TaskUtility.GetTypeWithinAssembly(dictionary["ObjectType"] as string);
								if (typeWithinAssembly != null)
								{
									Task task2 = TaskUtility.CreateInstance(typeWithinAssembly) as Task;
									DeserializeJSON.DeserializeObject(task2, task2, dictionary, variableSource, unityObjects);
									allFields[i].SetValue(task, task2);
								}
							}
							else if (DeserializeJSON.taskIDs != null)
							{
								List<int> list4 = new List<int>();
								list4.Add(Convert.ToInt32(dict[key]));
								DeserializeJSON.taskIDs.Add(new DeserializeJSON.TaskField(task, allFields[i]), list4);
							}
						}
						else
						{
							allFields[i].SetValue(obj, DeserializeJSON.ValueToObject(task, fieldType, dict[key], variableSource, unityObjects));
						}
					}
				}
				else if (typeof(SharedVariable).IsAssignableFrom(allFields[i].FieldType))
				{
					Type type3 = TaskUtility.SharedVariableToConcreteType(allFields[i].FieldType);
					if (type3 == null)
					{
						return;
					}
					key = type3 + "," + allFields[i].Name;
					if (dict.ContainsKey(key))
					{
						SharedVariable sharedVariable = TaskUtility.CreateInstance(allFields[i].FieldType) as SharedVariable;
						sharedVariable.SetValue(DeserializeJSON.ValueToObject(task, type3, dict[key], variableSource, unityObjects));
						allFields[i].SetValue(obj, sharedVariable);
					}
					else
					{
						SharedVariable value = TaskUtility.CreateInstance(allFields[i].FieldType) as SharedVariable;
						allFields[i].SetValue(obj, value);
					}
				}
			}
		}

		// Token: 0x06000A1A RID: 2586 RVA: 0x000222E4 File Offset: 0x000204E4
		private static object ValueToObject(Task task, Type type, object obj, IVariableSource variableSource, List<UnityEngine.Object> unityObjects)
		{
			if (type.Equals(typeof(SharedVariable)) || type.IsSubclassOf(typeof(SharedVariable)))
			{
				SharedVariable sharedVariable = DeserializeJSON.DeserializeSharedVariable(obj as Dictionary<string, object>, variableSource, false, unityObjects);
				if (sharedVariable == null)
				{
					sharedVariable = (TaskUtility.CreateInstance(type) as SharedVariable);
				}
				return sharedVariable;
			}
			if (type.Equals(typeof(UnityEngine.Object)) || type.IsSubclassOf(typeof(UnityEngine.Object)))
			{
				return DeserializeJSON.IndexToUnityObject(Convert.ToInt32(obj), unityObjects);
			}
			if (!type.IsPrimitive)
			{
				if (!type.Equals(typeof(string)))
				{
					goto IL_C5;
				}
			}
			try
			{
				return Convert.ChangeType(obj, type);
			}
			catch (Exception)
			{
				return null;
			}
			IL_C5:
			if (type.IsSubclassOf(typeof(Enum)))
			{
				try
				{
					return Enum.Parse(type, (string)obj);
				}
				catch (Exception)
				{
					return null;
				}
			}
			if (type.Equals(typeof(Vector2)))
			{
				return DeserializeJSON.StringToVector2((string)obj);
			}
			if (type.Equals(typeof(Vector3)))
			{
				return DeserializeJSON.StringToVector3((string)obj);
			}
			if (type.Equals(typeof(Vector4)))
			{
				return DeserializeJSON.StringToVector4((string)obj);
			}
			if (type.Equals(typeof(Quaternion)))
			{
				return DeserializeJSON.StringToQuaternion((string)obj);
			}
			if (type.Equals(typeof(Matrix4x4)))
			{
				return DeserializeJSON.StringToMatrix4x4((string)obj);
			}
			if (type.Equals(typeof(Color)))
			{
				return DeserializeJSON.StringToColor((string)obj);
			}
			if (type.Equals(typeof(Rect)))
			{
				return DeserializeJSON.StringToRect((string)obj);
			}
			if (type.Equals(typeof(LayerMask)))
			{
				return DeserializeJSON.ValueToLayerMask(Convert.ToInt32(obj));
			}
			if (type.Equals(typeof(AnimationCurve)))
			{
				return DeserializeJSON.ValueToAnimationCurve((Dictionary<string, object>)obj);
			}
			object obj2 = TaskUtility.CreateInstance(type);
			DeserializeJSON.DeserializeObject(task, obj2, obj as Dictionary<string, object>, variableSource, unityObjects);
			return obj2;
		}

		// Token: 0x06000A1B RID: 2587 RVA: 0x00022590 File Offset: 0x00020790
		private static Vector2 StringToVector2(string vector2String)
		{
			string[] array = vector2String.Substring(1, vector2String.Length - 2).Split(new char[]
			{
				','
			});
			return new Vector2(float.Parse(array[0]), float.Parse(array[1]));
		}

		// Token: 0x06000A1C RID: 2588 RVA: 0x000225D4 File Offset: 0x000207D4
		private static Vector3 StringToVector3(string vector3String)
		{
			string[] array = vector3String.Substring(1, vector3String.Length - 2).Split(new char[]
			{
				','
			});
			return new Vector3(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]));
		}

		// Token: 0x06000A1D RID: 2589 RVA: 0x00022620 File Offset: 0x00020820
		private static Vector4 StringToVector4(string vector4String)
		{
			string[] array = vector4String.Substring(1, vector4String.Length - 2).Split(new char[]
			{
				','
			});
			return new Vector4(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]), float.Parse(array[3]));
		}

		// Token: 0x06000A1E RID: 2590 RVA: 0x00022674 File Offset: 0x00020874
		private static Quaternion StringToQuaternion(string quaternionString)
		{
			string[] array = quaternionString.Substring(1, quaternionString.Length - 2).Split(new char[]
			{
				','
			});
			return new Quaternion(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]), float.Parse(array[3]));
		}

		// Token: 0x06000A1F RID: 2591 RVA: 0x000226C8 File Offset: 0x000208C8
		private static Matrix4x4 StringToMatrix4x4(string matrixString)
		{
			string[] array = matrixString.Split(null);
			return new Matrix4x4
			{
				m00 = float.Parse(array[0]),
				m01 = float.Parse(array[1]),
				m02 = float.Parse(array[2]),
				m03 = float.Parse(array[3]),
				m10 = float.Parse(array[4]),
				m11 = float.Parse(array[5]),
				m12 = float.Parse(array[6]),
				m13 = float.Parse(array[7]),
				m20 = float.Parse(array[8]),
				m21 = float.Parse(array[9]),
				m22 = float.Parse(array[10]),
				m23 = float.Parse(array[11]),
				m30 = float.Parse(array[12]),
				m31 = float.Parse(array[13]),
				m32 = float.Parse(array[14]),
				m33 = float.Parse(array[15])
			};
		}

		// Token: 0x06000A20 RID: 2592 RVA: 0x000227E0 File Offset: 0x000209E0
		private static Color StringToColor(string colorString)
		{
			string[] array = colorString.Substring(5, colorString.Length - 6).Split(new char[]
			{
				','
			});
			return new Color(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]), float.Parse(array[3]));
		}

		// Token: 0x06000A21 RID: 2593 RVA: 0x00022834 File Offset: 0x00020A34
		private static Rect StringToRect(string rectString)
		{
			string[] array = rectString.Substring(1, rectString.Length - 2).Split(new char[]
			{
				','
			});
			return new Rect(float.Parse(array[0].Substring(2, array[0].Length - 2)), float.Parse(array[1].Substring(3, array[1].Length - 3)), float.Parse(array[2].Substring(7, array[2].Length - 7)), float.Parse(array[3].Substring(8, array[3].Length - 8)));
		}

		// Token: 0x06000A22 RID: 2594 RVA: 0x000228C8 File Offset: 0x00020AC8
		private static LayerMask ValueToLayerMask(int value)
		{
			return new LayerMask
			{
				value = value
			};
		}

		// Token: 0x06000A23 RID: 2595 RVA: 0x000228E8 File Offset: 0x00020AE8
		private static AnimationCurve ValueToAnimationCurve(Dictionary<string, object> value)
		{
			AnimationCurve animationCurve = new AnimationCurve();
			object obj;
			if (value.TryGetValue("Keys", out obj))
			{
				List<object> list = obj as List<object>;
				for (int i = 0; i < list.Count; i++)
				{
					List<object> list2 = list[i] as List<object>;
					animationCurve.AddKey(new Keyframe((float)Convert.ChangeType(list2[0], typeof(float)), (float)Convert.ChangeType(list2[1], typeof(float)), (float)Convert.ChangeType(list2[2], typeof(float)), (float)Convert.ChangeType(list2[3], typeof(float)))
					{
						tangentMode = (int)Convert.ChangeType(list2[4], typeof(int))
					});
				}
			}
			if (value.TryGetValue("PreWrapMode", out obj))
			{
				animationCurve.preWrapMode = (WrapMode)((int)Enum.Parse(typeof(WrapMode), (string)obj));
			}
			if (value.TryGetValue("PostWrapMode", out obj))
			{
				animationCurve.postWrapMode = (WrapMode)((int)Enum.Parse(typeof(WrapMode), (string)obj));
			}
			return animationCurve;
		}

		// Token: 0x06000A24 RID: 2596 RVA: 0x00022A44 File Offset: 0x00020C44
		private static UnityEngine.Object IndexToUnityObject(int index, List<UnityEngine.Object> unityObjects)
		{
			if (index < 0 || index >= unityObjects.Count)
			{
				return null;
			}
			return unityObjects[index];
		}

		// Token: 0x040007A0 RID: 1952
		private static Dictionary<DeserializeJSON.TaskField, List<int>> taskIDs;

		// Token: 0x040007A1 RID: 1953
		private static GlobalVariables globalVariables;

		// Token: 0x02000231 RID: 561
		private struct TaskField
		{
			// Token: 0x06000A25 RID: 2597 RVA: 0x00022A64 File Offset: 0x00020C64
			public TaskField(Task t, FieldInfo f)
			{
				this.task = t;
				this.fieldInfo = f;
			}

			// Token: 0x040007A2 RID: 1954
			public Task task;

			// Token: 0x040007A3 RID: 1955
			public FieldInfo fieldInfo;
		}
	}
}
