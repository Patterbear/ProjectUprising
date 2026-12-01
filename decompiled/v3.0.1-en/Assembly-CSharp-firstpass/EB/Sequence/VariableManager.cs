using System;
using System.Collections;
using EB.Sequence.Runtime;
using UnityEngine;

namespace EB.Sequence
{
	// Token: 0x02000429 RID: 1065
	public class VariableManager : MonoBehaviour
	{
		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06001A55 RID: 6741 RVA: 0x00071348 File Offset: 0x0006F548
		// (set) Token: 0x06001A56 RID: 6742 RVA: 0x00071350 File Offset: 0x0006F550
		public static VariableManager Instance { get; private set; }

		// Token: 0x06001A57 RID: 6743 RVA: 0x00071358 File Offset: 0x0006F558
		public void AddNode(Node node, string name)
		{
			ArrayList arrayList = (ArrayList)this._listeners[name];
			if (arrayList == null)
			{
				arrayList = new ArrayList();
				this._listeners[name] = arrayList;
			}
			arrayList.Remove(node);
			arrayList.Add(node);
		}

		// Token: 0x06001A58 RID: 6744 RVA: 0x000713A0 File Offset: 0x0006F5A0
		public void RmvNode(Node node, string name)
		{
			ArrayList arrayList = (ArrayList)this._listeners[name];
			if (arrayList != null)
			{
				arrayList.Remove(node);
			}
		}

		// Token: 0x06001A59 RID: 6745 RVA: 0x000713CC File Offset: 0x0006F5CC
		public void Awake()
		{
			VariableManager.Instance = this;
		}

		// Token: 0x06001A5A RID: 6746 RVA: 0x000713D4 File Offset: 0x0006F5D4
		public double GetNumber(string name, double defaultV)
		{
			object variable = this.GetVariable(name);
			double result;
			if (variable != null && double.TryParse(variable.ToString(), out result))
			{
				return result;
			}
			this.SetVariable(name, defaultV);
			return defaultV;
		}

		// Token: 0x06001A5B RID: 6747 RVA: 0x00071414 File Offset: 0x0006F614
		public string GetString(string name, string defaultV)
		{
			object variable = this.GetVariable(name);
			if (variable != null)
			{
				return variable.ToString();
			}
			this.SetVariable(name, defaultV);
			return defaultV;
		}

		// Token: 0x06001A5C RID: 6748 RVA: 0x00071440 File Offset: 0x0006F640
		public virtual object GetVariable(string name)
		{
			return this._values[name];
		}

		// Token: 0x06001A5D RID: 6749 RVA: 0x00071450 File Offset: 0x0006F650
		public void RemoveVariable(string name)
		{
			this._values.Remove(name);
		}

		// Token: 0x06001A5E RID: 6750 RVA: 0x00071460 File Offset: 0x0006F660
		public void SetVariable(string name, object value)
		{
			this._values[name] = value;
			ArrayList arrayList = (ArrayList)this._listeners[name];
			if (arrayList != null)
			{
				foreach (object obj in arrayList)
				{
					Node node = (Node)obj;
					node.GlobalValueChanged();
				}
			}
		}

		// Token: 0x06001A5F RID: 6751 RVA: 0x000714F0 File Offset: 0x0006F6F0
		public void Save(Hashtable data)
		{
			foreach (object obj in this._values)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				data[dictionaryEntry.Key] = dictionaryEntry.Value;
			}
		}

		// Token: 0x06001A60 RID: 6752 RVA: 0x0007156C File Offset: 0x0006F76C
		public void Load(Hashtable data)
		{
			this._values = new Hashtable(data);
		}

		// Token: 0x040011AB RID: 4523
		private Hashtable _values = new Hashtable();

		// Token: 0x040011AC RID: 4524
		private Hashtable _listeners = new Hashtable();
	}
}
