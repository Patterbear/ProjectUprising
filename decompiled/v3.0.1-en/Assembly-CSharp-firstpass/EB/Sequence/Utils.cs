using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using EB.Sequence.Runtime;
using EB.Sequence.Serialization;
using UnityEngine;

namespace EB.Sequence
{
	// Token: 0x0200046C RID: 1132
	public static class Utils
	{
		// Token: 0x06001B2D RID: 6957 RVA: 0x000744EC File Offset: 0x000726EC
		private static void Initialize()
		{
			List<Assembly> list = new List<Assembly>();
			foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
			{
				string fullName = assembly.FullName;
				if (fullName.StartsWith("Assembly-") && !fullName.ToLower().Contains("editor"))
				{
					Debug.Log("Adding Assembly: " + fullName, new object[0]);
					list.Add(assembly);
				}
			}
			Utils._assemblies = list.ToArray();
		}

		// Token: 0x06001B2E RID: 6958 RVA: 0x0007457C File Offset: 0x0007277C
		public static MenuItemAttribute GetMenuAttribute(Type type)
		{
			object[] customAttributes = type.GetCustomAttributes(typeof(MenuItemAttribute), false);
			if (customAttributes.Length > 0)
			{
				return customAttributes[0] as MenuItemAttribute;
			}
			return null;
		}

		// Token: 0x06001B2F RID: 6959 RVA: 0x000745B0 File Offset: 0x000727B0
		public static PropertyAttribute GetPropertyAttribute(Type type, string name)
		{
			FieldInfo field = type.GetField(name);
			if (field != null)
			{
				object[] customAttributes = field.GetCustomAttributes(typeof(PropertyAttribute), true);
				if (customAttributes.Length > 0)
				{
					return customAttributes[0] as PropertyAttribute;
				}
			}
			return null;
		}

		// Token: 0x06001B30 RID: 6960 RVA: 0x000745F0 File Offset: 0x000727F0
		public static VariableAttribute GetVariableAttribute(Type type, string name)
		{
			FieldInfo field = type.GetField(name);
			if (field != null)
			{
				object[] customAttributes = field.GetCustomAttributes(typeof(VariableAttribute), true);
				if (customAttributes.Length > 0)
				{
					return customAttributes[0] as VariableAttribute;
				}
			}
			return null;
		}

		// Token: 0x06001B31 RID: 6961 RVA: 0x00074630 File Offset: 0x00072830
		public static TriggerAttribute GetTriggerAttribute(Type type, string name)
		{
			FieldInfo field = type.GetField(name);
			if (field != null)
			{
				object[] customAttributes = field.GetCustomAttributes(typeof(TriggerAttribute), true);
				if (customAttributes.Length > 0)
				{
					return customAttributes[0] as TriggerAttribute;
				}
			}
			return null;
		}

		// Token: 0x06001B32 RID: 6962 RVA: 0x00074670 File Offset: 0x00072870
		public static EntryAttribute GetEntryAttribute(Type type, string name)
		{
			MethodInfo method = type.GetMethod(name);
			if (method != null)
			{
				object[] customAttributes = method.GetCustomAttributes(typeof(EntryAttribute), true);
				if (customAttributes.Length > 0)
				{
					return customAttributes[0] as EntryAttribute;
				}
			}
			return null;
		}

		// Token: 0x06001B33 RID: 6963 RVA: 0x000746B0 File Offset: 0x000728B0
		public static Type[] GetAllTypes()
		{
			List<Type> list = new List<Type>();
			if (Utils._assemblies.Length == 0)
			{
				Utils.Initialize();
			}
			foreach (Assembly assembly in Utils._assemblies)
			{
				foreach (Type type in assembly.GetTypes())
				{
					if (type.GetCustomAttributes(typeof(MenuItemAttribute), false).Length > 0)
					{
						list.Add(type);
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x06001B34 RID: 6964 RVA: 0x00074744 File Offset: 0x00072944
		public static NodeType GetNodeType(Type type)
		{
			if (type.IsSubclassOf(typeof(EB.Sequence.Runtime.Event)))
			{
				return NodeType.Event;
			}
			if (type.IsSubclassOf(typeof(EB.Sequence.Runtime.Action)))
			{
				return NodeType.Action;
			}
			if (type.IsSubclassOf(typeof(Condition)))
			{
				return NodeType.Condition;
			}
			if (type.IsSubclassOf(typeof(Variable)))
			{
				return NodeType.Variable;
			}
			throw new System.Exception("Invalid node type of type: " + type.Name);
		}

		// Token: 0x06001B35 RID: 6965 RVA: 0x000747C4 File Offset: 0x000729C4
		public static PropertyType GetPropertyType(Type type)
		{
			if (type == typeof(int))
			{
				return PropertyType.Int;
			}
			if (type == typeof(float))
			{
				return PropertyType.Float;
			}
			if (type == typeof(string))
			{
				return PropertyType.String;
			}
			if (type == typeof(GameObject))
			{
				return PropertyType.GameObject;
			}
			if (type == typeof(bool))
			{
				return PropertyType.Boolean;
			}
			if (type == typeof(Color))
			{
				return PropertyType.Color;
			}
			if (type == typeof(Vector2))
			{
				return PropertyType.Vector2;
			}
			if (type == typeof(Vector3))
			{
				return PropertyType.Vector3;
			}
			if (type == typeof(Vector4))
			{
				return PropertyType.Vector4;
			}
			if (type == typeof(AnimationClip))
			{
				return PropertyType.AnimationClip;
			}
			throw new System.Exception("Invalid property of type: " + type.Name);
		}

		// Token: 0x06001B36 RID: 6966 RVA: 0x0007489C File Offset: 0x00072A9C
		public static Type GetTypeFromName(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				return null;
			}
			if (Utils._assemblies.Length == 0)
			{
				Utils.Initialize();
			}
			Type type = Type.GetType(name, false);
			if (type == null)
			{
				foreach (Assembly assembly in Utils._assemblies)
				{
					type = assembly.GetType(name, false);
					if (type != null)
					{
						return type;
					}
				}
			}
			return type;
		}

		// Token: 0x06001B37 RID: 6967 RVA: 0x00074908 File Offset: 0x00072B08
		public static EB.Sequence.Serialization.Node CreateSerializationNode(Type runtimeType, int id)
		{
			EB.Sequence.Serialization.Node node = new EB.Sequence.Serialization.Node();
			node.nodeType = Utils.GetNodeType(runtimeType);
			node.id = id;
			node.RuntimeType = runtimeType;
			Utils.UpdateSerializationNode(node);
			return node;
		}

		// Token: 0x06001B38 RID: 6968 RVA: 0x0007493C File Offset: 0x00072B3C
		public static void UpdateSerializationNode(EB.Sequence.Serialization.Node node)
		{
			Type runtimeType = node.RuntimeType;
			if (runtimeType != null)
			{
				object obj = Activator.CreateInstance(runtimeType);
				foreach (FieldInfo fieldInfo in runtimeType.GetFields())
				{
					PropertyAttribute[] array = (PropertyAttribute[])fieldInfo.GetCustomAttributes(typeof(PropertyAttribute), true);
					if (array.Length > 0)
					{
						if (fieldInfo.FieldType.IsArray)
						{
							PropertyArray propertyArray = node.GetPropertyArray(fieldInfo.Name);
							if (propertyArray == null)
							{
								propertyArray = new PropertyArray();
								propertyArray.name = fieldInfo.Name;
								propertyArray.type = Utils.GetPropertyType(fieldInfo.FieldType.GetElementType());
								node.propertyArrays.Add(propertyArray);
							}
							foreach (Property property in propertyArray.items)
							{
								property.Value = property.Value;
							}
						}
						else
						{
							Property property2 = node.GetProperty(fieldInfo.Name);
							if (property2 == null)
							{
								property2 = new Property();
								property2.name = fieldInfo.Name;
								property2.type = Utils.GetPropertyType(fieldInfo.FieldType);
								property2.Value = fieldInfo.GetValue(obj);
								node.properties.Add(property2);
							}
							property2.Value = property2.Value;
						}
					}
				}
				foreach (Property property3 in node.properties.ToArray())
				{
					FieldInfo field = runtimeType.GetField(property3.name);
					if (field == null || field.GetCustomAttributes(typeof(PropertyAttribute), true).Length == 0)
					{
						node.properties.Remove(property3);
					}
				}
				foreach (PropertyArray propertyArray2 in node.propertyArrays.ToArray())
				{
					FieldInfo field2 = runtimeType.GetField(propertyArray2.name);
					if (field2 == null || field2.GetCustomAttributes(typeof(PropertyAttribute), true).Length == 0)
					{
						node.propertyArrays.Remove(propertyArray2);
					}
				}
			}
		}

		// Token: 0x06001B39 RID: 6969 RVA: 0x00074BA4 File Offset: 0x00072DA4
		public static EB.Sequence.Runtime.Node CreateRuntimeNode(EB.Sequence.Serialization.Node node, Component parent)
		{
			Type runtimeType = node.RuntimeType;
			if (runtimeType == null)
			{
				Debug.LogError("No type for class " + node.runtimeTypeName, new object[0]);
				return null;
			}
			EB.Sequence.Runtime.Node node2 = (EB.Sequence.Runtime.Node)Activator.CreateInstance(runtimeType);
			node2.Parent = parent;
			node2.Id = node.id;
			foreach (Property property in node.properties)
			{
				FieldInfo field = runtimeType.GetField(property.name);
				if (field != null && !field.FieldType.IsArray)
				{
					field.SetValue(node2, property.Value);
				}
			}
			foreach (PropertyArray propertyArray in node.propertyArrays)
			{
				FieldInfo field2 = runtimeType.GetField(propertyArray.name);
				if (field2 == null || !field2.FieldType.IsArray)
				{
					Debug.LogWarning("Failed to find property:" + propertyArray.name, new object[0]);
				}
				else
				{
					Array array = Array.CreateInstance(field2.FieldType.GetElementType(), propertyArray.items.Count);
					for (int i = 0; i < propertyArray.items.Count; i++)
					{
						array.SetValue(propertyArray.items[i].Value, i);
					}
					field2.SetValue(node2, array);
				}
			}
			node2.Init();
			return node2;
		}

		// Token: 0x06001B3A RID: 6970 RVA: 0x00074D8C File Offset: 0x00072F8C
		public static void SetProperyValue(EB.Sequence.Serialization.Node node, string name, object value)
		{
			foreach (Property property in node.properties)
			{
				if (property.name == name)
				{
					property.Value = value;
				}
			}
		}

		// Token: 0x06001B3B RID: 6971 RVA: 0x00074E04 File Offset: 0x00073004
		public static string EditorName(string name, Type type)
		{
			TriggerAttribute triggerAttribute = Utils.GetTriggerAttribute(type, name);
			if (triggerAttribute != null && !string.IsNullOrEmpty(triggerAttribute.EditorName))
			{
				return triggerAttribute.EditorName;
			}
			return Utils.NiceName(name);
		}

		// Token: 0x06001B3C RID: 6972 RVA: 0x00074E3C File Offset: 0x0007303C
		public static string NiceName(string name)
		{
			string[] array = name.Split(new char[]
			{
				'_'
			});
			name = array[array.Length - 1];
			string text = string.Empty;
			while (name.Length > 0)
			{
				int num = name.IndexOfAny(Utils.UpperCase, 1);
				if (num > 0)
				{
					text = text + name.Substring(0, num) + " ";
					name = name.Substring(num);
				}
				else
				{
					text += name;
					name = string.Empty;
				}
			}
			return text;
		}

		// Token: 0x06001B3D RID: 6973 RVA: 0x00074EC4 File Offset: 0x000730C4
		public static bool IsCompatableType(Type type1, Type type2)
		{
			type1 = (type1 ?? typeof(object));
			type2 = (type2 ?? typeof(object));
			if (type1 == type2)
			{
				return true;
			}
			if (type1.IsArray)
			{
				return Utils.IsCompatableType(type1.GetElementType(), type2);
			}
			return type1.IsSubclassOf(type2);
		}

		// Token: 0x06001B3E RID: 6974 RVA: 0x00074F24 File Offset: 0x00073124
		public static bool ValidateTrigger(EB.Sequence.Serialization.Node node, string name)
		{
			FieldInfo field = node.RuntimeType.GetField(Utils.FieldName(name));
			return field != null && Utils.IsCompatableType(field.FieldType, typeof(Trigger));
		}

		// Token: 0x06001B3F RID: 6975 RVA: 0x00074F60 File Offset: 0x00073160
		public static bool ValidateVariable(EB.Sequence.Serialization.Node node, string name)
		{
			FieldInfo field = node.RuntimeType.GetField(Utils.FieldName(name));
			if (field != null)
			{
				return Utils.IsCompatableType(field.FieldType, typeof(Variable));
			}
			return node.nodeType == NodeType.Variable && name == "Value";
		}

		// Token: 0x06001B40 RID: 6976 RVA: 0x00074FBC File Offset: 0x000731BC
		public static Type GetVariableType(EB.Sequence.Serialization.Node node, string feildName, out bool anyType)
		{
			Type type = null;
			anyType = false;
			NodeType nodeType = node.nodeType;
			if (nodeType != NodeType.Variable)
			{
				VariableAttribute variableAttribute = Utils.GetVariableAttribute(node.RuntimeType, Utils.FieldName(feildName));
				if (variableAttribute != null)
				{
					type = variableAttribute.ExpectedType;
					if (type == null)
					{
						anyType = true;
					}
				}
			}
			else
			{
				MenuItemAttribute menuAttribute = Utils.GetMenuAttribute(node.RuntimeType);
				if (menuAttribute != null)
				{
					type = menuAttribute.VariableType;
					if (type == null)
					{
						anyType = true;
					}
				}
			}
			return type;
		}

		// Token: 0x06001B41 RID: 6977 RVA: 0x00075038 File Offset: 0x00073238
		public static bool ValidateVariableTypes(EB.Sequence.Serialization.Node outNode, string outName, EB.Sequence.Serialization.Node inNode, string inName)
		{
			bool flag = false;
			Type variableType = Utils.GetVariableType(outNode, outName, out flag);
			bool flag2 = false;
			Type variableType2 = Utils.GetVariableType(inNode, inName, out flag2);
			return flag || flag2 || (variableType != null && variableType2 != null && Utils.IsCompatableType(variableType, variableType2));
		}

		// Token: 0x06001B42 RID: 6978 RVA: 0x00075080 File Offset: 0x00073280
		public static bool ValidateEntry(EB.Sequence.Serialization.Node node, string name)
		{
			return Utils.GetEntryAttribute(node.RuntimeType, name) != null;
		}

		// Token: 0x06001B43 RID: 6979 RVA: 0x000750A4 File Offset: 0x000732A4
		public static T[] GetObjectList<T>(object value)
		{
			List<T> list = new List<T>();
			if (value != null)
			{
				if (value is T)
				{
					list.Add((T)((object)value));
				}
				else if (value is IEnumerable)
				{
					IEnumerable enumerable = (IEnumerable)value;
					foreach (object value2 in enumerable)
					{
						T[] objectList = Utils.GetObjectList<T>(value2);
						foreach (T item in objectList)
						{
							list.Add(item);
						}
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x06001B44 RID: 6980 RVA: 0x00075180 File Offset: 0x00073380
		public static bool Filter<T>(Variable variable, T obj)
		{
			return variable.IsNull || Utils.Contains<T>(variable.Value, obj);
		}

		// Token: 0x06001B45 RID: 6981 RVA: 0x0007519C File Offset: 0x0007339C
		public static bool Contains<T>(object value, T obj)
		{
			if (value != null)
			{
				if (value is T)
				{
					return obj.Equals(value);
				}
				if (value is IEnumerable)
				{
					IEnumerable enumerable = (IEnumerable)value;
					foreach (object value2 in enumerable)
					{
						if (Utils.Contains<T>(value2, obj))
						{
							return true;
						}
					}
					return false;
				}
			}
			return false;
		}

		// Token: 0x06001B46 RID: 6982 RVA: 0x00075248 File Offset: 0x00073448
		public static LinkFieldInfo ParseField(string name)
		{
			string[] array = name.Split(Utils.kSplits, StringSplitOptions.RemoveEmptyEntries);
			LinkFieldInfo result;
			if (array.Length == 1)
			{
				result.field = name;
				result.index = -1;
			}
			else
			{
				result.field = array[0];
				result.index = int.Parse(array[1]);
			}
			return result;
		}

		// Token: 0x06001B47 RID: 6983 RVA: 0x0007529C File Offset: 0x0007349C
		public static string FieldName(string name)
		{
			int num = name.IndexOf('[');
			if (num >= 0)
			{
				return name.Substring(0, num);
			}
			return name;
		}

		// Token: 0x06001B48 RID: 6984 RVA: 0x000752C4 File Offset: 0x000734C4
		public static Utils.LinkType GetLinkType(EB.Sequence.Serialization.Node node, string name)
		{
			if (node.nodeType == NodeType.Variable && (name == "Value" || name == string.Empty))
			{
				return Utils.LinkType.Variable;
			}
			string name2 = Utils.FieldName(name);
			VariableAttribute variableAttribute = Utils.GetVariableAttribute(node.RuntimeType, name2);
			if (variableAttribute != null)
			{
				return Utils.LinkType.Variable;
			}
			TriggerAttribute triggerAttribute = Utils.GetTriggerAttribute(node.RuntimeType, name2);
			if (triggerAttribute != null)
			{
				return Utils.LinkType.Trigger;
			}
			EntryAttribute entryAttribute = Utils.GetEntryAttribute(node.RuntimeType, name2);
			if (entryAttribute != null)
			{
				return Utils.LinkType.Entry;
			}
			return Utils.LinkType.None;
		}

		// Token: 0x06001B49 RID: 6985 RVA: 0x00075348 File Offset: 0x00073548
		public static Direction GetLinkDirection(EB.Sequence.Serialization.Node node, string name)
		{
			if (node.nodeType == NodeType.Variable && (name == "Value" || name == string.Empty))
			{
				return Direction.InOut;
			}
			string name2 = Utils.FieldName(name);
			VariableAttribute variableAttribute = Utils.GetVariableAttribute(node.RuntimeType, name2);
			if (variableAttribute != null)
			{
				return variableAttribute.Direction;
			}
			TriggerAttribute triggerAttribute = Utils.GetTriggerAttribute(node.RuntimeType, name2);
			if (triggerAttribute != null)
			{
				return Direction.Out;
			}
			EntryAttribute entryAttribute = Utils.GetEntryAttribute(node.RuntimeType, name2);
			if (entryAttribute != null)
			{
				return Direction.In;
			}
			return Direction.InOut;
		}

		// Token: 0x06001B4A RID: 6986 RVA: 0x000753D0 File Offset: 0x000735D0
		public static bool InvalidNode(EB.Sequence.Serialization.Node node)
		{
			return node.RuntimeType == null;
		}

		// Token: 0x06001B4B RID: 6987 RVA: 0x000753DC File Offset: 0x000735DC
		public static bool InvalidLink(Component sequence, Link link)
		{
			bool result = true;
			EB.Sequence.Serialization.Node node = sequence.FindById(link.inId);
			EB.Sequence.Serialization.Node node2 = sequence.FindById(link.outId);
			if (node != null && node2 != null)
			{
				result = (Utils.ValidateLink(node2, link.outName, node, link.inName) != Utils.ValidateLinkResult.Ok);
			}
			return result;
		}

		// Token: 0x06001B4C RID: 6988 RVA: 0x0007542C File Offset: 0x0007362C
		public static bool InvalidGroup(Component sequence, Group group)
		{
			bool result = true;
			foreach (int id in group.Ids)
			{
				EB.Sequence.Serialization.Node node = sequence.FindById(id);
				if (node != null)
				{
					result = false;
				}
			}
			return result;
		}

		// Token: 0x06001B4D RID: 6989 RVA: 0x000754A0 File Offset: 0x000736A0
		public static Utils.ValidateLinkResult ValidateLink(EB.Sequence.Serialization.Node outNode, string outName, EB.Sequence.Serialization.Node inNode, string inName)
		{
			Utils.LinkType linkType = Utils.GetLinkType(outNode, outName);
			Utils.LinkType linkType2 = Utils.GetLinkType(inNode, inName);
			Debug.Log(string.Format("ValidateLink: ({0}:{1} => {2}:{3})", new object[]
			{
				linkType,
				outName,
				linkType2,
				inName
			}), new object[0]);
			Utils.LinkType linkType3 = linkType;
			if (linkType3 != Utils.LinkType.Variable)
			{
				if (linkType3 == Utils.LinkType.Trigger)
				{
					if (Utils.ValidateTrigger(outNode, outName) && linkType2 == Utils.LinkType.Entry && Utils.ValidateEntry(inNode, inName))
					{
						return Utils.ValidateLinkResult.Ok;
					}
				}
			}
			else if (Utils.ValidateVariable(outNode, outName) && linkType2 == Utils.LinkType.Variable && Utils.ValidateVariable(inNode, inName))
			{
				if (Utils.ValidateVariableTypes(outNode, outName, inNode, inName))
				{
					return Utils.ValidateLinkResult.Ok;
				}
				Debug.LogWarning("Invalid Variable Type: " + inName, new object[0]);
				return Utils.ValidateLinkResult.InvalidType;
			}
			return Utils.ValidateLinkResult.InvalidLink;
		}

		// Token: 0x0400128F RID: 4751
		private static Assembly[] _assemblies = new Assembly[0];

		// Token: 0x04001290 RID: 4752
		private static char[] UpperCase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();

		// Token: 0x04001291 RID: 4753
		private static char[] kSplits = new char[]
		{
			'[',
			']'
		};

		// Token: 0x0200046D RID: 1133
		public enum ValidateLinkResult
		{
			// Token: 0x04001293 RID: 4755
			Ok,
			// Token: 0x04001294 RID: 4756
			InvalidType,
			// Token: 0x04001295 RID: 4757
			InvalidLink
		}

		// Token: 0x0200046E RID: 1134
		public enum LinkType
		{
			// Token: 0x04001297 RID: 4759
			None,
			// Token: 0x04001298 RID: 4760
			Variable,
			// Token: 0x04001299 RID: 4761
			Trigger,
			// Token: 0x0400129A RID: 4762
			Entry
		}
	}
}
