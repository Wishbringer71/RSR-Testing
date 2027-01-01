# UI.TeachingMode

<!-- Written by function_docs.py; changes here are overwritten. -->

Hervorhebung der nächsten Aktion auf der Kommandoleiste.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## DrawingHighlightHotbar

Draws the teaching mode highlight: a tinted frame around every visible hotbar and cross hotbar slot that holds one of the actions or items to show. Owned by HotbarHighlightManager. (beschrieben)

[DrawingHighlightHotbar.cs](../../RotationSolver/UI/TeachingMode/DrawingHighlightHotbar.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| DisposeTexture() | Frees the frame texture shared by all instances; the next instance created loads it again. | beschrieben |
| DrawingHighlightHotbar() | Registers the element for drawing and loads the game's icon frame texture as a white mask, once for all instances. If the game file is missing the texture stays null and nothing is drawn. | beschrieben |
| DrawingHighlightHotbar(Vector4, HotbarID\[\]) | Creates the highlight with a color and the initial wanted ids; these are only drawn once SetDisplayIds has been called. | beschrieben |
| FindCrossBarFrameNode(AtkComponentNode\*) | Returns the node whose rectangle is highlighted on a cross hotbar slot, recognized inside the slot's component by its width of 72; null if the expected structure is not there. | beschrieben |
| GetGrandParent(AtkComponentNode\*) | Returns the UI node two levels above a slot's icon, whose rectangle is highlighted on normal hotbars; null if either level is missing. | beschrieben |
| IsActionSlotRight(ActionManager\*, ActionBarSlot, in HotbarSlot) | True if the slot's action, after the game's adjustment to its current form, matches one of the displayed ids. | beschrieben |
| SetDisplayIds(IEnumerable\<HotbarID\>) | Replaces the ids that are actually drawn; HotbarIDs, the wanted ones, stays untouched, so the manager can delay a change on screen. | beschrieben |
| To2D() | Returns one frame image in screen coordinates for each visible hotbar slot matching a displayed id; empty without texture, displayed ids or the game's hotbar and action modules. | beschrieben |
| UpdateOnFrame() | Does nothing; the highlight is computed entirely in To2D. | beschrieben |

## HotbarAddonHelper

Finds the game's hotbar windows (ten normal bars, cross hotbar, double cross hotbars) and matches their slots with RSR's actions and items; used by highlight, disabled tint and keybind display. (**verlässlich**)

[HotbarAddonHelper.HighQuality.cs](../../RotationSolver/UI/TeachingMode/HotbarAddonHelper.HighQuality.cs) · [HotbarAddonHelper.cs](../../RotationSolver/UI/TeachingMode/HotbarAddonHelper.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AddonCount | = \_addonNames.Length | abgeleitet |
| GetAddonNames() | Collects the window names of all hotbars from the client structs' attributes, in the order normal bars, cross hotbar, double cross hotbars; the other methods' addon indexes rely on this order. | beschrieben |
| GetGeneralActionHotbarID(IBaseAction) | Returns the general action entry that triggers the action, from a lookup built out of the game sheet on first use; null if there is none or the sheet is unavailable. | beschrieben |
| GetHotbarAddon(int) | = Svc.GameGui.GetAddonByName(\_addonNames\[index\], 1) | abgeleitet |
| GetHotbarAddons(List\<nint\>) | Refills the list with the addresses of all hotbar windows that currently exist, hidden ones included; missing ones are left out, so positions do not match the addon index. | beschrieben |
| GetHotbarID(IAction?) | Returns the slot type and id to look for on the hotbars: an item, a general action (categories 10 and 11) or the action's adjusted id. Null for null, other kinds, or a general action the sheet does not know. | beschrieben |
| IsSlotMatch(uint, in HotbarSlot, HotbarID) | True if the slot holds the wanted entry: type and id must agree, high-quality items counting as their normal item; a PvP combo slot matches by the action it currently shows. | beschrieben |
| IsVisible(AtkResNode\*) | True if the UI node and all its parents are visible; also true for a null node. | **verlässlich** |
| IsVisible(AtkUnitBase\*) | = unit != null && unit-\>IsVisible && unit-\>VisibilityFlags != 1 && IsVisible(unit-\>RootNode) | abgeleitet |
| SlotActionId(uint, HotbarSlotType) | The id a hotbar slot shows, comparable with RSR's: the game numbers a high-quality item apart from the normal one, RSR names both by the normal one (A1299). | 1× bestätigt |
| TryGetRaptureHotbarIndex(nint, int, RaptureHotbarModule\*, out int) | Translates a hotbar window into the index of the hotbar data it shows; the cross hotbars report the set they currently display. False if that index lies outside the module's hotbars. | beschrieben |
| TryMatchPvPCombo(in HotbarSlot, uint, out bool) | Returns whether the slot holds a PvP combo; isMatch says whether the slot currently shows the given action, and is set whatever the return value. | beschrieben |

## HotbarDisabledColor

Tints the hotbar icons of actions switched off in RSR by writing the color into the game's own icon nodes, and restores them to white; active only with ReddenDisabledHotbarActions. (beschrieben)

[HotbarDisabledColor.cs](../../RotationSolver/UI/TeachingMode/HotbarDisabledColor.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ApplyFrame() | Tints the icons of disabled actions on all visible hotbars with HotbarDisabledTintColor and whitens all other action icons, at most every 100 ms. | beschrieben |
| ApplyIconReddening(AtkComponentIcon\*, bool, byte, byte, byte) | Sets an icon image's color to the given tint, or to plain white if it is not to be reddened; does nothing without an image. | beschrieben |
| CollectDisabledActionIds() | Refills the set of base ids of all actions of the current rotation and duty rotation that are switched off; items are ignored. | beschrieben |
| Reset() | Sets the hotbar icons back to white if a tint was applied, and lets the next ApplyFrame run without waiting. | beschrieben |
| ResetAllHotbarIconColors() | Sets every icon on every existing hotbar to white, hidden bars and slots without an action included. | beschrieben |
| ResetOnUnload() | Removes the tint while the plugin unloads, on the framework thread and waiting at most a second for it; errors are only logged. | beschrieben |

## HotbarHighlightManager

Holds the teaching mode highlight: takes the ids of RSR's next action, spaces out quick changes so each stays visible, and provides the drawings for the overlay window. (beschrieben)

[HotbarHighlightManager.cs](../../RotationSolver/UI/TeachingMode/HotbarHighlightManager.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ClearElements() | Removes the highlight at once, together with all changes still waiting to be shown. | beschrieben |
| Dispose() | Disposes every registered overlay element, drops the highlight and frees its texture. | beschrieben |
| GetDrawingOrder(object) | = drawing switch { PolylineDrawing poly =\> poly.\_thickness == 0 ? 0 : 1, ImageDrawing =\> 1, \_ =\> 2, } | abgeleitet |
| HighlightColor | Reads or sets the color of the highlight; before Init and after Dispose it reads as white and setting it does nothing. | beschrieben |
| HotbarIDs | = \_highLight?.HotbarIDs ?? \[\] | abgeleitet |
| Init() | Creates the highlight in the configured teaching color, which also loads its texture, and takes over the settings. | beschrieben |
| SameIds(HashSet\<HotbarID\>, HotbarID\[\]) | True if both hold the same ids regardless of order; the array must be free of duplicates. | beschrieben |
| UpdateElements() | Queues a changed set of ids, shows the next one once the current has been visible for its minimum time, and rebuilds the drawings at a limited rate. If changes come faster, the oldest waiting ones are dropped. | beschrieben |
| UpdateSettings() | Takes over the highlight color and enables the drawing if teaching mode or the disabled-action tint is on, RSR is activated and the game state is valid. Called each cycle only while teaching mode is on. | beschrieben |

## HotbarID

Identifies what a hotbar slot holds: the slot type (action, item, general action) and its row id. Used to match RSR's next action with slots for highlight and keybind. (beschrieben)

[DrawingHighlightHotbar.cs](../../RotationSolver/UI/TeachingMode/DrawingHighlightHotbar.cs)

## HotbarKeybindHelper

Finds the key bound to RSR's next action on the hotbars, for the next action window; computed in the framework update and read while drawing. (beschrieben)

[HotbarKeybindHelper.cs](../../RotationSolver/UI/TeachingMode/HotbarKeybindHelper.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| BuildSlotInputIds() | Builds the table of input ids for bar and slot (ten bars of twelve slots) from the enum names; an entry the client structs do not know is null. | beschrieben |
| CleanHint(string) | Strips brackets and spaces from the game's keybind hint; returns empty if it contains control or private-use characters, such as gamepad symbols. | beschrieben |
| FindKeybind(IAction) | Returns the key text of the first visible hotbar slot that holds the action and has one: the slot's own hint, on normal hotbars else the bound key. Empty if no such slot exists. | beschrieben |
| FormatKeySetting(KeySetting) | Writes a key with its modifiers in front, in the order Shift-, Ctrl-, Alt-. | beschrieben |
| GetBoundKeyText(int, int) | Returns the first key bound to a slot of a normal hotbar (both indexes from 0) in the game's keybind settings, modifiers included; empty if none is bound. | beschrieben |
| GetKeybind(IAction?) | Returns the keybind text found in the last update, but only for that very action object; empty for any other action, null or without a binding. | beschrieben |
| GetKeyName(SeVirtualKey) | Returns a readable name for a game key: Dalamud's name for codes below 128 or codes the game's enum does not define, else the enum name. | beschrieben |
| Update() | Looks up the keybind of the next action and publishes it for GetKeybind; results are cached for a quarter second. Clears everything if the next action window or its keybind display is off or there is no next action. | beschrieben |

## HotbarKeybindHelper.KeybindEntry

The next action together with its keybind text, replaced as one object so that text and action always belong together. (beschrieben)

[HotbarKeybindHelper.cs](../../RotationSolver/UI/TeachingMode/HotbarKeybindHelper.cs)

## IDrawing2D

An element the overlay window draws on the screen, such as the hotbar highlight; collected by HotbarHighlightManager. (beschrieben)

[DrawingHighlightHotbar.cs](../../RotationSolver/UI/TeachingMode/DrawingHighlightHotbar.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Draw() | Draws the element into the draw list of the current ImGui window, so it must run while the overlay window is being drawn. | beschrieben |

## ImageDrawing

Overlay element that draws a tinted texture, or a part of it, into a screen rectangle; used for the hotbar highlight frames. (beschrieben)

[DrawingHighlightHotbar.cs](../../RotationSolver/UI/TeachingMode/DrawingHighlightHotbar.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Draw() | ImGui.GetWindowDrawList().AddImage(\_texture.Handle, \_pt1, \_pt2, \_uv1, \_uv2, \_col); | abgeleitet |
| ImageDrawing(IDalamudTextureWrap, Vector2, Vector2, Vector2, Vector2, uint) | Creates an image from the screen rectangle pt1 to pt2 that shows only the texture part between uv1 and uv2 (0..1), tinted with the packed color. | beschrieben |

## PolylineDrawing

Overlay element made of connected points: filled if the thickness is 0, a closed line if positive, an open line of its absolute value if negative. Nothing in this repository creates one. (beschrieben)

[DrawingHighlightHotbar.cs](../../RotationSolver/UI/TeachingMode/DrawingHighlightHotbar.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Draw() | Draws the points into the current ImGui window as filled shape, closed line or open line depending on the thickness being zero, positive or negative; nothing with fewer than two points. | beschrieben |
