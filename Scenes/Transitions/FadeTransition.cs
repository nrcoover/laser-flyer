using Godot;
using LaserFlyer.Constants;

public partial class FadeTransition : CanvasLayer
{
  [Export] private AnimationPlayer _animationPlayer;

  public void PlayAnimation()
  {
    _animationPlayer.Play(Constants.Animations.Loading.Fade);
  }

  public void SwitchScene()
  {
    GameManager.LoadNextScene();
  }
}
