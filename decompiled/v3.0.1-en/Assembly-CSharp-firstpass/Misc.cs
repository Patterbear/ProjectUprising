using System;
using System.Collections.Generic;
using System.Threading;
using EB;
using UnityEngine;

// Token: 0x020006E3 RID: 1763
public static class Misc
{
	// Token: 0x060031D7 RID: 12759 RVA: 0x000D4FE0 File Offset: 0x000D31E0
	public static bool IsPhone()
	{
		return false;
	}

	// Token: 0x060031D8 RID: 12760 RVA: 0x000D4FE4 File Offset: 0x000D31E4
	public static bool IsTablet()
	{
		return false;
	}

	// Token: 0x060031D9 RID: 12761 RVA: 0x000D4FE8 File Offset: 0x000D31E8
	public static bool HDAtlas()
	{
		return false;
	}

	// Token: 0x060031DA RID: 12762 RVA: 0x000D4FEC File Offset: 0x000D31EC
	public static bool IsRetina()
	{
		return Screen.dpi > 300f;
	}

	// Token: 0x060031DB RID: 12763 RVA: 0x000D5000 File Offset: 0x000D3200
	public static bool IsSlow()
	{
		return false;
	}

	// Token: 0x060031DC RID: 12764 RVA: 0x000D5004 File Offset: 0x000D3204
	public static float OSVersion()
	{
		return -1f;
	}

	// Token: 0x060031DD RID: 12765 RVA: 0x000D5018 File Offset: 0x000D3218
	public static Mesh MakeQuadMesh(float xmin, float ymin, float xmax, float ymax)
	{
		return new Mesh
		{
			vertices = new Vector3[]
			{
				new Vector3(xmin, ymin, 0f),
				new Vector3(xmin, ymax, 0f),
				new Vector3(xmax, ymax, 0f),
				new Vector3(xmax, ymin, 0f)
			},
			uv = new Vector2[]
			{
				new Vector2(0f, 0f),
				new Vector2(0f, 1f),
				new Vector2(1f, 1f),
				new Vector2(1f, 0f)
			},
			triangles = new int[]
			{
				0,
				1,
				3,
				1,
				2,
				3
			}
		};
	}

	// Token: 0x060031DE RID: 12766 RVA: 0x000D5128 File Offset: 0x000D3328
	public static Mesh MakeCircleMesh(float radius, int segs)
	{
		Mesh mesh = new Mesh();
		Vector3[] array = new Vector3[segs + 1];
		Vector2[] array2 = new Vector2[segs + 1];
		int[] array3 = new int[segs * 3];
		float f = 360f / (float)segs * 0.017453292f;
		float num = Mathf.Sin(f);
		float num2 = Mathf.Cos(f);
		float num3 = 1f;
		float num4 = 0f;
		int i;
		for (i = 0; i < segs; i++)
		{
			array[i] = new Vector3(num3 * radius, num4 * radius, 0f);
			array2[i] = new Vector2(num3 * radius + 0.5f, num4 * radius + 0.5f);
			float num5 = num3 * num2 - num4 * num;
			num4 = num3 * num + num4 * num2;
			num3 = num5;
			int num6 = i * 3;
			array3[num6] = (i + 1) % segs;
			array3[num6 + 1] = i % segs;
			array3[num6 + 2] = segs;
		}
		array[i] = Vector3.zero;
		array2[i] = new Vector2(0.5f, 0.5f);
		mesh.vertices = array;
		mesh.triangles = array3;
		mesh.uv = array2;
		return mesh;
	}

	// Token: 0x060031DF RID: 12767 RVA: 0x000D5264 File Offset: 0x000D3464
	public static GameObject[] GetObjects(GameObject obj, string name)
	{
		List<GameObject> list = new List<GameObject>();
		if (obj == null)
		{
			return list.ToArray();
		}
		if (obj.name.Contains(name))
		{
			list.Add(obj);
		}
		foreach (object obj2 in obj.transform)
		{
			Transform transform = (Transform)obj2;
			foreach (GameObject item in Misc.GetObjects(transform.gameObject, name))
			{
				list.Add(item);
			}
		}
		return list.ToArray();
	}

	// Token: 0x060031E0 RID: 12768 RVA: 0x000D533C File Offset: 0x000D353C
	public static GameObject GetObject(GameObject obj, string name)
	{
		return Misc.GetObject(obj, name, false);
	}

	// Token: 0x060031E1 RID: 12769 RVA: 0x000D5348 File Offset: 0x000D3548
	public static GameObject GetObjectExactMatch(GameObject obj, string name)
	{
		return Misc.GetObject(obj, name, true);
	}

	// Token: 0x060031E2 RID: 12770 RVA: 0x000D5354 File Offset: 0x000D3554
	public static GameObject GetObject(GameObject obj, string name, bool bExactMatch)
	{
		if (obj == null)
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
		foreach (object obj2 in obj.transform)
		{
			Transform transform = (Transform)obj2;
			GameObject @object = Misc.GetObject(transform.gameObject, name, bExactMatch);
			if (@object != null)
			{
				return @object;
			}
		}
		return null;
	}

	// Token: 0x060031E3 RID: 12771 RVA: 0x000D5424 File Offset: 0x000D3624
	public static T FindOrAdd<T>(GameObject root) where T : Component
	{
		T component = root.GetComponent<T>();
		if (!component)
		{
			return root.AddComponent<T>();
		}
		return component;
	}

	// Token: 0x060031E4 RID: 12772 RVA: 0x000D5450 File Offset: 0x000D3650
	public static T FindInTreeOrAdd<T>(GameObject root) where T : Component
	{
		T componentInChildren = root.GetComponentInChildren<T>();
		if (!componentInChildren)
		{
			return root.AddComponent<T>();
		}
		return componentInChildren;
	}

	// Token: 0x060031E5 RID: 12773 RVA: 0x000D547C File Offset: 0x000D367C
	public static string GetLocaleSuffix()
	{
		switch (EB.Version.GetCountry())
		{
		case Country.Argentina:
		case Country.Bolivia:
		case Country.Chile:
		case Country.Colombia:
		case Country.CostaRica:
		case Country.DominicanRepublic:
		case Country.Ecuador:
		case Country.ElSalvador:
		case Country.Guatemala:
		case Country.Honduras:
		case Country.Mexico:
		case Country.Nicaragua:
		case Country.Panama:
		case Country.Paraguay:
		case Country.Peru:
		case Country.Uruguay:
		case Country.Venezuela:
			return "SP_LATAM";
		case Country.Brazil:
			return "BRZ";
		case Country.China:
			return "SIM_CHN";
		case Country.France:
			return "FR";
		case Country.Germany:
			return "GER";
		case Country.HongKong:
			return "HK";
		case Country.Italy:
			return "ITY";
		case Country.Japon:
			return "JAP";
		case Country.Korea:
			return "KOR";
		case Country.Portugal:
			return "POR";
		case Country.Russia:
			return "RUS";
		case Country.Spain:
			return "SP_SPAIN";
		case Country.Taiwan:
			return "TRAD_CHN";
		}
		return "ENG";
	}

	// Token: 0x060031E6 RID: 12774 RVA: 0x000D5570 File Offset: 0x000D3770
	public static void ReportHeap(string desc)
	{
		EB.Debug.Log(string.Format("{0} : Mono Heap {1} Used Heap {2} TotalAlloc {3} TotalReserv {4} TotalUnreserv {5}", new object[]
		{
			desc,
			Profiler.GetMonoHeapSize(),
			Profiler.GetMonoUsedSize(),
			Profiler.GetTotalAllocatedMemory(),
			Profiler.GetTotalReservedMemory(),
			Profiler.GetTotalUnusedReservedMemory()
		}), new object[0]);
		if (Misc.DebugSettings.CollectOnReport)
		{
			GC.Collect();
		}
	}

	// Token: 0x060031E7 RID: 12775 RVA: 0x000D55EC File Offset: 0x000D37EC
	public static void ReportTotalUsedMono(string desc, bool collect = false)
	{
		collect = (collect || Misc.DebugSettings.CollectOnReport);
		EB.Debug.Log(string.Format("{0} : TotalUsedMono {1} Collect {2}", desc, GC.GetTotalMemory(collect), collect), new object[0]);
	}

	// Token: 0x04001FA4 RID: 8100
	public static Thread MAIN_THREAD;

	// Token: 0x020006E4 RID: 1764
	public static class DebugSettings
	{
		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x060031E8 RID: 12776 RVA: 0x000D5628 File Offset: 0x000D3828
		// (set) Token: 0x060031E9 RID: 12777 RVA: 0x000D5630 File Offset: 0x000D3830
		public static bool ClearOnDisconnect { get; set; }

		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x060031EA RID: 12778 RVA: 0x000D5638 File Offset: 0x000D3838
		// (set) Token: 0x060031EB RID: 12779 RVA: 0x000D5640 File Offset: 0x000D3840
		public static bool No3DFECharacters { get; set; }

		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x060031EC RID: 12780 RVA: 0x000D5648 File Offset: 0x000D3848
		// (set) Token: 0x060031ED RID: 12781 RVA: 0x000D5650 File Offset: 0x000D3850
		public static bool CleanDataOnDisconnect { get; set; }

		// Token: 0x170007E9 RID: 2025
		// (get) Token: 0x060031EE RID: 12782 RVA: 0x000D5658 File Offset: 0x000D3858
		// (set) Token: 0x060031EF RID: 12783 RVA: 0x000D5660 File Offset: 0x000D3860
		public static bool CollectOnReport { get; set; }

		// Token: 0x170007EA RID: 2026
		// (get) Token: 0x060031F0 RID: 12784 RVA: 0x000D5668 File Offset: 0x000D3868
		// (set) Token: 0x060031F1 RID: 12785 RVA: 0x000D5670 File Offset: 0x000D3870
		public static bool LoadEmptyStage { get; set; }

		// Token: 0x170007EB RID: 2027
		// (get) Token: 0x060031F2 RID: 12786 RVA: 0x000D5678 File Offset: 0x000D3878
		// (set) Token: 0x060031F3 RID: 12787 RVA: 0x000D5680 File Offset: 0x000D3880
		public static bool IgnoreAudioRequests { get; set; }

		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x060031F4 RID: 12788 RVA: 0x000D5688 File Offset: 0x000D3888
		// (set) Token: 0x060031F5 RID: 12789 RVA: 0x000D5690 File Offset: 0x000D3890
		public static bool StopOnStageLoad { get; set; }

		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x060031F6 RID: 12790 RVA: 0x000D5698 File Offset: 0x000D3898
		// (set) Token: 0x060031F7 RID: 12791 RVA: 0x000D56A0 File Offset: 0x000D38A0
		public static bool StopOnPlayerLoad { get; set; }

		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x060031F8 RID: 12792 RVA: 0x000D56A8 File Offset: 0x000D38A8
		// (set) Token: 0x060031F9 RID: 12793 RVA: 0x000D56B0 File Offset: 0x000D38B0
		public static bool StopOnMisc1 { get; set; }

		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x060031FA RID: 12794 RVA: 0x000D56B8 File Offset: 0x000D38B8
		// (set) Token: 0x060031FB RID: 12795 RVA: 0x000D56C0 File Offset: 0x000D38C0
		public static bool ShowHeapGUI { get; set; }

		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x060031FC RID: 12796 RVA: 0x000D56C8 File Offset: 0x000D38C8
		// (set) Token: 0x060031FD RID: 12797 RVA: 0x000D56D0 File Offset: 0x000D38D0
		public static bool NoBuildNGUIGeom { get; set; }
	}
}
