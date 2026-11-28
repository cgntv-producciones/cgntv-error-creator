namespace CGNTV.ErrorCreator;

/// <summary>Tipo de alerta nativa. El orden coincide con el de la lista desplegable.</summary>
internal enum AlertKind
{
    Error,
    Warning,
    Info,
    Question
}

/// <summary>Datos que el usuario configura para el error falso.</summary>
internal sealed record ErrorSettings(
    string Title,
    string Message,
    AlertKind Kind,
    string Button1,
    string Button2,
    bool HasOption,
    string OptionText);
