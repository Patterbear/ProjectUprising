using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x020004DA RID: 1242
public class OrderedHashtable : Hashtable
{
	// Token: 0x060028C7 RID: 10439 RVA: 0x000F0ADC File Offset: 0x000EECDC
	public OrderedHashtable()
	{
	}

	// Token: 0x060028C8 RID: 10440 RVA: 0x000F0AE4 File Offset: 0x000EECE4
	public OrderedHashtable(Hashtable table)
	{
		if (table == null)
		{
			return;
		}
		foreach (object obj in table)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
			this.Add(dictionaryEntry.Key, dictionaryEntry.Value);
		}
	}

	// Token: 0x060028C9 RID: 10441 RVA: 0x000F0B68 File Offset: 0x000EED68
	public OrderedHashtable(string data)
	{
		if (string.IsNullOrEmpty(data))
		{
			return;
		}
		Hashtable hashtable = (Hashtable)JSON.Parse(data);
		foreach (object obj in hashtable)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
			this.Add(dictionaryEntry.Key, dictionaryEntry.Value);
		}
	}

	// Token: 0x060028CA RID: 10442 RVA: 0x000F0C00 File Offset: 0x000EEE00
	public override IDictionaryEnumerator GetEnumerator()
	{
		return new OrderedHashtable.OrderedHashtableEnumerator(this);
	}

	// Token: 0x020004DB RID: 1243
	public class OrderedHashtableEnumerator : IEnumerator, IDictionaryEnumerator
	{
		// Token: 0x060028CB RID: 10443 RVA: 0x000F0C08 File Offset: 0x000EEE08
		public OrderedHashtableEnumerator(OrderedHashtable table)
		{
			this.items = new DictionaryEntry[table.Count];
			int num = 0;
			foreach (object key in table.Keys)
			{
				this.items[num] = new DictionaryEntry(key, table[key]);
				num++;
			}
			Array.Sort<DictionaryEntry>(this.items, delegate(DictionaryEntry a, DictionaryEntry b)
			{
				int result = 0;
				try
				{
					result = (a.Key as IComparable).CompareTo(b.Key as IComparable);
				}
				catch (Exception message)
				{
					UnityEngine.Debug.LogWarning(message);
				}
				return result;
			});
		}

		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x060028CC RID: 10444 RVA: 0x000F0CD8 File Offset: 0x000EEED8
		public object Current
		{
			get
			{
				this.ValidateIndex();
				return this.items[this.index];
			}
		}

		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x060028CD RID: 10445 RVA: 0x000F0CFC File Offset: 0x000EEEFC
		public DictionaryEntry Entry
		{
			get
			{
				return (DictionaryEntry)this.Current;
			}
		}

		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x060028CE RID: 10446 RVA: 0x000F0D0C File Offset: 0x000EEF0C
		public object Key
		{
			get
			{
				this.ValidateIndex();
				return this.items[this.index].Key;
			}
		}

		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x060028CF RID: 10447 RVA: 0x000F0D2C File Offset: 0x000EEF2C
		public object Value
		{
			get
			{
				this.ValidateIndex();
				return this.items[this.index].Value;
			}
		}

		// Token: 0x060028D0 RID: 10448 RVA: 0x000F0D4C File Offset: 0x000EEF4C
		public bool MoveNext()
		{
			if (this.index < this.items.Length - 1)
			{
				this.index++;
				return true;
			}
			return false;
		}

		// Token: 0x060028D1 RID: 10449 RVA: 0x000F0D80 File Offset: 0x000EEF80
		private void ValidateIndex()
		{
			if (this.index < 0 || this.index >= this.items.Length)
			{
				throw new InvalidOperationException("Enumerator is before or after the collection.");
			}
		}

		// Token: 0x060028D2 RID: 10450 RVA: 0x000F0DB8 File Offset: 0x000EEFB8
		public void Reset()
		{
			this.index = -1;
		}

		// Token: 0x040032A4 RID: 12964
		private DictionaryEntry[] items;

		// Token: 0x040032A5 RID: 12965
		private int index = -1;
	}
}
