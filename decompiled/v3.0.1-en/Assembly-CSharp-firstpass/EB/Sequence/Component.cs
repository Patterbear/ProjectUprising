using System;
using System.Collections.Generic;
using System.Reflection;
using EB.Sequence.Runtime;
using EB.Sequence.Serialization;
using UnityEngine;

namespace EB.Sequence
{
	// Token: 0x02000427 RID: 1063
	public class Component : MonoBehaviour
	{
		// Token: 0x06001A3B RID: 6715 RVA: 0x000707F0 File Offset: 0x0006E9F0
		public EB.Sequence.Serialization.Node FindById(int id)
		{
			foreach (EB.Sequence.Serialization.Node node in this.Nodes)
			{
				if (node.id == id)
				{
					return node;
				}
			}
			return null;
		}

		// Token: 0x06001A3C RID: 6716 RVA: 0x00070868 File Offset: 0x0006EA68
		public void Clear()
		{
			this.Nodes.Clear();
			this.Links.Clear();
			this.NextId = 1;
		}

		// Token: 0x06001A3D RID: 6717 RVA: 0x00070888 File Offset: 0x0006EA88
		public EB.Sequence.Serialization.Node AddNode(Type type, bool addToNodes = true)
		{
			EB.Sequence.Serialization.Node node = Utils.CreateSerializationNode(type, this.NextId++);
			if (addToNodes)
			{
				this.Nodes.Add(node);
			}
			return node;
		}

		// Token: 0x06001A3E RID: 6718 RVA: 0x000708C0 File Offset: 0x0006EAC0
		public EB.Sequence.Serialization.Node AddNode(EB.Sequence.Serialization.Node node)
		{
			node.id = this.NextId++;
			this.Nodes.Add(node);
			return node;
		}

		// Token: 0x06001A3F RID: 6719 RVA: 0x000708F4 File Offset: 0x0006EAF4
		public void RemoveNode(int nodeId)
		{
			EB.Sequence.Serialization.Node node = this.FindById(nodeId);
			if (node != null)
			{
				this.Nodes.Remove(node);
				this.Links.RemoveAll(new Predicate<Link>(new Component.LinkFinder(nodeId).Find));
			}
		}

		// Token: 0x06001A40 RID: 6720 RVA: 0x0007093C File Offset: 0x0006EB3C
		public void OnDestroy()
		{
			this.EndSequence();
		}

		// Token: 0x06001A41 RID: 6721 RVA: 0x00070944 File Offset: 0x0006EB44
		public Link AddLink(EB.Sequence.Serialization.Node outNode, string outName, EB.Sequence.Serialization.Node inNode, string inName)
		{
			if (Utils.ValidateLink(outNode, outName, inNode, inName) == Utils.ValidateLinkResult.Ok)
			{
				return this.AddLink(outNode.id, outName, inNode.id, inName);
			}
			return null;
		}

		// Token: 0x06001A42 RID: 6722 RVA: 0x00070978 File Offset: 0x0006EB78
		private Link AddLink(int outId, string outName, int inId, string inName)
		{
			if (this.FindLink(outId, outName, inId, inName) != null)
			{
				return null;
			}
			Link link = new Link();
			link.outId = outId;
			link.outName = outName;
			link.inId = inId;
			link.inName = inName;
			this.Links.Add(link);
			return link;
		}

		// Token: 0x06001A43 RID: 6723 RVA: 0x000709C8 File Offset: 0x0006EBC8
		public Link FindLink(int outId, string outName, int inId, string inName)
		{
			foreach (Link link in this.Links)
			{
				if (link.outId == outId && link.inId == inId && link.outName == outName && link.inName == inName)
				{
					return link;
				}
			}
			return null;
		}

		// Token: 0x06001A44 RID: 6724 RVA: 0x00070A6C File Offset: 0x0006EC6C
		public void RmvLink(Link link)
		{
			this.Links.Remove(link);
		}

		// Token: 0x06001A45 RID: 6725 RVA: 0x00070A7C File Offset: 0x0006EC7C
		private static string GoName(GameObject go)
		{
			return (!(go != null)) ? "null" : go.name;
		}

		// Token: 0x06001A46 RID: 6726 RVA: 0x00070A9C File Offset: 0x0006EC9C
		public static void Activate(GameObject instigator, object target, Type eventType)
		{
			EB.Sequence.Runtime.Event.Activate(instigator, target, eventType);
		}

		// Token: 0x06001A47 RID: 6727 RVA: 0x00070AA8 File Offset: 0x0006ECA8
		public void AddToUpdate(Operation node)
		{
			if (!this._activeOperations.Contains(node))
			{
				this._activeOperations.Add(node);
			}
		}

		// Token: 0x06001A48 RID: 6728 RVA: 0x00070AC8 File Offset: 0x0006ECC8
		public void VariableChanged(Variable variable)
		{
			foreach (Link link in this.Links)
			{
				if (link.outId == variable.Id)
				{
					EB.Sequence.Runtime.Node node = this.GetNode(link.inId);
					if (node != null)
					{
						node.OnInputChanged();
					}
				}
			}
		}

		// Token: 0x06001A49 RID: 6729 RVA: 0x00070B54 File Offset: 0x0006ED54
		public EB.Sequence.Runtime.Node GetNode(int id)
		{
			EB.Sequence.Runtime.Node result;
			if (this._allNodes.TryGetValue(id, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x06001A4A RID: 6730 RVA: 0x00070B78 File Offset: 0x0006ED78
		protected void Update()
		{
			if (this._activeOperations.Count > 0)
			{
				for (int i = 0; i < this._activeOperations.Count; i++)
				{
					Operation operation = this._activeOperations[i];
					if (!operation.Update())
					{
						this._removeList.Add(operation);
					}
				}
				if (this._removeList.Count > 0)
				{
					foreach (Operation operation2 in this._removeList)
					{
						operation2.IsActive = false;
						this._activeOperations.Remove(operation2);
					}
					this._removeList.Clear();
				}
			}
			if (this._kill)
			{
				this.EndSequence();
				this.DestroyMe();
			}
		}

		// Token: 0x06001A4B RID: 6731 RVA: 0x00070C78 File Offset: 0x0006EE78
		protected virtual void DestroyMe()
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}

		// Token: 0x06001A4C RID: 6732 RVA: 0x00070C88 File Offset: 0x0006EE88
		public void KillSequence()
		{
			if (!this._kill)
			{
				this._kill = true;
				Component.Activate(base.gameObject, base.gameObject, typeof(SequenceEvent_SequenceKilled));
			}
		}

		// Token: 0x06001A4D RID: 6733 RVA: 0x00070CC4 File Offset: 0x0006EEC4
		protected void AllocateNodes()
		{
			if (this._allNodes.Count > 0)
			{
				return;
			}
			foreach (EB.Sequence.Serialization.Node node in this.Nodes)
			{
				this._allNodes[node.id] = Utils.CreateRuntimeNode(node, this);
			}
			Component._numNodes += this._allNodes.Count;
		}

		// Token: 0x06001A4E RID: 6734 RVA: 0x00070D64 File Offset: 0x0006EF64
		public virtual void StartSequence()
		{
			if (this._dontDestroyOnLoad)
			{
				UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			}
			this.AllocateNodes();
			this.LinkNodes();
			this.ActivateVariables();
			Component.Activate(base.gameObject, base.gameObject, typeof(SequenceEvent_SequenceStarted));
		}

		// Token: 0x06001A4F RID: 6735 RVA: 0x00070DB4 File Offset: 0x0006EFB4
		protected void ActivateVariables()
		{
			foreach (EB.Sequence.Runtime.Node node in this._allNodes.Values)
			{
				if (node is Variable)
				{
					this.VariableChanged((Variable)node);
				}
			}
		}

		// Token: 0x06001A50 RID: 6736 RVA: 0x00070E30 File Offset: 0x0006F030
		protected void LinkNodes()
		{
			foreach (Link link in this.Links)
			{
				EB.Sequence.Runtime.Node node = this.GetNode(link.inId);
				EB.Sequence.Runtime.Node node2 = this.GetNode(link.outId);
				if (node == null)
				{
					Debug.LogError(string.Concat(new object[]
					{
						"Invalid Link: inNode is null ",
						link.inId,
						" ",
						base.name
					}), new object[0]);
				}
				else if (node2 == null)
				{
					Debug.LogError(string.Concat(new object[]
					{
						"Invalid Link: outNode is null ",
						link.outId,
						" ",
						base.name
					}), new object[0]);
				}
				else
				{
					LinkFieldInfo linkFieldInfo = Utils.ParseField(link.inName);
					LinkFieldInfo linkFieldInfo2 = Utils.ParseField(link.outName);
					if (node2 is Variable && (link.outName == "Value" || link.outName == string.Empty))
					{
						FieldInfo field = node.GetType().GetField(linkFieldInfo.field);
						if (field != null)
						{
							if (field.FieldType.IsArray)
							{
								List<Variable> list = new List<Variable>();
								Variable[] array = (Variable[])field.GetValue(node);
								if (array != null)
								{
									foreach (Variable item in array)
									{
										list.Add(item);
									}
								}
								if (linkFieldInfo.index == -1)
								{
									list.Add((Variable)node2);
								}
								else
								{
									while (list.Count <= linkFieldInfo.index)
									{
										list.Add(Variable.Null);
									}
									list[linkFieldInfo.index] = (Variable)node2;
								}
								field.SetValue(node, list.ToArray());
							}
							else
							{
								field.SetValue(node, node2);
							}
						}
						else
						{
							Debug.LogWarning("Failed to find variable link: " + link.inName, new object[0]);
						}
					}
					else
					{
						FieldInfo field2 = node2.GetType().GetField(linkFieldInfo2.field);
						if (field2 != null)
						{
							Trigger trigger;
							if (field2.FieldType.IsArray)
							{
								List<Trigger> list2 = new List<Trigger>();
								Trigger[] array3 = (Trigger[])field2.GetValue(node2);
								if (array3 != null)
								{
									foreach (Trigger item2 in array3)
									{
										list2.Add(item2);
									}
								}
								if (linkFieldInfo2.index == -1)
								{
									trigger = new Trigger();
									list2.Add(trigger);
								}
								else
								{
									while (list2.Count <= linkFieldInfo2.index)
									{
										list2.Add(new Trigger());
									}
									trigger = list2[linkFieldInfo2.index];
								}
								field2.SetValue(node2, list2.ToArray());
							}
							else
							{
								trigger = (Trigger)field2.GetValue(node2);
							}
							MethodInfo method = node.GetType().GetMethod(link.inName);
							if (method != null)
							{
								Delegate @delegate = Delegate.CreateDelegate(typeof(EB.Action), node, method, false);
								if (@delegate != null)
								{
									trigger.trigger += (EB.Action)@delegate;
								}
								else
								{
									Debug.LogError("Failed to create delegate for function {0} on type {1}", new object[]
									{
										link.inName,
										node.GetType()
									});
								}
							}
							else
							{
								Debug.LogError("Failed to get methodInfo for function {0} on type {1}", new object[]
								{
									link.inName,
									node.GetType()
								});
							}
						}
						else
						{
							Debug.LogWarning("Failed to find link: " + link.outName, new object[0]);
						}
					}
				}
			}
		}

		// Token: 0x06001A51 RID: 6737 RVA: 0x0007123C File Offset: 0x0006F43C
		public virtual void EndSequence()
		{
			if (this._allNodes != null)
			{
				Component._numNodes -= this._allNodes.Count;
				foreach (EB.Sequence.Runtime.Node node in this._allNodes.Values)
				{
					node.Dispose();
				}
				this._allNodes.Clear();
			}
			if (this._activeOperations != null)
			{
				this._activeOperations.Clear();
			}
		}

		// Token: 0x040011A0 RID: 4512
		[HideInInspector]
		public int NextId = 1;

		// Token: 0x040011A1 RID: 4513
		public List<EB.Sequence.Serialization.Node> Nodes = new List<EB.Sequence.Serialization.Node>();

		// Token: 0x040011A2 RID: 4514
		public List<Link> Links = new List<Link>();

		// Token: 0x040011A3 RID: 4515
		public List<Group> Groups = new List<Group>();

		// Token: 0x040011A4 RID: 4516
		public bool _dontDestroyOnLoad = true;

		// Token: 0x040011A5 RID: 4517
		protected List<Operation> _activeOperations = new List<Operation>();

		// Token: 0x040011A6 RID: 4518
		protected Dictionary<int, EB.Sequence.Runtime.Node> _allNodes = new Dictionary<int, EB.Sequence.Runtime.Node>();

		// Token: 0x040011A7 RID: 4519
		private List<Operation> _removeList = new List<Operation>();

		// Token: 0x040011A8 RID: 4520
		private bool _kill;

		// Token: 0x040011A9 RID: 4521
		private static int _numNodes;

		// Token: 0x02000428 RID: 1064
		private class LinkFinder
		{
			// Token: 0x06001A52 RID: 6738 RVA: 0x000712E8 File Offset: 0x0006F4E8
			public LinkFinder(int id)
			{
				this._id = id;
			}

			// Token: 0x06001A53 RID: 6739 RVA: 0x000712F8 File Offset: 0x0006F4F8
			public bool Find(Link link)
			{
				return link.inId == this._id || link.outId == this._id;
			}

			// Token: 0x040011AA RID: 4522
			private int _id;
		}
	}
}
