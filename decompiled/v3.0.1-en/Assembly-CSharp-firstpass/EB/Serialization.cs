using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace EB
{
	// Token: 0x02000389 RID: 905
	public static class Serialization
	{
		// Token: 0x06001655 RID: 5717 RVA: 0x0005D20C File Offset: 0x0005B40C
		static Serialization()
		{
			Serialization.RegisterCallbacks(typeof(Vector2), new Serialization.SerializeDelagate(Serialization.SerializeVector2), new Serialization.DeserializeDelagate(Serialization.DeserializeVector2));
			Serialization.RegisterCallbacks(typeof(Vector3), new Serialization.SerializeDelagate(Serialization.SerializeVector3), new Serialization.DeserializeDelagate(Serialization.DeserializeVector3));
			Serialization.RegisterCallbacks(typeof(Vector4), new Serialization.SerializeDelagate(Serialization.SerializeVector4), new Serialization.DeserializeDelagate(Serialization.DeserializeVector4));
			Serialization.RegisterCallbacks(typeof(Quaternion), new Serialization.SerializeDelagate(Serialization.SerializeQuaternion), new Serialization.DeserializeDelagate(Serialization.DeserializeQuaternion));
			Serialization.RegisterCallbacks(typeof(Color), new Serialization.SerializeDelagate(Serialization.SerializeColor), new Serialization.DeserializeDelagate(Serialization.DeserializeColor));
			Serialization.RegisterCallbacks(typeof(Hashtable), new Serialization.SerializeDelagate(Serialization.SerializeHashtable), new Serialization.DeserializeDelagate(Serialization.DeserializeHashtable));
		}

		// Token: 0x06001656 RID: 5718 RVA: 0x0005D37C File Offset: 0x0005B57C
		private static object SerializeHashtable(object obj)
		{
			return obj;
		}

		// Token: 0x06001657 RID: 5719 RVA: 0x0005D380 File Offset: 0x0005B580
		private static object DeserializeHashtable(object obj)
		{
			if (obj is Hashtable)
			{
				return obj;
			}
			return Dot.EmptyObject;
		}

		// Token: 0x06001658 RID: 5720 RVA: 0x0005D394 File Offset: 0x0005B594
		private static object SerializeColor(object obj)
		{
			Color color = (Color)obj;
			Hashtable hashtable = new Hashtable();
			hashtable["r"] = Mathf.RoundToInt(color.r * 255f);
			hashtable["g"] = Mathf.RoundToInt(color.g * 255f);
			hashtable["b"] = Mathf.RoundToInt(color.b * 255f);
			hashtable["a"] = Mathf.RoundToInt(color.a * 255f);
			return hashtable;
		}

		// Token: 0x06001659 RID: 5721 RVA: 0x0005D438 File Offset: 0x0005B638
		private static object DeserializeColor(object obj)
		{
			Color white = Color.white;
			white.r = (float)Dot.Integer("r", obj, 255) / 255f;
			white.g = (float)Dot.Integer("g", obj, 255) / 255f;
			white.b = (float)Dot.Integer("b", obj, 255) / 255f;
			white.a = (float)Dot.Integer("a", obj, 255) / 255f;
			return white;
		}

		// Token: 0x0600165A RID: 5722 RVA: 0x0005D4CC File Offset: 0x0005B6CC
		private static object SerializeVector4(object obj)
		{
			Vector4 vector = (Vector4)obj;
			Hashtable hashtable = new Hashtable();
			hashtable["x"] = vector.x;
			hashtable["y"] = vector.y;
			hashtable["z"] = vector.z;
			hashtable["w"] = vector.w;
			return hashtable;
		}

		// Token: 0x0600165B RID: 5723 RVA: 0x0005D544 File Offset: 0x0005B744
		private static object DeserializeVector4(object obj)
		{
			Vector4 zero = Vector4.zero;
			zero.x = Dot.Single("x", obj, 0f);
			zero.y = Dot.Single("y", obj, 0f);
			zero.z = Dot.Single("z", obj, 0f);
			zero.w = Dot.Single("w", obj, 0f);
			return zero;
		}

		// Token: 0x0600165C RID: 5724 RVA: 0x0005D5BC File Offset: 0x0005B7BC
		private static object SerializeQuaternion(object obj)
		{
			Quaternion quaternion = (Quaternion)obj;
			Hashtable hashtable = new Hashtable();
			hashtable["x"] = quaternion.x;
			hashtable["y"] = quaternion.y;
			hashtable["z"] = quaternion.z;
			hashtable["w"] = quaternion.w;
			return hashtable;
		}

		// Token: 0x0600165D RID: 5725 RVA: 0x0005D634 File Offset: 0x0005B834
		private static object DeserializeQuaternion(object obj)
		{
			Quaternion identity = Quaternion.identity;
			identity.x = Dot.Single("x", obj, 0f);
			identity.y = Dot.Single("y", obj, 0f);
			identity.z = Dot.Single("z", obj, 0f);
			identity.w = Dot.Single("w", obj, 0f);
			return identity;
		}

		// Token: 0x0600165E RID: 5726 RVA: 0x0005D6AC File Offset: 0x0005B8AC
		private static object SerializeVector3(object obj)
		{
			Vector3 vector = (Vector3)obj;
			Hashtable hashtable = new Hashtable();
			hashtable["x"] = vector.x;
			hashtable["y"] = vector.y;
			hashtable["z"] = vector.z;
			return hashtable;
		}

		// Token: 0x0600165F RID: 5727 RVA: 0x0005D70C File Offset: 0x0005B90C
		private static object DeserializeVector3(object obj)
		{
			Vector3 zero = Vector3.zero;
			zero.x = Dot.Single("x", obj, 0f);
			zero.y = Dot.Single("y", obj, 0f);
			zero.z = Dot.Single("z", obj, 0f);
			return zero;
		}

		// Token: 0x06001660 RID: 5728 RVA: 0x0005D76C File Offset: 0x0005B96C
		private static object SerializeVector2(object obj)
		{
			Vector2 vector = (Vector2)obj;
			Hashtable hashtable = new Hashtable();
			hashtable["x"] = vector.x;
			hashtable["y"] = vector.y;
			return hashtable;
		}

		// Token: 0x06001661 RID: 5729 RVA: 0x0005D7B8 File Offset: 0x0005B9B8
		private static object DeserializeVector2(object obj)
		{
			Vector2 zero = Vector2.zero;
			zero.x = Dot.Single("x", obj, 0f);
			zero.y = Dot.Single("y", obj, 0f);
			return zero;
		}

		// Token: 0x06001662 RID: 5730 RVA: 0x0005D800 File Offset: 0x0005BA00
		public static bool CanSerializeType(Type type)
		{
			return type == typeof(string) || type == typeof(bool) || type.IsEnum || type.IsPrimitive || Serialization._callbacks.ContainsKey(type);
		}

		// Token: 0x06001663 RID: 5731 RVA: 0x0005D858 File Offset: 0x0005BA58
		public static void RegisterCallbacks(Type type, Serialization.SerializeDelagate serialize, Serialization.DeserializeDelagate deserialize)
		{
			Serialization.SerializationCallbacks value = default(Serialization.SerializationCallbacks);
			value.serialize = serialize;
			value.deserialize = deserialize;
			Serialization._callbacks[type] = value;
		}

		// Token: 0x06001664 RID: 5732 RVA: 0x0005D88C File Offset: 0x0005BA8C
		public static void RegisterDefault(object value)
		{
			Serialization.RegisterDefault(value.GetType(), value);
		}

		// Token: 0x06001665 RID: 5733 RVA: 0x0005D89C File Offset: 0x0005BA9C
		public static void RegisterDefault(Type type, object value)
		{
			Serialization._defaults[type] = value;
		}

		// Token: 0x06001666 RID: 5734 RVA: 0x0005D8AC File Offset: 0x0005BAAC
		public static bool DeserializeUntyped(string name, IDictionary hashtable, ref object result)
		{
			try
			{
				object obj = hashtable[name];
				if (obj == null || result == null)
				{
					return false;
				}
				result = Serialization.InternalDeserialize(obj, result.GetType());
			}
			catch (Exception ex)
			{
				Debug.Log("Failed to deserialize: " + ex.ToString(), new object[0]);
				return false;
			}
			return result != null;
		}

		// Token: 0x06001667 RID: 5735 RVA: 0x0005D93C File Offset: 0x0005BB3C
		public static bool Deserialize<T>(string name, IDictionary hashtable, ref T result)
		{
			try
			{
				object obj = hashtable[name];
				if (obj == null)
				{
					return false;
				}
				result = (T)((object)Serialization.InternalDeserialize(obj, typeof(T)));
			}
			catch (Exception ex)
			{
				Debug.Log("Failed to deserialize: " + ex.ToString(), new object[0]);
				return false;
			}
			return result != null;
		}

		// Token: 0x06001668 RID: 5736 RVA: 0x0005D9DC File Offset: 0x0005BBDC
		public static bool Deserialize<T>(object value, ref T result)
		{
			try
			{
				if (value == null)
				{
					return false;
				}
				result = (T)((object)Serialization.InternalDeserialize(value, typeof(T)));
			}
			catch (Exception ex)
			{
				Debug.Log("Failed to deserialize: " + ex.ToString(), new object[0]);
				return false;
			}
			return result != null;
		}

		// Token: 0x06001669 RID: 5737 RVA: 0x0005DA74 File Offset: 0x0005BC74
		public static Serialization.CachedClassInfo GetClassInfo(Type type)
		{
			Serialization.CachedClassInfo cachedClassInfo = null;
			if (!Serialization._classInfo.TryGetValue(type, out cachedClassInfo))
			{
				object[] customAttributes = type.GetCustomAttributes(typeof(SerializableAttribute), true);
				if (customAttributes.Length > 0)
				{
					cachedClassInfo = new Serialization.CachedClassInfo();
					cachedClassInfo.type = type;
					cachedClassInfo.main = (SerializableAttribute)customAttributes[0];
					cachedClassInfo.fields = new Dictionary<string, FieldInfo>();
					FieldInfo[] fields = type.GetFields();
					foreach (FieldInfo fieldInfo in fields)
					{
						if (fieldInfo.GetCustomAttributes(typeof(NoSerializeAttribute), true).Length <= 0 && fieldInfo.IsPublic)
						{
							string fieldName = Serialization.GetFieldName(fieldInfo);
							if (cachedClassInfo.fields.ContainsKey(fieldName))
							{
								Debug.LogError("Error: Type {0} contains conflicting field name {1}", new object[]
								{
									type.Name,
									fieldName
								});
							}
							cachedClassInfo.fields[fieldName] = fieldInfo;
						}
					}
					Serialization._classInfo[type] = cachedClassInfo;
				}
			}
			return cachedClassInfo;
		}

		// Token: 0x0600166A RID: 5738 RVA: 0x0005DB7C File Offset: 0x0005BD7C
		private static object CopyArray(List<object> items, Type arrayType, ArrayList counts)
		{
			if (!arrayType.IsArray)
			{
				IList list = (IList)Activator.CreateInstance(arrayType);
				foreach (object value in items)
				{
					list.Add(value);
				}
				return list;
			}
			if (arrayType.GetArrayRank() == 2)
			{
				int num = int.Parse(counts[0].ToString());
				int num2 = int.Parse(counts[1].ToString());
				Array array = Array.CreateInstance(arrayType.GetElementType(), num, num2);
				int num3 = num * num2;
				if (num3 != items.Count)
				{
					Debug.Log(string.Concat(new object[]
					{
						"Bad!!! size= ",
						num3,
						" count=",
						items.Count
					}), new object[0]);
				}
				int num4 = 0;
				int num5 = 0;
				for (int i = 0; i < items.Count; i++)
				{
					array.SetValue(items[i], num4, num5);
					num5++;
					if (num5 == num2)
					{
						num5 = 0;
						num4++;
					}
				}
				return array;
			}
			Array array2 = Array.CreateInstance(arrayType.GetElementType(), items.Count);
			Array.Copy(items.ToArray(), array2, items.Count);
			return array2;
		}

		// Token: 0x0600166B RID: 5739 RVA: 0x0005DD00 File Offset: 0x0005BF00
		private static Type GetType(object name)
		{
			if (name == null)
			{
				return null;
			}
			Type type = Type.GetType(name.ToString(), false);
			if (type == null)
			{
				string fullName = Assembly.GetExecutingAssembly().FullName;
				type = Type.GetType(string.Format("{0}, {1}", name.ToString(), fullName));
			}
			return type;
		}

		// Token: 0x0600166C RID: 5740 RVA: 0x0005DD4C File Offset: 0x0005BF4C
		private static Type GetElementType(Type type)
		{
			if (type.IsArray)
			{
				return type.GetElementType();
			}
			if (type.IsGenericType)
			{
				Type[] genericArguments = type.GetGenericArguments();
				if (genericArguments.Length > 0)
				{
					return genericArguments[0];
				}
			}
			return null;
		}

		// Token: 0x0600166D RID: 5741 RVA: 0x0005DD8C File Offset: 0x0005BF8C
		private static object InternalDeserializeArray(object value, Type type)
		{
			Type elementType = Serialization.GetElementType(type);
			if (elementType == null)
			{
				Debug.LogError("failed to determine element type of :" + type.ToString(), new object[0]);
				return null;
			}
			ArrayList arrayList = null;
			ArrayList arrayList2 = new ArrayList();
			if (value is ArrayList)
			{
				arrayList = (ArrayList)value;
				arrayList2 = new ArrayList();
				arrayList2.Add(arrayList.Count);
			}
			else if (value is Hashtable)
			{
				Hashtable hashtable = (Hashtable)value;
				arrayList = (hashtable["items"] as ArrayList);
				arrayList2 = (hashtable["ranks"] as ArrayList);
			}
			if (arrayList != null)
			{
				List<object> list = new List<object>();
				foreach (object value2 in arrayList)
				{
					object obj = Serialization.InternalDeserialize(value2, elementType);
					if (obj != null)
					{
						list.Add(obj);
					}
				}
				return Serialization.CopyArray(list, type, arrayList2);
			}
			Debug.LogError("Failed to deserialize array of type:" + type.ToString(), new object[0]);
			return null;
		}

		// Token: 0x0600166E RID: 5742 RVA: 0x0005DED4 File Offset: 0x0005C0D4
		private static object InternalDeserialize(object value, Type type)
		{
			if (value == null || value.ToString() == "null")
			{
				return null;
			}
			if (Serialization._callbacks.ContainsKey(type))
			{
				return Serialization._callbacks[type].deserialize(value);
			}
			if (Serialization.IsArray(type))
			{
				return Serialization.InternalDeserializeArray(value, type);
			}
			if (type.IsEnum)
			{
				try
				{
					string text = value.ToString();
					if (text.IndexOf('|') > 0)
					{
						int num = 0;
						foreach (string value2 in text.Split(new char[]
						{
							'|'
						}, StringSplitOptions.RemoveEmptyEntries))
						{
							int num2 = (int)Enum.Parse(type, value2, true);
							num |= num2;
						}
						return num;
					}
					return Enum.Parse(type, text, true);
				}
				catch
				{
					return null;
				}
			}
			if (type == typeof(string))
			{
				return value.ToString();
			}
			if (type == typeof(bool))
			{
				string text2 = value.ToString().ToLower();
				switch (text2)
				{
				case "true":
					return true;
				case "false":
					return false;
				case "0":
					return false;
				case "1":
					return true;
				}
				return false;
			}
			if (type.IsPrimitive)
			{
				return Convert.ChangeType(value.ToString(), type);
			}
			Serialization.CachedClassInfo classInfo = Serialization.GetClassInfo(type);
			if (classInfo != null)
			{
				object obj;
				if (type.IsSubclassOf(typeof(ScriptableObject)))
				{
					obj = ScriptableObject.CreateInstance(type);
				}
				else
				{
					obj = Activator.CreateInstance(type);
				}
				if (value is Hashtable)
				{
					Hashtable hashtable = (Hashtable)value;
					foreach (KeyValuePair<string, FieldInfo> keyValuePair in classInfo.fields)
					{
						FieldInfo value3 = keyValuePair.Value;
						string key = keyValuePair.Key;
						object obj2 = Serialization.InternalDeserialize(hashtable[key], value3.FieldType);
						if (obj2 != null)
						{
							value3.SetValue(obj, obj2);
						}
					}
				}
				return obj;
			}
			Debug.Log("missing serialization attribute " + type.FullName, new object[0]);
			return null;
		}

		// Token: 0x0600166F RID: 5743 RVA: 0x0005E1D8 File Offset: 0x0005C3D8
		public static T CopyFields<T>(object dest, object src)
		{
			Type typeFromHandle = typeof(T);
			FieldInfo[] fields = typeFromHandle.GetFields();
			foreach (FieldInfo fieldInfo in fields)
			{
				if (fieldInfo.GetCustomAttributes(typeof(NoSerializeAttribute), true).Length <= 0 && fieldInfo.IsPublic && !fieldInfo.IsStatic)
				{
					object value = fieldInfo.GetValue(src);
					fieldInfo.SetValue(dest, value);
				}
			}
			return (T)((object)dest);
		}

		// Token: 0x06001670 RID: 5744 RVA: 0x0005E264 File Offset: 0x0005C464
		public static void Serialize(string name, object obj, IDictionary hashtable, bool skipDefaults = true)
		{
			hashtable[name] = Serialization.InternalSerialize(obj, skipDefaults);
		}

		// Token: 0x06001671 RID: 5745 RVA: 0x0005E274 File Offset: 0x0005C474
		public static object Serialize(object obj, bool skipDefaults = true)
		{
			return Serialization.InternalSerialize(obj, skipDefaults);
		}

		// Token: 0x06001672 RID: 5746 RVA: 0x0005E280 File Offset: 0x0005C480
		private static object InternalSerializeArray(object obj, bool skipDefaults)
		{
			if (obj == null || !(obj is IList))
			{
				return string.Empty;
			}
			IList list = obj as IList;
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < list.Count; i++)
			{
				arrayList.Add(Serialization.InternalSerialize(list[i], skipDefaults));
			}
			return arrayList;
		}

		// Token: 0x06001673 RID: 5747 RVA: 0x0005E2E0 File Offset: 0x0005C4E0
		private static bool IsNumeric(object o)
		{
			return Array.IndexOf<Type>(Serialization.kNumericTypes, o.GetType()) >= 0;
		}

		// Token: 0x06001674 RID: 5748 RVA: 0x0005E2F8 File Offset: 0x0005C4F8
		private static bool IsArray(Type type)
		{
			if (type.IsArray)
			{
				return true;
			}
			foreach (Type type2 in type.GetInterfaces())
			{
				if (type2.Equals(typeof(IList)))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001675 RID: 5749 RVA: 0x0005E34C File Offset: 0x0005C54C
		private static string GetFieldName(FieldInfo field)
		{
			object[] customAttributes = field.GetCustomAttributes(typeof(SerializableAttribute), true);
			if (customAttributes.Length > 0)
			{
				SerializableAttribute serializableAttribute = (SerializableAttribute)customAttributes[0];
				if (!string.IsNullOrEmpty(serializableAttribute.Tag))
				{
					return serializableAttribute.Tag;
				}
			}
			return field.Name.Replace("_", string.Empty);
		}

		// Token: 0x06001676 RID: 5750 RVA: 0x0005E3AC File Offset: 0x0005C5AC
		private static object InternalSerialize(object obj, bool skipDefaults)
		{
			if (obj == null)
			{
				return null;
			}
			Type type = obj.GetType();
			if (Serialization._callbacks.ContainsKey(type))
			{
				return Serialization._callbacks[type].serialize(obj);
			}
			if (Serialization.IsNumeric(obj) || obj is bool)
			{
				return obj;
			}
			if (Serialization.IsArray(type))
			{
				return Serialization.InternalSerializeArray(obj, skipDefaults);
			}
			if (type.IsEnum)
			{
				return Convert.ChangeType(obj, typeof(int));
			}
			if (type.IsPrimitive || type == typeof(string))
			{
				return obj.ToString();
			}
			Serialization.CachedClassInfo classInfo = Serialization.GetClassInfo(type);
			if (classInfo != null)
			{
				Hashtable hashtable = new Hashtable();
				object obj2 = null;
				Serialization._defaults.TryGetValue(type, out obj2);
				foreach (KeyValuePair<string, FieldInfo> keyValuePair in classInfo.fields)
				{
					FieldInfo value = keyValuePair.Value;
					string key = keyValuePair.Key;
					object value2 = value.GetValue(obj);
					if (skipDefaults && obj2 != null)
					{
						object value3 = value.GetValue(obj2);
						if (value3 != null && value3.Equals(value2))
						{
							continue;
						}
					}
					hashtable[key] = Serialization.InternalSerialize(value2, skipDefaults);
				}
				return hashtable;
			}
			Debug.Log("missing serialization attribute " + type.Name, new object[0]);
			return string.Empty;
		}

		// Token: 0x04000E84 RID: 3716
		private static Dictionary<Type, Serialization.SerializationCallbacks> _callbacks = new Dictionary<Type, Serialization.SerializationCallbacks>();

		// Token: 0x04000E85 RID: 3717
		private static Dictionary<Type, object> _defaults = new Dictionary<Type, object>();

		// Token: 0x04000E86 RID: 3718
		private static Dictionary<Type, Serialization.CachedClassInfo> _classInfo = new Dictionary<Type, Serialization.CachedClassInfo>();

		// Token: 0x04000E87 RID: 3719
		private static Type[] kNumericTypes = new Type[]
		{
			typeof(short),
			typeof(int),
			typeof(long),
			typeof(double),
			typeof(float),
			typeof(byte)
		};

		// Token: 0x0200038A RID: 906
		private struct SerializationCallbacks
		{
			// Token: 0x04000E89 RID: 3721
			public Serialization.SerializeDelagate serialize;

			// Token: 0x04000E8A RID: 3722
			public Serialization.DeserializeDelagate deserialize;
		}

		// Token: 0x0200038B RID: 907
		public class CachedClassInfo
		{
			// Token: 0x04000E8B RID: 3723
			public Type type;

			// Token: 0x04000E8C RID: 3724
			public SerializableAttribute main;

			// Token: 0x04000E8D RID: 3725
			public Dictionary<string, FieldInfo> fields;
		}

		// Token: 0x0200091C RID: 2332
		// (Invoke) Token: 0x06003C41 RID: 15425
		public delegate object SerializeDelagate(object obj);

		// Token: 0x0200091D RID: 2333
		// (Invoke) Token: 0x06003C45 RID: 15429
		public delegate object DeserializeDelagate(object value);
	}
}
