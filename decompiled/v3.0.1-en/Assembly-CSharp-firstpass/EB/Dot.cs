using System;
using System.Collections;
using System.Collections.Generic;
using EB.Collections;
using UnityEngine;

namespace EB
{
	// Token: 0x02000352 RID: 850
	public static class Dot
	{
		// Token: 0x1700022E RID: 558
		// (get) Token: 0x060014BD RID: 5309 RVA: 0x00054C1C File Offset: 0x00052E1C
		public static ArrayList EmptyArray
		{
			get
			{
				if (Dot._emptyArr == null)
				{
					Dot._emptyArr = new ArrayList();
				}
				else if (Dot._emptyArr.Count > 0)
				{
					Debug.LogError("Empty Array isnt empty anymore!", new object[0]);
					Dot._emptyArr = new ArrayList();
				}
				return Dot._emptyArr;
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x060014BE RID: 5310 RVA: 0x00054C74 File Offset: 0x00052E74
		public static List<string> EmptyStringList
		{
			get
			{
				if (Dot._emptyStringList == null)
				{
					Dot._emptyStringList = new List<string>();
				}
				else if (Dot._emptyStringList.Count > 0)
				{
					Debug.LogError("Empty String List isnt empty anymore!", new object[0]);
					Dot._emptyStringList = new List<string>();
				}
				return Dot._emptyStringList;
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x060014BF RID: 5311 RVA: 0x00054CCC File Offset: 0x00052ECC
		public static Hashtable EmptyObject
		{
			get
			{
				if (Dot._emptyObj == null)
				{
					Dot._emptyObj = new Hashtable();
				}
				else if (Dot._emptyObj.Count > 0)
				{
					Debug.LogError("Empty Object isnt empty anymore!", new object[0]);
					Dot._emptyObj = new Hashtable();
				}
				return Dot._emptyObj;
			}
		}

		// Token: 0x060014C0 RID: 5312 RVA: 0x00054D24 File Offset: 0x00052F24
		public static bool Is<T>(string name, object obj)
		{
			return Dot.Is<T>(new string[]
			{
				name
			}, obj);
		}

		// Token: 0x060014C1 RID: 5313 RVA: 0x00054D38 File Offset: 0x00052F38
		public static bool Is<T>(string[] names, object obj)
		{
			for (int i = 0; i < names.Length; i++)
			{
				object obj2 = Dot.Find(names[i], obj);
				if (obj2 != null)
				{
					return obj2 is T;
				}
			}
			return false;
		}

		// Token: 0x060014C2 RID: 5314 RVA: 0x00054D74 File Offset: 0x00052F74
		public static object Find(string name, object obj)
		{
			if (string.IsNullOrEmpty(name) || obj == null)
			{
				return obj;
			}
			string text = name;
			string name2 = string.Empty;
			int num = name.IndexOf('.');
			if (num != -1)
			{
				text = name.Substring(0, num);
				name2 = name.Substring(num + 1);
			}
			int num2 = -1;
			if (!string.IsNullOrEmpty(text))
			{
				if (obj is IDictionary)
				{
					IDictionary dictionary = (IDictionary)obj;
					obj = dictionary[text];
				}
				else if (obj is IList && int.TryParse(text, out num2))
				{
					IList list = (IList)obj;
					if (num2 < 0 || num2 >= list.Count)
					{
						Debug.LogWarning(string.Concat(new object[]
						{
							"EB.Dot.Find > out of array bounds [index ",
							num2,
							" vs. arr size ",
							list.Count,
							"], stopping"
						}), new object[0]);
						return null;
					}
					obj = list[num2];
				}
			}
			return Dot.Find(name2, obj);
		}

		// Token: 0x060014C3 RID: 5315 RVA: 0x00054E80 File Offset: 0x00053080
		public static object DeepCopy(object source, object dest)
		{
			if (source is Hashtable)
			{
				Hashtable hashtable = (Hashtable)source;
				Hashtable hashtable2 = (Hashtable)dest;
				foreach (object obj in hashtable)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					object value = dictionaryEntry.Value;
					if (hashtable2.ContainsKey(dictionaryEntry.Key))
					{
						hashtable2[dictionaryEntry.Key] = Dot.DeepCopy(value, hashtable2[dictionaryEntry.Key]);
					}
					else
					{
						hashtable2.Add(dictionaryEntry.Key, dictionaryEntry.Value);
					}
				}
			}
			else
			{
				dest = source;
			}
			return dest;
		}

		// Token: 0x060014C4 RID: 5316 RVA: 0x00054F60 File Offset: 0x00053160
		public static ArrayList Array(string name, object obj, ArrayList defaultValue)
		{
			return Dot.Array(new string[]
			{
				name
			}, obj, defaultValue);
		}

		// Token: 0x060014C5 RID: 5317 RVA: 0x00054F74 File Offset: 0x00053174
		public static ArrayList Array(string[] names, object obj, ArrayList defaultValue)
		{
			for (int i = 0; i < names.Length; i++)
			{
				object obj2 = Dot.Find(names[i], obj);
				if (obj2 != null && obj2 is ArrayList)
				{
					return (ArrayList)obj2;
				}
			}
			return defaultValue;
		}

		// Token: 0x060014C6 RID: 5318 RVA: 0x00054FB8 File Offset: 0x000531B8
		public static List<string> StringList(string name, object obj, List<string> defaultValue)
		{
			return Dot.StringList(new string[]
			{
				name
			}, obj, defaultValue);
		}

		// Token: 0x060014C7 RID: 5319 RVA: 0x00054FCC File Offset: 0x000531CC
		public static List<string> StringList(string[] names, object obj, List<string> defaultValue)
		{
			for (int i = 0; i < names.Length; i++)
			{
				object obj2 = Dot.Find(names[i], obj);
				if (obj2 != null && obj2 is ArrayList)
				{
					List<string> list = new List<string>();
					ArrayList arrayList = (ArrayList)obj2;
					foreach (object obj3 in arrayList)
					{
						string text = obj3 as string;
						if (text != null)
						{
							list.Add(text);
						}
					}
					return list;
				}
			}
			return defaultValue;
		}

		// Token: 0x060014C8 RID: 5320 RVA: 0x0005508C File Offset: 0x0005328C
		public static Dictionary<K, V> Dictionary<K, V>(string name, object obj, Dictionary<K, V> defaultValue) where V : Dot.IDotListItem
		{
			Hashtable hashtable = Dot.Object(name, obj, null);
			if (hashtable != null)
			{
				Dictionary<K, V> dictionary = new Dictionary<K, V>();
				foreach (object obj2 in hashtable)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj2;
					K k = (K)((object)dictionaryEntry.Key);
					if (k != null && dictionaryEntry.Value != null)
					{
						V value = (V)((object)Activator.CreateInstance(typeof(V), new object[]
						{
							dictionaryEntry.Value
						}));
						if (value.IsValid)
						{
							dictionary.Add(k, value);
						}
					}
				}
				return dictionary;
			}
			return null;
		}

		// Token: 0x060014C9 RID: 5321 RVA: 0x00055174 File Offset: 0x00053374
		public static List<T> List<T>(string name, object obj, List<T> defaultValue, bool invalidIsError = false) where T : Dot.IDotListItem
		{
			return Dot.List<T>(new string[]
			{
				name
			}, obj, defaultValue, invalidIsError);
		}

		// Token: 0x060014CA RID: 5322 RVA: 0x00055188 File Offset: 0x00053388
		public static List<T> List<T>(string[] names, object obj, List<T> defaultValue, bool invalidIsError = false) where T : Dot.IDotListItem
		{
			foreach (string text in names)
			{
				ArrayList arrayList = Dot.Array(text, obj, null);
				if (arrayList != null)
				{
					List<T> list = new List<T>();
					foreach (object obj2 in arrayList)
					{
						if (obj2 != null)
						{
							Hashtable hashtable = obj2 as Hashtable;
							if (hashtable != null)
							{
								T item = (T)((object)Activator.CreateInstance(typeof(T), new object[]
								{
									hashtable
								}));
								if (item.IsValid)
								{
									list.Add(item);
								}
								else if (invalidIsError)
								{
									Debug.LogError("Invalid Item in {0}->{1}", new object[]
									{
										text,
										hashtable
									});
								}
								else
								{
									Debug.Log("Invalid Item in {0}->{1}", new object[]
									{
										text,
										hashtable
									});
								}
							}
						}
					}
					return list;
				}
			}
			return defaultValue;
		}

		// Token: 0x060014CB RID: 5323 RVA: 0x000552B4 File Offset: 0x000534B4
		public static List<T> List<T, D>(string name, object obj, D d, List<T> defaultValue, bool invalidIsError = false) where T : Dot.IDotListItem
		{
			return Dot.List<T, D>(new string[]
			{
				name
			}, obj, d, defaultValue, invalidIsError);
		}

		// Token: 0x060014CC RID: 5324 RVA: 0x000552CC File Offset: 0x000534CC
		public static List<T> List<T, D>(string[] names, object obj, D d, List<T> defaultValue, bool invalidIsError = false) where T : Dot.IDotListItem
		{
			foreach (string text in names)
			{
				ArrayList arrayList = Dot.Array(text, obj, null);
				if (arrayList != null)
				{
					List<T> list = new List<T>();
					foreach (object obj2 in arrayList)
					{
						if (obj2 != null)
						{
							Hashtable hashtable = obj2 as Hashtable;
							if (hashtable != null)
							{
								T item = (T)((object)Activator.CreateInstance(typeof(T), new object[]
								{
									d,
									hashtable
								}));
								if (item.IsValid)
								{
									list.Add(item);
								}
								else if (invalidIsError)
								{
									Debug.LogError("Invalid Item in {0}->{1}", new object[]
									{
										text,
										hashtable
									});
								}
								else
								{
									Debug.Log("Invalid Item in {0}->{1}", new object[]
									{
										text,
										hashtable
									});
								}
							}
						}
					}
					return list;
				}
			}
			return defaultValue;
		}

		// Token: 0x060014CD RID: 5325 RVA: 0x00055400 File Offset: 0x00053600
		public static List<T> IndexedList<T>(string name, object obj, List<T> defaultValue, bool invalidIsError = false) where T : Dot.IDotListItem
		{
			return Dot.IndexedList<T>(new string[]
			{
				name
			}, obj, defaultValue, invalidIsError);
		}

		// Token: 0x060014CE RID: 5326 RVA: 0x00055414 File Offset: 0x00053614
		public static List<T> IndexedList<T>(string[] names, object obj, List<T> defaultValue, bool invalidIsError = false) where T : Dot.IDotListItem
		{
			foreach (string text in names)
			{
				ArrayList arrayList = Dot.Array(text, obj, null);
				if (arrayList != null)
				{
					List<T> list = new List<T>();
					int num = 0;
					foreach (object obj2 in arrayList)
					{
						if (obj2 != null)
						{
							Hashtable hashtable = obj2 as Hashtable;
							if (hashtable != null)
							{
								T item = (T)((object)Activator.CreateInstance(typeof(T), new object[]
								{
									num++,
									hashtable
								}));
								if (item.IsValid)
								{
									list.Add(item);
								}
								else if (invalidIsError)
								{
									Debug.LogError("Invalid Item in {0}->{1}", new object[]
									{
										text,
										hashtable
									});
								}
								else
								{
									Debug.Log("Invalid Item in {0}->{1}", new object[]
									{
										text,
										hashtable
									});
								}
							}
						}
					}
					return list;
				}
			}
			return defaultValue;
		}

		// Token: 0x060014CF RID: 5327 RVA: 0x00055550 File Offset: 0x00053750
		public static Hashtable Object(string name, object obj, Hashtable defaultValue)
		{
			return Dot.Object(new string[]
			{
				name
			}, obj, defaultValue);
		}

		// Token: 0x060014D0 RID: 5328 RVA: 0x00055564 File Offset: 0x00053764
		public static Hashtable Object(string[] names, object obj, Hashtable defaultValue)
		{
			for (int i = 0; i < names.Length; i++)
			{
				object obj2 = Dot.Find(names[i], obj);
				if (obj2 != null && obj2 is Hashtable)
				{
					return (Hashtable)obj2;
				}
			}
			return defaultValue;
		}

		// Token: 0x060014D1 RID: 5329 RVA: 0x000555A8 File Offset: 0x000537A8
		public static string String(string name, object obj, string defaultValue)
		{
			return Dot.String(new string[]
			{
				name
			}, obj, defaultValue);
		}

		// Token: 0x060014D2 RID: 5330 RVA: 0x000555BC File Offset: 0x000537BC
		public static string String(string[] names, object obj, string defaultValue)
		{
			int i = 0;
			while (i < names.Length)
			{
				object obj2 = Dot.Find(names[i], obj);
				if (obj2 != null)
				{
					if (obj2 is string)
					{
						return (string)obj2;
					}
					return obj2.ToString();
				}
				else
				{
					i++;
				}
			}
			return defaultValue;
		}

		// Token: 0x060014D3 RID: 5331 RVA: 0x00055608 File Offset: 0x00053808
		public static string Loc(string name, object obj, string defaultValue)
		{
			return Dot.Loc(new string[]
			{
				name
			}, obj, defaultValue);
		}

		// Token: 0x060014D4 RID: 5332 RVA: 0x0005561C File Offset: 0x0005381C
		public static string Loc(string[] names, object obj, string defaultValue)
		{
			foreach (string text in names)
			{
				object obj2 = Dot.Find(text + "_loc", obj);
				if (obj2 != null)
				{
					string localization = Localizer.GetLocalization(obj2);
					if (!string.IsNullOrEmpty(localization))
					{
						return localization;
					}
				}
				obj2 = Dot.Find(text, obj);
				if (obj2 != null)
				{
					string localization2 = Localizer.GetLocalization(obj2);
					if (!string.IsNullOrEmpty(localization2))
					{
						return localization2;
					}
				}
			}
			return defaultValue;
		}

		// Token: 0x060014D5 RID: 5333 RVA: 0x00055694 File Offset: 0x00053894
		public static T Enum<T>(string name, object obj, T defaultValue) where T : struct, IConvertible
		{
			return Dot.Enum<T>(new string[]
			{
				name
			}, obj, defaultValue);
		}

		// Token: 0x060014D6 RID: 5334 RVA: 0x000556A8 File Offset: 0x000538A8
		public static T Enum<T>(string[] names, object obj, T defaultValue) where T : struct, IConvertible
		{
			if (!typeof(T).IsEnum)
			{
				throw new ArgumentException("T must be an enumerated type");
			}
			for (int i = 0; i < names.Length; i++)
			{
				object obj2 = Dot.Find(names[i], obj);
				if (obj2 != null)
				{
					try
					{
						return (T)((object)System.Enum.Parse(typeof(T), obj2.ToString(), true));
					}
					catch
					{
					}
				}
			}
			return defaultValue;
		}

		// Token: 0x060014D7 RID: 5335 RVA: 0x00055744 File Offset: 0x00053944
		public static int Integer(string name, object obj, int defaultValue)
		{
			return Dot.Integer(new string[]
			{
				name
			}, obj, defaultValue);
		}

		// Token: 0x060014D8 RID: 5336 RVA: 0x00055758 File Offset: 0x00053958
		public static int Integer(string[] names, object obj, int defaultValue)
		{
			for (int i = 0; i < names.Length; i++)
			{
				object obj2 = Dot.Find(names[i], obj);
				if (obj2 != null)
				{
					if (obj2 is double)
					{
						return (int)((double)obj2);
					}
					double num = 0.0;
					if (double.TryParse(obj2.ToString(), out num))
					{
						return (int)num;
					}
				}
			}
			return defaultValue;
		}

		// Token: 0x060014D9 RID: 5337 RVA: 0x000557BC File Offset: 0x000539BC
		public static uint UInteger(string name, object obj, uint defaultValue)
		{
			return Dot.UInteger(new string[]
			{
				name
			}, obj, defaultValue);
		}

		// Token: 0x060014DA RID: 5338 RVA: 0x000557D0 File Offset: 0x000539D0
		public static uint UInteger(string[] names, object obj, uint defaultValue)
		{
			for (int i = 0; i < names.Length; i++)
			{
				object obj2 = Dot.Find(names[i], obj);
				if (obj2 != null)
				{
					if (obj2 is double)
					{
						return (uint)((double)obj2);
					}
					uint result = 0U;
					if (uint.TryParse(obj2.ToString(), out result))
					{
						return result;
					}
				}
			}
			return defaultValue;
		}

		// Token: 0x060014DB RID: 5339 RVA: 0x0005582C File Offset: 0x00053A2C
		public static long Long(string name, object obj, long defaultValue)
		{
			return Dot.Long(new string[]
			{
				name
			}, obj, defaultValue);
		}

		// Token: 0x060014DC RID: 5340 RVA: 0x00055840 File Offset: 0x00053A40
		public static long Long(string[] names, object obj, long defaultValue)
		{
			for (int i = 0; i < names.Length; i++)
			{
				object obj2 = Dot.Find(names[i], obj);
				if (obj2 != null)
				{
					if (obj2 is double)
					{
						return (long)((double)obj2);
					}
					long result = 0L;
					if (long.TryParse(obj2.ToString(), out result))
					{
						return result;
					}
				}
			}
			return defaultValue;
		}

		// Token: 0x060014DD RID: 5341 RVA: 0x0005589C File Offset: 0x00053A9C
		public static float Single(string name, object obj, float defaultValue)
		{
			return Dot.Single(new string[]
			{
				name
			}, obj, defaultValue);
		}

		// Token: 0x060014DE RID: 5342 RVA: 0x000558B0 File Offset: 0x00053AB0
		public static float Single(string[] names, object obj, float defaultValue)
		{
			for (int i = 0; i < names.Length; i++)
			{
				object obj2 = Dot.Find(names[i], obj);
				if (obj2 != null)
				{
					if (obj2 is double)
					{
						return (float)((double)obj2);
					}
					double num = 0.0;
					if (double.TryParse(obj2.ToString(), out num))
					{
						return (float)num;
					}
				}
			}
			return defaultValue;
		}

		// Token: 0x060014DF RID: 5343 RVA: 0x00055914 File Offset: 0x00053B14
		public static double Double(string name, object obj, float defaultValue)
		{
			return Dot.Double(new string[]
			{
				name
			}, obj, defaultValue);
		}

		// Token: 0x060014E0 RID: 5344 RVA: 0x00055928 File Offset: 0x00053B28
		public static double Double(string[] names, object obj, float defaultValue)
		{
			for (int i = 0; i < names.Length; i++)
			{
				object obj2 = Dot.Find(names[i], obj);
				if (obj2 != null)
				{
					if (obj2 is double)
					{
						return (double)obj2;
					}
					double result = 0.0;
					if (double.TryParse(obj2.ToString(), out result))
					{
						return result;
					}
				}
			}
			return (double)defaultValue;
		}

		// Token: 0x060014E1 RID: 5345 RVA: 0x0005598C File Offset: 0x00053B8C
		public static bool Bool(string name, object obj, bool defaultValue)
		{
			return Dot.Bool(new string[]
			{
				name
			}, obj, defaultValue);
		}

		// Token: 0x060014E2 RID: 5346 RVA: 0x000559A0 File Offset: 0x00053BA0
		public static bool Bool(string[] names, object obj, bool defaultValue)
		{
			for (int i = 0; i < names.Length; i++)
			{
				object obj2 = Dot.Find(names[i], obj);
				if (obj2 != null)
				{
					if (obj2 is bool)
					{
						return (bool)obj2;
					}
					bool result = false;
					if (bool.TryParse(obj2.ToString(), out result))
					{
						return result;
					}
					int num = 0;
					if (int.TryParse(obj2.ToString(), out num))
					{
						return num != 0;
					}
				}
			}
			return defaultValue;
		}

		// Token: 0x060014E3 RID: 5347 RVA: 0x00055A18 File Offset: 0x00053C18
		private static void _FlattenInternal(EB.Collections.Stack<string> prefixes, Hashtable result, object obj)
		{
			if (obj is IDictionary)
			{
				IDictionaryEnumerator dictionaryEnumerator = AOT.GetDictionaryEnumerator(obj);
				if (dictionaryEnumerator != null)
				{
					while (dictionaryEnumerator.MoveNext())
					{
						prefixes.Push(dictionaryEnumerator.Entry.Key.ToString());
						Dot._FlattenInternal(prefixes, result, dictionaryEnumerator.Entry.Value);
						prefixes.Pop();
					}
				}
			}
			else if (obj is IList)
			{
				int num = 0;
				IEnumerator enumerator = AOT.GetEnumerator(obj);
				if (enumerator != null)
				{
					while (enumerator.MoveNext())
					{
						prefixes.Push(num.ToString());
						Dot._FlattenInternal(prefixes, result, enumerator.Current);
						prefixes.Pop();
						num++;
					}
				}
			}
			else if (obj != null)
			{
				if (prefixes.Count == 1)
				{
					result[prefixes[0]] = obj;
				}
				else
				{
					result[ArrayUtils.Join(prefixes, '.')] = obj;
				}
			}
		}

		// Token: 0x060014E4 RID: 5348 RVA: 0x00055B10 File Offset: 0x00053D10
		public static bool Set(string path, object obj, object value)
		{
			string[] array = path.Split(new char[]
			{
				'.'
			});
			int num = path.IndexOf('.');
			string text = path;
			string text2 = string.Empty;
			if (num >= 0)
			{
				text = path.Substring(0, num);
				text2 = path.Substring(num + 1);
			}
			if (obj == null)
			{
				Debug.LogError("Null object passed into set!", new object[0]);
				return false;
			}
			if (string.IsNullOrEmpty(text2))
			{
				if (obj is Hashtable)
				{
					Hashtable hashtable = (Hashtable)obj;
					hashtable[text] = value;
					return true;
				}
				if (obj is ArrayList)
				{
					ArrayList arrayList = (ArrayList)obj;
					int i = 0;
					if (!int.TryParse(text, out i))
					{
						Debug.LogError("Invalid index name: " + text, new object[0]);
						return false;
					}
					while (i >= arrayList.Count)
					{
						arrayList.Add(null);
					}
					arrayList[i] = value;
					return true;
				}
				else
				{
					Debug.Log("Unsupported type " + obj.GetType() + " in set!", new object[0]);
				}
			}
			else
			{
				string s = array[1];
				int num2 = 0;
				object obj2;
				if (int.TryParse(s, out num2))
				{
					obj2 = new ArrayList();
				}
				else
				{
					obj2 = new Hashtable();
				}
				if (obj is Hashtable)
				{
					Hashtable hashtable2 = (Hashtable)obj;
					hashtable2[text] = (hashtable2[text] ?? obj2);
					return Dot.Set(text2, hashtable2[text], value);
				}
				if (obj is ArrayList)
				{
					ArrayList arrayList2 = (ArrayList)obj;
					int j = 0;
					if (!int.TryParse(text, out j))
					{
						Debug.LogError("Invalid index name: " + text, new object[0]);
						return false;
					}
					while (j >= arrayList2.Count)
					{
						arrayList2.Add(null);
					}
					arrayList2[j] = (arrayList2[j] ?? obj2);
					return Dot.Set(text2, arrayList2[j], value);
				}
				else
				{
					Debug.Log("Unsupported type " + obj.GetType() + " in set!", new object[0]);
				}
			}
			return false;
		}

		// Token: 0x060014E5 RID: 5349 RVA: 0x00055D30 File Offset: 0x00053F30
		public static Hashtable Flatten(object obj)
		{
			Hashtable result = new Hashtable();
			EB.Collections.Stack<string> prefixes = new EB.Collections.Stack<string>();
			Dot._FlattenInternal(prefixes, result, obj);
			return result;
		}

		// Token: 0x060014E6 RID: 5350 RVA: 0x00055D54 File Offset: 0x00053F54
		public static Color Colour(string name, object obj, Color defaultValue)
		{
			return Dot.Colour(new string[]
			{
				name
			}, obj, defaultValue);
		}

		// Token: 0x060014E7 RID: 5351 RVA: 0x00055D68 File Offset: 0x00053F68
		public static Color Colour(string[] names, object obj, Color defaultValue)
		{
			foreach (string name in names)
			{
				Hashtable hashtable = Dot.Object(name, obj, null);
				if (hashtable != null)
				{
					Color white = Color.white;
					white.r = (float)Dot.Integer("r", hashtable, 255) / 255f;
					white.g = (float)Dot.Integer("g", hashtable, 255) / 255f;
					white.b = (float)Dot.Integer("b", hashtable, 255) / 255f;
					white.a = Dot.Single("a", hashtable, 1f);
					return white;
				}
				string text = Dot.String(name, obj, null);
				if (text != null && text.StartsWith("rgba(") && text.EndsWith(")"))
				{
					string text2 = text.Substring(5, text.Length - 6);
					string[] array = text2.Split(new char[]
					{
						','
					});
					int num;
					int num2;
					int num3;
					float a;
					if (array.Length == 4 && int.TryParse(array[0], out num) && int.TryParse(array[1], out num2) && int.TryParse(array[2], out num3) && float.TryParse(array[3], out a))
					{
						Color white2 = Color.white;
						white2.r = (float)num / 255f;
						white2.g = (float)num2 / 255f;
						white2.b = (float)num3 / 255f;
						white2.a = a;
						return white2;
					}
				}
			}
			return defaultValue;
		}

		// Token: 0x04000D99 RID: 3481
		private static ArrayList _emptyArr;

		// Token: 0x04000D9A RID: 3482
		private static List<string> _emptyStringList;

		// Token: 0x04000D9B RID: 3483
		private static Hashtable _emptyObj;

		// Token: 0x02000353 RID: 851
		public interface IDotListItem
		{
			// Token: 0x17000231 RID: 561
			// (get) Token: 0x060014E8 RID: 5352
			bool IsValid { get; }
		}
	}
}
