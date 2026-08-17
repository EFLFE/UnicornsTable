#if UNITY_EDITOR

using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UdonSharp;
using UdonSharp.Compiler;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class UdonListCreator : EditorWindow
{
    [Serializable]
    struct ListItemData
    {
        public string Namespace;
        public string TypeName;
        public bool IsGameObject;
    }

    string targetTypeName;
    string targetNamespace;
    bool typeIsGameObject;

    string rootPath;
    string listdataJsonFile;
    List<ListItemData> listItemDataList;
    string csListItemSample;

    [MenuItem("Tools/Udon List Creator")]
    public static void RecompileAll()
    {
        var wnd = GetWindow<UdonListCreator>();
        wnd.titleContent = new GUIContent("Udon List Creator");
    }

    private void Init()
    {
        listItemDataList = new List<ListItemData>();
        rootPath = $"{Environment.CurrentDirectory}\\Assets\\Script\\List\\";
        listdataJsonFile = rootPath + "listdata.json";

        if (!File.Exists(listdataJsonFile))
            File.CreateText(listdataJsonFile);
        else
        {
            string txt = File.ReadAllText(listdataJsonFile);
            var data = JsonConvert.DeserializeObject<ListItemData[]>(txt);
            if (data != null)
                listItemDataList.AddRange(data);
        }

        // %0 = TypeName, %1 = #define IS_GAME_OBJECT, %2 = custom namespace
        csListItemSample = @"// Auto-generated
%1

using System;
using System.Runtime.CompilerServices;
using UdonSharp;
using UnityEngine;
%2

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class %0List : UdonSharpBehaviour
{
	public int Count => _count;
	public %0[] Items => _storage;

	[SerializeField] private %0[] _storage;
	private int _count;

	private UdonSharpBehaviour bindedUdonMonoBeh;
	private string bindedMethodName;

	public void Init(int initialCapacity)
	{
		_storage = new %0[initialCapacity];
	}

	/// <summary>
	/// Call bindedMethodName method in bindedUdonMonoBeh when collection changed.
	/// Used <see cref=""UdonSharpBehaviour.SendCustomEvent""/>.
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
		%0[] newBuffer = new %0[_storage.Length + extraCapacity];
		Array.Copy(_storage, newBuffer, _count);
		_storage = newBuffer;
	}

	/// <summary>
	/// Try get item or default.
	/// </summary>
	public %0 this[int index]
	{
		get
		{
			if (index >= _count || 0 > index)
			{
				return default(%0);
			}
			return _storage[index];
		}
	}

	public void Add(%0 item)
	{
		if (_count == _storage.Length)
		{
			ExpandCapacity(1);
		}
		_storage[_count] = item;
		_count++;
		CallCustomEventOnCollectionChanged();
	}

	public void Add(%0[] items)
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
	public bool Remove(%0 item) => Remove(item, false);
#endif
	/// <param name=""andDestroy""> Destroy gameObject item. Default false. </param>
	public bool Remove(%0 item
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
	
	public void Insert(int index, %0 item)
	{
		if ((uint)index > (uint)_count || index < 0)
		{
			//ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.index, ExceptionResource.ArgumentOutOfRange_ListInsert);
			UnityEngine.Debug.LogError($""{nameof(%0List)}.Insert: ThrowArgumentOutOfRangeException!"");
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
	/// <param name=""andDestroy""> Destroy gameObject item. Default false. </param>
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

		%0 firstItem = _storage[firstIndex];
		_storage[firstIndex] = _storage[secondIndex];
		_storage[secondIndex] = firstItem;
		CallCustomEventOnCollectionChanged();
	}
#if IS_GAME_OBJECT
	public void RemoveAt(int index) => RemoveAt(index, false);
#endif
	/// <summary> Swaps element awaiting for removal with last element, and then removes newly swapped last element </summary>
	/// <param name=""andDestroy""> Destroy gameObject item. Default false. </param>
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

	/// <param name=""andDestroy""> Destroy gameObject item. Default false. </param>
	/// <param name=""shrinkBuffer""> Decrease internal storage size after clearing the list? Default false. </param>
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
			_storage = new %0[ListManager.MIN_CAPACITY_EXPAND_SIZE];
		}
		CallCustomEventOnCollectionChanged();
	}

	/// <returns> True if element is present in the list, otherwise false </returns>
	public bool Contains(%0 item)
	{
		for (int index = 0; _count > index; index++)
		{
			if (_storage[index] == item) return true;
		}
		return false;
	}

	/// <returns> Index of given element if element was found, -1 if not </returns>
	public int IndexOf(%0 item)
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

	public %0 FirstOrDefault()
	{
		return _count == 0 ? default(%0) : _storage[0];
	}
}";
    }

    private void CreateGUI()
    {
        Init();
        VisualElement root = rootVisualElement;

        root.Add(new Label("Collection (click to delete):"));
        foreach (var listItemData in listItemDataList)
        {
            var btn = new Button();
            btn.clicked += () =>
            {
                var b = btn;
                for (int i = 0; i < listItemDataList.Count; i++)
                {
                    if (listItemDataList[i].TypeName == b.text)
                    {
                        listItemDataList.RemoveAt(i);
                        Refresh();
                        break;
                    }
                }
            };
            btn.name = listItemData.TypeName;
            btn.text = listItemData.TypeName;
            root.Add(btn);
        }

        root.Add(new Label("Create new:"));
        var namespaceField = new TextField("Namespace:");
        namespaceField.RegisterValueChangedCallback((t) => targetNamespace = t.newValue);
        root.Add(namespaceField);

        var textField = new TextField("Type name:");
        textField.RegisterValueChangedCallback((t) => targetTypeName = t.newValue);
        root.Add(textField);

        var toggle = new Toggle("Is GameObject:");
        toggle.RegisterValueChangedCallback(t => typeIsGameObject = t.newValue);
        root.Add(toggle);

        var button = new Button(CreateListItem);
        button.name = "Create";
        button.text = "Create";
        root.Add(button);

        var button2 = new Button(Refresh);
        button2.name = "Refresh";
        button2.text = "Refresh";
        root.Add(button2);
    }

    private void CreateListItem()
    {
        if (string.IsNullOrEmpty(targetTypeName))
            throw new Exception("Missing type name!");

        foreach (var nameItem in targetTypeName.Split(';'))
        {
            var item = new ListItemData
            {
                Namespace = targetNamespace == null ? "" : targetNamespace.Trim(),
                TypeName = nameItem.Trim(),
                IsGameObject = typeIsGameObject,
            };
            listItemDataList.Add(item);
        }
        Refresh();
    }

    private void Refresh()
    {
        var sb = new StringBuilder();

        // create cs items
        foreach (var listItemData in listItemDataList)
        {
            string fileName = rootPath + listItemData.TypeName + "List.cs";
            string csContent = csListItemSample
                .Replace("%0", listItemData.TypeName)
                .Replace("%1", listItemData.IsGameObject ? "#define IS_GAME_OBJECT" : "//#define IS_GAME_OBJECT")
                .Replace("%2", string.IsNullOrEmpty(listItemData.Namespace) ? "" : $"using {listItemData.Namespace};");

            File.WriteAllText(fileName, csContent);
            CreateUdonAsset(fileName, listItemData.TypeName + "List");
        }

        // create manager
        string fileManager = rootPath + "ListManager.cs";

        sb.Clear();
        sb.AppendLine(@"// Auto-generated
using UdonSharp;
using UnityEngine;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class ListManager : UdonSharpBehaviour
{
	public const int MIN_CAPACITY_EXPAND_SIZE = 8;

	[SerializeField] private Transform container;
	[Space]");
        foreach (var listItemData in listItemDataList)
        {
            sb.AppendLine($"\t[SerializeField] private GameObject _{listItemData.TypeName}List;");
        }

        sb.AppendLine("\tpublic void RunValidate() {");
        sb.AppendLine("\t\tif (container == null) Debug.LogError(\"ListManager container is null!\");");
        foreach (var listItemData in listItemDataList)
        {
            sb.AppendLine($"\t\tif (_{listItemData.TypeName}List == null) Debug.LogError(\"ListManager: '{listItemData.TypeName}' is null!\");");
            sb.AppendLine($"\t\telse if (_{listItemData.TypeName}List.GetComponent<{listItemData.TypeName}List>() == null) Debug.LogError(\"ListManager:  missing '{listItemData.TypeName}' component!\");");
        }
        sb.AppendLine("\t}");

        foreach (var listItemData in listItemDataList)
        {
            sb.AppendLine($"\tpublic {listItemData.TypeName}List New{listItemData.TypeName}List(int initialCapacity = MIN_CAPACITY_EXPAND_SIZE) {{");
            sb.AppendLine($"\t\tGameObject obj = Instantiate(_{listItemData.TypeName}List, container);");
            sb.AppendLine($"\t\tvar script = obj.GetComponent<{listItemData.TypeName}List>();");
            sb.AppendLine($"\t\tscript.Init(initialCapacity);");
            sb.AppendLine($"\t\treturn script;");
            sb.AppendLine("\t}");
        }
        sb.AppendLine("}");

        File.WriteAllText(fileManager, sb.ToString());
        CreateUdonAsset(fileManager, "ListManager");

        string json = JsonConvert.SerializeObject(listItemDataList.ToArray(), Formatting.Indented);
        File.WriteAllText(listdataJsonFile, json);

        AssetDatabase.Refresh();
        //UdonSharpCompilerV1.ForceCompile();
    }

    // UdonSharpBehaviourEditor.CreateUSharpScript()
    private void CreateUdonAsset(string fileName, string typeName)
    {
        string assetFile = rootPath + typeName + ".asset";
        if (File.Exists(assetFile))
            return;

        string relativePath = SanitizeScriptFilePath(fileName);
        AssetDatabase.ImportAsset(relativePath, ImportAssetOptions.ForceSynchronousImport);
        MonoScript newScript = AssetDatabase.LoadAssetAtPath<MonoScript>(relativePath);

        var newProgramAsset = CreateInstance<UdonSharpProgramAsset>();
        newProgramAsset.sourceCsScript = newScript;

        AssetDatabase.CreateAsset(newProgramAsset, relativePath + ".asset");
    }

    private static string SanitizeScriptFilePath(string file)
    {
        string fileName = Path.GetFileNameWithoutExtension(file);

        string filePath = Path.GetDirectoryName(file).Replace('\\', '/');

        string projectRoot = Path.GetDirectoryName(Application.dataPath).Replace('\\', '/');

        //make sure the path is relative to the project root
        if (filePath.StartsWith(projectRoot))
            filePath = filePath.Substring(projectRoot.Length + 1); //add 1 to remove trailing slash

        return $"{filePath}/{fileName}{Path.GetExtension(file)}";
    }

}

#endif