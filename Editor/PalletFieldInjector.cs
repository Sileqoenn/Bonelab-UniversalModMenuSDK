#if UNITY_EDITOR
using SLZ.Marrow.Warehouse;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.UIElements;
using UObject = UnityEngine.Object;

[InitializeOnLoad]
static class PalletFieldInjector
{
    private static readonly Type Inspector = Type.GetType("UnityEditor.InspectorWindow, UnityEditor");
    private static List<string> LoadList = new();
    private static Pallet self;

    private static ReorderableList List;
    private static bool ListExpanded = true;
    private static ReorderableList CreateLoadList() =>
        new ReorderableList(LoadList, typeof(string), true, false, true, true)
        {
            drawElementCallback = (rect, i, active, focused) =>
            {
                EditorGUI.BeginChangeCheck();
                var picked = (GameObject)EditorGUI.ObjectField(rect, $"Element {i}", GameObjectFromGUID(LoadList[i]), typeof(GameObject), false);
                if (!EditorGUI.EndChangeCheck())
                    return;

                string guid = GetGUID(picked);
                if (!string.IsNullOrEmpty(guid) && LoadList.Contains(guid))
                    return;

                LoadList[i] = guid;
                InjectGUIDs(self, "onload", LoadList.ToArray());
            },
            onAddCallback = d => LoadList.Add(null),
            onRemoveCallback = l =>
            {
                LoadList.RemoveAt(l.index >= 0 && l.index < LoadList.Count ? l.index : LoadList.Count - 1);
                InjectGUIDs(self, "onload", LoadList.ToArray());
            },
            onReorderCallback = l => InjectGUIDs(self, "onload", LoadList.ToArray()),
        };
    private static void ResizeLoadList(int size)
    {
        while (LoadList.Count > size) LoadList.RemoveAt(LoadList.Count - 1);
        while (LoadList.Count < size) LoadList.Add(null);
        InjectGUIDs(self, "onload", LoadList.ToArray());
    }

    static PalletFieldInjector() => EditorApplication.update += EditorUpdate;
    private static void EditorUpdate()
    {
        foreach (var window in Resources.FindObjectsOfTypeAll(Inspector))
        {
            var list = ((EditorWindow)window).rootVisualElement.Query(null, "unity-inspector-editors-list").Build().First();
            if (list == null) continue;

            const string uiname = "awesomepalletdrawerPOSTDRAW";
            var injected = list.Query(uiname).Build().First();
            if (injected == null)
            {
                injected = new IMGUIContainer(() => 
                {
                    if (Selection.activeObject is Pallet pallet)
                        Draw(pallet);
                })
                { name = uiname };
                list.Add(injected);
            }

            if (list[list.childCount - 1] != injected)
                injected.BringToFront();
        }
    }
    private static GameObject GameObjectFromGUID(string guid) => guid == null ? null : AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
    private static string GetGUID(GameObject go) => go == null ? null : AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(go));

    private static List<string> GetGUIDs(Pallet pallet, string name) => pallet.Tags.Where(t => t.StartsWith(name + "-"))
                                                                            .Select(t => t.Substring(name.Length + 1))
                                                                            .Distinct()
                                                                            .ToList();
    private static void InjectGUIDs(Pallet pallet, string name, string[] guids)
    {
        Undo.RecordObject(pallet, "set" + name);

        pallet.Tags.RemoveAll(t => t.StartsWith(name + "-"));

        pallet.Tags.AddRange(guids.Where(g => g != null).Distinct().Select(g => $"{name}-{g}"));

        pallet.Tags.RemoveAll(t => t == "UniversalModMenu");
        if (pallet.Tags.Any(t => t.StartsWith("ModMenu-") || t.StartsWith("onload-")))
            pallet.Tags.Add("UniversalModMenu");

        EditorUtility.SetDirty(pallet);
    }
    private static void Draw(Pallet pallet)
    {
        EditorGUILayout.BeginVertical(EditorStyles.inspectorDefaultMargins);
        string menuguid = GetGUIDs(pallet, "ModMenu").FirstOrDefault();

        EditorGUILayout.HelpBox("This gets loaded before any \"On Scene Load\".\nThis is the only place where you ModMenu would work,\ninstantiating it or using \"On Scene Load\" will do nothing", MessageType.Info);
        EditorGUI.BeginChangeCheck();
        var picked = EditorGUILayout.ObjectField("ModMenu", GameObjectFromGUID(menuguid), typeof(GameObject), false);
        if (EditorGUI.EndChangeCheck())
            InjectGUIDs(pallet, "ModMenu", new[] { GetGUID(((GameObject)picked)) });

        var loadlist = GetGUIDs(pallet, "onload");
        if (self != pallet)
        {
            self = pallet;
            LoadList = loadlist;
        }

        List ??= CreateLoadList();
        List.list = LoadList;

        var baser = EditorGUILayout.GetControlRect();

        ListExpanded = EditorGUI.Foldout(new Rect(baser.x, baser.y, baser.width - 50, baser.height), ListExpanded, "On Scene Load", true, EditorStyles.foldoutHeader);

        int length = EditorGUI.DelayedIntField(new Rect(baser.xMax - 50, baser.y, 50, baser.height), LoadList.Count);
        if (length != LoadList.Count)
            ResizeLoadList(length);

        if (ListExpanded)
            List.DoLayoutList();

        EditorGUILayout.EndVertical();
    }
}
#endif
