using System;
using System.Collections.Generic;
using EB;
using EB.Replication;

// Token: 0x02000608 RID: 1544
public class RPCDictionary : EB.Replication.ISerializable
{
	// Token: 0x060031B0 RID: 12720 RVA: 0x0011C534 File Offset: 0x0011A734
	public RPCDictionary()
	{
		this._dictionary = new Dictionary<string, object>();
	}

	// Token: 0x060031B1 RID: 12721 RVA: 0x0011C548 File Offset: 0x0011A748
	public RPCDictionary(Dictionary<string, object> copy)
	{
		this._dictionary = copy;
	}

	// Token: 0x17000726 RID: 1830
	// (get) Token: 0x060031B2 RID: 12722 RVA: 0x0011C558 File Offset: 0x0011A758
	public Dictionary<string, object> UnderlyingDictionary
	{
		get
		{
			return this._dictionary;
		}
	}

	// Token: 0x17000727 RID: 1831
	public object this[string key]
	{
		get
		{
			return this._dictionary[key];
		}
		set
		{
			this._dictionary[key] = value;
		}
	}

	// Token: 0x060031B5 RID: 12725 RVA: 0x0011C580 File Offset: 0x0011A780
	public void Serialize(BitStream bs)
	{
		int num = 0;
		if (!bs.isReading)
		{
			num = this._dictionary.Count;
		}
		bs.Serialize(ref num);
		object[] array = new object[num * 2];
		if (!bs.isReading)
		{
			int num2 = 0;
			foreach (string text in this._dictionary.Keys)
			{
				array[num2] = text;
				array[num2 + 1] = this._dictionary[text];
				num2 += 2;
			}
		}
		Manager.SerializeVarAgs(bs, ref array);
		if (bs.isReading)
		{
			for (int i = 0; i < array.Length; i += 2)
			{
				this._dictionary.Add((string)array[0], array[1]);
			}
		}
	}

	// Token: 0x040039B9 RID: 14777
	private Dictionary<string, object> _dictionary;
}
