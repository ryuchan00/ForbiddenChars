using Microsoft.CodeAnalysis;

namespace ForbiddenChars;

/// <summary>この Generator が報告する診断の定義。</summary>
static class Diagnostics
{
	/// <summary>診断のカテゴリ。</summary>
	const string Category = "ForbiddenChars";

	/// <summary>FC0001：フィールドを持つ型（外側の型を含む）が partial でない。</summary>
	public static readonly DiagnosticDescriptor TypeMustBePartial = new(
		"FC0001",
		"The containing type must be partial",
		"Type '{0}' must be declared partial so that a property can be generated for field '{1}'",
		Category,
		DiagnosticSeverity.Error,
		isEnabledByDefault: true);

	/// <summary>FC0002：属性を string 以外のフィールドに付けた。</summary>
	public static readonly DiagnosticDescriptor FieldMustBeString = new(
		"FC0002",
		"The field must be of type string",
		"[ForbiddenChars] can only be applied to string fields, but '{0}' is not a string",
		Category,
		DiagnosticSeverity.Error,
		isEnabledByDefault: true);

	/// <summary>FC0003：禁止する文字が指定されていない。</summary>
	public static readonly DiagnosticDescriptor EmptyChars = new(
		"FC0003",
		"The set of forbidden characters must not be empty",
		"[ForbiddenChars] on field '{0}' does not specify any characters to forbid",
		Category,
		DiagnosticSeverity.Error,
		isEnabledByDefault: true);
}
