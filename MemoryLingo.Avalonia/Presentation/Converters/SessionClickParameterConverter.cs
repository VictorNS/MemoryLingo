using System.Globalization;
using Avalonia.Data;
using Avalonia.Data.Converters;
using MemoryLingo.Core.Contracts.VocabularyReference;
using MemoryLingo.Presentation.Commands;

namespace MemoryLingo.Presentation.Converters;

/// <summary>
/// Combines the bound vocabulary row with the session index passed as ConverterParameter.
/// </summary>
public class SessionClickParameterConverter : IValueConverter
{
	public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		if (value is not VocabularyReferenceModel vocabularyFile)
			return BindingOperations.DoNothing;

		int sessionIndex;
		if (parameter is int intValue)
			sessionIndex = intValue;
		else if (parameter is string stringValue && int.TryParse(stringValue, out var parsedValue))
			sessionIndex = parsedValue;
		else
			return BindingOperations.DoNothing;

		return new SessionClickParameter
		{
			VocabularyFile = vocabularyFile,
			SessionIndex = sessionIndex
		};
	}

	public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		throw new NotSupportedException();
	}
}
