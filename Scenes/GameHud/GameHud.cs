using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class GameHud : Control
{
	[Export] private ColorRect _colorRect;
	[Export] private Label _gameOverLabel;
	[Export] private Label _scoreLabel;
	[Export] private Timer _completeTimer;
	[Export] private AudioStreamPlayer _youWinSound;
	[Export] private AudioStreamPlayer _gameOverSound;
	[Export] private HBoxContainer _hBHearts;

	private bool _canContinue;
	private int _scores;
	private List<TextureRect> _hearts;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
        GD.Print("GameHud is ready.");
        
        _hearts = _hBHearts.GetChildren().OfType<TextureRect>().ToList();
        
		_colorRect.Hide();
		SignalHub.Instance.OnLevelCompleted += OnLevelCompleted;
		SignalHub.Instance.OnScored += OnScored;
		SignalHub.Instance.OnPlayerHit += OnPlayerHit;
		_completeTimer.Timeout += OnCompleteTimerTimeout;
		UpdateScoreLabel(0);
	}

	public override void _ExitTree()
	{
		SignalHub.Instance.OnLevelCompleted -= OnLevelCompleted;
		SignalHub.Instance.OnScored -= OnScored;
		SignalHub.Instance.OnPlayerHit -= OnPlayerHit;
	}

	public override void _Input(InputEvent @event)
	{
		if (@event.IsActionPressed("quit"))
		{
			GameManager.ChangeToMain();
		}

		if (_canContinue && @event.IsActionPressed("shoot"))
		{
			GameManager.ChangeToMain();
		}
	}

	private void UpdateScoreLabel(int scores)
	{
		_scoreLabel.Text = scores.ToString("D4");
	}

	private void OnCompleteTimerTimeout()
	{
		_canContinue = true;
	}

	private void OnLevelCompleted(bool win)
	{
		GetTree().Paused = true;
		_colorRect.Show();
        
        if (win)
		{
			_youWinSound.Play();
            _gameOverLabel.Text = "YOU WIN!";
		}
		else
		{
			_gameOverSound.Play();
            _gameOverLabel.Text = "GAME OVER!";
		}
        
		_completeTimer.Start();
	}

	private void OnScored(int scores)
	{
		_scores += scores;
		UpdateScoreLabel(_scores);
	}

	private void OnPlayerHit(int health, bool shake)
	{
		for (int i = 0; i < _hearts.Count; i++)
		{
			_hearts[i].Visible = i < health;
		}
        
		if (health <= 0)
		{
			OnLevelCompleted(false);
		}
		else if (shake)
		{
			// Implement screen shake effect here
		}
	}
}
