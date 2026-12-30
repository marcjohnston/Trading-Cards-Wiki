using byMarc.Deskew;
using byMarc.NetCore3.Deskew.Models;
using byMarc.NetStandard2.Library.DataUrl;
using byMarc.NetStandard2.Library.Imaging;
using byMarc.NetStandard2.Library.Imaging.Analysis;
using byMarc.NetStandard2.Library.Imaging.Drawing;
using byMarc.NetStandard2.Library.Imaging.Images;
using byMarc.NetStandard2.Library.Imaging.Primitives;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Text;
using System.Windows.Forms;
using Point = byMarc.NetStandard2.Library.Imaging.Primitives.Point;
using Rectangle = byMarc.NetStandard2.Library.Imaging.Primitives.Rectangle;
using Size = byMarc.NetStandard2.Library.Imaging.Primitives.Size;

namespace WindowsFormsApp1
{
  public partial class Form1 : Form
  {
    private string filename = null;
    private ArgbImage scanImage;

    public Form1()
    {
      InitializeComponent();
    }

    private void Form1_Load(object sender, EventArgs e)
    {
      textBox1.Text = "70"; // This is about 35% contrast.
    }
   
    private void Deskew()
    {
      if (filename == null)
        return;

      Stopwatch stopwatch = new Stopwatch();
      stopwatch.Start();

      Bitmap bitmap = new Bitmap(filename);
      scanImage = ArgbImage.FromBitmap(bitmap);
      ArgbImage originalImage = (ArgbImage)ArgbImage.FromBitmap(bitmap);
      ArgbImage image = (ArgbImage)originalImage.Clone();
      pictureBox1.Image = image.ToBitmap();

      // Get the set of points bordering the edge of the image.
      SetOfPoints edgePoints = image.Rectangle.EdgePoints();

      // Compute the average color.
      ArgbColor average = edgePoints.Select((point) => image.Pixel[point.Y][point.X]).Average();

      // Build a color tester to test all of the pixels around the border for the average color with a tolerance specified by the IDE.
      byte tolerance = byte.Parse(textBox1.Text);
      ArgbDifferenceTestColor borderColorTest = new ArgbDifferenceTestColor(new ArgbColor(255, average.Red, average.Green, average.Blue), null, tolerance, tolerance, tolerance);
      ITestPixel borderTest = new TestPixel(new GetPixel<ArgbColor>(image), new ArgbDifferenceTestColor(new ArgbColor(255, average.Red, average.Green, average.Blue), null, tolerance, tolerance, tolerance));
      SetOfPoints[] shapes = Shapes.ExtractShapes(image.Rectangle, borderTest);

      // Sort the shapes for display.
      shapes = shapes.OrderByDescending((setOfPoints) => setOfPoints.Count).ToArray();

      List<string> shapeLengths = new List<string>();
      for (int index = 0; index < shapes.Length; index++)
      {
        SetOfPoints shape = shapes[index];
        shapeLengths.Add($"Shape#{index + 1} has {shape.Count} points.");
      }
      listBox1.Items.Clear();
      listBox1.Items.AddRange(shapeLengths.ToArray());

      int minimumShapeSize = (int)((double)(image.Width * image.Height) / 100); // We can recognize up to 100 images?
      List<SetOfPoints> detectedShapes = new List<SetOfPoints>();
      foreach (SetOfPoints shape in shapes)
      {
        if (shape.Count >= minimumShapeSize)
          detectedShapes.Add(shape);
      }

      listBox2.SuspendLayout();
      for (int index = 0; index < detectedShapes.Count; index++)
      {
        SetOfPoints shape = detectedShapes[index];
        listBox2.Items.Add($"Shape#{index + 1} has {shape.Count} points.");
      }
      listBox2.ResumeLayout();

      if (detectedShapes.Count == 0)
      {
        MessageBox.Show("No shapes detected.");
        return;
      }

      LRTBPoints lrtbPoints = LRTBPoints.DetectEdges(image.Size, detectedShapes[0]);

      UpdateListBox(listBox3, lrtbPoints.TopPoints);
      UpdateListBox(listBox4, lrtbPoints.BottomPoints);
      UpdateListBox(listBox5, lrtbPoints.LeftPoints);
      UpdateListBox(listBox6, lrtbPoints.RightPoints);

      ScannedLine topBestLine = ScannedLine.Detect(lrtbPoints.TopPoints);
      ScannedLine bottomBestLine = ScannedLine.Detect(lrtbPoints.BottomPoints);
      ScannedLine leftBestLine = ScannedLine.Detect(lrtbPoints.LeftPoints);
      ScannedLine rightBestLine = ScannedLine.Detect(lrtbPoints.RightPoints);

      ArgbImage borderLines = originalImage.Clone();
      IDrawPixel redDrawPixel = new ArgbDrawPixel(borderLines, 255, 255, 0, 0);
      BresenhamDrawLine drawRedLine = new BresenhamDrawLine(redDrawPixel);
      LineSegment topWindowLineSegment = topBestLine.LineFormula.ToLineSegment(image.Rectangle);
      drawRedLine.Draw(topWindowLineSegment);

      LineSegment bottomWindowLineSegment = bottomBestLine.LineFormula.ToLineSegment(image.Rectangle);
      drawRedLine.Draw(bottomWindowLineSegment);

      LineSegment leftWindowLineSegment = leftBestLine.LineFormula.ToLineSegment(image.Rectangle);
      drawRedLine.Draw(leftWindowLineSegment);

      LineSegment rightWindowLineSegment = rightBestLine.LineFormula.ToLineSegment(image.Rectangle);
      drawRedLine.Draw(rightWindowLineSegment);

      pictureBox8.Image = borderLines.ToBitmap();

      // Generate bounding line segments for the image.
      Quadrilateral quadrilateral = new Quadrilateral(topWindowLineSegment, bottomWindowLineSegment, leftWindowLineSegment, rightWindowLineSegment);
      ITestColor isTransparentColorTester = new ArgbDifferenceTestColor(new ArgbColor(0, 0, 0, 0), 0, 255, 255, 255);
      ITestPixel isTransparentColorPixelTester = new TestPixel(new GetPixel<ArgbColor>(image), isTransparentColorTester);
      TrimLib.Trim(quadrilateral, isTransparentColorPixelTester);

      ArgbImage intersectionsImage = originalImage.Clone();
      IDrawPixel blueDrawPixel = new ArgbDrawPixel(intersectionsImage, 255, 0, 0, 255);
      IDrawPixel redDrawPixelForIntersectionsImage = new ArgbDrawPixel(intersectionsImage, 255, 255, 0, 0);
      BresenhamDrawLine.DrawQuadrilateral(quadrilateral, redDrawPixelForIntersectionsImage);

      IDrawCircle drawCircle = new MidpointFillCircle(blueDrawPixel, new BresenhamDrawLine(blueDrawPixel));
      drawCircle.DrawCircle(quadrilateral.TopLeft, 25);
      drawCircle.DrawCircle(quadrilateral.TopRight, 25);
      drawCircle.DrawCircle(quadrilateral.BottomLeft, 25);
      drawCircle.DrawCircle(quadrilateral.BottomRight, 25);
      pictureBox4.Image = intersectionsImage.ToBitmap();

      // Generate a new image.
      Size newSize = quadrilateral.MaximalRectangle();
      ArgbImage argb32BitImage = new ArgbImage(newSize);
      DeskewLib.Process(quadrilateral, newSize, new GetPixel<ArgbColor>(image), new PutPixel<ArgbColor>(argb32BitImage));
      pictureBox5.Image = argb32BitImage.ToBitmap();

      stopwatch.Stop();
      label1.Text = $"{stopwatch.ElapsedMilliseconds} ms elapsed time";

      if (checkBox1.Checked)
      {
        string fullPath = System.IO.Path.GetFullPath(filename);
        string folder = System.IO.Path.GetDirectoryName(fullPath);
        string filenameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(fullPath);
        string extension = System.IO.Path.GetExtension(fullPath);
        string newFilename = System.IO.Path.Combine(folder, $"{filenameWithoutExtension}_deskew10{extension}");
        pictureBox5.Image.Save(newFilename);
      }
    }

    private void UpdateListScans(ListBox sortedListBox, ListBox inOrderListBox, ScannedLine[] scanResults)
    {
      inOrderListBox.Items.Clear();
      inOrderListBox.Items.AddRange(scanResults);

      sortedListBox.Items.Clear();
      sortedListBox.Items.AddRange(scanResults);
    }

    private void UpdateListBox(ListBox listBox, Point[] points)
    {
      List<object> items = new List<object>();
      foreach (Point point in points)
        items.Add(point);
      listBox.Items.Clear();
      listBox.Items.AddRange(items.ToArray());
    }


    private void tabPage8_DragDrop(object sender, DragEventArgs e)
    {
      string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
      foreach (string droppedFilename in files)
      {
        filename = droppedFilename;
        Deskew();
      }
    }

    private void tabPage8_DragOver(object sender, DragEventArgs e)
    {
      if (e.Data.GetDataPresent(DataFormats.FileDrop)) 
        e.Effect = DragDropEffects.Copy;
    }

    private void button1_Click(object sender, EventArgs e)
    {
      Deskew();
    }

    private void listBox10_SelectedIndexChanged(object sender, EventArgs e)
    {
      ShowScanResult((ScannedLine)listBox10.SelectedItem);
    }

    private void ShowScanResult(ScannedLine scanResult)
    {
      ArgbImage image = scanImage.Clone();
      BresenhamDrawLine line = new BresenhamDrawLine(new BoxDrawPixel(new ArgbDrawPixel(image, 255, 255, 0, 0)));
      line.Draw(scanResult.LeftPoint, scanResult.RightPoint);
      pictureBox3.Image = image.ToBitmap();
    }

    private void listBox9_SelectedIndexChanged(object sender, EventArgs e)
    {
      ShowScanResult((ScannedLine)listBox9.SelectedItem);
    }

    private void listBox7_SelectedIndexChanged(object sender, EventArgs e)
    {
      ShowScanResult((ScannedLine)listBox7.SelectedItem);
    }

    private void listBox8_SelectedIndexChanged(object sender, EventArgs e)
    {
      ShowScanResult((ScannedLine)listBox8.SelectedItem);
    }

    private void PlotPoints(ListBox.ObjectCollection items)
    {
      ArgbImage image = scanImage.Clone();
      IDrawPixel drawPixel = new BoxDrawPixel(new ArgbDrawPixel(image, 255, 255, 0, 0));
      foreach (Point point in items)
        drawPixel.Draw(point.X, point.Y);
      pictureBox6.Image = image.ToBitmap();
    }

    private void tabControl3_SelectedIndexChanged(object sender, EventArgs e)
    {
      ListBox listBox = (ListBox)tabControl3.SelectedTab.Controls[0];
      PlotPoints(listBox.Items);
    }

    private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
    {
      if (tabControl1.SelectedTab.Text == "TBLR Points")
      {
        ListBox listBox = (ListBox)tabControl3.SelectedTab.Controls[0];
        PlotPoints(listBox.Items);
      }
    }

    private void listBox11_SelectedIndexChanged(object sender, EventArgs e)
    {
      ShowScanResult((ScannedLine)listBox11.SelectedItem);
    }

    private void listBox12_SelectedIndexChanged(object sender, EventArgs e)
    {
      ShowScanResult((ScannedLine)listBox12.SelectedItem);
    }

    private void listBox13_SelectedIndexChanged(object sender, EventArgs e)
    {
      ShowScanResult((ScannedLine)listBox13.SelectedItem);
    }

    private void listBox14_SelectedIndexChanged(object sender, EventArgs e)
    {
      ShowScanResult((ScannedLine)listBox14.SelectedItem);
    }

    private void splitContainer3_Panel1_DragEnter(object sender, DragEventArgs e)
    {
      if (e.Data.GetDataPresent(DataFormats.FileDrop))
        e.Effect = DragDropEffects.Copy;
    }

    private async void splitContainer3_Panel1_DragDrop(object sender, DragEventArgs e)
    {
      try
      {
        string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
        foreach (string droppedFilename in files)
        {
          Image bitmap = Image.FromFile(droppedFilename);
          MemoryStream memoryStream = new MemoryStream();
          bitmap.Save(memoryStream, ImageFormat.Png); // We want to upload the original image ... without any loss.

          DeskewRequest request = new DeskewRequest()
          {
            ImageDataUrl = DataUrl.ConvertTo(memoryStream.ToArray()),
            Tolerance = byte.Parse(textBox2.Text)
          };

          using (HttpClient client = new HttpClient())
          {
            HttpContent httpContent = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8);
            httpContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            HttpResponseMessage response = await client.PostAsync(textBox3.Text, httpContent);
            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
              string responseContent = await response.Content.ReadAsStringAsync();
              DeskewResponse deskewResponse = JsonConvert.DeserializeObject<DeskewResponse>(responseContent);
              byte[] deskewedBytes = DataUrl.ConvertFrom(deskewResponse.DeskewedImageDataUrl);
              memoryStream = new MemoryStream(deskewedBytes);
              Image deskewedImage = Image.FromStream(memoryStream);
              pictureBox7.Image = deskewedImage;

              if (checkBox2.Checked)
              {
                string path = Path.GetDirectoryName(droppedFilename);
                string filename = Path.GetFileNameWithoutExtension(droppedFilename);
                string extension = Path.GetExtension(droppedFilename);
                deskewedImage.Save($@"{path}\_{filename}.{extension}", ImageFormat.Png);
              }
            }
            else
              label3.Text = response.StatusCode.ToString();
          }
        }
      }
      catch(Exception ex)
      {
        label3.Text = ex.Message;
      }
    }
  }

  public class BoxDrawPixel : IDrawPixel
  {
    private readonly IDrawPixel _drawPixel;
    public bool Cancel()
    {
      return _drawPixel.Cancel();
    }

    public void Draw(int x, int y)
    {
      Draw(new Point(x, y));
    }

    public void Draw(Point p)
    {
      _drawPixel.Draw(p.Offset(-1, -1));
      _drawPixel.Draw(p.Offset(0, -1));
      _drawPixel.Draw(p.Offset(1, -1));
      _drawPixel.Draw(p.Offset(-1, 0));
      _drawPixel.Draw(p.Offset(0, 0));
      _drawPixel.Draw(p.Offset(1, 0));
      _drawPixel.Draw(p.Offset(-1, 1));
      _drawPixel.Draw(p.Offset(0, 1));
      _drawPixel.Draw(p.Offset(1, 1));
    }
    public BoxDrawPixel(IDrawPixel drawPixel)
    {
      _drawPixel = drawPixel;
    }
  }

}
