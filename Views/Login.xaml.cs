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
        string usuarioIngresado = UsuarioEntry.Text;
        string passwordIngresado = PasswordEntry.Text;

        if (string.IsNullOrWhiteSpace(usuarioIngresado))
        {
            await DisplayAlertAsync("Error", "Debe ingresar el usuario.", "Aceptar");
            return;
        }

        if (string.IsNullOrWhiteSpace(passwordIngresado))
        {
            await DisplayAlertAsync("Error", "Debe ingresar la contraseña.", "Aceptar");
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
            await DisplayAlertAsync("Bienvenido", "Inicio de sesión correcto.", "Aceptar");
            
            string usuarioEnviar = Uri.EscapeDataString(usuarioIngresado);

            await Shell.Current.GoToAsync($"{nameof(Registro)}?usuario={usuarioEnviar}");
        }
        else
        {
            await DisplayAlertAsync("Dato incorrecto", "Usuario o contraseña incorrectos.", "Aceptar");
        }
    }
}