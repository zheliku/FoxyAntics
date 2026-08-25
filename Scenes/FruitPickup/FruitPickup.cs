using Godot;
using System;

public partial class FruitPickup : Area2D
{
	[Export] private AnimatedSprite2D _animatedSprite2D;
	[Export] private AudioStreamPlayer2D _sound;
	[Export] private int _scores = 2;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		PlayRandomAnimation();
		AreaEntered += OnAreaEntered;
		_sound.Finished += QueueFree; // QueueFree after sound finishes playing
	}

	private void PlayRandomAnimation()
	{
		var animNames = _animatedSprite2D.SpriteFrames.GetAnimationNames();
		var randomIndex = new Random().Next(animNames.Length);
		var randomAnimation = animNames[randomIndex];
		_animatedSprite2D.Play(randomAnimation);
	}

	private void OnAreaEntered(Area2D area)
	{
		_sound.Play();
		Hide();
        SignalHub.EmitScored(_scores);
		AreaEntered -= OnAreaEntered; // Unsubscribe to prevent multiple triggers
	}
}
