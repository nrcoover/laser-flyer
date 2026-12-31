using Godot;

public partial class SaveDataManager : Node
{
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
      }
    }
  }

  public override void _Ready()
  {
    Instance ??= this;
  }


}
