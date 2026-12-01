using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace EB
{
	// Token: 0x02000377 RID: 887
	public static class Memory
	{
		// Token: 0x14000026 RID: 38
		// (add) Token: 0x060015CE RID: 5582 RVA: 0x0005B394 File Offset: 0x00059594
		// (remove) Token: 0x060015CF RID: 5583 RVA: 0x0005B3AC File Offset: 0x000595AC
		public static event Action OnBreach;

		// Token: 0x060015D0 RID: 5584 RVA: 0x0005B3C4 File Offset: 0x000595C4
		private static Memory.TypeInfo GetTypeInfo(Type type)
		{
			Dictionary<Type, Memory.TypeInfo> types = Memory._types;
			Memory.TypeInfo typeInfo;
			lock (types)
			{
				if (!Memory._types.TryGetValue(type, out typeInfo))
				{
					typeInfo = new Memory.TypeInfo(type);
					Memory._types[type] = typeInfo;
				}
			}
			return typeInfo;
		}

		// Token: 0x060015D1 RID: 5585 RVA: 0x0005B42C File Offset: 0x0005962C
		public static void Lock(object instance)
		{
			Memory.Lock(instance, false);
		}

		// Token: 0x060015D2 RID: 5586 RVA: 0x0005B438 File Offset: 0x00059638
		public static void Lock(object instance, bool deep)
		{
			if (instance == null)
			{
				return;
			}
			Memory.Locked locked = new Memory.Locked();
			locked.instance = instance;
			locked.info = Memory.GetTypeInfo(instance.GetType());
			locked.deep = deep;
			locked.hash = locked.info.GetHash(instance, locked.deep);
			List<Memory.Locked> locked2 = Memory._locked;
			lock (locked2)
			{
				Memory._locked.Add(locked);
			}
		}

		// Token: 0x060015D3 RID: 5587 RVA: 0x0005B4C8 File Offset: 0x000596C8
		public static void Unlock(object instance)
		{
			List<Memory.Locked> locked = Memory._locked;
			lock (locked)
			{
				Memory._locked.RemoveAll((Memory.Locked obj) => obj.instance == instance);
			}
		}

		// Token: 0x060015D4 RID: 5588 RVA: 0x0005B530 File Offset: 0x00059730
		public static void Update(int maxItems)
		{
			if (Memory.Breach)
			{
				return;
			}
			List<Memory.Locked> locked = Memory._locked;
			lock (locked)
			{
				maxItems = Mathf.Min(maxItems, Memory._locked.Count);
				for (int i = 0; i < maxItems; i++)
				{
					Memory._index = (Memory._index + 1) % Memory._locked.Count;
					Memory.Locked locked2 = Memory._locked[Memory._index];
					if (locked2.instance == null)
					{
						Memory._locked[Memory._index] = Memory._locked[Memory._locked.Count - 1];
						Memory._locked.RemoveAt(Memory._locked.Count - 1);
					}
					else
					{
						byte[] hash = locked2.info.GetHash(locked2.instance, locked2.deep);
						for (int j = 0; j < hash.Length; j++)
						{
							if (hash[j] != locked2.hash[j])
							{
								Memory.Breach = true;
								Debug.LogError(string.Concat(new object[]
								{
									"Breach detected! for object ",
									locked2.instance,
									" ",
									Encoding.ToHexString(hash, 0),
									" != ",
									Encoding.ToHexString(locked2.hash, 0)
								}), new object[0]);
								if (Memory.OnBreach != null)
								{
									Memory.OnBreach();
								}
								return;
							}
						}
					}
				}
			}
		}

		// Token: 0x04000E63 RID: 3683
		private static Dictionary<Type, Memory.TypeInfo> _types = new Dictionary<Type, Memory.TypeInfo>();

		// Token: 0x04000E64 RID: 3684
		private static List<Memory.Locked> _locked = new List<Memory.Locked>();

		// Token: 0x04000E65 RID: 3685
		private static int _index = 0;

		// Token: 0x04000E66 RID: 3686
		public static SafeBool Breach = false;

		// Token: 0x02000378 RID: 888
		private class TypeInfo
		{
			// Token: 0x060015D5 RID: 5589 RVA: 0x0005B6D0 File Offset: 0x000598D0
			public TypeInfo(Type type)
			{
				FieldInfo[] array = type.GetFields(BindingFlags.Instance | BindingFlags.Public);
				foreach (FieldInfo fieldInfo in array)
				{
					if (fieldInfo.GetCustomAttributes(typeof(UncheckedAttribute), true).Length == 0)
					{
						this.fields.Add(fieldInfo);
					}
				}
				PropertyInfo[] array3 = type.GetProperties(BindingFlags.Instance | BindingFlags.Public);
				foreach (PropertyInfo propertyInfo in array3)
				{
					if (propertyInfo.GetCustomAttributes(typeof(CheckedAttribute), true).Length >= 1)
					{
						this.properties.Add(propertyInfo);
					}
				}
			}

			// Token: 0x060015D6 RID: 5590 RVA: 0x0005B798 File Offset: 0x00059998
			private void Hash(Digest digest, object value, bool deep)
			{
				if (value != null)
				{
					Type type = value.GetType();
					if (type.IsArray || value is IList)
					{
						IEnumerator enumerator = AOT.GetEnumerator(value);
						if (enumerator != null)
						{
							while (enumerator.MoveNext())
							{
								object value2 = enumerator.Current;
								this.Hash(digest, value2, deep);
							}
						}
					}
					else if (value is IDictionary)
					{
						IDictionaryEnumerator dictionaryEnumerator = AOT.GetDictionaryEnumerator(value);
						if (dictionaryEnumerator != null)
						{
							while (dictionaryEnumerator.MoveNext())
							{
								this.Hash(digest, dictionaryEnumerator.Key, deep);
								this.Hash(digest, dictionaryEnumerator.Value, deep);
							}
						}
					}
					else if (type == typeof(int))
					{
						digest.Update(BitConverter.GetBytes((int)value));
					}
					else if (type == typeof(uint))
					{
						digest.Update(BitConverter.GetBytes((uint)value));
					}
					else if (type == typeof(bool))
					{
						digest.Update(BitConverter.GetBytes((bool)value));
					}
					else if (type == typeof(ushort))
					{
						digest.Update(BitConverter.GetBytes((ushort)value));
					}
					else if (type == typeof(short))
					{
						digest.Update(BitConverter.GetBytes((short)value));
					}
					else if (type == typeof(float))
					{
						digest.Update(BitConverter.GetBytes((float)value));
					}
					else if (type == typeof(double))
					{
						digest.Update(BitConverter.GetBytes((double)value));
					}
					else if (type == typeof(ulong))
					{
						digest.Update(BitConverter.GetBytes((ulong)value));
					}
					else if (type == typeof(long))
					{
						digest.Update(BitConverter.GetBytes((uint)value));
					}
					else if (type == typeof(string))
					{
						digest.Update(Encoding.GetBytes((string)value));
					}
					else if (type.IsEnum)
					{
						digest.Update(BitConverter.GetBytes(Convert.ToInt32(value)));
					}
					else if (type.IsClass && deep)
					{
						Memory.TypeInfo typeInfo = Memory.GetTypeInfo(type);
						typeInfo._GetHash(digest, value, deep);
					}
				}
			}

			// Token: 0x060015D7 RID: 5591 RVA: 0x0005BA0C File Offset: 0x00059C0C
			private void _GetHash(Digest digest, object instance, bool deep)
			{
				foreach (FieldInfo fieldInfo in this.fields)
				{
					object value = fieldInfo.GetValue(instance);
					this.Hash(digest, value, deep);
				}
				foreach (PropertyInfo propertyInfo in this.properties)
				{
					object value2 = propertyInfo.GetValue(instance, null);
					this.Hash(digest, value2, deep);
				}
			}

			// Token: 0x060015D8 RID: 5592 RVA: 0x0005BAE0 File Offset: 0x00059CE0
			public byte[] GetHash(object instance, bool deep)
			{
				Digest digest = Digest.FNV64();
				this._GetHash(digest, instance, deep);
				return digest.Final();
			}

			// Token: 0x04000E68 RID: 3688
			public List<FieldInfo> fields = new List<FieldInfo>();

			// Token: 0x04000E69 RID: 3689
			public List<PropertyInfo> properties = new List<PropertyInfo>();
		}

		// Token: 0x02000379 RID: 889
		private class Locked
		{
			// Token: 0x04000E6A RID: 3690
			public object instance;

			// Token: 0x04000E6B RID: 3691
			public Memory.TypeInfo info;

			// Token: 0x04000E6C RID: 3692
			public byte[] hash;

			// Token: 0x04000E6D RID: 3693
			public bool deep;
		}
	}
}
