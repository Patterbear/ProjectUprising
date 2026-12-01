using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB
{
	// Token: 0x0200039C RID: 924
	public static class Util
	{
		// Token: 0x060016D7 RID: 5847 RVA: 0x0005FABC File Offset: 0x0005DCBC
		public static List<T>[] Group<T>(List<T> list, int count)
		{
			List<T>[] array = new List<T>[(int)Mathf.Ceil((float)list.Count / (float)count)];
			for (int i = 0; i < list.Count; i++)
			{
				int num = i / count;
				if (i % count == 0)
				{
					array[num] = new List<T>();
				}
				array[num].Add(list[i]);
			}
			return array;
		}

		// Token: 0x060016D8 RID: 5848 RVA: 0x0005FB1C File Offset: 0x0005DD1C
		public static List<string> GroupJoin(List<string> list, int count)
		{
			List<string>[] array = Util.Group<string>(list, count);
			List<string> list2 = new List<string>();
			foreach (List<string> list3 in array)
			{
				string item = string.Join(",", list3.ToArray());
				list2.Add(item);
			}
			return list2;
		}

		// Token: 0x060016D9 RID: 5849 RVA: 0x0005FB74 File Offset: 0x0005DD74
		public static T[] GetEnumValues<T>() where T : struct, IConvertible
		{
			return (T[])Enum.GetValues(typeof(T));
		}

		// Token: 0x060016DA RID: 5850 RVA: 0x0005FB8C File Offset: 0x0005DD8C
		public static T GetEnumValueFromString<T>(string s)
		{
			T result;
			try
			{
				result = (T)((object)Enum.Parse(typeof(T), s, true));
			}
			catch
			{
				result = default(T);
			}
			return result;
		}

		// Token: 0x060016DB RID: 5851 RVA: 0x0005FBEC File Offset: 0x0005DDEC
		public static Hashtable FromList(params object[] list)
		{
			if ((list.Length & 1) == 1)
			{
				throw new Exception("List must be even length!");
			}
			Hashtable hashtable = new Hashtable();
			int num = list.Length / 2;
			for (int i = 0; i < num; i++)
			{
				hashtable.Add(list[i * 2], list[i * 2 + 1]);
			}
			return hashtable;
		}

		// Token: 0x060016DC RID: 5852 RVA: 0x0005FC40 File Offset: 0x0005DE40
		public static Rect RectFromPointSize(Vector2 pt, Vector2 size)
		{
			Vector2 vector = size * 0.5f;
			return new Rect(pt.x - vector.x, pt.y - vector.y, size.x, size.y);
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x060016DD RID: 5853 RVA: 0x0005FC8C File Offset: 0x0005DE8C
		public static Vector2 ScreenSize
		{
			get
			{
				return new Vector2((float)Screen.width, (float)Screen.height);
			}
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x060016DE RID: 5854 RVA: 0x0005FCA0 File Offset: 0x0005DEA0
		public static Vector2 ScreenCenter
		{
			get
			{
				return Util.ScreenSize * 0.5f;
			}
		}

		// Token: 0x060016DF RID: 5855 RVA: 0x0005FCB4 File Offset: 0x0005DEB4
		public static void RecursiveOp(GameObject obj, Function<bool, GameObject> fnObj)
		{
			if (obj != null && fnObj(obj))
			{
				foreach (object obj2 in obj.transform)
				{
					Transform transform = (Transform)obj2;
					Util.RecursiveOp(transform.gameObject, fnObj);
				}
			}
		}

		// Token: 0x060016E0 RID: 5856 RVA: 0x0005FD40 File Offset: 0x0005DF40
		public static void SetActiveRecursive(GameObject obj, bool active)
		{
			if (obj != null)
			{
				obj.SetActive(active);
				foreach (object obj2 in obj.transform)
				{
					Transform transform = (Transform)obj2;
					Util.SetActiveRecursive(transform.gameObject, active);
				}
			}
		}

		// Token: 0x060016E1 RID: 5857 RVA: 0x0005FDC8 File Offset: 0x0005DFC8
		public static void SetActiveRecursive(GameObject obj, string name, bool active)
		{
			Util.SetActiveRecursive(Util.GetObject(obj, name, true), active);
		}

		// Token: 0x060016E2 RID: 5858 RVA: 0x0005FDD8 File Offset: 0x0005DFD8
		public static void SetLayerRecursive(GameObject obj, string name, int layer)
		{
			Util.SetLayerRecursive(Util.GetObject(obj, name), layer);
		}

		// Token: 0x060016E3 RID: 5859 RVA: 0x0005FDE8 File Offset: 0x0005DFE8
		public static void SetLayerRecursive(GameObject obj, int layer)
		{
			if (obj != null)
			{
				obj.layer = layer;
				foreach (object obj2 in obj.transform)
				{
					Transform transform = (Transform)obj2;
					Util.SetLayerRecursive(transform.gameObject, layer);
				}
			}
		}

		// Token: 0x060016E4 RID: 5860 RVA: 0x0005FE70 File Offset: 0x0005E070
		public static void SetLayerRecursive(GameObject obj, int layer, int checkLayer)
		{
			if (obj != null && obj.layer == checkLayer)
			{
				obj.layer = layer;
				foreach (object obj2 in obj.transform)
				{
					Transform transform = (Transform)obj2;
					Util.SetLayerRecursive(transform.gameObject, layer, checkLayer);
				}
			}
		}

		// Token: 0x060016E5 RID: 5861 RVA: 0x0005FF04 File Offset: 0x0005E104
		public static void SetLayerRecursiveCheckRoot(GameObject obj, string name, int layer)
		{
			if (obj != null && obj.layer != layer)
			{
				Util.SetLayerRecursive(obj, name, layer);
			}
		}

		// Token: 0x060016E6 RID: 5862 RVA: 0x0005FF34 File Offset: 0x0005E134
		public static void SetLayerRecursiveCheckRoot(GameObject root, int layer)
		{
			if (root != null && root.layer != layer)
			{
				Util.SetLayerRecursive(root, layer);
			}
		}

		// Token: 0x060016E7 RID: 5863 RVA: 0x0005FF58 File Offset: 0x0005E158
		public static T FindComponent<T>(GameObject obj, string name) where T : Component
		{
			return Util.FindComponent<T>(Util.GetObject(obj, name));
		}

		// Token: 0x060016E8 RID: 5864 RVA: 0x0005FF68 File Offset: 0x0005E168
		public static List<T> FindNestedComponents<T>(GameObject start) where T : Component
		{
			List<T> list = new List<T>();
			List<Transform> list2 = new List<Transform>();
			list2.Add(start.transform);
			while (list2.Count > 0)
			{
				List<Transform> list3 = new List<Transform>();
				foreach (Transform transform in list2)
				{
					foreach (object obj in transform)
					{
						Transform item = (Transform)obj;
						list3.Add(item);
					}
				}
				list2.Clear();
				foreach (Transform transform2 in list3)
				{
					T component = transform2.GetComponent<T>();
					if (component != null)
					{
						list.Add(component);
					}
					else
					{
						list2.Add(transform2);
					}
				}
			}
			return list;
		}

		// Token: 0x060016E9 RID: 5865 RVA: 0x000600D8 File Offset: 0x0005E2D8
		public static GameObject AddChild(GameObject parent, GameObject prefab)
		{
			if (prefab == null)
			{
				return null;
			}
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(prefab);
			if (gameObject != null && parent != null)
			{
				Transform transform = gameObject.transform;
				transform.SetParent(parent.transform);
				transform.localPosition = Vector3.zero;
				transform.localRotation = Quaternion.identity;
				transform.localScale = Vector3.one;
				Util.SetLayerRecursive(gameObject, parent.layer);
			}
			return gameObject;
		}

		// Token: 0x060016EA RID: 5866 RVA: 0x00060154 File Offset: 0x0005E354
		public static void Destroy(UnityEngine.Object obj)
		{
			if (obj != null)
			{
				if (Application.isPlaying)
				{
					GameObject gameObject = obj as GameObject;
					if (gameObject != null && gameObject.transform != null)
					{
						gameObject.transform.SetParent(null);
					}
					UnityEngine.Object.Destroy(obj);
				}
				else
				{
					UnityEngine.Object.DestroyImmediate(obj);
				}
			}
		}

		// Token: 0x060016EB RID: 5867 RVA: 0x000601B8 File Offset: 0x0005E3B8
		public static T FindComponentUnder<T>(GameObject obj, string containerName) where T : Component
		{
			return Util.FindComponent<T>(Util.GetObjectExactMatch(obj, containerName));
		}

		// Token: 0x060016EC RID: 5868 RVA: 0x000601C8 File Offset: 0x0005E3C8
		public static T FindComponent<T>(GameObject obj) where T : Component
		{
			if (obj != null)
			{
				T t = obj.GetComponent<T>();
				if (t != null)
				{
					return t;
				}
				foreach (object obj2 in obj.transform)
				{
					Transform transform = (Transform)obj2;
					t = Util.FindComponent<T>(transform.gameObject);
					if (t != null)
					{
						return t;
					}
				}
			}
			return (T)((object)null);
		}

		// Token: 0x060016ED RID: 5869 RVA: 0x00060288 File Offset: 0x0005E488
		public static Component FindComponent(GameObject obj, Type type)
		{
			if (obj != null)
			{
				Component component = obj.GetComponent(type);
				if (component != null)
				{
					return component;
				}
				foreach (object obj2 in obj.transform)
				{
					Transform transform = (Transform)obj2;
					component = Util.FindComponent(transform.gameObject, type);
					if (component != null)
					{
						return component;
					}
				}
			}
			return null;
		}

		// Token: 0x060016EE RID: 5870 RVA: 0x00060338 File Offset: 0x0005E538
		public static T FindComponentUpwards<T>(GameObject obj) where T : Component
		{
			if (obj != null)
			{
				T t = obj.GetComponent<T>();
				if (t != null)
				{
					return t;
				}
				Transform parent = obj.transform.parent;
				if (parent != null)
				{
					t = Util.FindComponentUpwards<T>(obj.transform.parent.gameObject);
					if (t != null)
					{
						return t;
					}
				}
			}
			return (T)((object)null);
		}

		// Token: 0x060016EF RID: 5871 RVA: 0x000603B4 File Offset: 0x0005E5B4
		public static Component[] FindAllComponents(GameObject obj, Type type)
		{
			List<Component> list = new List<Component>();
			if (obj != null)
			{
				Component[] array = obj.GetComponents(type);
				if (array != null)
				{
					foreach (Component item in array)
					{
						list.Add(item);
					}
				}
				foreach (object obj2 in obj.transform)
				{
					Transform transform = (Transform)obj2;
					array = Util.FindAllComponents(transform.gameObject, type);
					if (array != null)
					{
						foreach (Component item2 in array)
						{
							list.Add(item2);
						}
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x060016F0 RID: 5872 RVA: 0x000604B0 File Offset: 0x0005E6B0
		public static T[] FindAllComponents<T>(GameObject obj) where T : Component
		{
			List<T> list = new List<T>();
			if (obj != null)
			{
				T[] array = obj.GetComponents<T>();
				if (array != null)
				{
					foreach (T item in array)
					{
						list.Add(item);
					}
				}
				foreach (object obj2 in obj.transform)
				{
					Transform transform = (Transform)obj2;
					array = Util.FindAllComponents<T>(transform.gameObject);
					if (array != null)
					{
						foreach (T item2 in array)
						{
							list.Add(item2);
						}
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x060016F1 RID: 5873 RVA: 0x000605B4 File Offset: 0x0005E7B4
		public static void Parent(GameObject parent, string name, GameObject child)
		{
			Util.Parent(Util.GetObjectExactMatch(parent, name), child);
		}

		// Token: 0x060016F2 RID: 5874 RVA: 0x000605C4 File Offset: 0x0005E7C4
		public static void Parent(Transform parent, Transform child)
		{
			Vector3 localPosition = child.localPosition;
			Quaternion localRotation = child.localRotation;
			Vector3 localScale = child.localScale;
			child.SetParent(parent);
			child.localPosition = localPosition;
			child.localRotation = localRotation;
			child.localScale = localScale;
		}

		// Token: 0x060016F3 RID: 5875 RVA: 0x00060604 File Offset: 0x0005E804
		public static void Parent(GameObject parent, GameObject child)
		{
			if (parent != null && child != null)
			{
				Util.Parent(parent.transform, child.transform);
			}
		}

		// Token: 0x060016F4 RID: 5876 RVA: 0x0006063C File Offset: 0x0005E83C
		public static List<GameObject> GetSortedChildren(GameObject container, string prefix)
		{
			List<GameObject> list = new List<GameObject>();
			foreach (object obj in container.transform)
			{
				Transform transform = (Transform)obj;
				if (transform.name.StartsWith(prefix))
				{
					list.Add(transform.gameObject);
				}
			}
			list.Sort(delegate(GameObject child1, GameObject child2)
			{
				int num = 0;
				int value = 0;
				int.TryParse(child1.name.Substring(prefix.Length), out num);
				int.TryParse(child2.name.Substring(prefix.Length), out value);
				return num.CompareTo(value);
			});
			return list;
		}

		// Token: 0x060016F5 RID: 5877 RVA: 0x000606F0 File Offset: 0x0005E8F0
		public static GameObject[] GetObjects(GameObject obj, string name = null)
		{
			List<GameObject> list = new List<GameObject>();
			if (obj == null)
			{
				return list.ToArray();
			}
			if (name == null || obj.name.Contains(name))
			{
				list.Add(obj);
			}
			foreach (object obj2 in obj.transform)
			{
				Transform transform = (Transform)obj2;
				GameObject[] objects = Util.GetObjects(transform.gameObject, name);
				foreach (GameObject item in objects)
				{
					list.Add(item);
				}
			}
			return list.ToArray();
		}

		// Token: 0x060016F6 RID: 5878 RVA: 0x000607D0 File Offset: 0x0005E9D0
		public static GameObject[] GetObjectsExactMatch(GameObject obj, string name)
		{
			List<GameObject> list = new List<GameObject>();
			if (obj == null)
			{
				return list.ToArray();
			}
			if (obj.name.Equals(name))
			{
				list.Add(obj);
			}
			foreach (object obj2 in obj.transform)
			{
				Transform transform = (Transform)obj2;
				GameObject[] objectsExactMatch = Util.GetObjectsExactMatch(transform.gameObject, name);
				foreach (GameObject item in objectsExactMatch)
				{
					list.Add(item);
				}
			}
			return list.ToArray();
		}

		// Token: 0x060016F7 RID: 5879 RVA: 0x000608AC File Offset: 0x0005EAAC
		public static GameObject GetObject(GameObject obj, string name)
		{
			return Util.GetObject(obj, name, false);
		}

		// Token: 0x060016F8 RID: 5880 RVA: 0x000608B8 File Offset: 0x0005EAB8
		public static GameObject GetObjectExactMatch(GameObject obj, string name)
		{
			if (name.Contains("/"))
			{
				string[] array = name.Split(new char[]
				{
					'/'
				});
				GameObject gameObject = obj;
				foreach (string name2 in array)
				{
					gameObject = Util.GetObject(gameObject, name2, true);
				}
				return gameObject;
			}
			return Util.GetObjectBreadthFirst(obj, name, true);
		}

		// Token: 0x060016F9 RID: 5881 RVA: 0x0006091C File Offset: 0x0005EB1C
		public static GameObject GetObjectBreadthFirst(GameObject obj, string name, bool bExactMatch = true)
		{
			if (obj == null || string.IsNullOrEmpty(name))
			{
				return null;
			}
			List<Transform> list = new List<Transform>();
			list.Add(obj.transform);
			while (list.Count > 0)
			{
				List<Transform> list2 = new List<Transform>();
				foreach (Transform transform in list)
				{
					if (!bExactMatch)
					{
						if (transform.name.Contains(name))
						{
							return transform.gameObject;
						}
					}
					else if (transform.name == name)
					{
						return transform.gameObject;
					}
					foreach (object obj2 in transform)
					{
						Transform item = (Transform)obj2;
						list2.Add(item);
					}
				}
				list = list2;
			}
			return null;
		}

		// Token: 0x060016FA RID: 5882 RVA: 0x00060A68 File Offset: 0x0005EC68
		public static GameObject GetObject(GameObject obj, string name, bool bExactMatch)
		{
			if (obj == null || string.IsNullOrEmpty(name))
			{
				return null;
			}
			if (!bExactMatch)
			{
				if (obj.name.Contains(name))
				{
					return obj;
				}
			}
			else if (obj.name == name)
			{
				return obj;
			}
			if (obj.transform)
			{
				foreach (object obj2 in obj.transform)
				{
					Transform transform = (Transform)obj2;
					if (transform)
					{
						GameObject @object = Util.GetObject(transform.gameObject, name, bExactMatch);
						if (@object != null)
						{
							return @object;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x060016FB RID: 5883 RVA: 0x00060B64 File Offset: 0x0005ED64
		public static Material[] GatherMaterials(GameObject obj, string name)
		{
			List<Material> list = new List<Material>();
			if (obj != null)
			{
				Renderer component = obj.GetComponent<Renderer>();
				if (component != null)
				{
					if (string.IsNullOrEmpty(name))
					{
						foreach (Material item in component.materials)
						{
							list.Add(item);
						}
					}
					else
					{
						foreach (Material material in component.materials)
						{
							if (material.name.Contains(name))
							{
								list.Add(material);
							}
						}
					}
				}
				foreach (object obj2 in obj.transform)
				{
					Transform transform = (Transform)obj2;
					Material[] array = Util.GatherMaterials(transform.gameObject, name);
					foreach (Material item2 in array)
					{
						list.Add(item2);
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x060016FC RID: 5884 RVA: 0x00060CB8 File Offset: 0x0005EEB8
		public static int[] GetIntArray(ArrayList data)
		{
			List<int> list = new List<int>();
			if (data != null)
			{
				foreach (object obj in data)
				{
					if (obj != null)
					{
						int item = 0;
						if (int.TryParse(obj.ToString(), out item))
						{
							list.Add(item);
						}
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x060016FD RID: 5885 RVA: 0x00060D4C File Offset: 0x0005EF4C
		public static void BroadcastMessage(string message)
		{
			foreach (GameObject gameObject in UnityEngine.Object.FindObjectsOfType(typeof(GameObject)))
			{
				if (gameObject)
				{
					gameObject.SendMessage(message, SendMessageOptions.DontRequireReceiver);
				}
			}
		}

		// Token: 0x060016FE RID: 5886 RVA: 0x00060D9C File Offset: 0x0005EF9C
		public static void BroadcastMessage(string message, object value)
		{
			foreach (GameObject gameObject in UnityEngine.Object.FindObjectsOfType(typeof(GameObject)))
			{
				if (gameObject)
				{
					gameObject.SendMessage(message, value, SendMessageOptions.DontRequireReceiver);
				}
			}
		}

		// Token: 0x060016FF RID: 5887 RVA: 0x00060DEC File Offset: 0x0005EFEC
		public static float[] GetFloatArray(ArrayList data)
		{
			List<float> list = new List<float>();
			if (data != null)
			{
				foreach (object obj in data)
				{
					if (obj != null)
					{
						float item = 0f;
						if (float.TryParse(obj.ToString(), out item))
						{
							list.Add(item);
						}
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x06001700 RID: 5888 RVA: 0x00060E84 File Offset: 0x0005F084
		public static Transform Ascend(string ancestorName, Transform child)
		{
			if (!(child.transform.parent != null))
			{
				return null;
			}
			if (child.transform.parent.name == ancestorName)
			{
				return child.transform.parent;
			}
			return Util.Ascend(ancestorName, child.transform.parent);
		}

		// Token: 0x06001701 RID: 5889 RVA: 0x00060EE4 File Offset: 0x0005F0E4
		public static bool FloatEquals(float a, float b, float epsilon)
		{
			return Mathf.Abs(a - b) <= epsilon;
		}

		// Token: 0x06001702 RID: 5890 RVA: 0x00060EF4 File Offset: 0x0005F0F4
		public static int RoundToSignificantDigits(int d, int digits)
		{
			if (d == 0)
			{
				return 0;
			}
			double num = Math.Floor(Math.Log10((double)Math.Abs(d))) + 1.0;
			if (num <= (double)digits)
			{
				return d;
			}
			double num2 = Math.Pow(10.0, num);
			return (int)(num2 * Math.Round((double)d / num2, digits));
		}

		// Token: 0x06001703 RID: 5891 RVA: 0x00060F4C File Offset: 0x0005F14C
		public static Color ColourFromString(string rgba, Color defaultValue)
		{
			if (rgba != null && rgba.StartsWith("rgba(") && rgba.EndsWith(")"))
			{
				string text = rgba.Substring(5, rgba.Length - 6);
				string[] array = text.Split(new char[]
				{
					','
				});
				int num;
				int num2;
				int num3;
				float a;
				if (array.Length == 4 && int.TryParse(array[0], out num) && int.TryParse(array[1], out num2) && int.TryParse(array[2], out num3) && float.TryParse(array[3], out a))
				{
					Color white = Color.white;
					white.r = (float)num / 255f;
					white.g = (float)num2 / 255f;
					white.b = (float)num3 / 255f;
					white.a = a;
					return white;
				}
			}
			return defaultValue;
		}

		// Token: 0x06001704 RID: 5892 RVA: 0x00061028 File Offset: 0x0005F228
		public static Vector3 TransformPoint(Vector3 forward, Vector3 up, Vector3 startingPosition, Vector3 localPosition, Vector3 lossyScale)
		{
			Quaternion rotation = Quaternion.LookRotation(forward, up);
			return Util.TransformPoint(rotation, startingPosition, localPosition, lossyScale);
		}

		// Token: 0x06001705 RID: 5893 RVA: 0x00061048 File Offset: 0x0005F248
		public static Vector3 TransformPoint(Quaternion rotation, Vector3 startingPosition, Vector3 localPosition, Vector3 lossyScale)
		{
			return startingPosition + rotation * Vector3.Scale(lossyScale, localPosition);
		}

		// Token: 0x06001706 RID: 5894 RVA: 0x00061060 File Offset: 0x0005F260
		public static Vector3 TransformPoint(Vector3 forward, Vector3 up, Vector3 startingPosition, Vector3 localPosition)
		{
			Quaternion rotation = Quaternion.LookRotation(forward, up);
			return Util.TransformPoint(rotation, startingPosition, localPosition);
		}

		// Token: 0x06001707 RID: 5895 RVA: 0x00061080 File Offset: 0x0005F280
		public static Vector3 TransformPoint(Quaternion rotation, Vector3 startingPosition, Vector3 localPosition)
		{
			return startingPosition + rotation * localPosition;
		}

		// Token: 0x06001708 RID: 5896 RVA: 0x00061090 File Offset: 0x0005F290
		public static Vector3 InverseTransformPoint(Vector3 forward, Vector3 up, Vector3 startingPosition, Vector3 worldPosition)
		{
			Quaternion rotation = Quaternion.LookRotation(forward, up);
			return Util.InverseTransformPoint(rotation, startingPosition, worldPosition);
		}

		// Token: 0x06001709 RID: 5897 RVA: 0x000610B0 File Offset: 0x0005F2B0
		public static Vector3 InverseTransformPoint(Quaternion rotation, Vector3 startingPosition, Vector3 worldPosition)
		{
			return Quaternion.Inverse(rotation) * (worldPosition - startingPosition);
		}

		// Token: 0x0600170A RID: 5898 RVA: 0x000610C4 File Offset: 0x0005F2C4
		public static Vector3 InverseTransformPoint(Vector3 forward, Vector3 up, Vector3 startingPosition, Vector3 worldPosition, Vector3 lossyScale)
		{
			Quaternion rotation = Quaternion.LookRotation(forward, up);
			return Util.InverseTransformPoint(rotation, startingPosition, worldPosition, lossyScale);
		}

		// Token: 0x0600170B RID: 5899 RVA: 0x000610E4 File Offset: 0x0005F2E4
		public static Vector3 InverseTransformPoint(Quaternion rotation, Vector3 startingPosition, Vector3 worldPosition, Vector3 lossyScale)
		{
			return Vector3.Scale(new Vector3(1f / lossyScale.x, 1f / lossyScale.y, 1f / lossyScale.z), Quaternion.Inverse(rotation) * (worldPosition - startingPosition));
		}

		// Token: 0x0600170C RID: 5900 RVA: 0x00061134 File Offset: 0x0005F334
		public static DateTime UnixTimeStampToDateTime(double unixTimeStamp)
		{
			DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
			dateTime = dateTime.AddSeconds(unixTimeStamp);
			return dateTime.ToLocalTime();
		}

		// Token: 0x0200039D RID: 925
		public class ValueWrapper<T>
		{
			// Token: 0x0600170D RID: 5901 RVA: 0x00061164 File Offset: 0x0005F364
			public ValueWrapper()
			{
			}

			// Token: 0x0600170E RID: 5902 RVA: 0x0006116C File Offset: 0x0005F36C
			public ValueWrapper(T value)
			{
				this.Value = value;
			}

			// Token: 0x17000262 RID: 610
			// (get) Token: 0x0600170F RID: 5903 RVA: 0x0006117C File Offset: 0x0005F37C
			// (set) Token: 0x06001710 RID: 5904 RVA: 0x00061184 File Offset: 0x0005F384
			public T Value { get; set; }

			// Token: 0x06001711 RID: 5905 RVA: 0x00061190 File Offset: 0x0005F390
			public static implicit operator T(Util.ValueWrapper<T> wrapper)
			{
				if (wrapper == null)
				{
					return default(T);
				}
				return wrapper.Value;
			}
		}
	}
}
