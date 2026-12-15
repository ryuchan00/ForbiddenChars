// Records and init-only setters need this type, which netstandard2.0 does not define.
namespace System.Runtime.CompilerServices;

/// <summary>
/// record と init アクセサーを netstandard2.0 で使うための型。
/// netstandard2.0 には定義されていないので、自分で用意する。
/// </summary>
static class IsExternalInit;
