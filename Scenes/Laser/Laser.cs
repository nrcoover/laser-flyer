using Godot;

public partial class Laser : Area2D
{
	[Export] AudioStreamPlayer2D _laserBuzzAudio;

	public void PlayLaserBuzzAudio()
	{
		_laserBuzzAudio.Play();
	}
}
