using System;
using System.Collections.Generic;

// Token: 0x020008E1 RID: 2273
public class SpiritSet
{
	// Token: 0x060043EF RID: 17391 RVA: 0x00163C74 File Offset: 0x00161E74
	public SpiritSet(int numSpiritSlots)
	{
		this._spirits = new SpiritInstance[numSpiritSlots];
	}

	// Token: 0x060043F0 RID: 17392 RVA: 0x00163C88 File Offset: 0x00161E88
	public SpiritSet(SpiritSet rhs)
	{
		this._spirits = (rhs._spirits.Clone() as SpiritInstance[]);
	}

	// Token: 0x17000AE9 RID: 2793
	// (get) Token: 0x060043F1 RID: 17393 RVA: 0x00163CA8 File Offset: 0x00161EA8
	public int Cost
	{
		get
		{
			int num = 0;
			foreach (SpiritInstance spiritInstance in this._spirits)
			{
				if (spiritInstance != null)
				{
					num += spiritInstance.Model.cost;
				}
			}
			return num;
		}
	}

	// Token: 0x17000AEA RID: 2794
	public SpiritInstance this[int i]
	{
		get
		{
			return this.GetSpirit(i);
		}
		set
		{
			this.SetSpirit(i, value);
		}
	}

	// Token: 0x060043F4 RID: 17396 RVA: 0x00163D04 File Offset: 0x00161F04
	public SpiritInstance GetSpirit(int slotIndex)
	{
		return this._spirits[slotIndex];
	}

	// Token: 0x060043F5 RID: 17397 RVA: 0x00163D10 File Offset: 0x00161F10
	public void SetSpirit(int slotIndex, SpiritInstance spirit)
	{
		this._spirits[slotIndex] = spirit;
	}

	// Token: 0x060043F6 RID: 17398 RVA: 0x00163D1C File Offset: 0x00161F1C
	public IEnumerator<SpiritInstance> GetEnumerator()
	{
		for (int i = 0; i < this._spirits.Length; i++)
		{
			yield return this._spirits[i];
		}
		yield break;
	}

	// Token: 0x060043F7 RID: 17399 RVA: 0x00163D38 File Offset: 0x00161F38
	public List<SpiritInstance> GetSpiritList()
	{
		List<SpiritInstance> list = new List<SpiritInstance>();
		foreach (SpiritInstance spiritInstance in this._spirits)
		{
			if (spiritInstance != null)
			{
				list.Add(spiritInstance);
			}
		}
		return list;
	}

	// Token: 0x060043F8 RID: 17400 RVA: 0x00163D78 File Offset: 0x00161F78
	public void Each(Action<int, SpiritInstance> action)
	{
		for (int i = 0; i < this._spirits.Length; i++)
		{
			action(i, this._spirits[i]);
		}
	}

	// Token: 0x060043F9 RID: 17401 RVA: 0x00163DB0 File Offset: 0x00161FB0
	public SpiritInstance Remove(SpiritInstance spirit)
	{
		for (int i = 0; i < this._spirits.Length; i++)
		{
			if (this._spirits[i] != null && this._spirits[i].IsEqual(spirit))
			{
				SpiritInstance result = this._spirits[i];
				this._spirits[i] = null;
				return result;
			}
		}
		return null;
	}

	// Token: 0x060043FA RID: 17402 RVA: 0x00163E0C File Offset: 0x0016200C
	public void RemoveFirstSpirit()
	{
		for (int i = 0; i < this._spirits.Length; i++)
		{
			if (this._spirits[i] != null)
			{
				this.Remove(this._spirits[i]);
				return;
			}
		}
	}

	// Token: 0x04004A20 RID: 18976
	private SpiritInstance[] _spirits;
}
