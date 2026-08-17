// Auto-generated
#define IS_GAME_OBJECT

using System;
using System.Runtime.CompilerServices;
using UdonSharp;
using UnityEngine;


[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class ArrowNetDataList : UdonSharpBehaviour
{
	public int Count => _count;
	public ArrowNetData[] Items => _storage;

	[SerializeField] private ArrowNetData[] _storage;
	private int _count;

	private UdonSharpBehaviour bindedUdonMonoBeh;
	private string bindedMethodName;

	public void Init(int initialCapacity)
	{
		_storage = new ArrowNetData[initialCapacity];
	}

	/// <summary>
	/// Call bindedMethodName method in bindedUdonMonoBeh when collection changed.
	/// Used <see cref="UdonSharpBehaviour.SendCustomEvent"/>.
	/// </summary>
	public void BindCustomEventOnCollectionChanged(UdonSharpBehaviour bindedUdonMonoBeh, string bindedMethodName)
	{
		this.bindedUdonMonoBeh = bindedUdonMonoBeh;
		this.bindedMethodName = bindedMethodName;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void CallCustomEventOnCollectionChanged()
	{
		if (bindedUdonMonoBeh != null)
			bindedUdonMonoBeh.SendCustomEvent(bindedMethodName);
	}

	public void EnsureCapacity(int targetCapacity)
	{
		int diff = targetCapacity - _storage.Length;
		if (0 >= diff) return;
		ExpandCapacity(diff);
	}

	private void ExpandCapacity(int extraCapacity)
	{
		if (ListManager.MIN_CAPACITY_EXPAND_SIZE > extraCapacity)
		{
			extraCapacity = ListManager.MIN_CAPACITY_EXPAND_SIZE;
		}
		else if ((_storage.Length / 8) > extraCapacity)
		{
			extraCapacity = _storage.Length / 8;
		}
		ArrowNetData[] newBuffer = new ArrowNetData[_storage.Length + extraCapacity];
		Array.Copy(_storage, newBuffer, _count);
		_storage = newBuffer;
	}

	/// <summary>
	/// Try get item or default.
	/// </summary>
	public ArrowNetData this[int index]
	{
		get
		{
			if (index >= _count || 0 > index)
			{
				return default(ArrowNetData);
			}
			return _storage[index];
		}
	}

	public void Add(ArrowNetData item)
	{
		if (_count == _storage.Length)
		{
			ExpandCapacity(1);
		}
		_storage[_count] = item;
		_count++;
		CallCustomEventOnCollectionChanged();
	}

	public void Add(ArrowNetData[] items)
	{
		if (items == null) return;
		int newSize = _count + items.Length;
		if (newSize > _storage.Length)
		{
			ExpandCapacity(items.Length);
		}
		Array.Copy(items, 0, _storage, _count, items.Length);
		_count += items.Length;
		CallCustomEventOnCollectionChanged();
	}
#if IS_GAME_OBJECT
	public bool Remove(ArrowNetData item) => Remove(item, false);
#endif
	/// <param name="andDestroy"> Destroy gameObject item. Default false. </param>
	public bool Remove(ArrowNetData item
#if IS_GAME_OBJECT
		,bool andDestroy
#endif
		)
	{
		for (int index = 0; _count > index; index++)
		{
			if (ReferenceEquals(item, _storage[index]))
			{
				RemoveAt(index
#if IS_GAME_OBJECT
					,andDestroy
#endif
					);
				return true;
			}
		}
		return false;
	}
	
	public void Insert(int index, ArrowNetData item)
	{
		if ((uint)index > (uint)_count || index < 0)
		{
			//ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.index, ExceptionResource.ArgumentOutOfRange_ListInsert);
			UnityEngine.Debug.LogError($"{nameof(ArrowNetDataList)}.Insert: ThrowArgumentOutOfRangeException!");
		}
		if (_count == _storage.Length) 
			ExpandCapacity(1);
		if (index < _count)
			Array.Copy(_storage, index, _storage, index + 1, _count - index);
		_storage[index] = item;
		_count++;
	}
#if IS_GAME_OBJECT
	public void RemoveLast() => RemoveLast(false);
#endif
	/// <param name="andDestroy"> Destroy gameObject item. Default false. </param>
	public void RemoveLast(
#if IS_GAME_OBJECT
		bool andDestroy
#endif
		)
	{
		if (_count == 0) return;
		_count--;
#if IS_GAME_OBJECT
		if (andDestroy)
			Destroy(_storage[_count].gameObject);
#endif
		_storage[_count] = default;
		CallCustomEventOnCollectionChanged();
	}

	public void Swap(int firstIndex, int secondIndex)
	{
		if (firstIndex == secondIndex || firstIndex < 0 || secondIndex < 0 || firstIndex >= _count || secondIndex >= _count)
			return;

		ArrowNetData firstItem = _storage[firstIndex];
		_storage[firstIndex] = _storage[secondIndex];
		_storage[secondIndex] = firstItem;
		CallCustomEventOnCollectionChanged();
	}
#if IS_GAME_OBJECT
	public void RemoveAt(int index) => RemoveAt(index, false);
#endif
	/// <summary> Swaps element awaiting for removal with last element, and then removes newly swapped last element </summary>
	/// <param name="andDestroy"> Destroy gameObject item. Default false. </param>
	public void RemoveAt(int index
#if IS_GAME_OBJECT
		, bool andDestroy
#endif
		)
	{
		if (0 > index || index >= _count)
		{
			return;
		}
#if IS_GAME_OBJECT
		if (andDestroy)
		{
			var item = _storage[index];
			Destroy(item.gameObject);
		}
#endif
		_count--;
		_storage[index] = _storage[_count];
		_storage[_count] = default;
		CallCustomEventOnCollectionChanged();
	}

	public void Clear() => Clear(false
#if IS_GAME_OBJECT
		,false
#endif
		);

	/// <param name="andDestroy"> Destroy gameObject item. Default false. </param>
	/// <param name="shrinkBuffer"> Decrease internal storage size after clearing the list? Default false. </param>
	public void Clear(bool shrinkBuffer
#if IS_GAME_OBJECT
		, bool andDestroy
#endif
		)
	{
#if IS_GAME_OBJECT
		if (andDestroy)
		{
			for (int i = 0; i < _count; i++)
			{
				var item = _storage[i];
				Destroy(item.gameObject);
			}
		}
#endif

		Array.Clear(_storage, 0, _count);
		_count = 0;
		if (shrinkBuffer)
		{
			_storage = new ArrowNetData[ListManager.MIN_CAPACITY_EXPAND_SIZE];
		}
		CallCustomEventOnCollectionChanged();
	}

	/// <returns> True if element is present in the list, otherwise false </returns>
	public bool Contains(ArrowNetData item)
	{
		for (int index = 0; _count > index; index++)
		{
			if (_storage[index] == item) return true;
		}
		return false;
	}

	/// <returns> Index of given element if element was found, -1 if not </returns>
	public int IndexOf(ArrowNetData item)
	{
		for (int index = 0; _count > index; index++)
		{
			if (_storage[index] == item) return index;
		}
		return -1;
	}

	public void Shuffle(URandom rnd)
	{
		int j = _count;
		while (j > 1)
		{
			j--;
			int i = rnd.Next(j + 1);
			var value = _storage[i];
			_storage[i] = _storage[j];
			_storage[j] = value;
		}
	}

	public ArrowNetData FirstOrDefault()
	{
		return _count == 0 ? default(ArrowNetData) : _storage[0];
	}
}