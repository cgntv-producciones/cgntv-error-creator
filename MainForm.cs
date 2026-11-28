namespace CGNTV.ErrorCreator;

/// <summary>Ventana de configuración del error falso.</summary>
internal sealed class MainForm : Form
{
    private const string AppName = "CGNTV Error Creator";

    /// <summary>Segundos que pasan entre pulsar "Generar" y que aparezca el error.</summary>
    private const int DelaySeconds = 60;

    private const int Pad = 16;
    private const int ContentWidth = 440;
    private const int LabelHeight = 20;
    private const int InputHeight = 26;
    private const int Gap = 12;

    private readonly TextBox _title = new() { Text = "Error del sistema" };

    private readonly TextBox _message = new()
    {
        Text = "Se ha detectado un problema crítico en la memoria RAM. Guarde su trabajo.",
        Multiline = true,
        AcceptsReturn = true, // Enter escribe un salto de línea, no activa ningún botón
        ScrollBars = ScrollBars.Vertical
    };

    private readonly ComboBox _kind = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _button1 = new() { Text = "Aceptar" };
    private readonly TextBox _button2 = new() { Text = "Cancelar" };
    private readonly CheckBox _enableOption = new() { Text = "Activar casilla de &opción extra" };
    private readonly TextBox _optionText = new() { Text = "No volver a mostrar este mensaje" };
    private readonly Button _generate = new() { Text = $"&Generar (aparece en {DelaySeconds} s)" };

    private int _tabIndex;

    public MainForm()
    {
        Text = AppName;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;

        _kind.Items.AddRange(new object[]
        {
            "Crítico / Error (cruz roja)",
            "Advertencia (triángulo amarillo)",
            "Información (ícono de información)",
            "Pregunta (signo de interrogación)"
        });
        _kind.SelectedIndex = 0;

        int y = Pad;
        y = AddField(y, "&Título de la ventana:", "Título de la ventana", _title);
        y = AddField(y, "&Mensaje de error:", "Mensaje de error", _message, 70);
        y = AddField(y, "Tipo de &alerta nativa:", "Tipo de alerta nativa", _kind);
        y = AddField(y, "Texto del botón &1:", "Texto del botón 1", _button1);
        y = AddField(y, "Texto del botón &2 (vacío para no mostrarlo):", "Texto del botón 2", _button2);

        _enableOption.AccessibleName = "Activar casilla de opción extra";
        _enableOption.Location = new Point(Pad, y);
        _enableOption.Size = new Size(ContentWidth, 24);
        _enableOption.TabIndex = _tabIndex++;
        Controls.Add(_enableOption);
        y += 24 + 4;

        y = AddField(y, "Texto de la &casilla:", "Texto de la casilla de opción extra", _optionText);

        _generate.AccessibleName = "Generar";
        _generate.AccessibleDescription =
            $"Oculta esta ventana y muestra el error dentro de {DelaySeconds} segundos";
        _generate.Location = new Point(Pad, y + 4);
        _generate.Size = new Size(ContentWidth, 40);
        _generate.TabIndex = _tabIndex++;
        _generate.Click += OnGenerateClick;
        Controls.Add(_generate);

        ClientSize = new Size(ContentWidth + 2 * Pad, y + 4 + 40 + Pad);
        ActiveControl = _title;
    }

    /// <summary>Añade una etiqueta (con tecla de acceso Alt) seguida de su control, y devuelve la siguiente posición Y.</summary>
    private int AddField(int y, string labelText, string accessibleName, Control input, int height = InputHeight)
    {
        var label = new Label
        {
            Text = labelText,
            UseMnemonic = true,
            Location = new Point(Pad, y),
            Size = new Size(ContentWidth, LabelHeight),
            TabIndex = _tabIndex++
        };

        input.AccessibleName = accessibleName;
        input.Location = new Point(Pad, y + LabelHeight);
        input.Size = new Size(ContentWidth, height);
        input.TabIndex = _tabIndex++;

        Controls.Add(label);
        Controls.Add(input);

        return y + LabelHeight + height + Gap;
    }

    private async void OnGenerateClick(object? sender, EventArgs e)
    {
        var settings = new ErrorSettings(
            _title.Text,
            _message.Text,
            (AlertKind)Math.Max(0, _kind.SelectedIndex),
            _button1.Text,
            _button2.Text,
            _enableOption.Checked,
            _optionText.Text);

        _generate.Enabled = false;
        Hide(); // el panel desaparece y el programa queda esperando en segundo plano

        try
        {
            await Task.Delay(TimeSpan.FromSeconds(DelaySeconds));
            ErrorDialog.Show(settings);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"No se pudo mostrar el error: {ex.Message}",
                AppName,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            Application.Exit();
        }
    }
}
