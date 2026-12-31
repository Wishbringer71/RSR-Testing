# UI.SearchableConfigs

<!-- Written by function_docs.py; changes here are overwritten. -->

Bedienelemente der Einstellungen im Hauptfenster, je Art eines.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## AccentColorSearch

Setting control for the accent colour: a row of preset swatches plus a free colour, instead of a single colour field. (beschrieben)

[AccentColorSearch.cs](../../RotationSolver/UI/SearchableConfigs/AccentColorSearch.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| DrawMain() | Draws the accent colour's row with its swatches, wrapped to as many lines as the width needs, and writes the picked colour to the config. | beschrieben |

## AutoHealCheckBox

Setting control for AutoHeal: the switch and, while it is on, a table of the eight HP thresholds for healing (area or single, ability or spell, with and without a regen on the target). (beschrieben)

[AutoHealCheckBox.cs](../../RotationSolver/UI/SearchableConfigs/AutoHealCheckBox.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ConcatChildren(ISearchable\[\]) | Returns the given settings followed by the eight healing thresholds, so that the search finds these too. | beschrieben |
| CreateDragFloatSearch(string) | Creates the slider control for the Configs property with this name; throws an ArgumentException when there is none. | beschrieben |
| DrawChildren() | Draws the additional child settings passed at construction, then the table of healing thresholds for targets without and with a regen. Children attached later through AddChild are not drawn. | beschrieben |
| DrawHealthRow(string, DragFloatSearch, DragFloatSearch) | Draws one line of the healing threshold table: its label and the two sliders, for targets without and with a regen. | beschrieben |

## CheckBoxCondition

On/off setting control for config properties of type ConditionBoolean. (beschrieben)

[CheckBoxSearch.cs](../../RotationSolver/UI/SearchableConfigs/CheckBoxSearch.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Condition | = \_getter != null ? \_getter(Service.Config) : \_property.GetValue(Service.Config) as ConditionBoolean | abgeleitet |
| Value | Reads or writes the Value inside the ConditionBoolean of the current config. False, and writing does nothing, when the property holds no such object. | beschrieben |

## CheckBoxSearch

Base of the on/off setting controls: a switch row that can carry child settings, shown only while it is on, and the icon of a game action. (beschrieben)

[CheckBoxSearch.cs](../../RotationSolver/UI/SearchableConfigs/CheckBoxSearch.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AddChild(ISearchable) | Attaches a setting under this one and makes this its parent. | beschrieben |
| CheckBoxSearch(PropertyInfo, ISearchable\[\]) | Takes the linked action from the property's UI attribute and attaches the given settings as children. | beschrieben |
| Description | = Action == ActionID.None ? base.Description : Action.ToString() | abgeleitet |
| DrawChildren() | Draws the child settings in the order they were attached; called only while the switch is on. | beschrieben |
| DrawMain() | Draws the switch row, with the linked action's icon if it has one, writes a change to the config and, while it is on, draws the children in an indented group. | beschrieben |
| Value | Reads or writes the on/off state of the setting in the current config; the two derived classes supply it. | beschrieben |

## CheckBoxSearchNoCondition

On/off setting control for plain bool properties of the config, among them the per-job ones. (beschrieben)

[CheckBoxSearch.cs](../../RotationSolver/UI/SearchableConfigs/CheckBoxSearch.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Value | Reads or writes the setting in the current config, through a compiled accessor where the property allows it, otherwise by reflection. | beschrieben |

## ColorEditSearch

Setting control for colours stored as a Vector4: one swatch that opens a colour picker. (**verlässlich**)

[ColorEditSearch.cs](../../RotationSolver/UI/SearchableConfigs/ColorEditSearch.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| DrawMain() | Draws the setting's row with its colour swatch and writes a changed colour to the config. | beschrieben |
| Value | Reads or writes the colour in the current config, through a compiled accessor where the property allows it, otherwise by reflection. | beschrieben |

## DragFloatRangeSearch

Setting control for a range of two numbers stored as a Vector2 (X lowest, Y highest): a slider with two handles. Used for random delays, among others. (beschrieben)

[DragFloatRangeSearch.cs](../../RotationSolver/UI/SearchableConfigs/DragFloatRangeSearch.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| DragFloatRangeSearch(PropertyInfo) | Prepares the accessors and takes the limits from the property's Range attribute, 0 to 1 without one. | beschrieben |
| DrawMain() | Draws the range slider's row, with percentages shown times 100, and writes a change to the config. A Step in the Range attribute has no effect here. | beschrieben |
| Value | Reads or writes the range in the current config, as stored: percentages as fractions, not times 100. | beschrieben |

## DragFloatSearch

Setting control for a float: a slider within the limits of the property's Range attribute, as a full row or as a compact one for table cells. (beschrieben)

[DragFloatSearch.cs](../../RotationSolver/UI/SearchableConfigs/DragFloatSearch.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| DragFloatSearch(PropertyInfo) | Prepares the accessors and takes the limits from the property's Range attribute, 0 to 1 without one. | **verlässlich** |
| DrawCompact(float) | Draws only the slider within the given width, without label, reset mark or job check, for the healing threshold table; writes a change to the config and keeps tooltip and right-click menu. | beschrieben |
| DrawMain() | Draws the setting's row with its slider, percentages shown times 100, and writes a change to the config. | beschrieben |
| FromSlider(float) | Turns the slider's shown value back into the stored one, dividing percentages by 100; settings with a Step are rounded to four decimals. | beschrieben |
| Value | Reads or writes the number in the current config, as stored: percentages as fractions, not times 100. | beschrieben |

## DragIntRangeSearch

Setting control for a range of two whole numbers stored as a Vector2Int: a slider with two handles. No setting has that type at present. (beschrieben)

[DragIntRangeSearch.cs](../../RotationSolver/UI/SearchableConfigs/DragIntRangeSearch.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| DragIntRangeSearch(PropertyInfo) | Prepares the accessors and takes the limits from the property's Range attribute, cut to whole numbers; 0 to 1 without one. | beschrieben |
| DrawMain() | Draws the range slider's row and writes a change to the config; the unit of the Range attribute is not shown on the slider. | beschrieben |
| Value | Reads or writes the pair of whole numbers in the current config, through a compiled accessor where possible, otherwise by reflection. | beschrieben |

## DragIntSearch

Setting control for a whole number: a slider within the limits of the property's Range attribute. (beschrieben)

[DragIntSearch.cs](../../RotationSolver/UI/SearchableConfigs/DragIntSearch.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| DragIntSearch(PropertyInfo) | Prepares the accessors and takes the limits from the property's Range attribute, cut to whole numbers; 0 to 1 without one. | beschrieben |
| DrawMain() | Draws the setting's row with its slider and writes a change to the config; the unit of the Range attribute is not shown. | beschrieben |
| Value | Reads or writes the whole number in the current config, through a compiled accessor where possible, otherwise by reflection. | beschrieben |

## EnumSearch

Setting control for enums: a combo box of their translated descriptions, with a right-click menu that offers a chat command per value. (beschrieben)

[EnumSearch.cs](../../RotationSolver/UI/SearchableConfigs/EnumSearch.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| CopyCommand(string) | Puts the command on the clipboard and shows a notification that it was copied. | beschrieben |
| CreateEnumAccessors(PropertyInfo) | Returns a getter and a setter that carry the enum as an int: compiled for enum properties of Configs, plain reflection for anything else. | beschrieben |
| CreateEnumAccessorsCore\`1(PropertyInfo) | Builds the int getter and setter for one enum type from the property's accessors, by reflection where one is missing. Called only through reflection by CreateEnumAccessors. | beschrieben |
| DrawMain() | Draws the setting's row with its combo box and writes the choice to the config. A stored value the enum does not know shows as the first entry. Draws nothing for an enum without values. | beschrieben |
| DrawPopupItem(string, Action) | Draws one line of the right-click menu; a click runs the action and closes the menu. | beschrieben |
| EnsureEnumCache() | Fills the lists of enum values and their translated names on first use and again after a change of the plugin language. Names that share a value collapse into one entry. | beschrieben |
| PreparePopup() | Draws the right-click menu while it is open: reset to default and, for each enum value, running or copying the chat command that sets it. | beschrieben |
| Value | Reads or writes the enum setting in the current config as its int value; the accessors are built on first use. | beschrieben |

## ISearchable

A setting the main window can draw and its search can find; implemented by all setting controls through Searchable. (beschrieben)

[ISearchable.cs](../../RotationSolver/UI/SearchableConfigs/ISearchable.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Draw() | Draws the setting in the current ImGui window, including its child settings; also applies the changes the player makes to it. | beschrieben |
| Parent | The on/off setting this one is nested under; null at the top level. Set by CheckBoxSearch.AddChild. | beschrieben |
| PvEFilter | The jobs or roles the setting applies to in PvE; for others it is drawn struck through as unavailable, or not at all when the filter names no job. | beschrieben |
| PvPFilter | The jobs or roles the setting applies to in PvP; for others it is drawn struck through as unavailable, or not at all when the filter names no job. | beschrieben |
| SearchingKeys | The text the search compares with: name and description in the plugin's language. | beschrieben |

## JobFilter

Says for which jobs a setting is shown, built from roles and single jobs. Searchable holds one for PvE and one for PvP; a filter with neither list lets every job through. (beschrieben)

[Searchable.cs](../../RotationSolver/UI/SearchableConfigs/Searchable.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AllJobs | Returns every job the filter names, the roles expanded into their jobs first, then the single jobs, without duplicates. Empty both for a filter that lets every job through and for one that lets none through. | beschrieben |
| BuildDescription(Job\[\]) | Puts the client-language names of the given jobs, one per line, into the localized "not in job" text; a job without a sheet row appears with its enum name. | beschrieben |
| CanDraw | True when the current job passes the filter: always without lists, never with only empty lists, otherwise when the current rotation's role or the current job is listed. Without a loaded rotation any role list passes. | **verlässlich** |
| Description | Returns the localized text saying which jobs the setting is for, cached per filter type and language version; a filter built without a type builds it anew on each read. | beschrieben |
| JobFilter(JobFilterType) | Fills the role and job lists for the given filter type: None leaves both null (every job), NoJob sets an empty role list (no job). Sleep covers healers, casters and melee. | beschrieben |

## Searchable

Base of the settings rows: binds one property of Configs to its name, description, job filter, chat command, search text, reset button and right-click popup. Subclasses draw the control itself in DrawMain. (beschrieben)

[Searchable.cs](../../RotationSolver/UI/SearchableConfigs/Searchable.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Bulleted(string) | A bulleted description broken at the readable line length; BulletText would run it on in one line (A654). | 1× bestätigt |
| Command | Returns the chat command that sets this setting to its default value (not its current one); the value is left out when it formats to nothing. | beschrieben |
| ControlId | = \_controlId ??= $"##Config\_{ID}{GetHashCode()}" | abgeleitet |
| CreateGetter\`1(PropertyInfo) | Returns a typed delegate reading the property from a Configs, so no reflection runs per frame; null if it has no getter, is not declared on Configs or is not exactly of type T. | beschrieben |
| CreateSetter\`1(PropertyInfo) | Returns a typed delegate writing the property on a Configs, so no reflection runs per frame; null if it has no setter, is not declared on Configs or is not exactly of type T. | beschrieben |
| Description | = string.IsNullOrEmpty(\_ui?.Description) ? string.Empty : Loc.Get(LocalizationKey + ".Description", \_ui.Description) | abgeleitet |
| Draw() | Draws the whole row: control, side button and popup. If the job filter for the current mode (PvE or PvP) excludes the job, it draws a struck-through row instead, and nothing if the filter names no job at all. | beschrieben |
| DrawGutter() | Draws the small button beside the row: a plug with the owner's note while the setting is overridden, else, if it has a stored value, an undo arrow that resets it and offers Undo in a snackbar. | beschrieben |
| DrawMain() | Draws the setting's row with its control; each subclass supplies it and must call RecordRow, directly or through RowInteractions, for the reset button to appear. | beschrieben |
| DrawUnavailable(JobFilter, bool) | Draws the setting as a disabled, struck-through row that names the allowed jobs on hover. That text is kept per mode from the first hover on, also after a language change. | beschrieben |
| Filter | = \_ui?.Filter ?? string.Empty | abgeleitet |
| GutterSize | = 22f \* Scale | abgeleitet |
| ID | = \_property.Name | abgeleitet |
| IsJob | = \_isJob | abgeleitet |
| LabelColor | = OverrideOwner != null ? M3.Scheme.Tertiary : null | abgeleitet |
| LocalizationKey | = \_localizationKey ??= \_property.DeclaringType == null ? \_property.Name : $"{Loc.TypeKey(\_property.DeclaringType)}.{\_property.Name}" | abgeleitet |
| Name | = \_ui == null ? string.Empty : Loc.Get(LocalizationKey + ".Name", \_ui.Name) | abgeleitet |
| OnUserChanged() | Tells the config store that the user changed this setting; while an ImGui item is still active (a slider being dragged) the store commits it only after release. Does nothing without a schema entry or store. | beschrieben |
| OverrideNote(string) | Returns the localized note that the named owner (a plugin or a command) currently overrides the setting; cached until owner or language changes. | beschrieben |
| OverrideOwner | = Setting is { } setting && ConfigStore.Instance is { } store ? store.OverrideOwner(setting) : null | abgeleitet |
| PopupKey | = \_popupKey ??= $"Rotation Solver RightClicking##{ID}\_{GetHashCode()}" | abgeleitet |
| PreparePopup() | Draws the right-click popup while it is open: reset to default, for a per-job setting also reset for all jobs, and run or copy the chat command. | beschrieben |
| RecordRow(in M3RowInfo) | Remembers where the drawn row left room for the small button beside it, which DrawGutter uses in the same frame; a row without that room gets no button. | beschrieben |
| ResetToDefault() | Resets the setting through the config store, for a per-job setting only the current job's value. Without store or schema entry it copies the default value straight into the config, unless that is null. | beschrieben |
| ResetTooltip(ConfigSetting) | Returns the reset button's tooltip with the default value, for a per-job setting also with the current job; cached until job or language changes. | beschrieben |
| RowIcon | = IsJob ? FontAwesomeIcon.UserCog : FontAwesomeIcon.None | abgeleitet |
| RowInteractions(in M3RowInfo) | Adds the common behaviour to a drawn row: records its button position, shows the tooltip on hover and opens the popup on right-click. | beschrieben |
| RowLabel | Returns the setting's name, for a job-specific setting with the job appended whose value is being edited; cached per job, name and language version. | beschrieben |
| RowTooltip(in M3RowInfo, string) | Shows the description and the hint as tooltip of a hovered row, but not when the setting has no description or the row already carries any text below its name, a mere override note included. | beschrieben |
| Scale | = M3.Scale | abgeleitet |
| SearchingKeys | Returns the name and description joined by a space, which the settings search is matched against; cached until the language version changes. | beschrieben |
| Setting | Returns the config schema's entry for this property, or null if it has none. Looked up on every read until the schema is built, then kept, a null included. | beschrieben |
| ShowTooltip(bool) | Shows the description, if any, as tooltip regardless of hovering and opens the popup on right-click if the last ImGui item is hovered; the caller checks the hover. | beschrieben |
| SupportingText | Returns the text under the row's name: the description if inline descriptions are on, preceded by a note naming the owner if the setting is temporarily overridden; null if neither applies. | beschrieben |

## UnitSearchable

Base of the numeric settings rows that carry a unit and a step from their Range attribute; adds the unit to the description and formats values with it. Without the attribute: unit None, step 0. (beschrieben)

[Searchable.cs](../../RotationSolver/UI/SearchableConfigs/Searchable.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Description | Returns the setting's description with the name of its unit on a new line, or the unit's name alone if there is no description; so it is never empty. | beschrieben |
| Format(float) | Formats a value with its unit symbol: a percent value (stored as 0..1) times 100 with no decimals, or one if the step is finer than a percent; every other unit with two decimals. | beschrieben |
| SliderFormat | = (Unit == ConfigUnitType.Percent ? "%.1f" : "%.2f") + Unit.ToSymbol().Replace("%", "%%") | abgeleitet |
| SliderScale | = Unit == ConfigUnitType.Percent ? 100f : 1f | abgeleitet |
