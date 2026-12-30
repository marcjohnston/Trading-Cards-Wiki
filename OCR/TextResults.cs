namespace TradingCardsWiki.OCR
{
  public class TextResults
  {
    public string Text { get; set; }
    public int WordCount { get; set; }
    public int ValidCount { get; set; }

    public double ValidPercentage
    {
      get
      {
        return (double)ValidCount / (double)WordCount;
      }
    }
  }
}
