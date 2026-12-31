#if UNITY_EDITOR
using Newtonsoft.Json;
using NoodledEvents;
using SLZ.Marrow.Warehouse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using UltEvents;
using UnityEngine;
using static NoodledEvents.CookBook.NodeDef;
using parg = UltEvents.PersistentArgument;
using pcall = UltEvents.PersistentCall;
using UObject = UnityEngine.Object;
public static class PersistentArgumentPropertySetChainCalling
{
    public static parg SetColor(this parg arg, Color c)
    {
        arg.FSetType(PersistentArgumentType.Color);
        arg.Color = c;
        return arg;
    }
    public static parg SetString(this parg arg, string str)
    {
        arg.FSetType(PersistentArgumentType.String);
        arg.String = str;
        return arg;
    }
    public static parg SetObject(this parg arg, UObject obj)
    {
        arg.FSetType(PersistentArgumentType.Object);
        arg.Object = obj;
        return arg;
    }
    public static parg SetBool(this parg arg, bool v)
    {
        arg.FSetType(PersistentArgumentType.Bool);
        arg.Bool = v;
        return arg;
    }
    public static parg SetFloat(this parg arg, float v)
    {
        arg.FSetType(PersistentArgumentType.Float);
        arg.Float = v;
        return arg;
    }
    public static parg SetInt(this parg arg, int v)
    {
        arg.FSetType(PersistentArgumentType.Int);
        arg.Int = v;
        return arg;
    }
}
namespace pleaseexception {
// stole this from https://github.com/yowchap/BoneLib/blob/main/BoneLib/BoneLib/Notifications.cs
public enum NotificationType
{
    Information = 0,
    Warning = 1,
    Error = 2,
    Success = 3,
    CustomIcon = 4
}
}

public class UniversalModMenuCookBook : CookBook
{
    public override void CollectDefs(Action<IEnumerable<NodeDef>, float> progressCallback, Action completedCallback)
    {
        List<NodeDef> allDefs = new();

        allDefs.Add(new NodeDef(this, "menu.notify(string, string, float, NotifType, Sprite)",
            inputs: () => new[] { new Pin("Exec"), new Pin("Title", typeof(string)), new Pin("Message", typeof(string)), new Pin("PopupLength", typeof(float))
                    , new Pin("Type", typeof(pleaseexception.NotificationType)), new Pin("CustomIcon", typeof(Sprite))},
            outputs: () => new[] { new Pin("Done") },
            bookTag: "notify"));
        allDefs.Add(new NodeDef(this, "menu.addMainPage(Color)",
            inputs: () => new[] { new Pin("Exec"), new Pin("Color", typeof(Color)) },
            outputs: () => new[] { new Pin("Done"), new Pin("Page", typeof(GameObject)) },
            bookTag: "addMainPage"));
        allDefs.Add(new NodeDef(this, "menu.addMainPage(Color, string)",
            inputs: () => new[] { new Pin("Exec"), new Pin("Color", typeof(Color)), new Pin("Name override", typeof(string)) },
            outputs: () => new[] { new Pin("Done"), new Pin("Page", typeof(GameObject)) },
            bookTag: "addMainPage0"));
        allDefs.Add(new NodeDef(this, "menu.addPage(Color, string)",
           inputs: () => new[] { new Pin("Exec"), new Pin("Color", typeof(Color)), new Pin("Name", typeof(string)) },
           outputs: () => new[] { new Pin("Done"), new Pin("Page", typeof(GameObject)) },
           bookTag: "addPage"));
        allDefs.Add(new NodeDef(this, "menu.addPageLink(Page, Color, string, Page)",
           inputs: () => new[] { new Pin("Exec"), new Pin("Page", typeof(GameObject)), new Pin("Color", typeof(Color)), new Pin("Name", typeof(string)),
                 new Pin("Page to open", typeof(GameObject))},
           outputs: () => new[] { new Pin("Done") },
           bookTag: "addPageLink"));
        allDefs.Add(new NodeDef(this, "menu.addCallback(Pallet, string)",
            inputs: () => new[] { new Pin("Exec"), new Pin("Pallet", typeof(Pallet)), new Pin("VarName", typeof(string)), new Pin("ImmediateInvoke", typeof(bool)) },
            outputs: () => new[] { new Pin("Done"), new Pin("OnCallbackReceived"), new Pin("CallbackValue", typeof(object)) },
            bookTag: "addCallback"));
        allDefs.Add(new NodeDef(this, "menu.addBool(Page, Color, string, bool)",
            inputs: () => new[] { new Pin("Exec"), new Pin("Page", typeof(GameObject)), new Pin("Color", typeof(Color)), new Pin("Name", typeof(string)), new Pin("Default", typeof(bool)) },
            outputs: () => new[] { new Pin("Done") },
            bookTag: "addBool"));
        allDefs.Add(new NodeDef(this, "menu.addInt(Page, Color, string, int, int, int, int)",
            inputs: () => new[] { new Pin("Exec"), new Pin("Page", typeof(GameObject)), new Pin("Color", typeof(Color)), new Pin("Name", typeof(string)), 
                new Pin("Default", typeof(int)), new Pin("Minimal", typeof(int)), new Pin("Maximal", typeof(int)), new Pin("Increment", typeof(int)) },
            outputs: () => new[] { new Pin("Done") },
            bookTag: "addInt"));
        allDefs.Add(new NodeDef(this, "menu.addFloat(Page, Color, string, float, float, float, float)",
            inputs: () => new[] { new Pin("Exec"), new Pin("Page", typeof(GameObject)), new Pin("Color", typeof(Color)), new Pin("Name", typeof(string)), 
                new Pin("Default", typeof(float)), new Pin("Minimal", typeof(float)), new Pin("Maximal", typeof(float)), new Pin("Increment", typeof(float)) },
            outputs: () => new[] { new Pin("Done") },
            bookTag: "addFloat"));
        allDefs.Add(new NodeDef(this, "menu.addEnum(Page, Color, string, int, string)",
            inputs: () => new[] { new Pin("Exec"), new Pin("Page", typeof(GameObject)), new Pin("Color", typeof(Color)), new Pin("Name", typeof(string)),
                new Pin("Default", typeof(int)), new Pin("Values", typeof(string)) },
            outputs: () => new[] { new Pin("Done") },
            bookTag: "addEnum"));
        allDefs.Add(new NodeDef(this, "menu.addFunction(Page, Color, string)",
            inputs: () => new[] { new Pin("Exec"), new Pin("Page", typeof(GameObject)), new Pin("Color", typeof(Color)), new Pin("Name", typeof(string)) },
            outputs: () => new[] { new Pin("Done") },
            bookTag: "addFunction"));
        allDefs.Add(new NodeDef(this, "menu.addTitle(Page, Color, string)",
            inputs: () => new[] { new Pin("Exec"), new Pin("Page", typeof(GameObject)), new Pin("Color", typeof(Color)), new Pin("Title", typeof(string)) },
            outputs: () => new[] { new Pin("Done") },
            bookTag: "addTitle"));
        allDefs.Add(new NodeDef(this, "menu.addSpacing(Page, float)",
            inputs: () => new[] { new Pin("Exec"), new Pin("Page", typeof(GameObject)), new Pin("Amount", typeof(float)) },
            outputs: () => new[] { new Pin("Done") },
            bookTag: "addSpacing"));
        allDefs.Add(new NodeDef(this, "menu.addCustomElement(Page, GameObject)",
            inputs: () => new[] { new Pin("Exec"), new Pin("Page", typeof(GameObject)), new Pin("Element", typeof(GameObject)) },
            outputs: () => new[] { new Pin("Done") },
            bookTag: "addCustomElement"));

        progressCallback.Invoke(allDefs, 1);
        completedCallback.Invoke();
    }
    private static readonly MethodInfo GetCachedArray = typeof(ArrayCache<object>).GetMethod("GetTempArray");
    private static readonly MethodInfo GetCallStorage = typeof(ValueHolder<UltEventHolder>).GetMethod("GetValue");
    private static readonly MethodInfo GetArrayElement = typeof(Accessors).GetMethod("GetArrayElement");
    private static readonly MethodInfo Invoke2 = typeof(Reflectors).GetMethods().First(m => m.Name == "Invoke" && m.GetParameters().Length == 2);
    private static string GetFullCallPath(string apicall) => apicall.StartsWith("$UMM.API.") ? apicall : "$UMM.API." + apicall;
    private struct InputOrConst
    {
        private parg @default;
        private NoodleDataInput input;
        public object Value => input?.Source == null ? @default : input;
        public InputOrConst(parg @default = null, NoodleDataInput input = null)
        {
            this.@default = @default;
            this.input = input;
        }
    }
    public override void CompileNode(UltEventBase evt, SerializedNode node, Transform dataRoot)
    {
        base.CompileNode(evt, node, dataRoot);
        if (evt.PersistentCallsList == null) evt.FSetPCalls(new());
        int GetSharedArgArray()
        {
            for (int i = 0; i < evt.PersistentCallsList.Count; i++)
            {
                var call = evt.PersistentCallsList[i];
                if (call.Method == GetCachedArray)
                    return i;
            }
            var created = new pcall(GetCachedArray, null);
            created.PersistentArguments[0].Int = 16;
            evt.PersistentCallsList.Add(created);
            return evt.PersistentCallsList.Count - 1;
        }
        pcall retval = null;
        int GetFromReserved(int slot)
        {
            if (slot > 5) throw new ArgumentOutOfRangeException("slot must be from 0 to 5");
            var sharedarray = GetSharedArgArray();
            if (slot == 0)
            {
                for (int i = 0; i < evt.PersistentCallsList.Count; i++)
                {
                    var call = evt.PersistentCallsList[i];
                    if (call.Method == GetArrayElement && call.PersistentArguments[0].FGetInt() == sharedarray && call.PersistentArguments[1].FGetInt() == (slot + 10))
                        return i;
                }
            }
            var created = new pcall(GetArrayElement, null);
            created.PersistentArguments[0].ToRetVal(sharedarray, typeof(Array));
            created.PersistentArguments[1].Int = slot + 10;
            evt.PersistentCallsList.Add(created);
            if (slot == 1)
                retval = created;
            return evt.PersistentCallsList.Count - 1;
        }
        int GetAPICall(string method)
        {
            var path = GetFullCallPath(method);
            for (int i = 0; i < evt.PersistentCallsList.Count; i++)
            {
                var call = evt.PersistentCallsList[i];
                if (call.Method == GetCallStorage && call.PersistentArguments[0].FGetString() == path)
                    return i;
            }

            var apicall = new pcall(GetCallStorage, null);
            apicall.PersistentArguments[0].String = path;
            evt.PersistentCallsList.Add(apicall);
            return evt.PersistentCallsList.Count - 1;
        }
        int APICall(string method, bool isvoid, params InputOrConst[] args)
        {
            if (args.Length > 10) throw new ArgumentOutOfRangeException("args.Length > 10, last 6 slots are reserved");
            var stack = GetSharedArgArray();

            for (int i = 0; i < args.Length; i++)
            {
                switch (args[i].Value)
                {
                    case NoodleDataInput input:
                        evt.PersistentCallsList.AddArraySet(stack, input, i, evt, dataRoot);
                        break;
                    case parg constant:
                        evt.PersistentCallsList.AddArraySet(stack, constant, i);
                        break;
                }
            }
            var call = GetAPICall(method);

            var fcall = new pcall(Invoke2, null);
            fcall.PersistentArguments[0].ToRetVal(GetFromReserved(0), typeof(MethodInfo));
            fcall.PersistentArguments[1].ToRetVal(call, typeof(object));
            evt.PersistentCallsList.Add(fcall);

            if (isvoid) return -1;
            return GetFromReserved(1);
        }

        switch (node.BookTag)
        {
            case "notify":
                {
                    APICall("Notify", true,
                        new InputOrConst(new parg(typeof(string)).SetString(node.DataInputs[0].DefaultStringValue), node.DataInputs[0]),
                        new InputOrConst(new parg(typeof(string)).SetString(node.DataInputs[1].DefaultStringValue), node.DataInputs[1]),
                        new InputOrConst(new parg(typeof(float)).SetFloat(node.DataInputs[2].DefaultFloatValue), node.DataInputs[2]),
                        new InputOrConst(new parg(typeof(int)).SetInt(node.DataInputs[3].DefaultIntValue), node.DataInputs[3]),
                        new InputOrConst(new parg(typeof(UObject)).FSetObject(node.DataInputs[4].DefaultObject).FSetString(typeof(Sprite).AssemblyQualifiedName), node.DataInputs[4])
                    );
                }
                break;
            case "addMainPage":
            {
                APICall("AddMainPage", false,
                    new InputOrConst(new parg(typeof(Color)).SetColor(node.DataInputs[0].DefaultColorValue), node.DataInputs[0]),
                    new InputOrConst(new parg(typeof(string)).SetString(""))
                );
            } break;
            case "addMainPage0":
            {
                APICall("AddMainPage", false,
                    new InputOrConst(new parg(typeof(Color)).SetColor(node.DataInputs[0].DefaultColorValue), node.DataInputs[0]),
                    new InputOrConst(new parg(typeof(string)).SetString(node.DataInputs[1].DefaultStringValue), node.DataInputs[1])
                );
            } break;
            case "addPage":
            {
                APICall("AddPage", false,
                    new InputOrConst(new parg(typeof(Color)).SetColor(node.DataInputs[0].DefaultColorValue), node.DataInputs[0]),
                    new InputOrConst(new parg(typeof(string)).SetString(node.DataInputs[1].DefaultStringValue), node.DataInputs[1])
                );
            } break;
            case "addPageLink":
            {
                APICall("AddPageLink", true,
                    new InputOrConst(new parg(typeof(GameObject)).SetObject(node.DataInputs[0].DefaultObject), node.DataInputs[0]),
                    new InputOrConst(new parg(typeof(Color)).SetColor(node.DataInputs[1].DefaultColorValue), node.DataInputs[1]),
                    new InputOrConst(new parg(typeof(string)).SetString(node.DataInputs[2].DefaultStringValue), node.DataInputs[2]),
                    new InputOrConst(new parg(typeof(GameObject)).SetBool(node.DataInputs[3].DefaultObject), node.DataInputs[3])
                );
            } break;
            case "addCallback":
            {
                var holder = dataRoot.StoreComp<UltEventHolder>("OnCallbackReceived");
                holder.gameObject.SetActive(true);

                APICall("AddCallback", true,
                    new InputOrConst(new parg(typeof(Pallet)).SetObject(node.DataInputs[0].DefaultObject), node.DataInputs[0]),
                    new InputOrConst(new parg(typeof(string)).SetString(node.DataInputs[1].DefaultStringValue), node.DataInputs[1]),
                    new InputOrConst(new parg(typeof(UltEventHolder)).SetObject(holder)),
                    new InputOrConst(new parg(typeof(bool)).SetBool(node.DataInputs[2].DefaultBoolValue), node.DataInputs[2])
                );

                    node.DataOutputs[0].CompEvt = holder.Event;
                node.DataOutputs[0].UseCompAsParam = true;
                node.DataOutputs[0].CompAsParam = -1;
                node.CompileNext(holder.Event, holder.transform, 1);
                } break;
            case "addBool":
            {
                APICall("AddBool", true,
                    new InputOrConst(new parg(typeof(GameObject)).SetObject(node.DataInputs[0].DefaultObject), node.DataInputs[0]),
                    new InputOrConst(new parg(typeof(Color)).SetColor(node.DataInputs[1].DefaultColorValue), node.DataInputs[1]),
                    new InputOrConst(new parg(typeof(string)).SetString(node.DataInputs[2].DefaultStringValue), node.DataInputs[2]),
                    new InputOrConst(new parg(typeof(bool)).SetBool(node.DataInputs[3].DefaultBoolValue), node.DataInputs[3])
                );
            } break;
            case "addInt":
            {
                APICall("AddInt", true,
                    new InputOrConst(new parg(typeof(GameObject)).SetObject(node.DataInputs[0].DefaultObject), node.DataInputs[0]),
                    new InputOrConst(new parg(typeof(Color)).SetColor(node.DataInputs[1].DefaultColorValue), node.DataInputs[1]),
                    new InputOrConst(new parg(typeof(string)).SetString(node.DataInputs[2].DefaultStringValue), node.DataInputs[2]),
                    new InputOrConst(new parg(typeof(int)).FSetInt(node.DataInputs[3].DefaultIntValue), node.DataInputs[3]),
                    new InputOrConst(new parg(typeof(int)).FSetInt(node.DataInputs[4].DefaultIntValue), node.DataInputs[4]),
                    new InputOrConst(new parg(typeof(int)).FSetInt(node.DataInputs[5].DefaultIntValue), node.DataInputs[5]),
                    new InputOrConst(new parg(typeof(int)).FSetInt(node.DataInputs[6].DefaultIntValue), node.DataInputs[6])
                );
            } break;
            case "addFloat":
            {
                APICall("AddFloat", true,
                    new InputOrConst(new parg(typeof(GameObject)).SetObject(node.DataInputs[0].DefaultObject), node.DataInputs[0]),
                    new InputOrConst(new parg(typeof(Color)).SetColor(node.DataInputs[1].DefaultColorValue), node.DataInputs[1]),
                    new InputOrConst(new parg(typeof(string)).SetString(node.DataInputs[2].DefaultStringValue), node.DataInputs[2]),
                    new InputOrConst(new parg(typeof(float)).SetFloat(node.DataInputs[3].DefaultFloatValue), node.DataInputs[3]),
                    new InputOrConst(new parg(typeof(float)).SetFloat(node.DataInputs[4].DefaultFloatValue), node.DataInputs[4]),
                    new InputOrConst(new parg(typeof(float)).SetFloat(node.DataInputs[5].DefaultFloatValue), node.DataInputs[5]),
                    new InputOrConst(new parg(typeof(float)).SetFloat(node.DataInputs[6].DefaultFloatValue), node.DataInputs[6])
                );
            } break;
            case "addEnum":
            {
                if (node.DataInputs[4].Source != null) throw new Exception("\"Values\" must use a constant value");

                const string separator = "‱‱";
                string[] values;
                try { values = JsonConvert.DeserializeObject<string[]>($"[{node.DataInputs[4].DefaultStringValue}]"); }
                catch (Exception) { throw new FormatException("\"Values\" was not in a correct format, correct format: \"enumexample1\", \"enumexample2\""); }
                if (values.Length < 2) throw new Exception("quantity of \"Values\" must be above 1");

                var sb = new StringBuilder();
                sb.AppendJoin(separator, values);

                APICall("AddEnum", true,
                    new InputOrConst(new parg(typeof(GameObject)).SetObject(node.DataInputs[0].DefaultObject), node.DataInputs[0]),
                    new InputOrConst(new parg(typeof(Color)).SetColor(node.DataInputs[1].DefaultColorValue), node.DataInputs[1]),
                    new InputOrConst(new parg(typeof(string)).SetString(node.DataInputs[2].DefaultStringValue), node.DataInputs[2]),
                    new InputOrConst(new parg(typeof(int)).SetInt(node.DataInputs[3].DefaultIntValue), node.DataInputs[3]),
                    new InputOrConst(new parg(typeof(string)).SetString(sb.ToString()), null)
                );
            } break;
            case "addFunction":
            {
                APICall("AddFunction", true,
                    new InputOrConst(new parg(typeof(GameObject)).SetObject(node.DataInputs[0].DefaultObject), node.DataInputs[0]),
                    new InputOrConst(new parg(typeof(Color)).SetColor(node.DataInputs[1].DefaultColorValue), node.DataInputs[1]),
                    new InputOrConst(new parg(typeof(string)).SetString(node.DataInputs[2].DefaultStringValue), node.DataInputs[2])
                );
            } break;
            case "addTitle":
            {
                APICall("AddTitle", true,
                    new InputOrConst(new parg(typeof(GameObject)).SetObject(node.DataInputs[0].DefaultObject), node.DataInputs[0]),
                    new InputOrConst(new parg(typeof(Color)).SetColor(node.DataInputs[1].DefaultColorValue), node.DataInputs[1]),
                    new InputOrConst(new parg(typeof(string)).SetString(node.DataInputs[2].DefaultStringValue), node.DataInputs[2])
                );
            } break;
            case "addSpacing":
            {
                APICall("AddSpacing", true,
                    new InputOrConst(new parg(typeof(GameObject)).SetObject(node.DataInputs[0].DefaultObject), node.DataInputs[0]),
                    new InputOrConst(new parg(typeof(float)).SetFloat(node.DataInputs[1].DefaultFloatValue), node.DataInputs[1])
                );
            } break;
            case "addCustomElement":
            {
                APICall("AddCustomElement", true,
                    new InputOrConst(new parg(typeof(GameObject)).SetObject(node.DataInputs[0].DefaultObject), node.DataInputs[0]),
                    new InputOrConst(new parg(typeof(GameObject)).SetObject(node.DataInputs[1].DefaultObject), node.DataInputs[1])
                );
            } break;
        }
        if (retval != null)
        {
            node.DataOutputs[0].CompEvt = evt;
            node.DataOutputs[0].CompCall = retval;
        }
        node.CompileNext(evt, dataRoot);
    }

    public override void PostCompile(SerializedBowl bowl)
    {
        
    }
}
#endif
