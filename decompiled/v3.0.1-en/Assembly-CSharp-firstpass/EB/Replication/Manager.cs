using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using EB.Collections;
using EB.Sparx;
using UnityEngine;

namespace EB.Replication
{
	// Token: 0x02000419 RID: 1049
	public class Manager
	{
		// Token: 0x060019BA RID: 6586 RVA: 0x0006D904 File Offset: 0x0006BB04
		static Manager()
		{
			Manager.RegisterRPC("0", new Action<uint, uint, string, bool, bool>(Manager._LoadLevelRPC));
			Manager.RegisterRPC("1", new Action<uint>(Manager._LoadLevelCompleteRPC));
			Manager.RegisterRPC("2", new Action<uint, uint, UnityEngine.Object, Vector3, Quaternion, string>(Manager._InstantiateRPC));
			Manager.RegisterRPC("4", new Action<uint, uint>(Manager._TransferSceneOwnershipRPC));
			Manager.RegisterRPC("5", new Action<ViewId, uint, uint>(Manager._TransferOwnershipRPC));
			Manager.RegisterRPC("6", new Action<uint, uint>(Manager._DestroyRPC));
			Manager.RegisterRPC("7", new Action<string>(Manager._BroadcastMessageRPC));
			Manager.RegisterRPC("8", new Action<string>(Manager._RegisterPrefabRPC));
			Manager.RegisterRPC("9", new Action<long, uint, bool>(Manager._PingRPC));
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x060019BB RID: 6587 RVA: 0x0006DA94 File Offset: 0x0006BC94
		// (set) Token: 0x060019BC RID: 6588 RVA: 0x0006DA9C File Offset: 0x0006BC9C
		public static int UpdateRate { get; set; } = 15;

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x060019BD RID: 6589 RVA: 0x0006DAA4 File Offset: 0x0006BCA4
		// (set) Token: 0x060019BE RID: 6590 RVA: 0x0006DAAC File Offset: 0x0006BCAC
		public static bool BlockLevelLoading { get; set; }

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x060019BF RID: 6591 RVA: 0x0006DAB4 File Offset: 0x0006BCB4
		public static bool IsHost
		{
			get
			{
				return Manager._game == null || Manager._game.IsHost;
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x060019C0 RID: 6592 RVA: 0x0006DAD0 File Offset: 0x0006BCD0
		public static uint LocalPlayerId
		{
			get
			{
				return Manager._localP;
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x060019C1 RID: 6593 RVA: 0x0006DAD8 File Offset: 0x0006BCD8
		public static Player LocalPlayer
		{
			get
			{
				return (Manager._game == null) ? null : Manager._game.LocalPlayer;
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x060019C2 RID: 6594 RVA: 0x0006DAF4 File Offset: 0x0006BCF4
		public static int LocalPlayerIndex
		{
			get
			{
				return (Manager._game == null) ? 0 : Manager._game.LocalPlayer.Index;
			}
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x060019C3 RID: 6595 RVA: 0x0006DB18 File Offset: 0x0006BD18
		public static bool IsConnected
		{
			get
			{
				return Manager._game != null;
			}
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x060019C4 RID: 6596 RVA: 0x0006DB28 File Offset: 0x0006BD28
		public static List<Player> Players
		{
			get
			{
				List<Player> result;
				if (Manager._game != null)
				{
					result = Manager._game.Players;
				}
				else
				{
					result = new List<Player>();
					Manager.Players.Add(new Player(new Id(), 0U));
				}
				return result;
			}
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x060019C5 RID: 6597 RVA: 0x0006DB70 File Offset: 0x0006BD70
		public static bool IsLocalGame
		{
			get
			{
				return Manager._game == null || Manager._game.Network.IsLocal;
			}
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x060019C6 RID: 6598 RVA: 0x0006DB90 File Offset: 0x0006BD90
		// (set) Token: 0x060019C7 RID: 6599 RVA: 0x0006DB98 File Offset: 0x0006BD98
		public static bool IsLoadingLevel { get; private set; }

		// Token: 0x060019C8 RID: 6600 RVA: 0x0006DBA0 File Offset: 0x0006BDA0
		public static void ShutDown()
		{
			Manager._viewMap = new Dictionary<ViewId, View>();
		}

		// Token: 0x060019C9 RID: 6601 RVA: 0x0006DBAC File Offset: 0x0006BDAC
		public static View GetView(ViewId id)
		{
			View result;
			Manager._viewMap.TryGetValue(id, out result);
			return result;
		}

		// Token: 0x060019CA RID: 6602 RVA: 0x0006DBC8 File Offset: 0x0006BDC8
		public static GameObject GetObject(ViewId id)
		{
			View view = Manager.GetView(id);
			return (!view) ? null : view.gameObject;
		}

		// Token: 0x060019CB RID: 6603 RVA: 0x0006DBF4 File Offset: 0x0006BDF4
		public static void PauseViewUpdates(bool pause)
		{
			Manager._pauseViewUpdates = pause;
		}

		// Token: 0x060019CC RID: 6604 RVA: 0x0006DBFC File Offset: 0x0006BDFC
		public static void SetGame(Game game)
		{
			Manager._game = game;
			Manager._localP = game.LocalPlayer.PlayerId;
			Manager._localN = 1U;
			Manager._lastUpdate = DateTime.Now;
			Manager._myIds.Clear();
			Manager._myIds.Add(Manager._localP);
			for (uint num = 10U; num <= 20U; num += 1U)
			{
				Manager._myIds.Add(num);
			}
			Manager._buffer.Reset();
			Manager._reliable = new Dictionary<uint, List<Buffer>>();
			Manager._unreliable = new Dictionary<uint, List<Buffer>>();
		}

		// Token: 0x060019CD RID: 6605 RVA: 0x0006DC88 File Offset: 0x0006BE88
		public static bool IsMine(ViewId id)
		{
			return Manager._myIds.Contains(id.p) || id == default(ViewId);
		}

		// Token: 0x060019CE RID: 6606 RVA: 0x0006DCC0 File Offset: 0x0006BEC0
		public static Player GetPlayer(uint p)
		{
			if (Manager._game != null)
			{
				return Manager._game.GetPlayer(p);
			}
			return null;
		}

		// Token: 0x060019CF RID: 6607 RVA: 0x0006DCDC File Offset: 0x0006BEDC
		public static void ClearGame()
		{
			Manager._game = null;
		}

		// Token: 0x060019D0 RID: 6608 RVA: 0x0006DCE4 File Offset: 0x0006BEE4
		public static void RegisterSerializable(Type type)
		{
			Manager._serializablesIn[Manager._serializeNext] = type;
			Manager._serializablesOut[type] = Manager._serializeNext;
			Manager._serializeNext += 1;
		}

		// Token: 0x060019D1 RID: 6609 RVA: 0x0006DD14 File Offset: 0x0006BF14
		public static ViewId Register(View view)
		{
			ViewId viewId = Manager.AllocateViewId();
			Manager._viewMap[viewId] = view;
			return viewId;
		}

		// Token: 0x060019D2 RID: 6610 RVA: 0x0006DD34 File Offset: 0x0006BF34
		public static void Unregister(View view)
		{
			Manager._viewMap.Remove(view.viewId);
		}

		// Token: 0x060019D3 RID: 6611 RVA: 0x0006DD48 File Offset: 0x0006BF48
		public static void Unregister(ViewId viewId)
		{
			Manager._viewMap.Remove(viewId);
		}

		// Token: 0x060019D4 RID: 6612 RVA: 0x0006DD58 File Offset: 0x0006BF58
		public static void RegisterRPC(string name, Delegate function)
		{
			Manager._rpc[name] = new Manager.DelegateRpc(function);
		}

		// Token: 0x060019D5 RID: 6613 RVA: 0x0006DD6C File Offset: 0x0006BF6C
		public static void RegisterPrefab(UnityEngine.Object obj)
		{
			if (obj == null)
			{
				return;
			}
			Manager._objMap[Hash.StringHash(obj.name)] = obj;
		}

		// Token: 0x060019D6 RID: 6614 RVA: 0x0006DD94 File Offset: 0x0006BF94
		public static void RegisterResource(string path)
		{
			Manager.RegisterPrefab(Assets.Load<UnityEngine.Object>(path));
		}

		// Token: 0x060019D7 RID: 6615 RVA: 0x0006DDA4 File Offset: 0x0006BFA4
		public static void RegisterResourceFolder(string folder)
		{
			foreach (UnityEngine.Object obj in Assets.LoadAll<UnityEngine.Object>(folder, true))
			{
				Manager.RegisterPrefab(obj);
			}
		}

		// Token: 0x060019D8 RID: 6616 RVA: 0x0006DDD8 File Offset: 0x0006BFD8
		public static void TransferSceneOwnership()
		{
			uint localN = Manager._localN;
			Manager._localN += 2000U;
			Manager.RPC("4", RPCMode.All, new object[]
			{
				Manager._localP,
				localN
			});
		}

		// Token: 0x060019D9 RID: 6617 RVA: 0x0006DE24 File Offset: 0x0006C024
		public static ViewId TransferOwnershipTo(View view, uint owner)
		{
			if (!Manager.IsLocalGame)
			{
				Debug.LogError("Cant call this silly function in a online game!", new object[0]);
				return view.viewId;
			}
			ViewId viewId = view.viewId;
			Manager._viewMap.Remove(viewId);
			viewId.p = owner;
			Manager._viewMap.Add(viewId, view);
			return viewId;
		}

		// Token: 0x060019DA RID: 6618 RVA: 0x0006DE7C File Offset: 0x0006C07C
		public static void TransferOwnership(ViewId viewId)
		{
			uint localN = Manager._localN;
			Manager._localN += 1U;
			Manager.RPC("5", RPCMode.AllBuffered, new object[]
			{
				viewId,
				Manager._localP,
				localN
			});
		}

		// Token: 0x060019DB RID: 6619 RVA: 0x0006DECC File Offset: 0x0006C0CC
		public static void TransferOwnershipAway(ViewId viewId, uint newOwner)
		{
			uint localN = Manager._localN;
			Manager._localN += 1U;
			Manager.RPC("5", RPCMode.AllBuffered, new object[]
			{
				viewId,
				newOwner,
				localN
			});
		}

		// Token: 0x060019DC RID: 6620 RVA: 0x0006DF18 File Offset: 0x0006C118
		private static void _DestroyRPC(uint p, uint n)
		{
			ViewId viewId = default(ViewId);
			viewId.n = n;
			viewId.p = p;
			View view;
			if (Manager._viewMap.TryGetValue(viewId, out view))
			{
				UnityEngine.Object.Destroy(view.gameObject);
			}
			else
			{
				Debug.LogError("Failed to destroy object " + viewId, new object[0]);
			}
		}

		// Token: 0x060019DD RID: 6621 RVA: 0x0006DF7C File Offset: 0x0006C17C
		private static void _TransferOwnershipRPC(ViewId viewId, uint newOwner, uint nextId)
		{
			View view;
			if (!Manager._viewMap.TryGetValue(viewId, out view))
			{
				Debug.LogError("Transfer ownership failed, can't find object for view id " + viewId, new object[0]);
				return;
			}
			Manager.Push(newOwner, nextId, 1U, viewId.s);
			view.TransferOwnership();
			Manager.Pop();
		}

		// Token: 0x060019DE RID: 6622 RVA: 0x0006DFD4 File Offset: 0x0006C1D4
		private static void _TransferSceneOwnershipRPC(uint newOwner, uint nextId)
		{
			List<View> list = new List<View>();
			foreach (KeyValuePair<ViewId, View> keyValuePair in Manager._viewMap)
			{
				if (keyValuePair.Key.s)
				{
					list.Add(keyValuePair.Value);
				}
			}
			list.Sort((View a, View b) => a.viewId.CompareTo(b.viewId));
			Manager.Push(newOwner, nextId, 2000U, true);
			foreach (View view in list)
			{
				view.TransferOwnership();
			}
			Manager.Pop();
		}

		// Token: 0x060019DF RID: 6623 RVA: 0x0006E0E0 File Offset: 0x0006C2E0
		public static void Update()
		{
			if (Manager._game != null)
			{
				float num = 1f / (float)Manager.UpdateRate;
				double totalSeconds = (DateTime.Now - Manager._lastUpdate).TotalSeconds;
				if (totalSeconds < (double)num)
				{
					if (Manager._needsFlush)
					{
						Manager.Flush();
					}
					return;
				}
				if (!Manager.IsLocalGame && !Manager._pauseViewUpdates)
				{
					Manager.SerializeViews();
				}
				Manager._lastUpdate = DateTime.Now;
				Manager.Flush();
				if (Manager._sinceLastPing > 1f)
				{
					Manager._sinceLastPing = 0f;
					Manager.RPC("9", RPCMode.Others, new object[]
					{
						Monitor.GetNowMilliseconds(),
						Manager._localP,
						false
					});
				}
				else
				{
					Manager._sinceLastPing += Time.deltaTime;
				}
			}
		}

		// Token: 0x060019E0 RID: 6624 RVA: 0x0006E1C0 File Offset: 0x0006C3C0
		public static NetworkStats Stats()
		{
			if (Manager._game != null)
			{
				return Manager._game.Stats;
			}
			return default(NetworkStats);
		}

		// Token: 0x060019E1 RID: 6625 RVA: 0x0006E1F0 File Offset: 0x0006C3F0
		private static void ClearOutgoing(uint playerIdToClear, Dictionary<uint, List<Buffer>> dic)
		{
			dic.Remove(playerIdToClear);
		}

		// Token: 0x060019E2 RID: 6626 RVA: 0x0006E1FC File Offset: 0x0006C3FC
		public static void OnPlayerJoined(Game game, Player player)
		{
			if (game != Manager._game)
			{
				Debug.LogWarning("Player joined another game?  That's weird", new object[0]);
				return;
			}
			Manager.ClearOutgoing(player.PlayerId, Manager._reliable);
			Manager.ClearOutgoing(player.PlayerId, Manager._unreliable);
		}

		// Token: 0x060019E3 RID: 6627 RVA: 0x0006E248 File Offset: 0x0006C448
		public static void OnPlayerLeft(Game game, Player player)
		{
			if (game != Manager._game)
			{
				Debug.LogWarning("Player left another game?  That's weird", new object[0]);
				return;
			}
			uint playerId = player.PlayerId;
			bool isHost = Manager.IsHost;
			List<View> list = new List<View>(16);
			List<View> list2 = new List<View>(16);
			foreach (KeyValuePair<ViewId, View> keyValuePair in Manager._viewMap)
			{
				if (keyValuePair.Key.p == playerId)
				{
					NetworkMigrationSynchronization migrationSynchronization = keyValuePair.Value.migrationSynchronization;
					if (migrationSynchronization != NetworkMigrationSynchronization.Destroy)
					{
						if (migrationSynchronization == NetworkMigrationSynchronization.Host)
						{
							if (isHost)
							{
								list.Add(keyValuePair.Value);
							}
						}
					}
					else
					{
						list2.Add(keyValuePair.Value);
					}
				}
			}
			foreach (View view in list2)
			{
				Debug.Log("Migration: Destroying " + view.name, new object[0]);
				UnityEngine.Object.Destroy(view.gameObject);
			}
			foreach (View view2 in list)
			{
				Debug.Log("Migration: Transfering " + view2.name, new object[0]);
				Manager.TransferOwnership(view2.viewId);
			}
			Manager.Flush();
		}

		// Token: 0x060019E4 RID: 6628 RVA: 0x0006E438 File Offset: 0x0006C638
		public static void Receive(uint fromId, Buffer buffer)
		{
			try
			{
				BitStream bitStream = new BitStream(buffer, false);
				while (bitStream.DataAvailable)
				{
					byte b = 0;
					bitStream.Serialize(ref b);
					if (b == Manager._rpcCmd)
					{
						Manager.ReadRPC(fromId, bitStream);
					}
					else if (b == Manager._viewCmd)
					{
						Manager.ReadViewUpdate(fromId, bitStream);
					}
					else
					{
						if (b != Manager._viewRpcCmd)
						{
							throw new ArgumentException("Unknow command " + b);
						}
						Manager.ReadViewRPC(fromId, bitStream);
					}
					bitStream.ResetBoolFlag();
				}
			}
			catch (Exception ex)
			{
				ArraySegment<byte> arraySegment = buffer.ToArraySegment(true);
				Debug.LogError("Invalid packet: " + Encoding.ToHexString(arraySegment.Array, arraySegment.Offset, arraySegment.Count, 1), new object[0]);
				throw ex;
			}
		}

		// Token: 0x060019E5 RID: 6629 RVA: 0x0006E52C File Offset: 0x0006C72C
		public static void Flush()
		{
			Manager.Flush(Manager._reliable, Channel.Game_Reliable);
			Manager.Flush(Manager._unreliable, Channel.Game_UnReliable);
			Manager._buffer.Reset();
			Manager._needsFlush = false;
		}

		// Token: 0x060019E6 RID: 6630 RVA: 0x0006E560 File Offset: 0x0006C760
		private static void Send(uint playerId, Channel channel, Buffer buffer)
		{
			if (playerId == 4294967295U)
			{
				Manager._game.Broadcast(channel, buffer);
			}
			else
			{
				Manager._game.SendTo(playerId, channel, buffer);
			}
		}

		// Token: 0x060019E7 RID: 6631 RVA: 0x0006E588 File Offset: 0x0006C788
		private static void Flush(Dictionary<uint, List<Buffer>> dic, Channel channel)
		{
			foreach (KeyValuePair<uint, List<Buffer>> keyValuePair in dic)
			{
				uint key = keyValuePair.Key;
				List<Buffer> value = keyValuePair.Value;
				Manager._tmp.Reset();
				foreach (Buffer buffer in value)
				{
					if (buffer.Length > 512)
					{
						if (Manager._tmp.Length > 0)
						{
							Manager.Send(key, channel, Manager._tmp);
							Manager._tmp.Reset();
						}
						Manager.Send(key, channel, buffer);
					}
					else
					{
						if (Manager._tmp.Length + buffer.Length > 512)
						{
							Manager.Send(key, channel, Manager._tmp);
							Manager._tmp.Reset();
						}
						Manager._tmp.WriteBuffer(buffer);
					}
				}
				if (Manager._tmp.Length > 0)
				{
					Manager.Send(key, channel, Manager._tmp);
					Manager._tmp.Reset();
				}
				value.Clear();
			}
		}

		// Token: 0x060019E8 RID: 6632 RVA: 0x0006E6F8 File Offset: 0x0006C8F8
		private static void SerializeViews()
		{
			List<ViewId> list = null;
			foreach (KeyValuePair<ViewId, View> keyValuePair in Manager._viewMap)
			{
				ViewId key = keyValuePair.Key;
				View value = keyValuePair.Value;
				if (key.p == Manager._localP)
				{
					if (value == null)
					{
						if (list == null)
						{
							list = new List<ViewId>();
						}
						list.Add(key);
						Debug.LogError(string.Format("Missing View in SerializeViews({0})", key), new object[0]);
					}
					else if (value.enabled && value.gameObject.activeSelf && value.gameObject.activeInHierarchy && value.observed != null && value.stateSynchronization != NetworkStateSynchronization.Off)
					{
						Manager._tmp.Reset();
						BitStream bitStream = new BitStream(Manager._buffer, true);
						BitStream bitStream2 = new BitStream(Manager._tmp, true);
						bitStream.Serialize(ref Manager._viewCmd);
						bitStream.SerializeUInt24(ref key.n);
						value.Serialize(bitStream2);
						Buffer buffer = bitStream2.Slice();
						if (buffer.Length > 0)
						{
							bitStream.Serialize(ref buffer);
							if (value.stateSynchronization == NetworkStateSynchronization.ReliableDeltaCompressed)
							{
								int num = buffer.Digest();
								if (num != value.lastHash)
								{
									value.lastHash = num;
									Manager.GetPacketList(uint.MaxValue, Manager._reliable).Add(bitStream.Slice());
								}
							}
							else
							{
								Manager.GetPacketList(uint.MaxValue, Manager._unreliable).Add(bitStream.Slice());
							}
						}
					}
				}
			}
			if (list != null)
			{
				foreach (ViewId viewId in list)
				{
					Manager.Unregister(viewId);
				}
			}
		}

		// Token: 0x060019E9 RID: 6633 RVA: 0x0006E92C File Offset: 0x0006CB2C
		private static List<Buffer> GetPacketList(uint playerId, Dictionary<uint, List<Buffer>> dic)
		{
			List<Buffer> list;
			if (!dic.TryGetValue(playerId, out list))
			{
				list = new List<Buffer>();
				dic.Add(playerId, list);
			}
			return list;
		}

		// Token: 0x060019EA RID: 6634 RVA: 0x0006E958 File Offset: 0x0006CB58
		public static void RPC(string name, RPCMode mode, params object[] args)
		{
			uint localN = Manager._localN;
			Manager._localN += 12U;
			if (Manager.IsLocalGame)
			{
				if (mode != RPCMode.Others && mode != RPCMode.OthersBuffered)
				{
					Manager.CallRPC(Manager._localP, localN, name, args);
				}
				return;
			}
			switch (mode)
			{
			case RPCMode.Server:
				if (Manager._game != null)
				{
					Player hostPlayer = Manager._game.HostPlayer;
					if (hostPlayer.PlayerId == Manager._localP)
					{
						Manager.CallRPC(Manager._localP, localN, name, args);
					}
					else
					{
						Manager.WriteRPC(hostPlayer.PlayerId, localN, name, args);
					}
				}
				break;
			case RPCMode.Others:
			case RPCMode.OthersBuffered:
				Manager.WriteRPC(uint.MaxValue, localN, name, args);
				break;
			case RPCMode.All:
			case RPCMode.AllBuffered:
			{
				Buffer buffer = Manager.WriteRPC(uint.MaxValue, localN, name, args);
				Manager.Receive(Manager._localP, buffer.Clone());
				break;
			}
			}
			if (mode != RPCMode.AllBuffered && mode != RPCMode.OthersBuffered)
			{
				Manager._needsFlush = true;
			}
		}

		// Token: 0x060019EB RID: 6635 RVA: 0x0006EA54 File Offset: 0x0006CC54
		public static void ViewRPC(string name, ViewId id, RPCMode mode, params object[] args)
		{
			uint localN = Manager._localN;
			Manager._localN += 12U;
			if (Manager.IsLocalGame)
			{
				if (mode != RPCMode.Others && mode != RPCMode.OthersBuffered)
				{
					Manager.CallViewRPC(id.p, localN, name, id, args);
				}
				return;
			}
			if (id.n == 0U && id.p == 0U)
			{
				Debug.LogError("Sending RPC for recycled/deleted object.", new object[0]);
				return;
			}
			switch (mode)
			{
			case RPCMode.Server:
				if (Manager._game != null)
				{
					Player hostPlayer = Manager._game.HostPlayer;
					if (hostPlayer.PlayerId == Manager._localP)
					{
						Manager.CallViewRPC(Manager._localP, localN, name, id, args);
					}
					else
					{
						Manager.WriteViewRPC(hostPlayer.PlayerId, localN, id, name, args);
					}
				}
				break;
			case RPCMode.Others:
			case RPCMode.OthersBuffered:
				Manager.WriteViewRPC(uint.MaxValue, localN, id, name, args);
				break;
			case RPCMode.All:
			case RPCMode.AllBuffered:
			{
				Buffer buffer = Manager.WriteViewRPC(uint.MaxValue, localN, id, name, args);
				Manager.Receive(Manager._localP, buffer.Clone());
				break;
			}
			}
			if (mode != RPCMode.AllBuffered && mode != RPCMode.OthersBuffered)
			{
				Manager._needsFlush = true;
			}
		}

		// Token: 0x060019EC RID: 6636 RVA: 0x0006EB80 File Offset: 0x0006CD80
		public static GameObject GetObjectFromViewId(ViewId viewId)
		{
			View view = null;
			Manager._viewMap.TryGetValue(viewId, out view);
			return (!(view != null)) ? null : view.gameObject;
		}

		// Token: 0x060019ED RID: 6637 RVA: 0x0006EBB8 File Offset: 0x0006CDB8
		private static void ReadViewUpdate(uint fromId, BitStream bs)
		{
			ViewId viewId = default(ViewId);
			viewId.p = fromId;
			bs.SerializeUInt24(ref viewId.n);
			byte[] array = null;
			bs.Serialize(ref array);
			View view;
			if (Manager._viewMap.TryGetValue(viewId, out view))
			{
				BitStream bs2 = new BitStream(array);
				try
				{
					view.Serialize(bs2);
				}
				catch (Exception ex)
				{
					Debug.LogError("Exception while deserializing view {0}, buffer {1}, {2}, ex: {3}", new object[]
					{
						viewId,
						array.Length,
						Encoding.ToHexString(array, 1),
						ex
					});
				}
			}
			else
			{
				Debug.LogWarning("Failed to deserialize view update for id: " + viewId, new object[0]);
			}
		}

		// Token: 0x060019EE RID: 6638 RVA: 0x0006EC88 File Offset: 0x0006CE88
		private static void ReadRPC(uint fromId, BitStream bs)
		{
			string empty = string.Empty;
			bs.Serialize(ref empty);
			uint nextId = 0U;
			bs.Serialize(ref nextId);
			Monitor.RecordRPCReceived();
			object[] args = null;
			Manager.SerializeVarAgs(bs, ref args);
			Manager.CallRPC(fromId, nextId, empty, args);
		}

		// Token: 0x060019EF RID: 6639 RVA: 0x0006ECC8 File Offset: 0x0006CEC8
		private static void ReadViewRPC(uint fromId, BitStream bs)
		{
			string empty = string.Empty;
			bs.Serialize(ref empty);
			ViewId id = default(ViewId);
			bs.Serialize(ref id);
			uint nextId = 0U;
			bs.Serialize(ref nextId);
			Monitor.RecordRPCReceived();
			object[] args = null;
			Manager.SerializeVarAgs(bs, ref args);
			Manager.CallViewRPC(fromId, nextId, empty, id, args);
		}

		// Token: 0x060019F0 RID: 6640 RVA: 0x0006ED18 File Offset: 0x0006CF18
		private static Buffer WriteViewRPC(uint playerId, uint nextId, ViewId id, string name, object[] args)
		{
			BitStream bitStream = new BitStream(Manager._buffer, true);
			bitStream.Serialize(ref Manager._viewRpcCmd);
			bitStream.Serialize(ref name);
			bitStream.Serialize(ref id);
			bitStream.Serialize(ref nextId);
			Monitor.RecordRPCSent();
			Manager.SerializeVarAgs(bitStream, ref args);
			Buffer buffer = bitStream.Slice();
			Manager.GetPacketList(playerId, Manager._reliable).Add(buffer);
			return buffer;
		}

		// Token: 0x060019F1 RID: 6641 RVA: 0x0006ED7C File Offset: 0x0006CF7C
		private static Buffer WriteRPC(uint playerId, uint nextId, string name, object[] args)
		{
			BitStream bitStream = new BitStream(Manager._buffer, true);
			bitStream.Serialize(ref Manager._rpcCmd);
			bitStream.Serialize(ref name);
			bitStream.Serialize(ref nextId);
			Monitor.RecordRPCSent();
			Manager.SerializeVarAgs(bitStream, ref args);
			Buffer buffer = bitStream.Slice();
			Manager.GetPacketList(playerId, Manager._reliable).Add(buffer);
			return buffer;
		}

		// Token: 0x060019F2 RID: 6642 RVA: 0x0006EDD8 File Offset: 0x0006CFD8
		private static void CallRPC(uint ownerId, uint nextId, string name, object[] args)
		{
			Manager.Push(ownerId, nextId, 12U, false);
			Manager.IRpcCaller rpcCaller = null;
			if (Manager._rpc.TryGetValue(name, out rpcCaller))
			{
				rpcCaller.Invoke(args);
			}
			else
			{
				Debug.LogError("Failed to call RPC : " + name, new object[0]);
			}
			Manager.Pop();
		}

		// Token: 0x060019F3 RID: 6643 RVA: 0x0006EE2C File Offset: 0x0006D02C
		private static void CallViewRPC(uint ownerId, uint nextId, string name, ViewId Id, object[] args)
		{
			View view;
			if (!Manager._viewMap.TryGetValue(Id, out view))
			{
				Debug.LogError(string.Concat(new object[]
				{
					"Failed to call RPC : ",
					name,
					" on view ",
					Id
				}), new object[0]);
				return;
			}
			Manager.Push(ownerId, nextId, 12U, false);
			Component observed = view.observed;
			if (observed != null)
			{
				try
				{
					observed.GetType().InvokeMember(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.InvokeMethod, null, observed, args);
				}
				catch (MissingMethodException)
				{
					Debug.LogError("Missing method " + name + " on " + observed.name, new object[0]);
				}
				catch (Exception ex)
				{
					Debug.LogError("Exception: on " + observed.name + " " + ex.ToString(), new object[0]);
				}
			}
			Manager.Pop();
		}

		// Token: 0x060019F4 RID: 6644 RVA: 0x0006EF44 File Offset: 0x0006D144
		public static void SerializeVarAgs(BitStream bs, ref object[] args)
		{
			byte b = 0;
			if (bs.isReading)
			{
				byte b2 = 0;
				bs.Serialize(ref b2);
				args = new object[(int)b2];
				for (int i = 0; i < (int)b2; i++)
				{
					bs.Serialize(ref b);
					switch (b)
					{
					case 0:
						args[i] = null;
						break;
					case 1:
					{
						bool flag = false;
						bs.Serialize(ref flag);
						args[i] = flag;
						break;
					}
					case 2:
					{
						byte b3 = 0;
						bs.Serialize(ref b3);
						args[i] = b3;
						break;
					}
					case 3:
					{
						short num = 0;
						bs.Serialize(ref num);
						args[i] = num;
						break;
					}
					case 4:
					{
						ushort num2 = 0;
						bs.Serialize(ref num2);
						args[i] = num2;
						break;
					}
					case 5:
					{
						int num3 = 0;
						bs.Serialize(ref num3);
						args[i] = num3;
						break;
					}
					case 6:
					{
						uint num4 = 0U;
						bs.Serialize(ref num4);
						args[i] = num4;
						break;
					}
					case 7:
					{
						long num5 = 0L;
						bs.Serialize(ref num5);
						args[i] = num5;
						break;
					}
					case 8:
					{
						ulong num6 = 0UL;
						bs.Serialize(ref num6);
						args[i] = num6;
						break;
					}
					case 9:
					{
						float num7 = 0f;
						bs.Serialize(ref num7);
						args[i] = num7;
						break;
					}
					case 10:
					{
						double num8 = 0.0;
						bs.Serialize(ref num8);
						args[i] = num8;
						break;
					}
					case 11:
					{
						int hashId = 0;
						bs.Serialize(ref hashId);
						args[i] = Manager.GetObjectFromHashId(hashId);
						break;
					}
					case 12:
					{
						string empty = string.Empty;
						bs.Serialize(ref empty);
						args[i] = empty;
						break;
					}
					case 13:
					{
						Vector2 zero = Vector2.zero;
						bs.Serialize(ref zero);
						args[i] = zero;
						break;
					}
					case 14:
					{
						Vector3 zero2 = Vector3.zero;
						bs.Serialize(ref zero2);
						args[i] = zero2;
						break;
					}
					case 15:
					{
						Vector4 zero3 = Vector4.zero;
						bs.Serialize(ref zero3);
						args[i] = zero3;
						break;
					}
					case 16:
					{
						Quaternion identity = Quaternion.identity;
						bs.Serialize(ref identity);
						args[i] = identity;
						break;
					}
					case 17:
					{
						ViewId viewId = default(ViewId);
						bs.Serialize(ref viewId);
						args[i] = viewId;
						break;
					}
					default:
					{
						Type type;
						if (!Manager._serializablesIn.TryGetValue(b, out type))
						{
							throw new ArgumentException("Unknown var arg type: " + b);
						}
						ISerializable serializable = (ISerializable)Activator.CreateInstance(type);
						serializable.Serialize(bs);
						args[i] = serializable;
						break;
					}
					}
				}
			}
			else
			{
				if (args.Length > 255)
				{
					throw new ArgumentException("Too many args!");
				}
				byte b4 = (byte)args.Length;
				bs.Serialize(ref b4);
				for (int j = 0; j < (int)b4; j++)
				{
					object obj = args[j];
					if (obj == null)
					{
						b = 0;
						bs.Serialize(ref b);
					}
					else if (obj is bool)
					{
						bool flag2 = (bool)obj;
						b = 1;
						bs.Serialize(ref b);
						bs.Serialize(ref flag2);
					}
					else if (obj is byte)
					{
						byte b5 = (byte)obj;
						b = 2;
						bs.Serialize(ref b);
						bs.Serialize(ref b5);
					}
					else if (obj is ushort)
					{
						ushort num9 = (ushort)obj;
						b = 4;
						bs.Serialize(ref b);
						bs.Serialize(ref num9);
					}
					else if (obj is short)
					{
						short num10 = (short)obj;
						b = 3;
						bs.Serialize(ref b);
						bs.Serialize(ref num10);
					}
					else if (obj is int)
					{
						int num11 = (int)obj;
						b = 5;
						bs.Serialize(ref b);
						bs.Serialize(ref num11);
					}
					else if (obj is uint)
					{
						uint num12 = (uint)obj;
						b = 6;
						bs.Serialize(ref b);
						bs.Serialize(ref num12);
					}
					else if (obj is long)
					{
						long num13 = (long)obj;
						b = 7;
						bs.Serialize(ref b);
						bs.Serialize(ref num13);
					}
					else if (obj is ulong)
					{
						ulong num14 = (ulong)obj;
						b = 8;
						bs.Serialize(ref b);
						bs.Serialize(ref num14);
					}
					else if (obj is float)
					{
						float num15 = (float)obj;
						b = 9;
						bs.Serialize(ref b);
						bs.Serialize(ref num15);
					}
					else if (obj is double)
					{
						double num16 = (double)obj;
						b = 10;
						bs.Serialize(ref b);
						bs.Serialize(ref num16);
					}
					else if (obj is string)
					{
						string text = (string)obj;
						b = 12;
						bs.Serialize(ref b);
						bs.Serialize(ref text);
					}
					else if (obj is UnityEngine.Object)
					{
						int hashId2 = Hash.StringHash(((UnityEngine.Object)obj).name);
						if (Manager.GetObjectFromHashId(hashId2) == null)
						{
							Debug.LogError("Cant serialize object " + ((UnityEngine.Object)obj).name + " Because is hasnt been register", new object[0]);
						}
						b = 11;
						bs.Serialize(ref b);
						bs.Serialize(ref hashId2);
					}
					else if (obj is Vector2)
					{
						Vector2 vector = (Vector2)obj;
						b = 13;
						bs.Serialize(ref b);
						bs.Serialize(ref vector);
					}
					else if (obj is Vector3)
					{
						Vector3 vector2 = (Vector3)obj;
						b = 14;
						bs.Serialize(ref b);
						bs.Serialize(ref vector2);
					}
					else if (obj is Vector4)
					{
						Vector4 vector3 = (Vector4)obj;
						b = 15;
						bs.Serialize(ref b);
						bs.Serialize(ref vector3);
					}
					else if (obj is Quaternion)
					{
						Quaternion quaternion = (Quaternion)obj;
						b = 16;
						bs.Serialize(ref b);
						bs.Serialize(ref quaternion);
					}
					else if (obj is ViewId)
					{
						ViewId viewId2 = (ViewId)obj;
						b = 17;
						bs.Serialize(ref b);
						bs.Serialize(ref viewId2);
					}
					else
					{
						if (!(obj is ISerializable))
						{
							throw new ArgumentException("Unknown var arg type: " + obj.GetType());
						}
						ISerializable serializable2 = (ISerializable)obj;
						if (!Manager._serializablesOut.TryGetValue(serializable2.GetType(), out b))
						{
							throw new ArgumentException("Unregister serializable type " + serializable2.GetType());
						}
						bs.Serialize(ref b);
						serializable2.Serialize(bs);
					}
				}
			}
		}

		// Token: 0x060019F5 RID: 6645 RVA: 0x0006F62C File Offset: 0x0006D82C
		private static UnityEngine.Object GetObjectFromHashId(int hashId)
		{
			UnityEngine.Object result;
			if (Manager._objMap.TryGetValue(hashId, out result))
			{
				return result;
			}
			Debug.LogError("Cant find object for hash " + hashId, new object[0]);
			return null;
		}

		// Token: 0x060019F6 RID: 6646 RVA: 0x0006F66C File Offset: 0x0006D86C
		public static void LoadLevel(string name, bool additive = false, bool force = false)
		{
			uint localN = Manager._localN;
			Manager._localN += 2000U;
			Manager.RPC("0", RPCMode.All, new object[]
			{
				Manager._localP,
				localN,
				name,
				additive,
				force
			});
		}

		// Token: 0x060019F7 RID: 6647 RVA: 0x0006F6CC File Offset: 0x0006D8CC
		public static void Destroy(GameObject go)
		{
			if (go != null)
			{
				View component = go.GetComponent<View>();
				if (component)
				{
					Manager.RPC("6", RPCMode.All, new object[]
					{
						component.viewId.p,
						component.viewId.n
					});
				}
				else
				{
					Debug.LogError("Can't call destroy on a object that doesn't have a network view", new object[0]);
				}
			}
		}

		// Token: 0x060019F8 RID: 6648 RVA: 0x0006F74C File Offset: 0x0006D94C
		public static UnityEngine.Object Instantiate(UnityEngine.Object prefab, Vector3 position, Quaternion rotation, string key = "")
		{
			uint localN = Manager._localN;
			Manager._localN += 12U;
			if (Manager.GetObjectFromHashId(Hash.StringHash(prefab.name)) == null)
			{
				Debug.LogError("Instantiate: Prefab not registered " + prefab.name, new object[0]);
				return null;
			}
			Manager.RPC("2", RPCMode.Others, new object[]
			{
				Manager._localP,
				localN,
				prefab,
				position,
				rotation,
				key
			});
			return Manager._Instantiate(Manager._localP, localN, prefab, position, rotation, key);
		}

		// Token: 0x060019F9 RID: 6649 RVA: 0x0006F7F4 File Offset: 0x0006D9F4
		public static UnityEngine.Object InstantiateAs(uint connId, UnityEngine.Object prefab, Vector3 position, Quaternion rotation)
		{
			uint localN = Manager._localN;
			Manager._localN += 12U;
			Manager.RPC("2", RPCMode.Others, new object[]
			{
				connId,
				localN,
				prefab,
				position,
				rotation,
				string.Empty
			});
			return Manager._Instantiate(connId, localN, prefab, position, rotation, string.Empty);
		}

		// Token: 0x060019FA RID: 6650 RVA: 0x0006F864 File Offset: 0x0006DA64
		private static ViewId AllocateViewId()
		{
			if (Manager._allocations.Count == 0)
			{
				throw new Exception("Failed to allocate view Id!");
			}
			return Manager._allocations.Peek().Allocate();
		}

		// Token: 0x060019FB RID: 6651 RVA: 0x0006F890 File Offset: 0x0006DA90
		private static void Push(uint p, uint n, uint m, bool s)
		{
			Manager._allocations.Push(new Manager.AllocationInfo(p, n, m, s));
		}

		// Token: 0x060019FC RID: 6652 RVA: 0x0006F8A8 File Offset: 0x0006DAA8
		private static void Pop()
		{
			Manager._allocations.Pop();
		}

		// Token: 0x060019FD RID: 6653 RVA: 0x0006F8B8 File Offset: 0x0006DAB8
		private static UnityEngine.Object _Instantiate(uint ownerId, uint nextId, UnityEngine.Object prefab, Vector3 position, Quaternion rotation, string key)
		{
			Manager.Push(ownerId, nextId, 12U, false);
			UnityEngine.Object @object = null;
			if (prefab != null)
			{
				if (Manager.InstantiateMethod != null)
				{
					@object = Manager.InstantiateMethod(prefab, position, rotation, key);
				}
				else
				{
					@object = UnityEngine.Object.Instantiate(prefab, position, rotation);
				}
				if (!Manager.IsLocalGame)
				{
					if (@object is ReplicationView)
					{
						ReplicationView replicationView = @object as ReplicationView;
						replicationView.AllocateId();
						replicationView.gameObject.SendMessage("OnViewIdAllocated", replicationView, SendMessageOptions.DontRequireReceiver);
					}
					else if (@object is GameObject)
					{
						ReplicationView[] componentsInChildren = (@object as GameObject).GetComponentsInChildren<ReplicationView>();
						for (int i = 0; i < componentsInChildren.Length; i++)
						{
							componentsInChildren[i].AllocateId();
							componentsInChildren[i].gameObject.SendMessage("OnViewIdAllocated", componentsInChildren[i], SendMessageOptions.DontRequireReceiver);
						}
					}
				}
			}
			else
			{
				Debug.LogError("Network instantiate prefab is null! ", new object[0]);
			}
			Manager.Pop();
			return @object;
		}

		// Token: 0x060019FE RID: 6654 RVA: 0x0006F9A4 File Offset: 0x0006DBA4
		private static void _InstantiateRPC(uint ownerId, uint nextId, UnityEngine.Object prefab, Vector3 position, Quaternion rotation, string key)
		{
			Manager._Instantiate(ownerId, nextId, prefab, position, rotation, key);
		}

		// Token: 0x060019FF RID: 6655 RVA: 0x0006F9B4 File Offset: 0x0006DBB4
		private static void _PingRPC(long millisecondTimestamp, uint playerId, bool isAcknowledge)
		{
			if (isAcknowledge)
			{
				if (playerId == Manager._localP)
				{
					Monitor.RecordPing(millisecondTimestamp);
				}
			}
			else
			{
				Manager.RPC("9", RPCMode.Others, new object[]
				{
					millisecondTimestamp,
					playerId,
					true
				});
			}
		}

		// Token: 0x06001A00 RID: 6656 RVA: 0x0006FA0C File Offset: 0x0006DC0C
		private static void _RegisterPrefabRPC(string name)
		{
			UnityEngine.Object obj = FusionLoader.Load(name, eFileExtension.PREFAB);
			Manager.RegisterPrefab(obj);
		}

		// Token: 0x06001A01 RID: 6657 RVA: 0x0006FA28 File Offset: 0x0006DC28
		public static void RegisterPrefabRemote(string name)
		{
			Manager._RegisterPrefabRPC(name);
			Manager.RPC("8", RPCMode.Others, new object[]
			{
				name
			});
		}

		// Token: 0x06001A02 RID: 6658 RVA: 0x0006FA48 File Offset: 0x0006DC48
		private static void _LoadLevelRPC(uint ownerId, uint nextId, string name, bool additive, bool force)
		{
			Coroutines.Run(Manager._LoadLevelCoroutine(ownerId, nextId, name, additive, force));
		}

		// Token: 0x06001A03 RID: 6659 RVA: 0x0006FA5C File Offset: 0x0006DC5C
		private static IEnumerator _LoadLevelCoroutine(uint ownerId, uint nextId, string name, bool additive, bool force)
		{
			while (Manager.BlockLevelLoading)
			{
				yield return null;
			}
			Manager.IsLoadingLevel = true;
			Manager._pauseViewUpdates = true;
			yield return 1;
			Manager.Push(ownerId, nextId, 2000U, true);
			if (additive)
			{
				yield return Assets.LoadLevelAdditive(name, null);
			}
			else if (force)
			{
				yield return Assets.ForceLoadLevel(name, null);
			}
			else
			{
				yield return Assets.LoadLevel(name, null);
			}
			yield return new WaitForFixedUpdate();
			yield return new WaitForFixedUpdate();
			if (!Manager.IsLocalGame)
			{
				ReplicationView[] views = UnityEngine.Object.FindObjectsOfType(typeof(ReplicationView)) as ReplicationView[];
				for (int i = 0; i < views.Length; i++)
				{
					views[i].AllocateId();
					views[i].gameObject.SendMessage("OnViewIdAllocated", views[i], SendMessageOptions.DontRequireReceiver);
				}
			}
			Manager._allocations.Peek().ClearSceneFlag();
			Manager.RPC("1", RPCMode.All, new object[]
			{
				Manager._localP
			});
			for (;;)
			{
				bool allLoaded = true;
				if (Manager._game != null && !Manager._game.Network.IsLocal)
				{
					foreach (Player player in Manager._game.Players)
					{
						if (!Manager._doneLoading.ContainsKey(player.PlayerId))
						{
							allLoaded = false;
						}
					}
				}
				if (Manager._game == null)
				{
					break;
				}
				if (allLoaded)
				{
					goto Block_9;
				}
				yield return 1;
			}
			Debug.LogWarning("Game is null, aborting wait for level load", new object[0]);
			Block_9:
			yield return new WaitForFixedUpdate();
			Manager._doneLoading.Clear();
			if (Manager.IsHost || Manager._game == null)
			{
				Manager.RPC("7", RPCMode.All, new object[]
				{
					"OnNetworkLoadedLevel"
				});
			}
			Manager.Pop();
			Manager.IsLoadingLevel = false;
			Manager._pauseViewUpdates = false;
			yield break;
		}

		// Token: 0x06001A04 RID: 6660 RVA: 0x0006FAB8 File Offset: 0x0006DCB8
		private static void _BroadcastMessageRPC(string name)
		{
			foreach (GameObject gameObject in UnityEngine.Object.FindObjectsOfType(typeof(GameObject)))
			{
				gameObject.SendMessage(name, SendMessageOptions.DontRequireReceiver);
			}
		}

		// Token: 0x06001A05 RID: 6661 RVA: 0x0006FAFC File Offset: 0x0006DCFC
		private static void _LoadLevelCompleteRPC(uint playerId)
		{
			Manager._doneLoading[playerId] = true;
		}

		// Token: 0x0400113E RID: 4414
		private const string LoadLevelRPC = "0";

		// Token: 0x0400113F RID: 4415
		private const string LoadLevelCompleteRPC = "1";

		// Token: 0x04001140 RID: 4416
		private const string InstantiateRPC = "2";

		// Token: 0x04001141 RID: 4417
		private const string TransferSceneOwnershipRPC = "4";

		// Token: 0x04001142 RID: 4418
		private const string TransferOwnershipRPC = "5";

		// Token: 0x04001143 RID: 4419
		private const string DestroyRPC = "6";

		// Token: 0x04001144 RID: 4420
		private const string BroadcastRPC = "7";

		// Token: 0x04001145 RID: 4421
		private const string RegisterPrefabRPC = "8";

		// Token: 0x04001146 RID: 4422
		private const string PingRPC = "9";

		// Token: 0x04001147 RID: 4423
		private const uint MaxNetworkViewsPerObject = 12U;

		// Token: 0x04001148 RID: 4424
		private const uint MaxNetworkViewsPerScene = 2000U;

		// Token: 0x04001149 RID: 4425
		private const int MaxPacketSize = 512;

		// Token: 0x0400114A RID: 4426
		private const float PingFrequency = 1f;

		// Token: 0x0400114B RID: 4427
		public static Manager.InstantiateMethodDelegate InstantiateMethod = null;

		// Token: 0x0400114C RID: 4428
		private static Dictionary<ViewId, View> _viewMap = new Dictionary<ViewId, View>();

		// Token: 0x0400114D RID: 4429
		private static Dictionary<string, Manager.IRpcCaller> _rpc = new Dictionary<string, Manager.IRpcCaller>();

		// Token: 0x0400114E RID: 4430
		private static Game _game = null;

		// Token: 0x0400114F RID: 4431
		private static EB.Collections.Stack<Manager.AllocationInfo> _allocations = new EB.Collections.Stack<Manager.AllocationInfo>();

		// Token: 0x04001150 RID: 4432
		private static uint _localP;

		// Token: 0x04001151 RID: 4433
		private static uint _localN;

		// Token: 0x04001152 RID: 4434
		private static List<uint> _myIds = new List<uint>();

		// Token: 0x04001153 RID: 4435
		private static byte _viewCmd = 0;

		// Token: 0x04001154 RID: 4436
		private static byte _rpcCmd = 1;

		// Token: 0x04001155 RID: 4437
		private static byte _viewRpcCmd = 2;

		// Token: 0x04001156 RID: 4438
		private static DateTime _lastUpdate;

		// Token: 0x04001157 RID: 4439
		private static float _sinceLastPing;

		// Token: 0x04001158 RID: 4440
		private static Dictionary<uint, List<Buffer>> _reliable = new Dictionary<uint, List<Buffer>>();

		// Token: 0x04001159 RID: 4441
		private static Dictionary<uint, List<Buffer>> _unreliable = new Dictionary<uint, List<Buffer>>();

		// Token: 0x0400115A RID: 4442
		private static Dictionary<int, UnityEngine.Object> _objMap = new Dictionary<int, UnityEngine.Object>();

		// Token: 0x0400115B RID: 4443
		private static Buffer _buffer = new Buffer(262144);

		// Token: 0x0400115C RID: 4444
		private static Buffer _tmp = new Buffer(16384);

		// Token: 0x0400115D RID: 4445
		private static bool _needsFlush = false;

		// Token: 0x0400115E RID: 4446
		private static bool _pauseViewUpdates = false;

		// Token: 0x0400115F RID: 4447
		private static Dictionary<byte, Type> _serializablesIn = new Dictionary<byte, Type>();

		// Token: 0x04001160 RID: 4448
		private static Dictionary<Type, byte> _serializablesOut = new Dictionary<Type, byte>();

		// Token: 0x04001161 RID: 4449
		private static byte _serializeNext = 18;

		// Token: 0x04001162 RID: 4450
		private static Hashtable _doneLoading = new Hashtable();

		// Token: 0x0200041A RID: 1050
		private class AllocationInfo
		{
			// Token: 0x06001A07 RID: 6663 RVA: 0x0006FB38 File Offset: 0x0006DD38
			public AllocationInfo(uint p, uint n, uint m, bool s)
			{
				this._p = p;
				this._n = n;
				this._m = n + m;
				this._s = s;
			}

			// Token: 0x06001A08 RID: 6664 RVA: 0x0006FB60 File Offset: 0x0006DD60
			public ViewId Allocate()
			{
				if (this._n == this._m)
				{
					throw new Exception("Ran out of view ids: " + this.ToString());
				}
				ViewId result = default(ViewId);
				result.p = this._p;
				result.n = this._n;
				result.s = this._s;
				this._n += 1U;
				return result;
			}

			// Token: 0x06001A09 RID: 6665 RVA: 0x0006FBD4 File Offset: 0x0006DDD4
			public void ClearSceneFlag()
			{
				this._s = false;
			}

			// Token: 0x06001A0A RID: 6666 RVA: 0x0006FBE0 File Offset: 0x0006DDE0
			public override string ToString()
			{
				return string.Format("[AllocationInfo: p{0}, n{1}, m{2}, s{3}]", new object[]
				{
					this._p,
					this._n,
					this._m,
					this._s
				});
			}

			// Token: 0x04001167 RID: 4455
			private uint _p;

			// Token: 0x04001168 RID: 4456
			private uint _n;

			// Token: 0x04001169 RID: 4457
			private uint _m;

			// Token: 0x0400116A RID: 4458
			private bool _s;
		}

		// Token: 0x0200041B RID: 1051
		private interface IRpcCaller
		{
			// Token: 0x06001A0B RID: 6667
			void Invoke(object[] args);
		}

		// Token: 0x0200041C RID: 1052
		private class DelegateRpc : Manager.IRpcCaller
		{
			// Token: 0x06001A0C RID: 6668 RVA: 0x0006FC38 File Offset: 0x0006DE38
			public DelegateRpc(Delegate cb)
			{
				this._cb = cb;
			}

			// Token: 0x06001A0D RID: 6669 RVA: 0x0006FC48 File Offset: 0x0006DE48
			public void Invoke(object[] args)
			{
				if (this._cb != null)
				{
					try
					{
						this._cb.DynamicInvoke(args);
					}
					catch (Exception ex)
					{
						Debug.LogError("Exception calling delegate RPC: " + this._cb.ToString() + " " + ex.ToString(), new object[0]);
					}
				}
			}

			// Token: 0x0400116B RID: 4459
			private Delegate _cb;
		}

		// Token: 0x0200041D RID: 1053
		private class MethodRpc : Manager.IRpcCaller
		{
			// Token: 0x06001A0E RID: 6670 RVA: 0x0006FCC0 File Offset: 0x0006DEC0
			public MethodRpc(object target, string method)
			{
				this._t = target;
				this._m = method;
			}

			// Token: 0x06001A0F RID: 6671 RVA: 0x0006FCD8 File Offset: 0x0006DED8
			public void Invoke(object[] args)
			{
				if (this._t != null)
				{
					try
					{
						this._t.GetType().InvokeMember(this._m, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.InvokeMethod, null, this._t, args);
					}
					catch (Exception ex)
					{
						Debug.LogError(string.Concat(new object[]
						{
							"Failed to call ",
							this._m,
							" ",
							ex
						}), new object[0]);
					}
				}
			}

			// Token: 0x0400116C RID: 4460
			private object _t;

			// Token: 0x0400116D RID: 4461
			private string _m;
		}

		// Token: 0x0200041E RID: 1054
		private enum VarArgsType
		{
			// Token: 0x0400116F RID: 4463
			Null,
			// Token: 0x04001170 RID: 4464
			Boolean,
			// Token: 0x04001171 RID: 4465
			Byte,
			// Token: 0x04001172 RID: 4466
			Short,
			// Token: 0x04001173 RID: 4467
			UShort,
			// Token: 0x04001174 RID: 4468
			Int,
			// Token: 0x04001175 RID: 4469
			UInt,
			// Token: 0x04001176 RID: 4470
			Long,
			// Token: 0x04001177 RID: 4471
			ULong,
			// Token: 0x04001178 RID: 4472
			Single,
			// Token: 0x04001179 RID: 4473
			Double,
			// Token: 0x0400117A RID: 4474
			Object,
			// Token: 0x0400117B RID: 4475
			String,
			// Token: 0x0400117C RID: 4476
			Vector2,
			// Token: 0x0400117D RID: 4477
			Vector3,
			// Token: 0x0400117E RID: 4478
			Vector4,
			// Token: 0x0400117F RID: 4479
			Quaternion,
			// Token: 0x04001180 RID: 4480
			ViewId,
			// Token: 0x04001181 RID: 4481
			Serializable
		}

		// Token: 0x02000920 RID: 2336
		// (Invoke) Token: 0x06003C51 RID: 15441
		public delegate UnityEngine.Object InstantiateMethodDelegate(UnityEngine.Object prefab, Vector3 position, Quaternion rotation, string key);
	}
}
