using System.Globalization;

namespace PaymentProviders.Api.Klarna.Transport;

/// <summary>Collects the query parameters that have a value.</summary>
internal sealed class KlarnaQuery
{
	private KlarnaQuery(IDictionary<string, object> values) => Values = values;

	public IDictionary<string, object> Values { get; }

	public static KlarnaQuery From(IDictionary<string, object>? source) =>
		new(source == null ? new Dictionary<string, object>() : new Dictionary<string, object>(source));

	public KlarnaQuery Add(string name, string? value)
	{
		if (value != null)
			Values[name] = value;
		return this;
	}

	public KlarnaQuery Add(string name, long? value) => Add(name, value?.ToString(CultureInfo.InvariantCulture));

	public KlarnaQuery Add(string name, decimal? value) => Add(name, value?.ToString(CultureInfo.InvariantCulture));

	public KlarnaQuery Add(string name, bool? value) => Add(name, value == null ? null : value.Value ? "true" : "false");

	/// <summary>An object sent as one <c>name[key]</c> parameter for every entry.</summary>
	public KlarnaQuery AddDeep(string name, IDictionary<string, string>? entries)
	{
		if (entries != null)
			foreach (var entry in entries)
				Add($"{name}[{entry.Key}]", entry.Value);
		return this;
	}

	/// <summary>A list that repeats the parameter.</summary>
	public KlarnaQuery AddEach(string name, IEnumerable<string>? values)
	{
		var list = values?.ToArray();
		if (list is { Length: > 0 })
			Values[name] = list;
		return this;
	}

	/// <summary>A list sent as one comma separated value.</summary>
	public KlarnaQuery AddJoined(string name, IEnumerable<string>? values)
	{
		var list = values?.ToArray();
		return list is { Length: > 0 } ? Add(name, string.Join(",", list)) : this;
	}
}
