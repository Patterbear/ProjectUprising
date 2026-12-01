using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x0200099C RID: 2460
public class SimpleGuildPaginatedDataSource<T> : IGuildPaginatedDataSource
{
	// Token: 0x06004A77 RID: 19063 RVA: 0x0017FE10 File Offset: 0x0017E010
	public SimpleGuildPaginatedDataSource(string prefabName, List<T> data)
	{
		this._data = new List<object>(data.Cast<object>());
		this._prefabName = prefabName;
	}

	// Token: 0x140000C8 RID: 200
	// (add) Token: 0x06004A78 RID: 19064 RVA: 0x0017FE30 File Offset: 0x0017E030
	// (remove) Token: 0x06004A79 RID: 19065 RVA: 0x0017FE4C File Offset: 0x0017E04C
	public event Action onDataSourceChanged;

	// Token: 0x17000C47 RID: 3143
	// (get) Token: 0x06004A7A RID: 19066 RVA: 0x0017FE68 File Offset: 0x0017E068
	public int Count
	{
		get
		{
			return this._data.Count;
		}
	}

	// Token: 0x17000C48 RID: 3144
	// (get) Token: 0x06004A7B RID: 19067 RVA: 0x0017FE78 File Offset: 0x0017E078
	public string PrefabName
	{
		get
		{
			return this._prefabName;
		}
	}

	// Token: 0x06004A7C RID: 19068 RVA: 0x0017FE80 File Offset: 0x0017E080
	public void GetEntries(int start, int count, Action<List<object>> callback)
	{
		start = Mathf.Max(start, 0);
		count = Mathf.Min(count, this._data.Count - start);
		callback(this._data.GetRange(start, Mathf.Min(count, this._data.Count)));
	}

	// Token: 0x06004A7D RID: 19069 RVA: 0x0017FED0 File Offset: 0x0017E0D0
	public void UpdateData(List<T> data)
	{
		this._data = new List<object>(data.Cast<object>());
		if (this.onDataSourceChanged != null)
		{
			this.onDataSourceChanged();
		}
	}

	// Token: 0x06004A7E RID: 19070 RVA: 0x0017FEFC File Offset: 0x0017E0FC
	public void AddData(T element)
	{
		this._data.Add(element);
		if (this.onDataSourceChanged != null)
		{
			this.onDataSourceChanged();
		}
	}

	// Token: 0x06004A7F RID: 19071 RVA: 0x0017FF28 File Offset: 0x0017E128
	public void InsertData(T element, int index)
	{
		this._data.Insert(index, element);
		if (this.onDataSourceChanged != null)
		{
			this.onDataSourceChanged();
		}
	}

	// Token: 0x04004F83 RID: 20355
	private List<object> _data;

	// Token: 0x04004F84 RID: 20356
	private string _prefabName;
}
