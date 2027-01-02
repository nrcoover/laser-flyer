using Godot;

public partial class GameManager : Node
{
  public static GameManager Instance { get; private set; }

  private PackedScene _nextScene;
  private PackedScene _mainMenuScene = GD.Load<PackedScene>("res://Scenes/MainMenu/MainMenu.tscn");
  private PackedScene _gameScene = GD.Load<PackedScene>("res://Scenes/Game/Game.tscn");
  private PackedScene _loadingScene = GD.Load<PackedScene>("res://Scenes/Transitions/LoadingScreen.tscn");


  public PackedScene NextScene 
  {
    get { return _nextScene; }
    set { _nextScene = value; }
  }

  public PackedScene GameScene { get { return _gameScene; } }
  public PackedScene MainMenuScene { get { return _mainMenuScene; } }
  public PackedScene LoadingScreenScene { get { return _loadingScene; } }

  public override void _Ready()
  {
    Instance ??= this;
    ProcessMode = ProcessModeEnum.Always;
  }

  public static void LoadNextScene()
  {
    if (Instance.NextScene != null)
    {
      Instance.GetTree().ChangeSceneToPacked(Instance.NextScene);
    }
  }

  public static void LoadMainMenu()
  {
    Instance.NextScene = Instance.MainMenuScene;
    Instance.GetTree().ChangeSceneToPacked(Instance.LoadingScreenScene);
  }

  public static void LoadGame()
  {
    Instance.NextScene = Instance.GameScene;
    Instance.GetTree().ChangeSceneToPacked(Instance.LoadingScreenScene);
  }
}
