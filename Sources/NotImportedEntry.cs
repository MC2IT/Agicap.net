namespace Mc2it.Agicap;

using System.Text.Json.Serialization;

/// <summary>
/// Provides the error types for a journal entry error.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<NotImportedEntryErrorType>))]
public enum NotImportedEntryErrorType {
	OTHER,
	UNKNOWN_ACCOUNTING_ACCOUNT,
	UNKNOWN_ANALYTICAL_CODE,
	UNKNOWN_CURRENCY,
	UNKNOWN_EXPENSE_ACCOUNT,
	UNKNOWN_JOURNAL_CODE,
	UNKNOWN_THIRD_PARTY,
	UNKNOWN_VAT_ACCOUNT
}

/// <summary>
/// Describes an import error for a journal entry.
/// </summary>
public class NotImportedEntryError {

	/// <summary>
	/// A message describing the error.
	/// </summary>
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? ErrorMessage { get; set; }

	/// <summary>
	/// The error type.
	/// </summary>
	public NotImportedEntryErrorType ErrorType { get; set; } = NotImportedEntryErrorType.OTHER;
}

/// <summary>
/// Identifies a journal entry that was not imported in the client accounting system.
/// </summary>
public class NotImportedEntry: ImportedEntry {

	/// <summary>
	/// The errors preventing the journal entry from being imported.
	/// </summary>
	public List<NotImportedEntryError> Errors { get; set; } = [];
}
