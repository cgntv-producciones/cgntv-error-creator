namespace CGNTV.ErrorCreator;

/// <summary>
/// Muestra el error como un cuadro de diálogo nativo de Windows (TaskDialog),
/// el mismo tipo de ventana que usa el sistema, por lo que NVDA y Narrador
/// leen título, mensaje y botones sin ningún ajuste extra.
/// </summary>
internal static class ErrorDialog
{
    private const string DefaultTitle = "Error del sistema";
    private const string DefaultButton = "Aceptar";

    public static void Show(ErrorSettings settings)
    {
        string title = string.IsNullOrWhiteSpace(settings.Title) ? DefaultTitle : settings.Title;

        var page = new TaskDialogPage
        {
            Caption = title,
            Heading = title,
            Text = settings.Message,
            Icon = GetIcon(settings.Kind),
            AllowCancel = true // Esc, Alt+F4 y la X cierran el diálogo aunque no haya botón Cancelar
        };

        AddButtonIfNotEmpty(page, settings.Button1);
        AddButtonIfNotEmpty(page, settings.Button2);

        if (page.Buttons.Count == 0)
        {
            page.Buttons.Add(new TaskDialogButton(DefaultButton));
        }

        if (settings.HasOption && !string.IsNullOrWhiteSpace(settings.OptionText))
        {
            page.Verification = new TaskDialogVerificationCheckBox
            {
                Text = Literal(settings.OptionText)
            };
        }

        TaskDialog.ShowDialog(page, TaskDialogStartupLocation.CenterScreen);
    }

    private static void AddButtonIfNotEmpty(TaskDialogPage page, string text)
    {
        if (!string.IsNullOrWhiteSpace(text))
        {
            page.Buttons.Add(new TaskDialogButton(Literal(text)));
        }
    }

    /// <summary>Evita que un "&amp;" escrito por el usuario se interprete como tecla de acceso.</summary>
    private static string Literal(string text) => text.Trim().Replace("&", "&&");

    private static TaskDialogIcon GetIcon(AlertKind kind) => kind switch
    {
        AlertKind.Error => TaskDialogIcon.Error,
        AlertKind.Warning => TaskDialogIcon.Warning,
        AlertKind.Info => TaskDialogIcon.Information,
        // TaskDialog no trae ícono de pregunta propio, así que se usa el del sistema.
        AlertKind.Question => new TaskDialogIcon(SystemIcons.Question),
        _ => TaskDialogIcon.Error
    };
}
