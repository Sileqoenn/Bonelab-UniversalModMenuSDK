#if UNITY_EDITOR
using System.Text.RegularExpressions;
using SLZ.Marrow.Warehouse;
using SLZ.MarrowEditor;
using UnityEditor;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEngine;

[InitializeOnLoad]
static class PalletInjectedPacker
{
    static PalletInjectedPacker() => AddressableAssetSettings.OnModificationGlobal += OnModified;
    private static void OnModified(AddressableAssetSettings settings, AddressableAssetSettings.ModificationEvent evt, object data)
    {
        if (evt != AddressableAssetSettings.ModificationEvent.EntryAdded && evt != AddressableAssetSettings.ModificationEvent.EntryMoved) return;
        if (data is not AddressableAssetEntry entry || entry.parentGroup?.Name != "Pallets" || entry.MainAsset is not Pallet pallet) return;

        AddInjected(settings, pallet);
    }
    const string grpname = "universalmodmenu";
    private static AddressableAssetGroup GetGroup(AddressableAssetSettings settings, Pallet pallet)
    {
        var group = settings.FindGroup("umm");
        if (group != null)
            return group;

        group = settings.CreateGroup(grpname, false, false, false, AddressablesManager.PackedPalletGroupTemplate.SchemaObjects);
        AddressablesManager.GroupGuidField.SetValue(group, AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(group)));

        var schema = group.GetSchema<BundledAssetGroupSchema>();
        AddressablesManager.SetCustomBuildPath(schema, AddressablesManager.EvaluateProfileValueBuildPathForPallet(pallet, AddressablesManager.ProfilePalletID));
        AddressablesManager.SetCustomLoadPath(schema, AddressablesManager.EvaluateProfileValueLoadPathForPallet(pallet, AddressablesManager.ProfilePalletID));
        return group;
    }
    private static void AddInjected(AddressableAssetSettings settings, Pallet pallet)
    {
        AddressableAssetGroup group = null;

        foreach (var tag in pallet.Tags)
        {
            if (tag == null || (!tag.StartsWith("ModMenu-") && !tag.StartsWith("onload-"))) continue;

            var split = tag.Split('-');
            if (split.Length != 2) continue;

            var guid = split[1];
            if (string.IsNullOrEmpty(AssetDatabase.GUIDToAssetPath(guid))) continue;

            group ??= GetGroup(settings, pallet);
            var added = settings.CreateOrMoveEntry(guid, group);
            added.address = "universalmenu/" + (split[0] == "onload" ? $"onload_{guid}" : split[0]);
        }

        if (group != null)
            EditorUtility.SetDirty(group);
    }
}
#endif
