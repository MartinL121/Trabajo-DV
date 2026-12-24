using Godot;
using System;
using System.Collections;

public partial class Ui : Control
{
    private Jugador jugador;
    private Label vidaLabel;
    private Label reinicio;
    private Sprite2D moriste;
    private Sprite2D muriendo;
    private Sprite2D ganaste;
    private bool mouseCap = true;
    public int enemigos_vivos=5;
    public Label restanteEnemigos;
    public void _ready()
    {
        jugador = GetNode<Jugador>("../../Entidades/Jugador");
        vidaLabel = GetNode<Label>("HP");
        moriste = GetNode<Sprite2D>("Moriste2");
        muriendo = GetNode<Sprite2D>("PeligroTexture");
        reinicio = GetNode<Label>("Reiniciar");
        ganaste = GetNode<Sprite2D>("Ganaste");
        restanteEnemigos =GetNode<Label>("RestanteEnemigos");

        jugador.VidaCambiada += ActualizarVida;
        ActualizarVida(jugador.jugador_vida);
    }

    private void ActualizarVida(int vida)
    {
        vidaLabel.Text = "Salud " + vida.ToString() + "%";
        float porcentaje = 1.0f - (vida / 100.0f);

        Color color= muriendo.Modulate;
        color.A = porcentaje;
        muriendo.Modulate = color;

        if (vida <= 0)
        {
            moriste.Visible=true;
            reinicio.Visible=true;
            vidaLabel.Text = "";
            jugador.QueueFree();
        }
    }
    public override void _Input(InputEvent @event)
    {
        if (Input.IsActionJustPressed("Reset"))
        {
            GetTree().ReloadCurrentScene();
        }
        if (Input.IsActionJustPressed("ui_cancel"))
		{
            if (mouseCap)
            {
                Input.MouseMode = Input.MouseModeEnum.Visible;
                mouseCap = false;
            }
            else
            {
                Input.MouseMode = Input.MouseModeEnum.Captured;
                mouseCap = true;
            }
		}
    }
    public override void _PhysicsProcess(double delta)
    {
        restanteEnemigos.Text= "Enemigos restantes \n" + enemigos_vivos.ToString();

        if(enemigos_vivos <= 0)
        {
            ganar();
        }
    }
    public void ganar()
    {
        reinicio.Visible=true;
        ganaste.Visible=true;
    }
}
