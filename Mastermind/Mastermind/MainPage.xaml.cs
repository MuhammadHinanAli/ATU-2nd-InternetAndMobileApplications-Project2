//using Newtonsoft.Json;
using System.Reflection;

namespace Mastermind;

public class GameState
{
    public int[] playerRows;

    public GameState()
    {
        playerRows = new int[3];
    }
}

public partial class MainPage : ContentPage
{
    private string filename = "myFile.txt";
    private GameState _gameState;
    private Random _random;

    //store the guess in first row for the results
    private Button currentGuessPeg;
    Color[] myColours = { Colors.Red, Colors.Green, Colors.Yellow, Colors.Blue };

    public MainPage()
    {
        InitializeComponent();
        _random = new Random();
        BtnGuess1.BackgroundColor = myColours[_random.Next(0, 4)];
        BtnGuess2.BackgroundColor = myColours[_random.Next(0, 4)];
        BtnGuess3.BackgroundColor = myColours[_random.Next(0, 4)];
        BtnGuess4.BackgroundColor = myColours[_random.Next(0, 4)];

    }
    private void BtnStart_Clicked(object sender, EventArgs e)
    {
        GameBoard.IsVisible = true;
        Intro.IsVisible = true;
        Intro1.IsVisible = true;
    }// button to start the game
    private void BtnCheck_Clicked(object sender, EventArgs e)
    {
        BtnGuess1.IsVisible = true;
        BtnGuess2.IsVisible = true;
        BtnGuess3.IsVisible = true;
        BtnGuess4.IsVisible = true;
    }// to check the results with guessed pegs 
    private void BtnReset_Clicked(object sender, EventArgs e)
    {
        Intro.IsVisible = false;
        Intro1.IsVisible = false;
        GameBoard.IsVisible = false;
        Colour.IsVisible = false;
        ColourBoard.IsVisible = false;
        BtnCheck.IsVisible = false;
        BtnGuess1.IsVisible = false;
        BtnGuess2.IsVisible = false;
        BtnGuess3.IsVisible = false;
        BtnGuess4.IsVisible = false;
        BtnReset.IsVisible = false;
        //ResetTheGameBoard();
    }// to check the results with guessed pegs 



    private void TapGestureRecognizer_Tapped(object sender, EventArgs e)
    {
    }

    private void Button_Clicked(object sender, EventArgs e)
    {
        if (currentGuessPeg != null) currentGuessPeg.BorderColor = Colors.Transparent;

        currentGuessPeg = (Button)sender;
        currentGuessPeg.BorderColor = Colors.Magenta;
        ColourBoard.IsVisible = true;
        Colour.IsVisible = true;
        BtnCheck.IsVisible = true;
        BtnReset.IsVisible = true;
    } // giving colour to the grid of the GAME BOARD from the ColourBoard

    private void ColorGuessBoxView_Tapped(object sender, EventArgs e)
    {
        BoxView b = (BoxView)sender;

        currentGuessPeg.BackgroundColor = b.Color;
        currentGuessPeg.BorderColor = Colors.Transparent;
        ColourBoard.IsVisible = true;
    } // drops the the colour to the GAME BOARD from the Colour Board

    private void ResetTheGameBoard()
    {
        Button button; // local variable

        foreach (var item in GameBoard.Children)
        {
            if (item.GetType() == typeof(Button))
            {
                button = (Button)item;
                button.IsVisible = true;
            }
        }
    } // make all buttons visible - use foreach statement
      // check all items in the Children collection

   /*
   private GameState ReadJsonFile()
   {
      GameState gs = null;
      string jsonText = "";

     try     // reading the local directory (environment.specialfolders)
     {
        string path = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string fname = Path.Combine(path, filename);
        using (var reader = new StreamReader(fname))
        {
            jsonText = reader.ReadToEnd();
        }
     }
     catch (Exception ex)    // if that fails, then read the embedded resource
     {
         string errorMsg = ex.Message;
     }   // end try catch
      if (jsonText != "")
      {
        gs = new GameState();
        gs = JsonConvert.DeserializeObject<GameState>(jsonText);
        return gs;
      }
    else
        return null;
   }
    public void SaveListOfData(GameState gs)
    {
       string path = Environment.GetFolderPath(
                                   Environment.SpecialFolder.LocalApplicationData);
        string fname = Path.Combine(path, filename);
        using (var writer = new StreamWriter(fname, false))
        {
           string jsonText = JsonConvert.SerializeObject(gs);
           writer.WriteLine(jsonText);
        }
    }

   private void BtnReadFile_Clicked(object sender, EventArgs e)
   {
       string fileContent = "";
       _gameState = ReadJsonFile();

      if(_gameState != null)
      {
        fileContent = "Row values: " + _gameState.playerRows[0];
      }
      else
      {
        fileContent = "no file found";
      }
      //        LblFileStuff.Text = fileContent;

   }

    private void BtnWriteFile_Clicked(object sender, EventArgs e)
    {
      GameState gs = new GameState();

       gs.playerRows[0] = 134;
       gs.playerRows[1] = 234;
       gs.playerRows[2] = 334;

       SaveListOfData(gs);

    }*/

}



