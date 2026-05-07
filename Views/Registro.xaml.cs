using Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific;

namespace DMera_Examen.Views;

[QueryProperty(nameof(Usuario), "usuario")]
public partial class Registro : ContentPage
{
    private string usuario;

    private const double CostoUps = 300;
    private const double PorcentajeInicial = 0.15;
    private const double PorcentajeRecargoCuota = 0.05;
    private const int NumeroCuotas = 3;

    public string Usuario
    {
        get
        {
            return usuario;
        }
        set
        {
            usuario = Uri.UnescapeDataString(value);
            UsuarioConectadoLabel.Text = $"Usuario conectado: {usuario}";
        }
    }

    public Registro()
    {
        InitializeComponent();

        double montoInicial = CostoUps * PorcentajeInicial;
        MontoInicialEntry.Text = montoInicial.ToString("0.00");
    }

    private async void OnCalcularPagoMensualClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NombreEntry.Text))
        {
            await DisplayAlert("Aviso", "Debe ingresar el nombre.", "Aceptar");
            return;
        }

        if (string.IsNullOrWhiteSpace(ApellidoEntry.Text))
        {
            await DisplayAlert("Aviso", "Debe ingresar el apellido.", "Aceptar");
            return;
        }

        if (VaPicker.SelectedIndex == -1)
        {
            await DisplayAlert("Aviso", "Debe seleccionar el VA.", "Aceptar");
            return;
        }

        if (CiudadPicker.SelectedIndex == -1)
        {
            await DisplayAlert("Aviso", "Debe seleccionar la ciudad.", "Aceptar");
            return;
        }

        if (string.IsNullOrWhiteSpace(MontoInicialEntry.Text))
        {
            await DisplayAlert("Aviso", "Debe ingresar el monto inicial.", "Aceptar");
            return;
        }

        bool montoValido = double.TryParse(MontoInicialEntry.Text, out double montoInicial);

        if (!montoValido)
        {
            await DisplayAlert("Aviso", "El monto inicial debe ser numérico.", "Aceptar");
            return;
        }

        double resto = CostoUps - montoInicial;
        double cuotaBase = resto / NumeroCuotas;
        double recargoPorCuota = CostoUps * PorcentajeRecargoCuota;
        double cuotaMensual = cuotaBase + recargoPorCuota;

        CuotaMensualEntry.Text = cuotaMensual.ToString("0.00");
    }

    private async void OnVerResumenClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(CuotaMensualEntry.Text))
        {
            await DisplayAlert("Aviso", "Primero debe calcular el pago mensual.", "Aceptar");
            return;
        }

        string nombre = NombreEntry.Text;
        string apellido = ApellidoEntry.Text;
        string va = VaPicker.SelectedItem.ToString();
        string ciudad = CiudadPicker.SelectedItem.ToString();
        string fecha = FechaDatePicker.Date?.ToString("dd/MM/yyyy") ?? string.Empty;
        string montoInicial = MontoInicialEntry.Text;
        string cuotaMensual = CuotaMensualEntry.Text;

        string resumen =
            $"Usuario conectado: {usuario}\n\n" +
            $"Nombre: {nombre}\n" +
            $"Apellido: {apellido}\n" +
            $"VA seleccionado: {va}\n" +
            $"Fecha: {fecha}\n" +
            $"Ciudad: {ciudad}\n" +
            $"Costo UPS: {CostoUps:0.00}\n" +
            $"Monto inicial: {montoInicial}\n" +
            $"Cuota mensual: {cuotaMensual}";

        await DisplayAlert("Resumen", resumen, "Aceptar");
    }

    private async void OnAcercaDeClicked(object sender, EventArgs e)
    {
        string usuarioEnviar = Uri.EscapeDataString(usuario);

        await Shell.Current.GoToAsync($"{nameof(AcercaDe)}?usuario={usuarioEnviar}");
    }
}