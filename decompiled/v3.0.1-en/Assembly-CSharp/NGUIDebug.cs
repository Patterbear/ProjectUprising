using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200013A RID: 314
[AddComponentMenu("NGUI/Internal/Debug")]
public class NGUIDebug : MonoBehaviour
{
	// Token: 0x17000127 RID: 295
	// (get) Token: 0x06000AC5 RID: 2757 RVA: 0x0005E740 File Offset: 0x0005C940
	// (set) Token: 0x06000AC6 RID: 2758 RVA: 0x0005E748 File Offset: 0x0005C948
	public static bool debugRaycast
	{
		get
		{
			return NGUIDebug.mRayDebug;
		}
		set
		{
			if (Application.isPlaying)
			{
				NGUIDebug.mRayDebug = value;
				if (value)
				{
					NGUIDebug.CreateInstance();
				}
			}
		}
	}

	// Token: 0x06000AC7 RID: 2759 RVA: 0x0005E768 File Offset: 0x0005C968
	public static void CreateInstance()
	{
		if (NGUIDebug.mInstance == null)
		{
			GameObject gameObject = new GameObject("_NGUI Debug");
			NGUIDebug.mInstance = gameObject.AddComponent<NGUIDebug>();
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
		}
	}

	// Token: 0x06000AC8 RID: 2760 RVA: 0x0005E7A4 File Offset: 0x0005C9A4
	private static void LogString(string text)
	{
		if (Application.isPlaying)
		{
			if (NGUIDebug.mLines.Count > 20)
			{
				NGUIDebug.mLines.RemoveAt(0);
			}
			NGUIDebug.mLines.Add(text);
			NGUIDebug.CreateInstance();
		}
		else
		{
			Debug.Log(text);
		}
	}

	// Token: 0x06000AC9 RID: 2761 RVA: 0x0005E7F4 File Offset: 0x0005C9F4
	public static void Log(params object[] objs)
	{
		string text = string.Empty;
		for (int i = 0; i < objs.Length; i++)
		{
			if (i == 0)
			{
				text += objs[i].ToString();
			}
			else
			{
				text = text + ", " + objs[i].ToString();
			}
		}
		NGUIDebug.LogString(text);
	}

	// Token: 0x06000ACA RID: 2762 RVA: 0x0005E850 File Offset: 0x0005CA50
	public static void Clear()
	{
		NGUIDebug.mLines.Clear();
	}

	// Token: 0x06000ACB RID: 2763 RVA: 0x0005E85C File Offset: 0x0005CA5C
	public static void DrawBounds(Bounds b)
	{
		Vector3 center = b.center;
		Vector3 vector = b.center - b.extents;
		Vector3 vector2 = b.center + b.extents;
		Debug.DrawLine(new Vector3(vector.x, vector.y, center.z), new Vector3(vector2.x, vector.y, center.z), Color.red);
		Debug.DrawLine(new Vector3(vector.x, vector.y, center.z), new Vector3(vector.x, vector2.y, center.z), Color.red);
		Debug.DrawLine(new Vector3(vector2.x, vector.y, center.z), new Vector3(vector2.x, vector2.y, center.z), Color.red);
		Debug.DrawLine(new Vector3(vector.x, vector2.y, center.z), new Vector3(vector2.x, vector2.y, center.z), Color.red);
	}

	// Token: 0x06000ACC RID: 2764 RVA: 0x0005E994 File Offset: 0x0005CB94
	private void OnGUI()
	{
		if (NGUIDebug.mLines.Count == 0)
		{
			if (NGUIDebug.mRayDebug && UICamera.hoveredObject != null && Application.isPlaying)
			{
				GUILayout.Label("Last Hit: " + NGUITools.GetHierarchy(UICamera.hoveredObject).Replace("\"", string.Empty), new GUILayoutOption[0]);
			}
		}
		else
		{
			int i = 0;
			int count = NGUIDebug.mLines.Count;
			while (i < count)
			{
				GUILayout.Label(NGUIDebug.mLines[i], new GUILayoutOption[0]);
				i++;
			}
		}
	}

	// Token: 0x040008D9 RID: 2265
	private static bool mRayDebug = false;

	// Token: 0x040008DA RID: 2266
	private static List<string> mLines = new List<string>();

	// Token: 0x040008DB RID: 2267
	private static NGUIDebug mInstance = null;
}
