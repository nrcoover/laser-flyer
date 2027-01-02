using Godot;

public partial class GameManager : Node
{
  public static GameManager Instance { get; private set; }

  private PackedScene _nextScene;
  private FadeTransition _fadeTransition;

  private PackedScene _mainMenuScene = GD.Load<PackedScene>("res://Scenes/MainMenu/MainMenu.tscn");
  private PackedScene _gameScene = GD.Load<PackedScene>("res://Scenes/Game/Game.tscn");
  private PackedScene _loadingScene = GD.Load<PackedScene>("res://Scenes/Transitions/LoadingScreen.tscn");
  private PackedScene _fadeTransitionScene = GD.Load<PackedScene>("res://Scenes/Transitions/FadeTransition.tscn");


  public PackedScene NextScene 
  {
    get { return _nextScene; }
    set { _nextScene = value; }
  }

  public PackedScene GameScene { get { return _gameScene; } }
  public PackedScene MainMenuScene { get { return _mainMenuScene; } }
  public PackedScene LoadingScreenScene { get { return _loadingScene; } }
  public PackedScene FadeTransitionScene { get { return _fadeTransitionScene; } }



  public override void _Ready()
  {
    Instance ??= this;
    ProcessMode = ProcessModeEnum.Always;

    AddFadeTransitionScene();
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
    Instance.StartSceneTransition(Instance.MainMenuScene);
  }

  public static void LoadGame()
  {
    Instance.StartSceneTransition(Instance.GameScene);
  }

  private void AddFadeTransitionScene()
  {
    _fadeTransition = _fadeTransitionScene.Instantiate<FadeTransition>();
    AddChild(_fadeTransition);
  }

  private void StartSceneTransition(PackedScene nextScene)
  {
    _nextScene = nextScene;
    _fadeTransition.PlayAnimation();
  }
}
