using Godot;

public partial class GameManager : Node
{
  public static GameManager Instance { get; private set; }

  private PackedScene _mainMenuScene = GD.Load<PackedScene>("res://Scenes/MainMenu/MainMenu.tscn");
  private PackedScene _gameScene = GD.Load<PackedScene>("res://Scenes/Game/Game.tscn");

  public PackedScene GameScene { get { return _gameScene; } }
  public PackedScene MainMenuScene { get { return _mainMenuScene; } }

  public override void _Ready()
  {
    Instance ??= this;
  }

  public static void LoadMainMenu()
  {
    Instance.GetTree().ChangeSceneToPacked(Instance.MainMenuScene);
  }

  public static void LoadGame()
  {
    Instance.GetTree().ChangeSceneToPacked(Instance.GameScene);
  }
}
