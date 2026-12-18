# Working on Upbit.Net

Consumer guidance belongs to the [Upbit.Net skill](.claude/skills/upbit-net/SKILL.md). Use [llms.txt](llms.txt) to find its references. This file describes repository development.

## Layout and conventions

- [Client interfaces](Upbit.Net/Interfaces/Clients) and [implementations](Upbit.Net/Clients): public contracts, native REST/socket calls, V1 compatibility, and V2 adapters.
- [Models and options](Upbit.Net/Objects), [enums](Upbit.Net/Enums), and [converters](Upbit.Net/Converters): wire models, configuration, enum mappings, and JSON source-generation metadata.
- [Regional environments](Upbit.Net/UpbitEnvironment.cs), [DI registration](Upbit.Net/ExtensionMethods/ServiceCollectionExtensions.cs), and [local order books](Upbit.Net/SymbolOrderBooks): environment selection and lifecycle integration.
- [Tests](Upbit.Net.UnitTests): request/response fixtures, socket fixtures, integration tests, and example compilation.
- [Examples](Examples/README.md): console, API, order book, tracker, and standalone programs.

Follow neighboring implementations for namespaces, XML documentation, nullability, request definitions, validation, result mapping, cancellation, and `ConfigureAwait(false)`. When changing an endpoint, update its interface, implementation, wire models, enum mappings, serialization context, and relevant fixtures together. Keep Shared API adapters and capability options consistent with supported native behavior and regional environments. Public spot market data is the current implemented scope; do not document private account APIs based on another library's structure.

Preserve public compatibility and all declared target frameworks. Keep unrelated dependencies, release configuration, and generated output outside focused changes.

## Build and test

Use the SDK version configured in [CI](.github/workflows/dotnet.yml). From the repository root:

```powershell
dotnet restore Upbit.Net.sln
dotnet build Upbit.Net.sln --no-restore
dotnet test Upbit.Net.UnitTests/Upbit.Net.UnitTests.csproj --no-build --filter "FullyQualifiedName~AiExampleCompileTests"
```

Debug builds normally target only `netstandard2.0` and `net11.0`. Validate every declared target with:

```powershell
dotnet build Upbit.Net/Upbit.Net.csproj -c Release -p:BuildAllFrameworks=true
dotnet pack Upbit.Net/Upbit.Net.csproj -c Release --no-build
```

Run the request and socket fixture tests relevant to code changes. `Documentation/AiExampleCompileTests.cs` compiles all standalone AI examples without running them. Live tests are separate: `UpbitRestIntegrationTests` has a `Run` gate and `SharedRestIntegrationTests` uses `ManualRun` or `INTEGRATION=1`. Do not enable live exchange tests as part of documentation validation. Compiling the [complete examples](Examples/Examples.sln) does not execute their exchange calls.

## Implementation conventions

REST and WebSocket clients expose `SpotApi`. Route REST methods to the matching topic (`ExchangeData`) where available.

- Use CRLF line endings.
- Use `IEnumerable<T>` for collection inputs and arrays (`T[]`) for collection outputs and model properties. Preserve existing public signatures.
- Use `SharedApi` for new shared capabilities. Preserve `SharedClient` compatibility. Verify capability support, trading modes and parameter rules against each native implementation.
- Register new wire types in [UpbitSourceGenerationContext](Upbit.Net/Converters/UpbitSourceGenerationContext.cs).
- Extend [RestRequestTests](Upbit.Net.UnitTests/RestRequestTests.cs) and the matching [endpoint fixtures](Upbit.Net.UnitTests/Endpoints/) when REST behavior changes.
- Extend [SocketSubscriptionTests](Upbit.Net.UnitTests/SocketSubscriptionTests.cs) and the matching [subscription fixtures](Upbit.Net.UnitTests/Subscriptions/) for stream changes.

## Naming

Use these terms for new public C# names when they describe the same concept. Preserve Upbit's exact field names and values in JSON mappings, requests, and XML documentation.

| Upbit term | Library term |
| --- | --- |
| Market or Instrument | Symbol |
| Currency | Asset |
| Amount or Size (when Size denotes a quantity) | Quantity |
| Chain | Network |
| Execution or Fill | Trade |
| Commission | Fee |

## Enums

- Use an enum for a bounded set of strings or integers that represent categories or states.
- Use `string` for open-ended network names in parameters and models. Preserve the exact spelling and casing because supported networks change frequently.
- Annotate the enum with `[JsonConverter(typeof(EnumConverter<ENUMTYPE>))]`, replacing `ENUMTYPE` with the enum's name.
- Map each member with `[Map("STRINGORINTVALUE")]`. Quote integer codes too, for example `[Map("1")]`.
- Write each member's XML summary as `["<c>JSONVALUE</c>"] VALUEDESCRIPTION`. Use the exact mapped value, including casing.

## Models

- Use `int` or `long` for whole numbers. Choose the type that covers the field's maximum range.
- Use `DateTime` for timestamps, including those encoded as integers.
- Use `decimal` for any numeric field that can have a fractional part, even when the API sends it as a JSON string.
- Use nullable annotations (`?`) for response properties that may be null, omitted, or empty. A count can usually be non-nullable because zero is a valid count. Use `decimal?` for `LastTradePrice` when no trade price is available, since zero would represent an actual price.
- Use `ArrayConverter<T>` when a JSON array represents a single C# object. Map each position with `[ArrayProperty(index)]`.
- Write each property's XML summary as `["<c>JSONVALUE</c>"] VALUEDESCRIPTION`, using the JSON field name for `JSONVALUE`.

## Endpoints

Keep API-wide serialization defaults in [UpbitExchange](Upbit.Net/UpbitExchange.cs). Build parameters with `new Parameters(UpbitExchange._parameterSerializationSettings)`. The default decimal format is a string.

Pass typed values directly to `parameters.Add`. Override serialization when adding a field only if its wire format differs from the applicable defaults.

Make optional API parameters nullable and default them to `null`. End every endpoint signature with `CancellationToken ct = default` and forward `ct` to the underlying call.

Keep parameters in this order, skipping groups that do not apply.

1. Symbol type or product category
2. Symbol
3. ID filters
4. Other value filters
5. Timestamp filters
6. Limit, offset, and other pagination filters
7. Cancellation token

Use `/// <inheritdoc />` on the concrete method. Document the REST interface method with the following template. Include one `<param>` per parameter in signature order, using the C# parameter name in `name` and the exact API field name in `<c>`.

```csharp
/// <summary>
/// ENDPOINT DESCRIPTION
/// <para>
/// Docs:<br />
/// <a href="ENDPOINTDOCUMENTATIONURL" /><br />
/// Endpoint:<br />
/// ENDPOINTMETHOD ENDPOINTPATH<br />
/// </para>
/// </summary>
/// <param name="type">["<c>JSONFIELDNAME</c>"] PARAMETERDESCRIPTION</param>
/// <param name="ct">Cancellation token</param>
```

For WebSocket subscriptions, document the native stream pattern in the endpoint block. Document callback parameters, cancellation and the returned subscription for streams.

## Documentation ownership

Maintain consumer routing in `.claude/skills/upbit-net/references/api-surfaces.md`, examples in `references/usage.md`, and distinct operational considerations in `references/safety.md`. Keep the skill entry point concise; `CLAUDE.md` imports this file and `llms.txt` is a link index.

The [project file](Upbit.Net/Upbit.Net.csproj) packs `.claude/skills/**` under `skills/`, without appending `%(RecursiveDir)`. Validate local links and anchors, compile changed snippets and examples, and inspect the archive: exactly five skill files under `skills/upbit-net/`, identical to their source files. Label repository links inside the skill as checkout-only so the packaged guidance remains usable independently.
