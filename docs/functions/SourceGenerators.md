# SourceGenerators

<!-- Written by function_docs.py; changes here are overwritten. -->

Codeerzeuger im Bau: Einstellungen, Übersetzungen, eingebettete Rotationsdaten, Prüfung der Startreihenfolge.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## SourceGenerators:ConditionBoolGenerator

Source generator for creating properties from fields marked with the ConditionBoolAttribute. (1× bestätigt)

[ConditionBoolGenerator.cs](../../RotationSolver.SourceGenerators/ConditionBoolGenerator.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Execute(SourceProductionContext, ImmutableArray\<ConditionBoolModel?\>) | Reports the warnings of faulty fields and writes one source file per containing type, with a ConditionBoolean property for each valid field that takes the field as its default. | beschrieben |
| GenerateClassCode(string, ImmutableArray\<TypeHierarchyPart\>, List\<string\>) | Returns the source of the partial type, nested in its namespace and enclosing types, with the given property texts as members. | beschrieben |
| Initialize(IncrementalGeneratorInitializationContext) | Initializes the incremental generator. | 1× bestätigt |
| Transform(GeneratorAttributeSyntaxContext) | Reads one field marked with ConditionBool into a model. Returns a model carrying warning RS001 when the name is already in Pascal case or RS002 when the type is not bool, and null when the node is no field. | beschrieben |

## SourceGenerators:ConditionBoolGenerator.ConditionBoolModel

Holds what the ConditionBool generator needs for one marked field: namespace, enclosing types, field and property name, copied attributes, or the diagnostic to report instead. Compares by value so that unchanged fields are not generated again. (beschrieben)

[ConditionBoolGenerator.cs](../../RotationSolver.SourceGenerators/ConditionBoolGenerator.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ConditionBoolModel(string, ImmutableArray\<TypeHierarchyPart\>, string, string, ImmutableArray\<string\>, DiagnosticSpec?) | Stores the data of one marked field as given; with a diagnostic set, the field is only reported and no property is generated for it. | beschrieben |
| Equals(ConditionBoolModel?) | True when all parts, including the diagnostic and both lists in order, are equal; false for null. | beschrieben |
| Equals(object?) | = Equals(obj as ConditionBoolModel) | abgeleitet |
| GetHashCode() | Combines the hashes of the same parts that Equals compares, including the contents of both lists. | beschrieben |

## SourceGenerators:DiagnosticSpec

Holds a diagnostic as plain values - id, file, position and an optional argument - so that generator models can be compared and cached without keeping a syntax tree; ToLocation rebuilds the place. (beschrieben)

[Util.cs](../../RotationSolver.SourceGenerators/Util.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| DiagnosticSpec(string, Location, string?) | Copies path and position out of the location; a location without a file gets an empty path, which ToLocation turns into no location. | beschrieben |
| Equals(DiagnosticSpec) | = Id == other.Id && FilePath == other.FilePath && TextSpan.Equals(other.TextSpan) && LineSpan.Equals(other.LineSpan) && Arg == other.Arg | abgeleitet |
| Equals(object?) | = obj is DiagnosticSpec other && Equals(other) | abgeleitet |
| GetHashCode() | Combines the hashes of all parts that Equals compares; a missing argument counts as 0. | beschrieben |
| ToLocation() | = string.IsNullOrEmpty(FilePath) ? Location.None : Location.Create(FilePath, TextSpan, LineSpan) | abgeleitet |

## SourceGenerators:FlatJson

Minimal JSON reader and writer for a single object of string keys and string values, used for the localization files. Reading throws FormatException on anything nested or not a string. (beschrieben)

[FlatJson.cs](../../RotationSolver.SourceGenerators/FlatJson.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AppendString(StringBuilder, string) | Appends the value as a quoted JSON string, escaping quotes, backslashes and control characters; other characters, non-ASCII included, are written as they are. | beschrieben |
| Expect(string, ref int, char) | Moves the index past the expected character; throws FormatException when another character or the end of the text is there. | beschrieben |
| Parse(string) | Reads a flat JSON object of strings into an ordinal dictionary. The last value of a repeated key wins and text after the closing brace is ignored; throws FormatException on any other structure. | beschrieben |
| Peek(string, int) | = index \< text.Length ? text\[index\] : throw new FormatException("Unexpected end of JSON.") | abgeleitet |
| ReadString(string, ref int) | Reads the quoted JSON string at the index, resolves its escapes and leaves the index behind the closing quote; throws FormatException on a missing quote, an unknown escape or the end of the text. | **verlässlich** |
| SkipWhitespace(string, ref int) | Moves the index past whitespace and byte order marks, up to the end of the text at most. | beschrieben |
| Write(IEnumerable\<KeyValuePair\<string, string\>\>) | Returns the entries as an indented JSON object, one per line, in the order given and with a line break at the end; no entries give an empty object. | beschrieben |

## SourceGenerators:JobChoiceConfigGenerator

Source generator for fields marked with JobChoiceConfig: creates a property whose value is stored per job and per chosen rotation, with separate rotation choices for PvE and PvP. Warns with RS004 when the field name is already in Pascal case. (beschrieben)

[JobChoiceConfigGenerator.cs](../../RotationSolver.SourceGenerators/JobChoiceConfigGenerator.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Execute(SourceProductionContext, ImmutableArray\<JobChoiceConfigModel?\>) | Reports the naming warnings and writes one source file per containing type. | beschrieben |
| Initialize(IncrementalGeneratorInitializationContext) | Registers the generator for fields of classes and structs that carry JobChoiceConfig; all of them are collected and written in one step. | beschrieben |
| Transform(GeneratorAttributeSyntaxContext) | Reads one field marked with JobChoiceConfig into a model. Returns a model carrying warning RS004 when the name is already in Pascal case, and null when the node is no field or its type cannot be resolved. | beschrieben |

## SourceGenerators:JobChoiceConfigGenerator.JobChoiceConfigModel

Holds what the JobChoiceConfig generator needs for one marked field: namespace, enclosing types, names, type, whether it can be created with new, copied attributes, or the diagnostic to report instead. Compares by value so that unchanged fields are not generated again. (**verlässlich**)

[JobChoiceConfigGenerator.cs](../../RotationSolver.SourceGenerators/JobChoiceConfigGenerator.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Equals(JobChoiceConfigModel?) | True when all parts, including the diagnostic and both lists in order, are equal; false for null. | beschrieben |
| Equals(object?) | = Equals(obj as JobChoiceConfigModel) | abgeleitet |
| GetHashCode() | Combines the hashes of the same parts that Equals compares, including the contents of both lists. | beschrieben |
| JobChoiceConfigModel(string, ImmutableArray\<TypeHierarchyPart\>, string, string, string, bool, ImmutableArray\<string\>, DiagnosticSpec?) | Stores the data of one marked field as given; with a diagnostic set, the field is only reported and no property is generated for it. | beschrieben |

## SourceGenerators:JobConfigGenerator

Source generator for creating job configuration properties. (1× bestätigt)

[JobConfigGenerator.cs](../../RotationSolver.SourceGenerators/JobConfigGenerator.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Execute(SourceProductionContext, ImmutableArray\<JobConfigModel?\>) | Reports the naming warnings and writes one source file per containing type. | beschrieben |
| Initialize(IncrementalGeneratorInitializationContext) | Initializes the generator. | 1× bestätigt |
| Transform(GeneratorAttributeSyntaxContext) | Reads one field marked with JobConfig into a model. Returns a model carrying warning RS003 when the name is already in Pascal case, and null when the node is no field or its type cannot be resolved. | beschrieben |

## SourceGenerators:JobConfigGenerator.JobConfigModel

Holds what the JobConfig generator needs for one marked field: namespace, enclosing types, names, type, whether it can be created with new, copied attributes, or the diagnostic to report instead. Compares by value so that unchanged fields are not generated again. (beschrieben)

[JobConfigGenerator.cs](../../RotationSolver.SourceGenerators/JobConfigGenerator.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Equals(JobConfigModel?) | True when all parts, including the diagnostic and both lists in order, are equal; false for null. | beschrieben |
| Equals(object?) | = Equals(obj as JobConfigModel) | abgeleitet |
| GetHashCode() | Combines the hashes of the same parts that Equals compares, including the contents of both lists. | **verlässlich** |
| JobConfigModel(string, ImmutableArray\<TypeHierarchyPart\>, string, string, string, bool, ImmutableArray\<string\>, DiagnosticSpec?) | Stores the data of one marked field as given; with a diagnostic set, the field is only reported and no property is generated for it. | beschrieben |

## SourceGenerators:LocalizationGenerator

Source generator that collects every translatable text of the code, checks it against en.json and the translation files, reports gaps as warnings RS005 to RS008 (RS009 as an error), and writes the translations into the LocalizationTables class. (beschrieben)

[LocalizationGenerator.Fork.cs](../../RotationSolver.SourceGenerators/LocalizationGenerator.Fork.cs) · [LocalizationGenerator.cs](../../RotationSolver.SourceGenerators/LocalizationGenerator.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AddOwn(Dictionary\<string, string\>, Dictionary\<string, string\>, IReadOnlyDictionary\<string, string\>) | Lays the fork's translations over upstream's and says what is missing: a text of today without a translation, an entry whose text is gone, a placeholder or line break the translation lost. | 1× bestätigt |
| Execute(SourceProductionContext, ImmutableArray\<EntryList\>, ImmutableArray\<EntryList\>, ImmutableArray\<EntryList\>, ImmutableArray\<LocalizationFile\>) | Parses the localization files, drops translations whose English text has changed or that equal it, lays the fork's own over them, reports invalid files, conflicts and gaps, and writes the tables. | beschrieben |
| Extract(ISymbol) | Returns the localization entries of one symbol; an empty list when it has no text or is excluded. | beschrieben |
| ExtractEnumMember(ISymbol) | Returns the entry of a described enum member. The first described member of an enum also brings the entries of all members without a description, so that each is collected exactly once. | beschrieben |
| FirstDescribedMember(INamedTypeSymbol) | Returns the first member of the enum, in declaration order, that has a Description attribute, or null when none has one. | beschrieben |
| GenerateTables(SortedDictionary\<string, Dictionary\<string, string\>\>) | Returns the source of the LocalizationTables class: Get maps a language code to its dictionary, built on first use, or to null for an unknown language. Empty translations are left out. | beschrieben |
| HasDescription(IFieldSymbol) | = field.GetAttributes().Any(static a =\> a.AttributeClass?.ToDisplayString() == LocalizationKeys.DescriptionAttribute) | abgeleitet |
| Identifier(string) | Returns the language code with every character that is no letter or digit replaced by an underscore, for use inside a member name. | beschrieben |
| Initialize(IncrementalGeneratorInitializationContext) | Registers the sources of texts - described enum members, UI members, rotation options, enums with localized names and window texts, without those in .g.cs files - and the JSON files, and passes them together to Execute. | beschrieben |
| IsForkFile(string) | True when the file lies directly in a folder named Fork, in any letter case: it then holds the fork's own translations, keyed by the English text itself. | beschrieben |
| IsGenerated(SyntaxNode) | = node.SyntaxTree.FilePath.EndsWith(".g.cs", StringComparison.OrdinalIgnoreCase) | abgeleitet |
| IsLocalizationFile(string) | True for a .json file lying directly in a folder named Localization, or in one named Fork, whatever that folder's parent is; case is ignored. | beschrieben |
| Shape(string) | Returns a comparison key of a text: its placeholders with format, sorted, followed by the number of line breaks. Two texts with the same key use the same values and lines in any order. | beschrieben |
| WindowTexts(IncrementalGeneratorInitializationContext) | Collects the texts of all Loc.Text and Loc.Say calls as entries that are their own key, leaving out texts without words. Reports error RS009 for each call whose text is neither a constant nor, for Loc.Say, an interpolated string. | beschrieben |

## SourceGenerators:LocalizationGenerator.EntryList

Holds the key and text pairs found at one place in the code. Compares by content, so that the generator runs again only when a text has changed. (beschrieben)

[LocalizationGenerator.cs](../../RotationSolver.SourceGenerators/LocalizationGenerator.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| EntryList(List\<KeyValuePair\<string, string\>\>) | Entries = \[.. entries\]; | abgeleitet |
| Equals(EntryList?) | True when both lists hold the same keys and texts in the same order; false for null. | beschrieben |
| Equals(object?) | = obj is EntryList other && Equals(other) | abgeleitet |
| GetHashCode() | Combines the hashes of the keys only; lists that differ just in their texts share a hash and are told apart by Equals. | beschrieben |

## SourceGenerators:LocalizationGenerator.LocalizationFile

Holds one localization JSON file: language code (the file name without extension), path and raw text. Compares by value for the generator's cache. (beschrieben)

[LocalizationGenerator.cs](../../RotationSolver.SourceGenerators/LocalizationGenerator.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Equals(LocalizationFile) | = Code == other.Code && Path == other.Path && Content == other.Content | abgeleitet |
| Equals(object?) | = obj is LocalizationFile other && Equals(other) | abgeleitet |
| GetHashCode() | = Path.GetHashCode() ^ Content.Length | abgeleitet |
| LocalizationFile(string, string, string) | Stores language code, path and raw text of the file; nothing is parsed here. | beschrieben |

## SourceGenerators:LocalizationKeys

Finds the translatable texts in the code and gives them their keys; used by the localization generator and by the export that writes en.json. (beschrieben)

[LocalizationKeys.RotationOptions.cs](../../RotationSolver.SourceGenerators/LocalizationKeys.RotationOptions.cs) · [LocalizationKeys.WindowTexts.cs](../../RotationSolver.SourceGenerators/LocalizationKeys.WindowTexts.cs) · [LocalizationKeys.cs](../../RotationSolver.SourceGenerators/LocalizationKeys.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AddSentence(ExpressionSyntax, StringBuilder, ref int) | The key PhraseHandler builds while the plugin runs: the words, and {n} with the format of each value. Interpolated strings joined by + are one sentence to the compiler, and here too. | 1× bestätigt |
| Collect(ISymbol, List\<KeyValuePair\<string, string\>\>) | Adds the entries a symbol itself brings: member names of an enum with LocalizedNames, the description of an enum member, name and tooltip of a rotation option, name and description of a UI member. | beschrieben |
| CollectAll(Compilation) | Returns all entries of the compilation, those from attributes first, then the window texts; repeated keys are not merged. | beschrieben |
| CollectRotationConfig(ISymbol, List\<KeyValuePair\<string, string\>\>) | A rotation's options: the row's name and its note, under the class that declares the property. | 1× bestätigt |
| CollectWindowTexts(Compilation, List\<KeyValuePair\<string, string\>\>) | Adds the text of every Loc.Text and Loc.Say call in the compilation, as its own key; silently skips calls whose text cannot be read at compile time or has no words. | beschrieben |
| FindAttribute(ISymbol, string) | Returns the first attribute of the symbol whose class has the given full name, or null; inherited attributes are not searched. | beschrieben |
| FirstStringArgument(AttributeData?) | = attribute is { ConstructorArguments.Length: \> 0 } && attribute.ConstructorArguments\[0\].Value is string text ? text : null | abgeleitet |
| HasAnyDescription(INamedTypeSymbol) | True when at least one member of the enum has a Description attribute; its members without one are then translated under their own name. | beschrieben |
| HasWords(string) | A sentence of values and marks alone has no words to translate. | 1× bestätigt |
| IsExcluded(ISymbol) | True for a symbol in the IPC namespace RotationSolver.Integrations.IPC or below it, whose texts are not translated; false in the global namespace. | beschrieben |
| IsWindowText(SyntaxNode) | True for a call written as Loc.Text(...) or Loc.Say(...) with at least one argument: a text a window writes itself, whose English text is its own key. | beschrieben |
| Merge(IEnumerable\<KeyValuePair\<string, string\>\>, List\<string\>) | Merges the entries into a dictionary sorted by key. The first text of a key wins; a key that also occurs with a different text is added to conflicts once. | beschrieben |
| TypeKey(INamedTypeSymbol) | = type.ContainingType == null ? type.Name : TypeKey(type.ContainingType) + "." + type.Name | abgeleitet |
| Visit(INamespaceOrTypeSymbol, List\<KeyValuePair\<string, string\>\>) | Walks a namespace or type with everything nested in it and adds the entries of every member to the output. | beschrieben |
| WindowText(SyntaxNode, SemanticModel) | The text of such a call, or null where nothing can be collected: the argument is no constant, and for Loc.Say no interpolated string either. | 1× bestätigt |

## SourceGenerators:StaticCodeGenerator

A source generator that generates static code for various enums and classes. (1× bestätigt)

[StaticCodeGenerator.cs](../../RotationSolver.SourceGenerators/StaticCodeGenerator.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Execute(IncrementalGeneratorPostInitializationContext) | Adds all generated enums and rotation base classes to the compilation. If one fails, a source file with an #error line is added, so that the build stops with the message. | beschrieben |
| GenerateActionCate(IncrementalGeneratorPostInitializationContext) | Adds the ActionCate enum, built from the embedded action category list, to the compilation. | beschrieben |
| GenerateActionID(IncrementalGeneratorPostInitializationContext) | Adds the ActionID enum, built from the embedded action list, to the compilation. | beschrieben |
| GenerateBaseRotation(IncrementalGeneratorPostInitializationContext) | Adds the generated parts of both CustomRotation and DutyRotation, from the embedded text, with nullable enabled. | beschrieben |
| GenerateBNpcNameID(IncrementalGeneratorPostInitializationContext) | Adds the enum NPCName, built from the embedded enemy name list, to the compilation; only the source file is called BNpcNameID. | beschrieben |
| GenerateContentType(IncrementalGeneratorPostInitializationContext) | Adds the TerritoryContentType enum, built from the embedded content type list, to the compilation. | beschrieben |
| GenerateOpCode(IncrementalGeneratorPostInitializationContext) | Adds the OpCode enum, built from the embedded opcode list, to the compilation. | beschrieben |
| GenerateRotations(IncrementalGeneratorPostInitializationContext) | context.AddSource("BaseRotations.g.cs", "#nullable enable\\n" + Properties.Rotation.Value); | abgeleitet |
| GenerateStatus(IncrementalGeneratorPostInitializationContext) | Adds the StatusID enum, built from the embedded status list, to the compilation. | beschrieben |
| Initialize(IncrementalGeneratorInitializationContext) | Initializes the generator with the provided context. | 1× bestätigt |

## SourceGenerators:StaticStartOrderAnalyzer

Refuses a start value of a static member that reads another start value of its class from another file, or from further down in the same file (RS010, concept 24, "Prüfungen der Struktur und Messung im Kampf"). Start values run in the order of the text and across partial files in the order the build lists them, which differs between Windows and Linux: read too early, a member is still null or 0, and the class throws when it is first used or works on with 0. (1× bestätigt)

[StaticStartOrderAnalyzer.cs](../../RotationSolver.SourceGenerators/StaticStartOrderAnalyzer.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Check(OperationAnalysisContext) | Reports RS010 for a static start value that reads, directly or through code it calls, a static member of the same class whose own start value stands in another file or further down. | beschrieben |
| Initialize(AnalysisContext) | Registers the check for every field and property start value, generated code included, and allows it to run in parallel. | beschrieben |
| StartValue(ISymbol, CancellationToken) | Returns the syntax of the start value a field or property is declared with, or null when it has none or is declared in another assembly. | beschrieben |

## SourceGenerators:StaticStartOrderAnalyzer.Walk

What a start value reads when it runs: its own text and every method, property and constructor of this project it calls. The body of a lambda and a method handed over read only once they are called. (1× bestätigt)

[StaticStartOrderAnalyzer.cs](../../RotationSolver.SourceGenerators/StaticStartOrderAnalyzer.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Enter(ISymbol) | Follows the source of a called method, constructor, local function or property, once per member; does nothing for code outside this project. | beschrieben |
| EnterInstance(INamedTypeSymbol) | The start values an instance is built with run before its constructor. | 1× bestätigt |
| Note(ISymbol) | Adds the member to Read when it is static and belongs to the type being checked; ignores every other member. | beschrieben |
| Run(SyntaxNode?) | Walks the operations of a piece of code; does nothing for null or for code of another compilation. | beschrieben |
| VisitAnonymousFunction(IAnonymousFunctionOperation) | Does nothing. | abgeleitet |
| VisitFieldReference(IFieldReferenceOperation) | Notes a field the start value reads, unless it is a constant, and walks on into the operands. | beschrieben |
| VisitInvocation(IInvocationOperation) | Follows the body of the called method, then walks on into its target and arguments. | beschrieben |
| VisitLocalFunction(ILocalFunctionOperation) | Does nothing. | abgeleitet |
| VisitMethodReference(IMethodReferenceOperation) | Does nothing. | abgeleitet |
| VisitNameOf(INameOfOperation) | Does nothing. | abgeleitet |
| VisitObjectCreation(IObjectCreationOperation) | Follows the constructor and the start values of the created type's instance members, then walks on into the arguments. | beschrieben |
| VisitPropertyReference(IPropertyReferenceOperation) | Notes a property the start value uses and follows the code of both its accessors, whether it is read or written. | beschrieben |

## SourceGenerators:TypeHierarchyPart

Holds one level of a nesting of types - its keyword and its name with type parameters - from which the generators write the partial declarations around a generated member. Compares by value. (beschrieben)

[Util.cs](../../RotationSolver.SourceGenerators/Util.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| Equals(object?) | = Equals(obj as TypeHierarchyPart) | abgeleitet |
| Equals(TypeHierarchyPart?) | = other is not null && Keyword == other.Keyword && NameWithTypeParams == other.NameWithTypeParams | abgeleitet |
| GetHashCode() | Combines the hashes of keyword and name, the two parts Equals compares. | beschrieben |
| TypeHierarchyPart(string, string) | Stores the keyword (class, struct, record or record struct) and the name with type parameters, as they are written into the generated declaration. | beschrieben |

## SourceGenerators:Util

Helpers of the source generators: names and nesting of types, copied attributes, file name prefixes, comparison and hashes of immutable arrays, indentation and Pascal case. (beschrieben)

[Util.cs](../../RotationSolver.SourceGenerators/Util.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| CanInstantiateWithParameterlessCtor(ITypeSymbol) | True for a class that can be created with new and no arguments: not abstract, not string, with a public or internal parameterless constructor. False for value types, arrays and type parameters. | beschrieben |
| GetAllowedAttributes(FieldDeclarationSyntax, SemanticModel, string\[\]) | Returns the source text, arguments included, of the field's attributes whose full type name is in the given list, in written order; attributes that cannot be resolved are skipped. | beschrieben |
| GetFullMetadataName(ISymbol?) | Returns the fully qualified display name, without global::, of the symbol if it is a type, otherwise of the type that contains it; empty for null, a namespace or a symbol outside a type. | beschrieben |
| GetFullyQualifiedTypeName(ITypeSymbol) | = typeSymbol.ToDisplayString(FullyQualifiedWithNullabilityFormat) | abgeleitet |
| GetNamespaceDisplay(INamedTypeSymbol) | = containingType.ContainingNamespace is { IsGlobalNamespace: false } ns ? ns.ToDisplayString() : string.Empty | abgeleitet |
| GetParent\`1(SyntaxNode?) | Returns the nearest node of the given type going up from the node, the node itself included; null if there is none. | beschrieben |
| GetSafeHintPrefix(string, ImmutableArray\<TypeHierarchyPart\>) | Returns the prefix of a generated file name: the namespace and an underscore, then the nested type names joined by dots, with characters unfit for a name replaced by underscores. | beschrieben |
| GetSequenceHashCode\`1(ImmutableArray\<T\>) | Returns a hash over all elements that depends on their order; null elements count as 0. | beschrieben |
| GetTypeHierarchy(INamedTypeSymbol) | Returns the type and all types around it, outermost first, as parts for partial declarations; anything that is neither struct nor record gets the keyword class. | beschrieben |
| SequenceEquals\`1(ImmutableArray\<T\>, ImmutableArray\<T\>) | True when both arrays have the same length and equal elements in the same order; throws on a default (uninitialised) array. | beschrieben |
| StringSequenceEquals(ImmutableArray\<string\>, ImmutableArray\<string\>) | True when both arrays hold the same strings in the same order, compared ordinally; throws on a default (uninitialised) array. | beschrieben |
| Table(string) | Indents each line of the string with four spaces. The indented string. | 1× bestätigt |
| ToPascalCase(string) | Converts the input string to PascalCase. The PascalCase string. | **verlässlich** |
