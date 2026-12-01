using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000456 RID: 1110
public class IndexedZoneComponent : MonoBehaviour
{
	// Token: 0x17000506 RID: 1286
	// (get) Token: 0x060023A3 RID: 9123 RVA: 0x000D87AC File Offset: 0x000D69AC
	// (set) Token: 0x060023A4 RID: 9124 RVA: 0x000D87B4 File Offset: 0x000D69B4
	public int Index
	{
		get
		{
			return this._index;
		}
		set
		{
			this._index = value;
		}
	}

	// Token: 0x060023A5 RID: 9125 RVA: 0x000D87C0 File Offset: 0x000D69C0
	public static Dictionary<int, GameObject> FindIndexedComponents(Transform root)
	{
		Dictionary<int, GameObject> dictionary = new Dictionary<int, GameObject>();
		Queue<Transform> queue = new Queue<Transform>(16);
		queue.Enqueue(root);
		while (queue.Count > 0)
		{
			Transform transform = queue.Dequeue();
			IndexedZoneComponent component = transform.GetComponent<IndexedZoneComponent>();
			if (component != null)
			{
				dictionary.Add(component.Index, component.gameObject);
			}
			int childCount = transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				queue.Enqueue(transform.GetChild(i));
			}
		}
		return dictionary;
	}

	// Token: 0x04002FCA RID: 12234
	[SerializeField]
	private int _index;
}
