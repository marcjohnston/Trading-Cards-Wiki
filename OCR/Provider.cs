using System.Drawing;
using System.IO;
using Tesseract;
using WeCantSpell.Hunspell;

namespace TradingCardsWiki.OCR
{
  public class Provider
  {
    private readonly WordList dictionary;

    public Provider()
    {
      using FileStream dictionaryStream = File.OpenRead("en_us.dic");
      using FileStream affixStream = File.OpenRead("en_us.aff");
      dictionary = WordList.CreateFromStreams(dictionaryStream, affixStream);
    }

    private int ValidWordCount(string[] words)
    {
      int count = 0;
      foreach (string word in words)
      {
        if (dictionary.Check(word))
          count++;
      }
      return count;
    }

    public TextResults GetText(Bitmap bitmap)
    {
      using MemoryStream outStream = new MemoryStream();
      bitmap.Save(outStream, System.Drawing.Imaging.ImageFormat.Tiff);
      byte[] tiffBitmapData = outStream.ToArray();

      // Load the TIFF image into a Pix object for Tesseract.
      using Pix image = Pix.LoadTiffFromMemory(tiffBitmapData);

      // OCR the image and get the text.
      TesseractEngine _tesseractEngine = new TesseractEngine(@"D:\TFS\marc-johnston.visualstudio.com\TradingCardsWiki\OCR\tessdata", "eng", EngineMode.Default);
      string text = _tesseractEngine.Process(image).GetText();

      string[] words = text.Split(' ', '\n');
      int validWordCount = ValidWordCount(words);

      return new TextResults()
      {
        Text = text,
        WordCount = words.Length,
        ValidCount = validWordCount
      };
    }

    /// <summary>
    /// Returns the text found from an optical-character-recogniztion (OCR) process (using Tesseract) from a bitmap.  This method performs the
    /// rotate and flip and then calls the GetText(Bitmap) method.
    /// </summary>
    /// <param name="bitmap"></param>
    /// <param name="rotateFlipType"></param>
    /// <returns></returns>
    public TextResults GetText(Bitmap bitmap, RotateFlipType rotateFlipType)
    {
      bitmap.RotateFlip(rotateFlipType);
      return GetText(bitmap);
    }

    /// <summary>
    /// Returns the text found from an optical-character-recogniztion (OCR) process (using Tesseract) from a data-url.  This method converts
    /// the data-url into a bitmap and then utilizes the GetText(Bitmap, RotateFlipType) method.
    /// </summary>
    /// <param name="dataUrlBytes"></param>
    /// <returns></returns>
    public TextResults GetText(byte[] dataUrlBytes)
    {
      // We need to convert the image into TIFF for Tesseract.  Tesseract does not support conversions in .NET Core.
      using MemoryStream inStream = new MemoryStream(dataUrlBytes);
      using Bitmap bitmap = new Bitmap(inStream);
      return GetText(bitmap, RotateFlipType.RotateNoneFlipNone);
    }

    //public SpellCheckResults SpellCheck(string text)
    //{
    //}

    //public string CorrectSpelling(string text)
    //{
    //  using FileStream dictionaryStream = File.OpenRead("en_us.dic");
    //  using FileStream affixStream = File.OpenRead("en_us.aff");
    //  {
    //    WordList dictionary = WordList.CreateFromStreams(dictionaryStream, affixStream);
    //    string[] words = text.Split(' ', '\n');
    //    foreach (string word in words)
    //    {
    //      if (!string.IsNullOrWhiteSpace(word) && !dictionary.Check(word))
    //      {
    //        string[] suggestions = dictionary.Suggest(word).ToArray();
    //        if (suggestions.Length > 0)
    //        {
    //          string newWord = suggestions[0];
    //        }
    //      }
    //    }
    //  }
    //  return text;
    //}
  }
}
