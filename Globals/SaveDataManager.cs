using Godot;

public partial class SaveDataManager : Node
{
  private const string SAVE_DATA_FILE_PATH = "user://laser-flyer-save-data.tres";

  public static SaveDataManager Instance { get; private set; }

  private int _highScore = 0;

  public int HighScore
  {
    get
    {
      return _highScore;
    }
    set
    {
      if (value > _highScore)
      {
        _highScore = value;
        SaveDataToFile();
      }
    }
  }

  public override void _Ready()
  {
    Instance ??= this;

    LoadSaveDataFromFile();
  }

  private void SaveDataToFile()
  {
    var highScoreResource = new HighScoreResource
    {
      HighScore = _highScore
    };

    ResourceSaver.Save(highScoreResource, SAVE_DATA_FILE_PATH);    
  }

  private void LoadSaveDataFromFile()
  {
    if (!ResourceLoader.Exists(SAVE_DATA_FILE_PATH))
    {
      return;
    }

    var highScoreResource = ResourceLoader.Load<HighScoreResource>(SAVE_DATA_FILE_PATH);

    if (highScoreResource != null)
    {
      _highScore = highScoreResource.HighScore;
    }
  }
}
