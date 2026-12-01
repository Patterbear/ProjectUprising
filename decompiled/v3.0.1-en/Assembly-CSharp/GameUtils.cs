using System;
using System.Collections.Generic;
using System.Globalization;
using EB;
using EB.Sparx;
using HutongGames.PlayMaker;
using Pathfinding;
using UnityEngine;

// Token: 0x02000437 RID: 1079
public static class GameUtils
{
	// Token: 0x060022A0 RID: 8864 RVA: 0x000D3DE4 File Offset: 0x000D1FE4
	public static T FusionGetComponent<T>(this GameObject self) where T : Component
	{
		GameUtils._kvp.Key = self;
		GameUtils._kvp.Value = typeof(T);
		Component component;
		if (GameUtils._getComponentCache.TryGetValue(GameUtils._kvp, out component) && component != null)
		{
			return (T)((object)component);
		}
		component = self.GetComponent<T>();
		GameUtils._getComponentCache[GameUtils._kvp] = (T)((object)component);
		return (T)((object)component);
	}

	// Token: 0x060022A1 RID: 8865 RVA: 0x000D3E68 File Offset: 0x000D2068
	public static T FusionGetComponent<T>(this Component self) where T : Component
	{
		GameUtils._kvp.Key = self.gameObject;
		GameUtils._kvp.Value = typeof(T);
		Component component;
		if (GameUtils._getComponentCache.TryGetValue(GameUtils._kvp, out component) && component != null)
		{
			return (T)((object)component);
		}
		component = self.gameObject.GetComponent<T>();
		GameUtils._getComponentCache[GameUtils._kvp] = (T)((object)component);
		return (T)((object)component);
	}

	// Token: 0x060022A2 RID: 8866 RVA: 0x000D3EF4 File Offset: 0x000D20F4
	public static CharacterRecord GetCurrentRecord()
	{
		return CharacterManager.Instance.CurrentCharacter ?? CharacterManager.Instance.GetCharacterRecordPreview(CharacterManager.Instance.LatestCharacterId);
	}

	// Token: 0x060022A3 RID: 8867 RVA: 0x000D3F28 File Offset: 0x000D2128
	public static bool IsGameObjectInLayerMask(GameObject theGameObject, LayerMask theLayerMask)
	{
		return 0 != (1 << theGameObject.layer & theLayerMask);
	}

	// Token: 0x060022A4 RID: 8868 RVA: 0x000D3F44 File Offset: 0x000D2144
	public static GameObject[] FindGameObjectsWithLayer(int layer)
	{
		GameObject[] array = UnityEngine.Object.FindObjectsOfType(typeof(GameObject)) as GameObject[];
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].layer == layer)
			{
				list.Add(array[i]);
			}
		}
		return list.ToArray();
	}

	// Token: 0x060022A5 RID: 8869 RVA: 0x000D3FA0 File Offset: 0x000D21A0
	public static Bounds CalculateBounds(List<Vector3> allPoints)
	{
		Vector3 vector = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
		Vector3 vector2 = new Vector3(float.MinValue, float.MinValue, float.MinValue);
		for (int i = 0; i < allPoints.Count; i++)
		{
			GameUtils.EncapsulatePoint(allPoints[i], ref vector, ref vector2);
		}
		Vector3 center = Vector3.Lerp(vector, vector2, 0.5f);
		Vector3 size = vector2 - vector;
		return new Bounds(center, size);
	}

	// Token: 0x060022A6 RID: 8870 RVA: 0x000D4020 File Offset: 0x000D2220
	public static Bounds CalculateBounds(List<GameObject> allPoints)
	{
		Vector3 vector = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
		Vector3 vector2 = new Vector3(float.MinValue, float.MinValue, float.MinValue);
		bool flag = false;
		for (int i = 0; i < allPoints.Count; i++)
		{
			if (null != allPoints[i])
			{
				flag = true;
				GameUtils.EncapsulatePoint(allPoints[i].transform.position, ref vector, ref vector2);
			}
		}
		Vector3 center = Vector3.zero;
		Vector3 size = Vector3.zero;
		if (flag)
		{
			center = Vector3.Lerp(vector, vector2, 0.5f);
			size = vector2 - vector;
		}
		return new Bounds(center, size);
	}

	// Token: 0x060022A7 RID: 8871 RVA: 0x000D40D4 File Offset: 0x000D22D4
	public static CharacterModel GetLocalPlayerCharacterModel()
	{
		PlayerController playerController = global::PlayerManager.LocalPlayerController();
		if (null != playerController)
		{
			return GameUtils.GetCharacterModel(playerController.gameObject);
		}
		return null;
	}

	// Token: 0x060022A8 RID: 8872 RVA: 0x000D4100 File Offset: 0x000D2300
	public static CharacterModel GetCharacterModel(GameObject characterObject)
	{
		if (null != characterObject)
		{
			CharacterComponent component = characterObject.GetComponent<CharacterComponent>();
			if (null != component)
			{
				return component.Model;
			}
			CharacterComponentPixie component2 = characterObject.GetComponent<CharacterComponentPixie>();
			if (null != component2)
			{
				return CharacterCatalog.Instance.GetModel(component2.modelID);
			}
		}
		return null;
	}

	// Token: 0x060022A9 RID: 8873 RVA: 0x000D4158 File Offset: 0x000D2358
	public static bool CalculateRenderBounds(GameObject obj, ref Bounds combinedBounds)
	{
		bool flag = false;
		combinedBounds.center = Vector3.zero;
		combinedBounds.size = Vector3.zero;
		if (null != obj)
		{
			Renderer component = obj.GetComponent<Renderer>();
			if (component != null && !(component is ParticleSystemRenderer))
			{
				combinedBounds.center = component.bounds.center;
				combinedBounds.size = component.bounds.size;
				flag = true;
			}
			Renderer[] componentsInChildren = obj.GetComponentsInChildren<Renderer>();
			foreach (Renderer renderer in componentsInChildren)
			{
				if (renderer != component && null != renderer && !(renderer is ParticleSystemRenderer))
				{
					if (!flag)
					{
						combinedBounds.center = renderer.bounds.center;
						combinedBounds.size = renderer.bounds.size;
						flag = true;
					}
					else
					{
						combinedBounds.Encapsulate(renderer.bounds);
					}
				}
			}
		}
		return flag;
	}

	// Token: 0x060022AA RID: 8874 RVA: 0x000D4264 File Offset: 0x000D2464
	public static bool IsSubclassOfRawGeneric(Type generic, Type toCheck)
	{
		while (toCheck != null && toCheck != typeof(object))
		{
			Type type = (!toCheck.IsGenericType) ? toCheck : toCheck.GetGenericTypeDefinition();
			if (generic == type)
			{
				return true;
			}
			toCheck = toCheck.BaseType;
		}
		return false;
	}

	// Token: 0x060022AB RID: 8875 RVA: 0x000D42B8 File Offset: 0x000D24B8
	public static bool IsTriangleInBoundsXZ(Vector3 triangleVert0, Vector3 triangleVert1, Vector3 triangleVert2, Vector3 minBounds, Vector3 maxBounds)
	{
		return (triangleVert0.x >= minBounds.x || triangleVert1.x >= minBounds.x || triangleVert2.x >= minBounds.x) && (triangleVert0.x <= maxBounds.x || triangleVert1.x <= maxBounds.x || triangleVert2.x <= maxBounds.x) && (triangleVert0.z >= minBounds.z || triangleVert1.z >= minBounds.z || triangleVert2.z >= minBounds.z) && (triangleVert0.z <= maxBounds.z || triangleVert1.z <= maxBounds.z || triangleVert2.z <= maxBounds.z);
	}

	// Token: 0x060022AC RID: 8876 RVA: 0x000D43AC File Offset: 0x000D25AC
	public static bool IsPointInsideCircle(Vector3 testPt, Vector3 origin, float rad)
	{
		Vector3 vector = testPt - origin;
		vector.y = 0f;
		return vector.sqrMagnitude <= rad * rad;
	}

	// Token: 0x060022AD RID: 8877 RVA: 0x000D43DC File Offset: 0x000D25DC
	public static Vector3 GetPointOnEdgeOfCircle(Vector3 testPt, Vector3 circleOrigin, float circleRadius, float additionalLength = 0f)
	{
		Vector3 a = testPt - circleOrigin;
		a.Normalize();
		Vector3 a2 = a * circleRadius + circleOrigin;
		return a2 + a * additionalLength;
	}

	// Token: 0x060022AE RID: 8878 RVA: 0x000D4418 File Offset: 0x000D2618
	public static int CircleToCircleCollision(Vector3 originA, float radA, Vector3 originB, float radB, out List<Vector3> intersectionPoints)
	{
		intersectionPoints = new List<Vector3>();
		Vector2 vector = new Vector2(originA.x, originA.z);
		Vector2 a = new Vector2(originB.x, originB.z);
		Vector2 a2 = a - vector;
		if (a2.sqrMagnitude > (radA + radB) * (radA + radB))
		{
			return 0;
		}
		float magnitude = a2.magnitude;
		if (magnitude <= Mathf.Abs(radA - radB))
		{
			return 0;
		}
		float num = (radA * radA - radB * radB + magnitude * magnitude) / (2f * magnitude);
		float num2 = Mathf.Sqrt(radA * radA - num * num);
		Vector2 a3 = vector + a2 * num / magnitude;
		Vector2 vector2 = a3 + num2 / magnitude * new Vector2(a2.y, -a2.x);
		intersectionPoints.Add(new Vector3(vector2.x, 0f, vector2.y));
		float f = magnitude - (radA + radB);
		if (Mathf.Abs(f) < 0.001f)
		{
			return 1;
		}
		vector2 = a3 + num2 / magnitude * new Vector2(a2.y, -a2.x);
		intersectionPoints.Add(new Vector3(vector2.x, 0f, vector2.y));
		return 2;
	}

	// Token: 0x060022AF RID: 8879 RVA: 0x000D4570 File Offset: 0x000D2770
	public static Transform SearchHierarchyForBone(Transform inRoot, string inName, bool ignoreDisabled = false, bool useMuzzleCache = false)
	{
		if (inRoot == null || inName.Length <= 0)
		{
			return null;
		}
		if (inRoot.name.Equals(inName))
		{
			return inRoot;
		}
		Queue<Transform> queue = new Queue<Transform>(16);
		queue.Enqueue(inRoot);
		while (queue.Count > 0)
		{
			Transform transform = queue.Dequeue();
			Transform transform2 = transform.Find(inName);
			if (transform2 && (!ignoreDisabled || transform2.gameObject.activeInHierarchy))
			{
				return transform2;
			}
			int childCount = transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				queue.Enqueue(transform.GetChild(i));
			}
		}
		return null;
	}

	// Token: 0x060022B0 RID: 8880 RVA: 0x000D462C File Offset: 0x000D282C
	public static void ClearResultCaches()
	{
		GameUtils._getComponentCache.Clear();
		GameUtils._getComponentCache = null;
		GameUtils._getComponentCache = new Dictionary<GameUtils.KVP, Component>();
	}

	// Token: 0x060022B1 RID: 8881 RVA: 0x000D4648 File Offset: 0x000D2848
	public static List<Transform> GetBoneHierarchyWithPrefix(Transform inParent, string inPrefix, bool ignoreDisabled = false)
	{
		if (inParent == null || string.IsNullOrEmpty(inPrefix))
		{
			return null;
		}
		List<Transform> list = new List<Transform>();
		if (inParent.name.StartsWith(inPrefix) && (!ignoreDisabled || inParent.gameObject.activeInHierarchy))
		{
			list.Add(inParent);
		}
		else
		{
			foreach (object obj in inParent)
			{
				Transform inParent2 = (Transform)obj;
				list.AddRange(GameUtils.GetBoneHierarchyWithPrefix(inParent2, inPrefix, false));
			}
		}
		return list;
	}

	// Token: 0x060022B2 RID: 8882 RVA: 0x000D470C File Offset: 0x000D290C
	public static List<Transform> GetBonesWithPrefix(Transform inParent, string inPrefix, bool ignoreDisabled = false)
	{
		if (inParent == null || string.IsNullOrEmpty(inPrefix))
		{
			return null;
		}
		List<Transform> list = new List<Transform>();
		if (inParent.name.StartsWith(inPrefix) && (!ignoreDisabled || inParent.gameObject.activeInHierarchy))
		{
			list.Add(inParent);
		}
		foreach (object obj in inParent)
		{
			Transform inParent2 = (Transform)obj;
			list.AddRange(GameUtils.GetBoneHierarchyWithPrefix(inParent2, inPrefix, false));
		}
		return list;
	}

	// Token: 0x060022B3 RID: 8883 RVA: 0x000D47CC File Offset: 0x000D29CC
	public static void SetShaderRecursive(Transform parent, string shaderName)
	{
		Shader shader;
		if (shaderName.StartsWith("Bundles"))
		{
			shader = FusionLoader.Load<Shader>(shaderName, eFileExtension.SHADER);
		}
		else
		{
			shader = Shader.Find(shaderName);
		}
		if (shader == null)
		{
			UnityEngine.Debug.LogWarning("GameUtils::SetShaderRecursive can't find shader '" + shaderName + "'!");
		}
		if (parent.GetComponent<Renderer>())
		{
			parent.GetComponent<Renderer>().material.shader = shader;
		}
		foreach (object obj in parent)
		{
			Transform parent2 = (Transform)obj;
			GameUtils.SetShaderRecursive(parent2, shaderName);
		}
	}

	// Token: 0x060022B4 RID: 8884 RVA: 0x000D48A0 File Offset: 0x000D2AA0
	public static T GetRandomEnum<T>(int offset = 0)
	{
		Array values = Enum.GetValues(typeof(T));
		return (T)((object)values.GetValue(UnityEngine.Random.Range(offset, values.Length)));
	}

	// Token: 0x060022B5 RID: 8885 RVA: 0x000D48D8 File Offset: 0x000D2AD8
	public static T GetRandomFromList<T>(List<T> list)
	{
		return list[UnityEngine.Random.Range(0, list.Count)];
	}

	// Token: 0x060022B6 RID: 8886 RVA: 0x000D48EC File Offset: 0x000D2AEC
	public static T[] Shuffle<T>(T[] array)
	{
		for (int i = array.Length; i > 1; i--)
		{
			int num = UnityEngine.Random.Range(0, i);
			T t = array[num];
			array[num] = array[i - 1];
			array[i - 1] = t;
		}
		return array;
	}

	// Token: 0x060022B7 RID: 8887 RVA: 0x000D4938 File Offset: 0x000D2B38
	public static List<T> Shuffle<T>(List<T> list)
	{
		for (int i = list.Count; i > 1; i--)
		{
			int index = UnityEngine.Random.Range(0, i);
			T value = list[index];
			list[index] = list[i - 1];
			list[i - 1] = value;
		}
		return list;
	}

	// Token: 0x060022B8 RID: 8888 RVA: 0x000D4988 File Offset: 0x000D2B88
	public static void CheckCreateInGame<T>(GameObject obj, ref T comp) where T : MonoBehaviour
	{
		if (null == comp && Application.isPlaying)
		{
			comp = obj.GetComponent<T>();
			if (null == comp)
			{
				comp = obj.AddComponent<T>();
			}
		}
	}

	// Token: 0x060022B9 RID: 8889 RVA: 0x000D49E4 File Offset: 0x000D2BE4
	public static Vector3 CalculateOffsetVectorWRTForward(Vector3 forward, Vector3 offset)
	{
		Quaternion q = Quaternion.LookRotation(forward, Vector3.up);
		Matrix4x4 lhs = Matrix4x4.TRS(Vector3.zero, q, Vector3.one);
		return lhs * offset;
	}

	// Token: 0x060022BA RID: 8890 RVA: 0x000D4A20 File Offset: 0x000D2C20
	public static Vector3 CalculateForwardVector(Quaternion quat)
	{
		Matrix4x4 transformMat = Matrix4x4.TRS(Vector3.zero, quat, Vector3.one);
		return GameUtils.GetForwardVector(transformMat);
	}

	// Token: 0x060022BB RID: 8891 RVA: 0x000D4A44 File Offset: 0x000D2C44
	public static Vector3 GetSideVector(Matrix4x4 transformMat)
	{
		return transformMat.GetColumn(0);
	}

	// Token: 0x060022BC RID: 8892 RVA: 0x000D4A60 File Offset: 0x000D2C60
	public static Vector3 GetUpVector(Matrix4x4 transformMat)
	{
		return transformMat.GetColumn(1);
	}

	// Token: 0x060022BD RID: 8893 RVA: 0x000D4A7C File Offset: 0x000D2C7C
	public static Vector3 GetForwardVector(Matrix4x4 transformMat)
	{
		return transformMat.GetColumn(2);
	}

	// Token: 0x060022BE RID: 8894 RVA: 0x000D4A98 File Offset: 0x000D2C98
	public static Vector3 GetPos(Matrix4x4 transformMat)
	{
		return transformMat.GetColumn(3);
	}

	// Token: 0x060022BF RID: 8895 RVA: 0x000D4AB4 File Offset: 0x000D2CB4
	public static void Normalize(ref Quaternion quat)
	{
		quat = Quaternion.Lerp(quat, quat, 1f);
	}

	// Token: 0x060022C0 RID: 8896 RVA: 0x000D4AD4 File Offset: 0x000D2CD4
	public static Vector3 SubXZ(Vector3 v1, Vector3 v2)
	{
		Vector3 result = v1 - v2;
		result.y = 0f;
		return result;
	}

	// Token: 0x060022C1 RID: 8897 RVA: 0x000D4AF8 File Offset: 0x000D2CF8
	public static float GetDistSqXZ(Vector3 v1, Vector3 v2)
	{
		Vector3 vector = v2 - v1;
		vector.y = 0f;
		return vector.sqrMagnitude;
	}

	// Token: 0x060022C2 RID: 8898 RVA: 0x000D4B20 File Offset: 0x000D2D20
	public static float GetDistXZ(Vector3 v1, Vector3 v2)
	{
		Vector3 vector = v2 - v1;
		vector.y = 0f;
		return vector.magnitude;
	}

	// Token: 0x060022C3 RID: 8899 RVA: 0x000D4B48 File Offset: 0x000D2D48
	public static float DotXZ(Vector3 v1, Vector3 v2)
	{
		return v1.x * v2.x + v1.z * v2.z;
	}

	// Token: 0x060022C4 RID: 8900 RVA: 0x000D4B6C File Offset: 0x000D2D6C
	public static float Square(float input)
	{
		return input * input;
	}

	// Token: 0x060022C5 RID: 8901 RVA: 0x000D4B74 File Offset: 0x000D2D74
	public static bool NormalizeXZ(ref Vector3 toNormalize)
	{
		toNormalize.y = 0f;
		toNormalize.Normalize();
		return toNormalize.sqrMagnitude > 0.25f;
	}

	// Token: 0x060022C6 RID: 8902 RVA: 0x000D4BA0 File Offset: 0x000D2DA0
	public static bool Normalize(ref Vector3 toNormalize)
	{
		toNormalize.Normalize();
		return toNormalize.sqrMagnitude > 0.25f;
	}

	// Token: 0x060022C7 RID: 8903 RVA: 0x000D4BC0 File Offset: 0x000D2DC0
	public static float WrapAngle(float angleInRadians)
	{
		return angleInRadians % 6.2831855f;
	}

	// Token: 0x060022C8 RID: 8904 RVA: 0x000D4BCC File Offset: 0x000D2DCC
	public static T FindFirstComponentUpwards<T>(Transform current) where T : Component
	{
		T t = (T)((object)null);
		while (current != null)
		{
			t = current.GetComponent<T>();
			if (t != null)
			{
				return t;
			}
			current = current.parent;
		}
		return t;
	}

	// Token: 0x060022C9 RID: 8905 RVA: 0x000D4C14 File Offset: 0x000D2E14
	public static bool FastRemove<T>(List<T> list, T element)
	{
		int num = list.IndexOf(element);
		if (num != -1)
		{
			GameUtils.FastRemove<T>(list, num);
			return true;
		}
		return false;
	}

	// Token: 0x060022CA RID: 8906 RVA: 0x000D4C3C File Offset: 0x000D2E3C
	public static void FastRemove<T>(List<T> list, int index)
	{
		if (index < list.Count)
		{
			int index2 = list.Count - 1;
			if (list.Count > 1)
			{
				T value = list[index2];
				list[index] = value;
			}
			list.RemoveAt(index2);
		}
	}

	// Token: 0x060022CB RID: 8907 RVA: 0x000D4C84 File Offset: 0x000D2E84
	public static Color HexToColor(string hex)
	{
		hex = hex.ToLower();
		byte r = byte.Parse(hex.Substring(0, 2), NumberStyles.HexNumber);
		byte g = byte.Parse(hex.Substring(2, 2), NumberStyles.HexNumber);
		byte b = byte.Parse(hex.Substring(4, 2), NumberStyles.HexNumber);
		return new Color32(r, g, b, byte.MaxValue);
	}

	// Token: 0x060022CC RID: 8908 RVA: 0x000D4CE4 File Offset: 0x000D2EE4
	public static string ColorToHex(Color32 color)
	{
		return color.r.ToString("X2") + color.g.ToString("X2") + color.b.ToString("X2");
	}

	// Token: 0x060022CD RID: 8909 RVA: 0x000D4D2C File Offset: 0x000D2F2C
	public static UnityEngine.Object InstantiateThroughObjectManager(UnityEngine.Object prefab, Vector3 position, Quaternion rotation, string key)
	{
		if (ObjectManager.instance.IsPoolable((GameObject)prefab))
		{
			return ObjectManager.instance.GetNext((GameObject)prefab, position, rotation, key);
		}
		return UnityEngine.Object.Instantiate(prefab, position, rotation);
	}

	// Token: 0x060022CE RID: 8910 RVA: 0x000D4D6C File Offset: 0x000D2F6C
	public static string ConvertToFriendlyName(string codeName)
	{
		if (codeName == string.Empty)
		{
			return string.Empty;
		}
		string str = char.ToUpper(codeName[0]) + string.Empty;
		int num = 1;
		for (int i = 1; i < codeName.Length; i++)
		{
			if (char.IsUpper(codeName[i]))
			{
				str = str + codeName.Substring(num, i - num) + " ";
				num = i;
			}
		}
		return str + codeName.Substring(num);
	}

	// Token: 0x060022CF RID: 8911 RVA: 0x000D4DFC File Offset: 0x000D2FFC
	public static void DestroyHierarchy()
	{
		UnityEngine.Object[] array = UnityEngine.Object.FindObjectsOfType(typeof(GameObject));
		foreach (GameObject obj in array)
		{
			UnityEngine.Object.Destroy(obj);
		}
	}

	// Token: 0x060022D0 RID: 8912 RVA: 0x000D4E40 File Offset: 0x000D3040
	public static float CalculateGroundHeight(Vector3 pos, int mask, float sphereCastStartingYOffset = 1f)
	{
		float result = 0f;
		RaycastHit raycastHit;
		GameUtils.CalculateGroundHeightHit(pos, mask, sphereCastStartingYOffset, out raycastHit, ref result);
		return result;
	}

	// Token: 0x060022D1 RID: 8913 RVA: 0x000D4E64 File Offset: 0x000D3064
	public static bool CalculateGroundHeightHit(Vector3 pos, int mask, float sphereCastStartYOffset, out RaycastHit hit, ref float outGroundHeight)
	{
		outGroundHeight = pos.y;
		if (Physics.SphereCast(pos + Vector3.up * sphereCastStartYOffset, 0.35f, Vector3.down, out hit, 10f, mask))
		{
			outGroundHeight = hit.point.y + 0.025f;
			return true;
		}
		if (null != AstarPath.active)
		{
			NNInfo nearest = AStarPathfindingUtils.GetNearest(pos);
			if (nearest.node != null)
			{
				pos.y = nearest.clampedPosition.y;
				if (Physics.SphereCast(pos + Vector3.up * sphereCastStartYOffset, 0.35f, Vector3.down, out hit, 10f, mask))
				{
					outGroundHeight = hit.point.y + 0.025f;
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x060022D2 RID: 8914 RVA: 0x000D4F40 File Offset: 0x000D3140
	public static void UpdateUIVisiblity(Transform parent, string name, bool visible)
	{
		Transform transform = GameUtils.SearchHierarchyForBone(parent, name, false, false);
		if (transform != null)
		{
			NGUITools.SetActive(transform.gameObject, visible);
		}
	}

	// Token: 0x060022D3 RID: 8915 RVA: 0x000D4F70 File Offset: 0x000D3170
	public static void ChangeChildrenLayers(GameObject parentObject, string layerName)
	{
		if (parentObject == null)
		{
			return;
		}
		int layer = LayerMask.NameToLayer(layerName);
		GameUtils.ChangeChildrenLayers(parentObject, layer);
	}

	// Token: 0x060022D4 RID: 8916 RVA: 0x000D4F98 File Offset: 0x000D3198
	public static void ChangeChildrenLayers(GameObject parentObject, int layer)
	{
		Transform[] componentsInChildren = parentObject.GetComponentsInChildren<Transform>(true);
		foreach (Transform transform in componentsInChildren)
		{
			transform.gameObject.layer = layer;
		}
	}

	// Token: 0x060022D5 RID: 8917 RVA: 0x000D4FD4 File Offset: 0x000D31D4
	public static void ChangeBtnSprite(UIButton btn, string keyword)
	{
		btn.normalSprite = "Button_" + keyword + "_Up";
		btn.hoverSprite = "Button_" + keyword + "_Down";
		btn.pressedSprite = "Button_" + keyword + "_Down";
		btn.GetComponentInChildren<UISprite>().spriteName = "Button_" + keyword + "_Up";
	}

	// Token: 0x060022D6 RID: 8918 RVA: 0x000D5040 File Offset: 0x000D3240
	public static void UpdateImageButtonSprite(GameObject target, string color)
	{
		target.GetComponent<UISprite>().spriteName = "Button_Square_" + color + "_Up";
		target.GetComponent<UIButton>().normalSprite = "Button_Square_" + color + "_Up";
		target.GetComponent<UIButton>().hoverSprite = "Button_Square_" + color + "_Down";
		target.GetComponent<UIButton>().pressedSprite = "Button_Square_" + color + "_Down";
	}

	// Token: 0x060022D7 RID: 8919 RVA: 0x000D50BC File Offset: 0x000D32BC
	public static bool FindEmptyNavMeshSpace(Vector3 origin, List<Vector3> positions, ref Vector3 traversablePosition)
	{
		if (null == AstarPath.active)
		{
			UnityEngine.Debug.LogWarning("GameUtils.FindEmptyNavMeshSpace() : null == AstarPath.active!");
			return false;
		}
		NNInfo nearest = AStarPathfindingUtils.GetNearest(origin);
		Vector3 vector = AStarPathfindingUtils.CalculatePointOnNavMeshOptimized(origin, 0.1f, new NNInfo?(nearest));
		if (GameUtils.IsEmptySpace(vector, 2.5f, positions))
		{
			traversablePosition = vector;
			return true;
		}
		float num = 10.4f;
		float num2 = 0f;
		for (float num3 = 2.6f; num3 < num; num3 += 2.6f)
		{
			for (int i = 0; i < 4; i++)
			{
				float f = GameUtils.WrapAngle(num2 + (float)i * 1.5707964f);
				Vector3 vector2 = vector + num3 * new Vector3(Mathf.Sin(f), 0f, Mathf.Cos(f));
				Vector3 zero = Vector3.zero;
				if (GameUtils.IsEmptySpace(vector2, 2.5f, positions) && AStarPathfindingUtils.IsVisibleOnNavMeshOptimized(ref vector, vector2, false, new NNInfo?(nearest), ref zero, null))
				{
					traversablePosition = vector2;
					return true;
				}
			}
			num2 = GameUtils.WrapAngle(0.7853982f);
		}
		return false;
	}

	// Token: 0x060022D8 RID: 8920 RVA: 0x000D51E0 File Offset: 0x000D33E0
	private static void EncapsulatePoint(Vector3 point, ref Vector3 BoundingBoxMin, ref Vector3 BoundingBoxMax)
	{
		BoundingBoxMin.x = ((point.x >= BoundingBoxMin.x) ? BoundingBoxMin.x : point.x);
		BoundingBoxMax.x = ((point.x <= BoundingBoxMax.x) ? BoundingBoxMax.x : point.x);
		BoundingBoxMin.y = ((point.y >= BoundingBoxMin.y) ? BoundingBoxMin.y : point.y);
		BoundingBoxMax.y = ((point.y <= BoundingBoxMax.y) ? BoundingBoxMax.y : point.y);
		BoundingBoxMin.z = ((point.z >= BoundingBoxMin.z) ? BoundingBoxMin.z : point.z);
		BoundingBoxMax.z = ((point.z <= BoundingBoxMax.z) ? BoundingBoxMax.z : point.z);
	}

	// Token: 0x060022D9 RID: 8921 RVA: 0x000D52EC File Offset: 0x000D34EC
	public static void SetShaderDefaults()
	{
		Vector4 v = new Vector4(1f, 1f, 1f, 0f);
		Shader.SetGlobalColor("_FogColor", v);
	}

	// Token: 0x060022DA RID: 8922 RVA: 0x000D5324 File Offset: 0x000D3524
	public static string FormatBytes(long bytes)
	{
		string[] array = new string[]
		{
			"GB",
			"MB",
			"KB",
			"Bytes"
		};
		long num = (long)Mathf.Pow(1024f, (float)(array.Length - 1));
		foreach (string arg in array)
		{
			if (bytes > num)
			{
				return string.Format("{0:##.##} {1}", decimal.Divide(bytes, num), arg);
			}
			num /= 1024L;
		}
		return "0 Bytes";
	}

	// Token: 0x060022DB RID: 8923 RVA: 0x000D53C4 File Offset: 0x000D35C4
	public static void PulseUI(GameObject toPulse, float duration = 0.5f)
	{
		foreach (object obj in toPulse.transform)
		{
			Transform transform = (Transform)obj;
			UnityEngine.Object.Destroy(transform.gameObject);
		}
		GameObject clone = UnityEngine.Object.Instantiate<GameObject>(toPulse);
		clone.transform.position = toPulse.transform.position;
		clone.transform.parent = toPulse.transform;
		UIWidget component = toPulse.GetComponent<UIWidget>();
		UIWidget component2 = clone.GetComponent<UIWidget>();
		if (component2.pivot != UIWidget.Pivot.Center && !(component2 is UILabel))
		{
			component2.rawPivot = UIWidget.Pivot.Center;
			clone.transform.localPosition = new Vector3(-component.pivotOffset.x * (float)component.width / 2f, 0f, 0f);
		}
		UILabel component3 = toPulse.GetComponent<UILabel>();
		if (component3 != null)
		{
			clone.GetComponent<UILabel>().LiteralText = component3.text;
		}
		TweenAlpha tweenAlpha = clone.AddComponent<TweenAlpha>();
		tweenAlpha.from = 1f;
		tweenAlpha.to = 0f;
		tweenAlpha.duration = duration;
		tweenAlpha.tweenGroup = 99;
		TweenScale tweenScale = clone.AddComponent<TweenScale>();
		tweenScale.from = new Vector3(1f, 1f, 1f);
		tweenScale.to = new Vector3(1.5f, 1.5f, 1.5f);
		tweenScale.duration = duration;
		tweenScale.tweenGroup = 99;
		UITweenActivator uitweenActivator = new UITweenActivator(clone, 99, true);
		uitweenActivator.PlayForward();
		uitweenActivator.onFinished += delegate()
		{
			UnityEngine.Object.Destroy(clone);
		};
	}

	// Token: 0x060022DC RID: 8924 RVA: 0x000D55D8 File Offset: 0x000D37D8
	public static void SetLayerRecursive(GameObject go, int newLayer, int[] excludeObjectsOnTheseLayers)
	{
		bool flag = false;
		if (excludeObjectsOnTheseLayers != null)
		{
			foreach (int num in excludeObjectsOnTheseLayers)
			{
				if (go.layer == num)
				{
					flag = true;
				}
			}
		}
		if (!flag)
		{
			go.layer = newLayer;
		}
		foreach (object obj in go.transform)
		{
			Transform transform = (Transform)obj;
			GameUtils.SetLayerRecursive(transform.gameObject, newLayer, excludeObjectsOnTheseLayers);
		}
	}

	// Token: 0x060022DD RID: 8925 RVA: 0x000D5694 File Offset: 0x000D3894
	public static void OpenSalesforceInWebBrowser()
	{
		if (!Hub.Instance || Hub.Instance.LoginManager == null)
		{
			return;
		}
		Hub.Instance.LoginManager.GetSupportUrl(delegate(string err, string result)
		{
			if (!string.IsNullOrEmpty(err))
			{
				UnityEngine.Debug.LogError("SettingsUIController.OpenSalesforceInWebBrowser : Error getting URL string : " + err);
			}
			else
			{
				Application.OpenURL(result);
			}
		});
	}

	// Token: 0x060022DE RID: 8926 RVA: 0x000D56EC File Offset: 0x000D38EC
	public static void OpenForumsInWebBrowser()
	{
		Application.OpenURL(GameConstants.ForumsURL);
	}

	// Token: 0x060022DF RID: 8927 RVA: 0x000D56F8 File Offset: 0x000D38F8
	public static void ShowNewTOS(object tosData)
	{
		string policyUrl = Dot.String("privacy_link", tosData, null);
		string tosUrl = Dot.String("tos_link", tosData, null);
		UIModalModel uimodalModel = new UIModalModel();
		uimodalModel.action = delegate(eModalButtons button)
		{
			Hub.Instance.GetManager<TosManager>().Accept();
		};
		uimodalModel.visualStyle = eModalVisualStyle.ToSDialog;
		uimodalModel.forceOverLoadingScreen = true;
		uimodalModel.canAutoBackstack = false;
		uimodalModel.canAutoEnstack = true;
		UIModalWindow uimodalWindow = uimodalModel.CreateAndShow();
		(uimodalWindow as UIModalToSWindow).SetURLs(policyUrl, tosUrl);
	}

	// Token: 0x060022E0 RID: 8928 RVA: 0x000D577C File Offset: 0x000D397C
	public static void RGBToHSV(Color rgb, out double h, out double s, out double l)
	{
		double num = (double)rgb.r;
		double num2 = (double)rgb.g;
		double num3 = (double)rgb.b;
		h = 0.0;
		s = 0.0;
		l = 0.0;
		double num4 = Math.Max(num, num2);
		num4 = Math.Max(num4, num3);
		double num5 = Math.Min(num, num2);
		num5 = Math.Min(num5, num3);
		l = (num5 + num4) / 2.0;
		if (l <= 0.0)
		{
			return;
		}
		double num6 = num4 - num5;
		s = num6;
		if (s > 0.0)
		{
			s /= ((l > 0.5) ? (2.0 - num4 - num5) : (num4 + num5));
			double num7 = (num4 - num) / num6;
			double num8 = (num4 - num2) / num6;
			double num9 = (num4 - num3) / num6;
			if (num == num4)
			{
				h = ((num2 != num5) ? (1.0 - num8) : (5.0 + num9));
			}
			else if (num2 == num4)
			{
				h = ((num3 != num5) ? (3.0 - num9) : (1.0 + num7));
			}
			else
			{
				h = ((num != num5) ? (5.0 - num7) : (3.0 + num8));
			}
			h /= 6.0;
			return;
		}
	}

	// Token: 0x060022E1 RID: 8929 RVA: 0x000D5908 File Offset: 0x000D3B08
	private static bool IsEmptySpace(Vector3 position, float radiusRequirement, List<Vector3> blockingPositionList)
	{
		for (int i = 0; i < blockingPositionList.Count; i++)
		{
			Vector3 v = blockingPositionList[i];
			float distSqXZ = GameUtils.GetDistSqXZ(position, v);
			if (distSqXZ < GameUtils.Square(radiusRequirement))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x060022E2 RID: 8930 RVA: 0x000D594C File Offset: 0x000D3B4C
	public static Attribute GetAttributeOfType(object[] attributes, Type type)
	{
		foreach (Attribute attribute in attributes)
		{
			if (attribute.GetType() == type)
			{
				return attribute;
			}
		}
		return null;
	}

	// Token: 0x060022E3 RID: 8931 RVA: 0x000D5988 File Offset: 0x000D3B88
	public static object GetFirstElement(object[] array)
	{
		if (array == null)
		{
			return null;
		}
		return array[0];
	}

	// Token: 0x060022E4 RID: 8932 RVA: 0x000D5998 File Offset: 0x000D3B98
	public static int SafeCastInt32<T>(T value, int defaultValue = -1)
	{
		try
		{
			return Convert.ToInt32(value);
		}
		catch
		{
		}
		return defaultValue;
	}

	// Token: 0x060022E5 RID: 8933 RVA: 0x000D59E0 File Offset: 0x000D3BE0
	public static float SafeCastFloat<T>(T value, float defaultValue = -1f)
	{
		try
		{
			return (float)Convert.ToDouble(value);
		}
		catch
		{
		}
		return defaultValue;
	}

	// Token: 0x060022E6 RID: 8934 RVA: 0x000D5A2C File Offset: 0x000D3C2C
	public static void LeaveCrittercismBreadcrumb(string breadcrumb)
	{
		UnityEngine.Debug.Log(" Crittiercism has been depricated " + breadcrumb);
	}

	// Token: 0x060022E7 RID: 8935 RVA: 0x000D5A40 File Offset: 0x000D3C40
	public static GameObject GetClosestEnemyInDirectionAndRange(Transform origin, Vector3 direction, float range)
	{
		float num = float.PositiveInfinity;
		GameObject result = null;
		List<Controller> teamMembers = TeamManager.Instance.GetTeamMembers(eTeamId.Enemy);
		for (int i = 0; i < teamMembers.Count; i++)
		{
			Vector3 to = teamMembers[i].transform.position - origin.position;
			float sqrMagnitude = to.sqrMagnitude;
			if (sqrMagnitude < range * range && Vector3.Angle(direction, to) < 20f && sqrMagnitude < num)
			{
				num = sqrMagnitude;
				result = teamMembers[i].gameObject;
			}
		}
		return result;
	}

	// Token: 0x060022E8 RID: 8936 RVA: 0x000D5AD4 File Offset: 0x000D3CD4
	public static bool CalculateScreenSizeInches(ref float screenSizeInches)
	{
		float dpi = Screen.dpi;
		if (dpi > 0f)
		{
			float num = (float)Screen.width / dpi;
			float num2 = (float)Screen.height / dpi;
			screenSizeInches = Mathf.Sqrt(num * num + num2 * num2);
			return true;
		}
		return false;
	}

	// Token: 0x060022E9 RID: 8937 RVA: 0x000D5B18 File Offset: 0x000D3D18
	public static bool HasTimeBeenReached(float time)
	{
		return UnityEngine.Time.realtimeSinceStartup >= time;
	}

	// Token: 0x060022EA RID: 8938 RVA: 0x000D5B28 File Offset: 0x000D3D28
	public static bool HasGameTimeBeenReached(float time)
	{
		return UnityEngine.Time.time >= time;
	}

	// Token: 0x060022EB RID: 8939 RVA: 0x000D5B38 File Offset: 0x000D3D38
	public static bool IsVeryCloseToZero(float value)
	{
		return Mathf.Abs(value) < 0.001f;
	}

	// Token: 0x060022EC RID: 8940 RVA: 0x000D5B54 File Offset: 0x000D3D54
	public static Quaternion RemovePitchAndRoll(Quaternion inputQuat)
	{
		Vector3 eulerAngles = inputQuat.eulerAngles;
		eulerAngles.z = 0f;
		eulerAngles.x = 0f;
		return Quaternion.Euler(eulerAngles);
	}

	// Token: 0x060022ED RID: 8941 RVA: 0x000D5B88 File Offset: 0x000D3D88
	public static Vector3 GetTopCenterInLocalSpace(Transform transform, float yPadding = 0f)
	{
		if (transform == null)
		{
			UnityEngine.Debug.LogError("GameUtils::GetTopCenterInLocalSpace called with null parent transform!");
			return Vector3.zero;
		}
		MeshFilter[] componentsInChildren = transform.GetComponentsInChildren<MeshFilter>();
		if (componentsInChildren.Length > 0)
		{
			Bounds bounds = default(Bounds);
			foreach (MeshFilter meshFilter in componentsInChildren)
			{
				bounds.Encapsulate(meshFilter.sharedMesh.bounds);
			}
			return new Vector3(bounds.center.x, bounds.max.y + yPadding, 0f);
		}
		return Vector3.zero;
	}

	// Token: 0x060022EE RID: 8942 RVA: 0x000D5C2C File Offset: 0x000D3E2C
	public static GameObject LoadChild(GameObject parent, string prefab)
	{
		GameObject gameObject = Assets.Load<GameObject>(prefab);
		if (gameObject == null)
		{
			return null;
		}
		GameObject result = NGUITools.AddChild(parent, gameObject);
		Assets.Unload(gameObject);
		return result;
	}

	// Token: 0x060022EF RID: 8943 RVA: 0x000D5C60 File Offset: 0x000D3E60
	public static void RestrictGameplayInteraction(bool preventMovement, bool preventAttack, bool preventInteraction, bool preventAbilities, bool keepCurrentDestination)
	{
		PlayerController playerController = global::PlayerManager.LocalPlayerController();
		if (playerController != null)
		{
			CharacterTargetingComponent targeting = playerController.Targeting;
			if (targeting != null)
			{
				if (!keepCurrentDestination)
				{
					targeting.SetMovementTarget(null, true, false);
				}
				targeting.SetMovementEnabled(!preventMovement);
				targeting.AttackEnabled = !preventAttack;
			}
			playerController.SetInteractEnabled(!preventInteraction);
			AbilityComponent abilityComponent = playerController.AbilityComponent;
			if (abilityComponent != null)
			{
				abilityComponent.SetAbilitiesEnabled(!preventAbilities);
				abilityComponent.RefreshUI();
			}
		}
	}

	// Token: 0x060022F0 RID: 8944 RVA: 0x000D5CEC File Offset: 0x000D3EEC
	public static void AssignPlayMakerGlobal(GameObject value, string variableName)
	{
		if (null != PlayMakerGlobals.Instance && PlayMakerGlobals.Instance.Variables != null)
		{
			FsmGameObject fsmGameObject = PlayMakerGlobals.Instance.Variables.FindFsmGameObject(variableName);
			if (fsmGameObject != null)
			{
				fsmGameObject.Value = value;
			}
		}
	}

	// Token: 0x060022F1 RID: 8945 RVA: 0x000D5D38 File Offset: 0x000D3F38
	public static List<Renderer> GetWeaponRenderersForCharacter(Controller characterController)
	{
		List<Renderer> result = new List<Renderer>();
		Transform transform = (!(null != characterController) || !(null != characterController.SkinnedRigPrefab)) ? null : characterController.SkinnedRigPrefab.transform;
		if (null != transform)
		{
			Transform weaponBoneTransform = GameUtils.SearchHierarchyForBone(transform, "h_male_rr_SH_rWeaponJ", false, false);
			GameUtils.GetWeaponRenderersForBone(weaponBoneTransform, ref result);
			weaponBoneTransform = GameUtils.SearchHierarchyForBone(transform, "h_male_rr_SH_rWeaponJ2", false, false);
			GameUtils.GetWeaponRenderersForBone(weaponBoneTransform, ref result);
		}
		return result;
	}

	// Token: 0x060022F2 RID: 8946 RVA: 0x000D5DB4 File Offset: 0x000D3FB4
	public static void GetWeaponRenderersForBone(Transform weaponBoneTransform, ref List<Renderer> refWeaponRenderers)
	{
		if (null != weaponBoneTransform)
		{
			for (int i = 0; i < weaponBoneTransform.childCount; i++)
			{
				Transform child = weaponBoneTransform.GetChild(i);
				if (null != child)
				{
					Renderer component = child.gameObject.GetComponent<Renderer>();
					if (null != component)
					{
						if (refWeaponRenderers == null)
						{
							refWeaponRenderers = new List<Renderer>();
						}
						refWeaponRenderers.Add(component);
					}
				}
			}
		}
	}

	// Token: 0x060022F3 RID: 8947 RVA: 0x000D5E28 File Offset: 0x000D4028
	public static bool RaycastAgainstGroundPlane(Ray ray, Vector3 groundPlanePos, out Vector3 hitPoint)
	{
		hitPoint = default(Vector3);
		Plane plane = new Plane(Vector3.up, groundPlanePos);
		float distance = 0f;
		if (plane.Raycast(ray, out distance))
		{
			hitPoint = ray.GetPoint(distance);
			return true;
		}
		return false;
	}

	// Token: 0x060022F4 RID: 8948 RVA: 0x000D5E78 File Offset: 0x000D4078
	public static eGender GetGender(CharacterComponent charComp)
	{
		if (null != charComp)
		{
			if (global::PlayerManager.IsLocalPlayer(charComp.gameObject))
			{
				return (CharacterManager.Instance.CurrentCharacter == null) ? eGender.Male : CharacterManager.Instance.CurrentCharacter.GeneralRecord.gender;
			}
			PlayerProxyController component = charComp.gameObject.GetComponent<PlayerProxyController>();
			if (null != component)
			{
				return component.PlayerInfo.Gender;
			}
			if (null != charComp.Model)
			{
				return charComp.Model.gender;
			}
		}
		return eGender.Male;
	}

	// Token: 0x060022F5 RID: 8949 RVA: 0x000D5F10 File Offset: 0x000D4110
	public static float Average(params float[] values)
	{
		float num = 0f;
		if (values != null && values.Length > 0)
		{
			for (int i = 0; i < values.Length; i++)
			{
				num += values[i];
			}
			num /= (float)values.Length;
		}
		return num;
	}

	// Token: 0x060022F6 RID: 8950 RVA: 0x000D5F54 File Offset: 0x000D4154
	public static bool ContainsNaNs(Vector3 vect)
	{
		return float.IsNaN(vect.x) || float.IsNaN(vect.y) || float.IsNaN(vect.z);
	}

	// Token: 0x060022F7 RID: 8951 RVA: 0x000D5F88 File Offset: 0x000D4188
	public static Vector3 SanitizeNaNs(Vector3 vect)
	{
		if (GameUtils.ContainsNaNs(vect))
		{
			return Vector3.zero;
		}
		return vect;
	}

	// Token: 0x060022F8 RID: 8952 RVA: 0x000D5F9C File Offset: 0x000D419C
	public static Quaternion SanitizeNaNs(Quaternion quaternion)
	{
		if (GameUtils.ContainsNaNs(quaternion.eulerAngles))
		{
			return Quaternion.identity;
		}
		return quaternion;
	}

	// Token: 0x060022F9 RID: 8953 RVA: 0x000D5FB8 File Offset: 0x000D41B8
	public static int StableHashString(string text)
	{
		if (text == null)
		{
			throw new NullReferenceException("Cannot hash null string");
		}
		int num = 23;
		foreach (char c in text)
		{
			num = num * 31 + (int)c;
		}
		return num;
	}

	// Token: 0x060022FA RID: 8954 RVA: 0x000D6004 File Offset: 0x000D4204
	public static GameObject LoadInstantiateAddPrefabChild(string prefabName, Transform parent)
	{
		GameObject gameObject = Assets.Load<GameObject>(prefabName);
		if (gameObject == null)
		{
			DebugSystem.LogError("Could not LoadInstantiateAddPrefabChild for: " + prefabName);
		}
		GameObject result = GameUtils.LoadInstantiateAddPrefabChild(gameObject, parent);
		Assets.Unload(prefabName);
		return result;
	}

	// Token: 0x060022FB RID: 8955 RVA: 0x000D6044 File Offset: 0x000D4244
	public static GameObject LoadInstantiateAddPrefabChild(UnityEngine.Object prefab, Transform parent)
	{
		GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(prefab);
		if (null != parent)
		{
			gameObject.transform.position = parent.position;
			gameObject.transform.rotation = parent.rotation;
			gameObject.transform.parent = parent;
		}
		return gameObject;
	}

	// Token: 0x060022FC RID: 8956 RVA: 0x000D6098 File Offset: 0x000D4298
	public static CharacterModel GetRandomFillerNPC(SocialSpaceFillerSpawnerComponent.FillerType requiredFillerType)
	{
		if (requiredFillerType == SocialSpaceFillerSpawnerComponent.FillerType.None)
		{
			DebugSystem.LogError("GameUtils.GetRandomFillerNPC() : requiredFillerType cannot be FillerType.None");
			return null;
		}
		if (null != ModelLoader.Instance && ModelLoader.Instance.FillerCharacters != null && requiredFillerType >= SocialSpaceFillerSpawnerComponent.FillerType.None && requiredFillerType < (SocialSpaceFillerSpawnerComponent.FillerType)ModelLoader.Instance.FillerCharacters.Length)
		{
			ModelLoader.Filter filter = ModelLoader.Instance.FillerCharacters[(int)requiredFillerType];
			if (filter != null)
			{
				List<int> list = filter.Get();
				if (list != null && list.Count > 0)
				{
					int index = UnityEngine.Random.Range(0, list.Count);
					return CharacterCatalog.Instance.GetModel(list[index]);
				}
			}
		}
		DebugSystem.LogWarning("GameUtils.GetRandomFillerNPC() : requiredFillerType: " + requiredFillerType + " has no models in the filter list");
		return null;
	}

	// Token: 0x060022FD RID: 8957 RVA: 0x000D6158 File Offset: 0x000D4358
	public static int GetAndroidSDKInt()
	{
		int result;
		using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("android.os.Build$VERSION"))
		{
			if (androidJavaClass != null)
			{
				result = androidJavaClass.GetStatic<int>("SDK_INT");
			}
			else
			{
				UnityEngine.Debug.LogError("No Valid Android SDK version found using 20 as a default");
				result = 20;
			}
		}
		return result;
	}

	// Token: 0x04002F07 RID: 12039
	public const float DefaultSphereCastStartingYOffset = 1f;

	// Token: 0x04002F08 RID: 12040
	public const float SpecialCaseSphereCastStartingYOffset = 5f;

	// Token: 0x04002F09 RID: 12041
	private static GameUtils.KVP _kvp;

	// Token: 0x04002F0A RID: 12042
	private static Dictionary<GameUtils.KVP, Component> _getComponentCache = new Dictionary<GameUtils.KVP, Component>();

	// Token: 0x02000438 RID: 1080
	public static class SmoothMovement
	{
		// Token: 0x06002300 RID: 8960 RVA: 0x000D6210 File Offset: 0x000D4410
		public static float CalculateMovement(float x, CameraLerp.LerpSmoothing smoothing)
		{
			float num = 1.5707964f;
			x = Mathf.Clamp01(x);
			switch (smoothing)
			{
			case CameraLerp.LerpSmoothing.slowFastSlow:
				x = (Mathf.Sin((x * 2f - 1f) * num) + 1f) * 0.5f;
				break;
			case CameraLerp.LerpSmoothing.fastSlow:
				x = Mathf.Cos((x - 1f) * num);
				break;
			}
			return x;
		}

		// Token: 0x06002301 RID: 8961 RVA: 0x000D628C File Offset: 0x000D448C
		public static float CalculateSpeed(float x, CameraLerp.LerpSmoothing smoothing)
		{
			float result = Mathf.Clamp01(x);
			switch (smoothing)
			{
			case CameraLerp.LerpSmoothing.linear:
				result = 1f;
				break;
			case CameraLerp.LerpSmoothing.slowFastSlow:
				result = 75610950f * Mathf.Cos((151221900f * x - 75610950f) / 48135428f) / 48135428f;
				break;
			case CameraLerp.LerpSmoothing.fastSlow:
				result = -(75610950f * Mathf.Sin(75610950f * (x - 1f) / 48135428f) / 48135428f);
				break;
			}
			return result;
		}

		// Token: 0x06002302 RID: 8962 RVA: 0x000D6320 File Offset: 0x000D4520
		public static float CalculateTopSpeed(CameraLerp.LerpSmoothing smoothing)
		{
			switch (smoothing)
			{
			case CameraLerp.LerpSmoothing.linear:
				return 1f;
			case CameraLerp.LerpSmoothing.slowFastSlow:
				return GameUtils.SmoothMovement.CalculateSpeed(0.5f, smoothing);
			case CameraLerp.LerpSmoothing.fastSlow:
				return GameUtils.SmoothMovement.CalculateSpeed(0f, smoothing);
			default:
				return 1f;
			}
		}
	}

	// Token: 0x02000439 RID: 1081
	private struct KVP
	{
		// Token: 0x04002F0D RID: 12045
		public GameObject Key;

		// Token: 0x04002F0E RID: 12046
		public Type Value;
	}
}
