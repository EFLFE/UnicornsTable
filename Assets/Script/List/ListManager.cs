// Auto-generated
using UdonSharp;
using UnityEngine;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class ListManager : UdonSharpBehaviour
{
	public const int MIN_CAPACITY_EXPAND_SIZE = 8;

	[SerializeField] private Transform container;
	[Space]
	[SerializeField] private GameObject _GameObjectList;
	[SerializeField] private GameObject _CardList;
	[SerializeField] private GameObject _SlotObjectList;
	[SerializeField] private GameObject _ArrowList;
	[SerializeField] private GameObject _ArrowNetDataList;
	[SerializeField] private GameObject _StringList;
	[SerializeField] private GameObject _ByteList;
	[SerializeField] private GameObject _Int32List;
	[SerializeField] private GameObject _PlayerPlaceList;
	[SerializeField] private GameObject _EventContextList;
	public void RunValidate() {
		if (container == null) Debug.LogError("ListManager container is null!");
		if (_GameObjectList == null) Debug.LogError("ListManager: 'GameObject' is null!");
		else if (_GameObjectList.GetComponent<GameObjectList>() == null) Debug.LogError("ListManager:  missing 'GameObject' component!");
		if (_CardList == null) Debug.LogError("ListManager: 'Card' is null!");
		else if (_CardList.GetComponent<CardList>() == null) Debug.LogError("ListManager:  missing 'Card' component!");
		if (_SlotObjectList == null) Debug.LogError("ListManager: 'SlotObject' is null!");
		else if (_SlotObjectList.GetComponent<SlotObjectList>() == null) Debug.LogError("ListManager:  missing 'SlotObject' component!");
		if (_ArrowList == null) Debug.LogError("ListManager: 'Arrow' is null!");
		else if (_ArrowList.GetComponent<ArrowList>() == null) Debug.LogError("ListManager:  missing 'Arrow' component!");
		if (_ArrowNetDataList == null) Debug.LogError("ListManager: 'ArrowNetData' is null!");
		else if (_ArrowNetDataList.GetComponent<ArrowNetDataList>() == null) Debug.LogError("ListManager:  missing 'ArrowNetData' component!");
		if (_StringList == null) Debug.LogError("ListManager: 'String' is null!");
		else if (_StringList.GetComponent<StringList>() == null) Debug.LogError("ListManager:  missing 'String' component!");
		if (_ByteList == null) Debug.LogError("ListManager: 'Byte' is null!");
		else if (_ByteList.GetComponent<ByteList>() == null) Debug.LogError("ListManager:  missing 'Byte' component!");
		if (_Int32List == null) Debug.LogError("ListManager: 'Int32' is null!");
		else if (_Int32List.GetComponent<Int32List>() == null) Debug.LogError("ListManager:  missing 'Int32' component!");
		if (_PlayerPlaceList == null) Debug.LogError("ListManager: 'PlayerPlace' is null!");
		else if (_PlayerPlaceList.GetComponent<PlayerPlaceList>() == null) Debug.LogError("ListManager:  missing 'PlayerPlace' component!");
		if (_EventContextList == null) Debug.LogError("ListManager: 'EventContext' is null!");
		else if (_EventContextList.GetComponent<EventContextList>() == null) Debug.LogError("ListManager:  missing 'EventContext' component!");
	}
	public GameObjectList NewGameObjectList(int initialCapacity = MIN_CAPACITY_EXPAND_SIZE) {
		GameObject obj = Instantiate(_GameObjectList, container);
		var script = obj.GetComponent<GameObjectList>();
		script.Init(initialCapacity);
		return script;
	}
	public CardList NewCardList(int initialCapacity = MIN_CAPACITY_EXPAND_SIZE) {
		GameObject obj = Instantiate(_CardList, container);
		var script = obj.GetComponent<CardList>();
		script.Init(initialCapacity);
		return script;
	}
	public SlotObjectList NewSlotObjectList(int initialCapacity = MIN_CAPACITY_EXPAND_SIZE) {
		GameObject obj = Instantiate(_SlotObjectList, container);
		var script = obj.GetComponent<SlotObjectList>();
		script.Init(initialCapacity);
		return script;
	}
	public ArrowList NewArrowList(int initialCapacity = MIN_CAPACITY_EXPAND_SIZE) {
		GameObject obj = Instantiate(_ArrowList, container);
		var script = obj.GetComponent<ArrowList>();
		script.Init(initialCapacity);
		return script;
	}
	public ArrowNetDataList NewArrowNetDataList(int initialCapacity = MIN_CAPACITY_EXPAND_SIZE) {
		GameObject obj = Instantiate(_ArrowNetDataList, container);
		var script = obj.GetComponent<ArrowNetDataList>();
		script.Init(initialCapacity);
		return script;
	}
	public StringList NewStringList(int initialCapacity = MIN_CAPACITY_EXPAND_SIZE) {
		GameObject obj = Instantiate(_StringList, container);
		var script = obj.GetComponent<StringList>();
		script.Init(initialCapacity);
		return script;
	}
	public ByteList NewByteList(int initialCapacity = MIN_CAPACITY_EXPAND_SIZE) {
		GameObject obj = Instantiate(_ByteList, container);
		var script = obj.GetComponent<ByteList>();
		script.Init(initialCapacity);
		return script;
	}
	public Int32List NewInt32List(int initialCapacity = MIN_CAPACITY_EXPAND_SIZE) {
		GameObject obj = Instantiate(_Int32List, container);
		var script = obj.GetComponent<Int32List>();
		script.Init(initialCapacity);
		return script;
	}
	public PlayerPlaceList NewPlayerPlaceList(int initialCapacity = MIN_CAPACITY_EXPAND_SIZE) {
		GameObject obj = Instantiate(_PlayerPlaceList, container);
		var script = obj.GetComponent<PlayerPlaceList>();
		script.Init(initialCapacity);
		return script;
	}
	public EventContextList NewEventContextList(int initialCapacity = MIN_CAPACITY_EXPAND_SIZE) {
		GameObject obj = Instantiate(_EventContextList, container);
		var script = obj.GetComponent<EventContextList>();
		script.Init(initialCapacity);
		return script;
	}
}
