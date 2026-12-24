using Godot;
using System;
using System.Collections;
using System.Runtime.CompilerServices;
public partial class Enemigo : CharacterBody3D
{
    private Area3D areaAtaque;
    private Area3D areaHostil;
    private bool puedeAtacar = true;
    private bool Peligro = false;
    private MeshInstance3D ojo;
    private int vida=100;
    private Label3D vidaLabel;
    private MeshInstance3D cabeza;
    private Jugador jugador;
    private Ui ui;
    [Export] private float cooldownAtaque = 1.5f;
    [Export] private int danio=20;

    public override void _Ready()
    {
        areaAtaque = GetNode<Area3D>("AreaAtaque");
        areaHostil = GetNode<Area3D>("AreaHostil");
        ojo = GetNode<MeshInstance3D>("Cabeza/Mirar");
        vidaLabel = GetNode<Label3D>("Vida");
        cabeza = GetNode<MeshInstance3D>("Cabeza");
        jugador = GetNode<Jugador>("../Jugador");
        ui = GetNode<Ui>("../../CanvasLayer/UI");
        areaHostil.BodyEntered += EnRango;
        areaHostil.BodyExited += NoRango;
    }
    private void MirarJugador()
    {
        if (jugador == null)
        {
            return;
        }
        Vector3 objetivo = jugador.GlobalPosition;
        cabeza.LookAt(objetivo, Vector3.Up);
    }
    private void EnRango(Node3D Body)
    {
        if (Body is Jugador)
        {
            Peligro = true;
            if (puedeAtacar)
            {
                Ataque();
            }
        }
        
    }
    public override void _Process(double delta)
    {
        if (Peligro)
        {
            MirarJugador();
        }
    }

    private void NoRango(Node3D Body)
    {
        if (Body is Jugador)
        {
            Peligro=false;
        }
    }
    private async void FlashAtaque()
    {
        StandardMaterial3D material = ojo.GetActiveMaterial(0) as StandardMaterial3D;

        if (material == null)
        {
            return;
        }
        material.AlbedoColor = Colors.White;
        await ToSignal(
            GetTree().CreateTimer(0.1f),SceneTreeTimer.SignalName.Timeout
        );
        material.AlbedoColor = Colors.Black;
    }
    private async void Ataque()
    {
        puedeAtacar = false;
        
        FlashAtaque();
        EjecutarGolpe();

        await ToSignal(
            GetTree().CreateTimer(cooldownAtaque),
            SceneTreeTimer.SignalName.Timeout
        );

        puedeAtacar = true;

        if (Peligro)
        {
            Ataque();
        }
    }
    private void EjecutarGolpe()
    {
        foreach (Node3D body in areaAtaque.GetOverlappingBodies())
        {
            if (body is Jugador jugador)
            {
                jugador.recibir_Danio(danio);
            }
        }
    }
    public void RecibirDanio(int danio)
    {
        vida -= danio;

        vidaLabel.Text = vida.ToString();

        if (vida <= 0)
        {
            Morir();
        }
    }
    private void Morir()
    {
        ui.enemigos_vivos -= 1;
        QueueFree();
    }
}
