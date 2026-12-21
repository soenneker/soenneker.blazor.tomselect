using System.Runtime.CompilerServices;
using Soenneker.Blazor.TomSelect.Base;
using Soenneker.Blazor.TomSelect.Configuration;
using Soenneker.Blazor.TomSelect.Dtos;
using System.Collections.Generic;
using System.Text.Json.Serialization.Metadata;
using System.Text.Json.Serialization;
using System.Text.Json;
using System;

namespace Soenneker.Blazor.TomSelect;

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull, ReadCommentHandling = JsonCommentHandling.Skip, UseStringEnumConverter = true, Converters = new[] { typeof(AddItemTypeMetadataConverter), typeof(TomSelectPluginTypeMetadataConverter) })]
[JsonSerializable(typeof(TomSelectConfiguration))]
[JsonSerializable(typeof(TomSelectOption))]
[JsonSerializable(typeof(IEnumerable<TomSelectOption>))]
[JsonSerializable(typeof(IEnumerable<string>))]
[JsonSerializable(typeof(List<string>))]
[JsonSerializable(typeof(object))]
[JsonSerializable(typeof(string))]
[JsonSerializable(typeof(bool))]
[JsonSerializable(typeof(int))]
[JsonSerializable(typeof(long))]
[JsonSerializable(typeof(double))]
[JsonSerializable(typeof(decimal))]
[JsonSerializable(typeof(float))]
[JsonSerializable(typeof(JsonElement))]
[JsonSerializable(typeof(Dictionary<string, object?>))]
[JsonSerializable(typeof(List<object?>))]
[JsonSerializable(typeof(string[]))]
[JsonSerializable(typeof(object[]))]
internal partial class LibraryJsonContext : JsonSerializerContext
{
    // The metadata context needs a visible converter declaration before enum source generation.
    internal static T ReadEnum<T>(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options, JsonConverter<T> converter, string error)
    {
        try
        {
            return converter.Read(ref reader, type, options)!;
        }
        catch (JsonException)
        {
            throw new JsonException(error);
        }
    }

    internal static JsonTypeInfo<T> Get<T>() =>
        (JsonTypeInfo<T>)(Default.GetTypeInfo(typeof(T)) ?? throw new NotSupportedException($"No generated JSON metadata for {typeof(T)}."));

    private static readonly ConditionalWeakTable<JsonSerializerContext, JsonSerializerOptions> _optionsByContext = new();

    internal static JsonSerializerOptions WithContext(JsonSerializerContext? additionalContext) =>
        additionalContext is null ? Default.Options : _optionsByContext.GetValue(additionalContext, CreateOptions);

    private static JsonSerializerOptions CreateOptions(JsonSerializerContext additionalContext)
    {
        JsonSerializerOptions defaults = Default.Options;
        var options = new JsonSerializerOptions(defaults)
        {
            TypeInfoResolver = JsonTypeInfoResolver.Combine(defaults.TypeInfoResolver!, additionalContext)
        };
        options.MakeReadOnly();
        return options;
    }
}

internal sealed class AddItemTypeMetadataConverter : JsonConverter<Enums.AddItemType>
{
    private static readonly Enums.AddItemTypeJsonConverter _converter = new();

    public override Enums.AddItemType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        LibraryJsonContext.ReadEnum(ref reader, typeToConvert, options, _converter, "Unknown AddItemType value.");

    public override void Write(Utf8JsonWriter writer, Enums.AddItemType value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.Value);
}

internal sealed class TomSelectPluginTypeMetadataConverter : JsonConverter<Enums.TomSelectPluginType>
{
    private static readonly Enums.TomSelectPluginTypeJsonConverter _converter = new();

    public override Enums.TomSelectPluginType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        LibraryJsonContext.ReadEnum(ref reader, typeToConvert, options, _converter, "Unknown TomSelectPluginType value.");

    public override void Write(Utf8JsonWriter writer, Enums.TomSelectPluginType value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.Value);
}
