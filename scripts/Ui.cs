using Godot;
using System;
using System.Collections;

public partial class Ui : Control
{
    private Jugador jugador;
    private Label vidaLabel;
    private Sprite2D moriste;
    private Sprite2D muriendo;

    public void _ready()
    {
        jugador = GetNode<Jugador>("../../Entidades/Jugador");
        vidaLabel = GetNode<Label>("HP");
        moriste = GetNode<Sprite2D>("Moriste2");
        muriendo = GetNode<Sprite2D>("PeligroTexture");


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
            vidaLabel.Text = "";
            jugador.QueueFree();
        }
    }

}
