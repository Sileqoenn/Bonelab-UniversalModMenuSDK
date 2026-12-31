# Universal Mod Menu SDK

SDK for a BONELAB mod that recreates [BoneLib](https://github.com/yowchap/BoneLib)'s mod menus.

## Features

- Menu system similar to bonelib's
- Spawning prefabs on scene start
- Message boxes for the player
- Mod page variable values persist between game sessions

## How to install
The Menu system and Message box manager are accesible via a custom [Noodled Events](https://github.com/holadivinus/Noodled-Events) cookbook.
Add this to your project via git in the package manager to get the cookbook
```
https://github.com/Sileqoenn/Bonelab-UniversalModMenuSDK.git
```


 !IMPORTANT!  When publishing a mod made with this, add [Universal Mod Menu](https://mod.io/g/bonelab/m/universal-mod-menu#description) as a dependency.

## How to make a menu
1. Create an empty Gameobject (for example named `ModMenuSetup`), add the UltEventHolder component.
2. Then with NoodledEvents and the new nodes make your menu.
3. Make a prefab out of that Gameobject.
4. Assign the prefab to the new Pallet field `ModMenu`<br><br>
(Node/new Pallet field documentation and examples are below)
## New Pallet fields

After installing the SDK, Pallets should have 2 new gameobject fields:

- `ModMenu`: gets spawned on scene start BUT before `On Scene Start`,
this is where you assign your `ModMenuSetup` prefab.
- `On Scene Start (list)`: these get spawned on scene start, spawn order not guaranteed.

![New fields](desc/pallet.png)

## Nodes

### Misc  
`these nodes can be called from anywhere`
- **menu.notify(Title, Message, PopupLength, Type, CustomIcon)**: shows a message box<br><br><br>

### Pages
`these nodes canonly be called inside ModMenu`
- **menu.addMainPage(Color)**: adds your mod's main page
  - >Page gets named with your mod's title, use the Name override overload to have a custom name
  - >A mod can only have 1 main page
- **menu.addMainPage(Color, Name override)**: adds your mod's main page with a custom name
- **menu.addPage(Color, Name)**: adds an unlinked page
- **menu.addPageLink(Page, Color, Name, Page to open)**: adds a button that opens another page <br><br><br>

### Elements 
`these nodes canonly be called inside ModMenu`
- **menu.addTitle(Page, Color, Title)**: adds a title to a page
- **menu.addSpacing(Page, Amount)**: adds an empty space to a page
  - >For scale amount of 5 takes up the same space as any non custom element
- **menu.addBool(Page, Color, Name, Default)**: adds a Boolean variable to a page
- **menu.addInt(Page, Color, Name, Default, Minimal, Maximal, Increment)**: adds an Integer variable to a page
- **menu.addFloat(Page, Color, Name, Default, Minimal, Maximal, Increment)**: adds a Float variable to a page
- **menu.addEnum(Page, Color, Name, Default, Values)**: adds an Enum variable to a page
  - >Values must be in this format: `"EnumVal1", "EnumVal2", "YouGetThePoint!!"`, must have more than 1 state to work 
- **menu.addFunction(Page, Color, Name)**: adds a button to a page
- **menu.addCustomElement(Page, Element)**: adds any gameobject to a page
  - >Instantiates the provided Gameobject, sets the local rotation to 0 0 0
- <br><br><br>

### Getting variable values/Callbacks
`these nodes can be called from anywhere`
- **menu.addCallback(Pallet, VarName, ImmediateInvoke)**: makes your logic run when a variable/button is changed/pressed
  - > The only way to get a variable's value (this is so mods dont spam call anything and dont tank the performance)
  - >ImmediateInvoke's intended purpose is for events that only exist to get a variable's value, if true will invoke your event as soon as the callback is added
## EXAMPLES
![Example 1](desc/example.png)
