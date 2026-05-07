namespace DMera_Examen.Views;

public partial class Login : ContentPage
{
    string[,] usuarios = new string[3, 2]
    {
        { "estudiante2025", "moviles" },
        { "uisrael", "2025" },
        { "sistemas", "2025_1" }
    };

    public Login()
    {
        InitializeComponent();
    }

    private async void OnIniciarSesionClicked(object sender, EventArgs e)
    {
        string usuarioIngresado = UsuarioEntry.Text?.Trim() ?? "";
        string passwordIngresado = PasswordEntry.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(usuarioIngresado))
        {
            await DisplayAlert("Error", "Debe ingresar el usuario.", "Aceptar");
            return;
        }

        if (string.IsNullOrWhiteSpace(passwordIngresado))
        {
            await DisplayAlert("Error", "Debe ingresar la contraseña.", "Aceptar");
            return;
        }

        bool datosCorrectos = false;

        for (int fila = 0; fila < usuarios.GetLength(0); fila++)
        {
            string usuarioCorrecto = usuarios[fila, 0];
            string passwordCorrecto = usuarios[fila, 1];

            if (usuarioIngresado == usuarioCorrecto && passwordIngresado == passwordCorrecto)
            {
                datosCorrectos = true;
                break;
            }
        }

        if (datosCorrectos)
        {
            await DisplayAlert($"Bienvenido {usuarioIngresado}", "Inicio de sesión correcto.", "Aceptar");

            await Navigation.PushAsync(new Registro(usuarioIngresado));
        }
        else
        {
            await DisplayAlert("Dato incorrecto", "Usuario o contraseña incorrectos.", "Aceptar");
        }
    }

    private async void OnAcercaDeClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AcercaDe());
    }
}