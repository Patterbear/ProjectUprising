using System;
using System.Collections.Generic;

// Token: 0x0200043B RID: 1083
public class GenericObjectPool<T>
{
	// Token: 0x06002309 RID: 8969 RVA: 0x000D6584 File Offset: 0x000D4784
	public T GetNext()
	{
		if (this._freeObjects.Count == 0)
		{
			this.Register(1);
		}
		T result = this._freeObjects[0];
		this._freeObjects.RemoveAt(0);
		return result;
	}

	// Token: 0x0600230A RID: 8970 RVA: 0x000D65C4 File Offset: 0x000D47C4
	public void PutBack(T instance)
	{
		this._freeObjects.Add(instance);
	}

	// Token: 0x0600230B RID: 8971 RVA: 0x000D65D4 File Offset: 0x000D47D4
	public void Register(int amount = 1)
	{
		if (amount <= 0)
		{
			return;
		}
		for (int i = 0; i < amount; i++)
		{
			this._freeObjects.Add((T)((object)typeof(T).GetConstructor(Type.EmptyTypes).Invoke(null)));
		}
	}

	// Token: 0x04002F1F RID: 12063
	private List<T> _freeObjects = new List<T>();
}
