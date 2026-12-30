using byMarc.NetStandard2.Library.DataUrl;
using byMarc.NetStandard2.Library.Imaging;
using byMarc.NetStandard2.Library.Imaging.Analysis;
using byMarc.NetStandard2.Library.Imaging.Drawing;
using byMarc.NetStandard2.Library.Imaging.Images;
using byMarc.NetStandard2.Library.Imaging.Primitives;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using TradingCardsWiki.Providers.Exceptions;
using TradingCardsWiki.OCR;
using Entities = TradingCardsWiki.Database.Entities;
//using System.Drawing; // DO NOT IMPORT THIS NAMESPACE.  We are importing the Entities namespace which is ambiguous.

namespace TradingCardsWiki.Providers.Images
{
  /// <summary>
  /// Represents the provider for handling image resources.
  /// </summary>
  public class ImagesProvider : IImagesProvider
  {
    private readonly Entities.TradingCardsWikiContext Context;
    private const int POSTER_WIDTH = 180;

    /// <summary>
    /// Instantiates a new images provider.
    /// </summary>
    /// <param name="context"></param>
    public ImagesProvider(Entities.TradingCardsWikiContext context)
    {
      Context = context;
    }

    private const string JpegContentType = "image/jpeg";
    private const string PngContentType = "image/png";
    private const string TiffContentType = "image/tiff";
    private const string WebpContentType = "image/webp";

    private System.Drawing.Bitmap ScaleImage(System.Drawing.Bitmap bitmap, int width)
    {
      // Compute the height for the raw poster image.
      int newHeight = (int)(width / (double)bitmap.Width * (double)bitmap.Height);

      // Create the raw poster image.
      System.Drawing.Bitmap newBitmap = new System.Drawing.Bitmap(width, (int)newHeight);

      // Create a graphics object.
      using System.Drawing.Graphics graphics = System.Drawing.Graphics.FromImage(newBitmap);

      // Draw the new image.
      graphics.DrawImage(bitmap, new System.Drawing.Rectangle(0, 0, width, newHeight));
      return newBitmap;
    }

    /// <summary>
    /// Rotates the image according to the Exif Orientation Property.  This process will detect and remove the Exif orientation, rotating the image
    /// accordingly so that the orientation property is no longer needed.
    /// </summary>
    /// <param name="image"></param>
    /// <returns></returns>
    private void RemoveExifOrientationProperty(System.Drawing.Bitmap image)
    {
      if (Array.IndexOf(image.PropertyIdList, (int)ExifPropertyIdEnum.Orientation) > -1)
      {
        ExifOrientationEnum orientation = (ExifOrientationEnum)image.GetPropertyItem((int)ExifPropertyIdEnum.Orientation).Value[0];

        switch (orientation)
        {
          case ExifOrientationEnum.TopLeft:
            break;
          case ExifOrientationEnum.TopRight:
            image.RotateFlip(System.Drawing.RotateFlipType.RotateNoneFlipX);
            break;
          case ExifOrientationEnum.BottomRight:
            image.RotateFlip(System.Drawing.RotateFlipType.Rotate180FlipNone);
            break;
          case ExifOrientationEnum.BottomLeft:
            image.RotateFlip(System.Drawing.RotateFlipType.Rotate180FlipX);
            break;
          case ExifOrientationEnum.LeftTop:
            image.RotateFlip(System.Drawing.RotateFlipType.Rotate90FlipX);
            break;
          case ExifOrientationEnum.RightTop:
            image.RotateFlip(System.Drawing.RotateFlipType.Rotate90FlipNone);
            break;
          case ExifOrientationEnum.RightBottom:
            image.RotateFlip(System.Drawing.RotateFlipType.Rotate270FlipX);
            break;
          case ExifOrientationEnum.LeftBottom:
            image.RotateFlip(System.Drawing.RotateFlipType.Rotate270FlipNone);
            break;
          default:
            throw new Exception("EXIF Orientation not supported.");
        }

        image.RemovePropertyItem((int)ExifPropertyIdEnum.Orientation);
      }
    }

    private string? GetContentType(string dataUrl)
    {
      if (dataUrl == null || dataUrl.Substring(0, 5) != "data:")
        return null;
      dataUrl = dataUrl.Substring(5);
      string contentType = dataUrl.Substring(0, dataUrl.IndexOf(';'));
      switch (contentType.ToLower())
      {
        case JpegContentType:
          return JpegContentType;
        case PngContentType:
          return PngContentType;
        case TiffContentType:
          return TiffContentType;
        case WebpContentType:
          return WebpContentType;
        default:
          return null;
      }
    }

    /// <inheritdoc/>
    public async Task<NewImageDetails> AddAsync(string cardSetGuid, string dataUrl, string filename)
    {
      if (filename == null)
        filename = "";

      // Get the card-set entity.  We need to verify it exists and we need to update the ImageCount property.
      Entities.CardSet cardSet = await Context.CardSets.SingleOrDefaultAsync(_cardSet => _cardSet.Guid == cardSetGuid);
      if (cardSet == null)
        throw new NotFoundException($"Card-set {cardSetGuid} not found.");

      // Extract from the dataUrl the content-type.
      string? contentType = GetContentType(dataUrl);

      // Check to see if that image type is supported.
      if (contentType == null)
        throw new Exception("Content type not supported.");

      // Convert the data-url into a byte array for the bitmap creation process.
      byte[] rawBinaryData = DataUrl.ConvertFrom(dataUrl);

      // Create a system.bitmap from the data.
      using MemoryStream rawBitmapMemoryStream = new MemoryStream(rawBinaryData);
      using System.Drawing.Bitmap rawBitmap = new System.Drawing.Bitmap(rawBitmapMemoryStream);

      // Remove the Exif orientation, if there is one.
      RemoveExifOrientationProperty(rawBitmap);

      // Finalize the preprocessing of the image by generating the PNG format image.
      using MemoryStream normalizedBitmapMemoryStream = new MemoryStream();
      rawBitmap.Save(normalizedBitmapMemoryStream, ImageFormat.Png);

      // Generate the raw bitmap entity that will be stored in the database.
      Entities.Bitmap rawBitmapEntity = new Entities.Bitmap
      {
        ActualWidthInPixels = rawBitmap.Width,
        ActualHeightInPixels = rawBitmap.Height,
        BitmapFormatId = null, // Preprocessed Raw Image
        ContentType = PngContentType,
        FileContent = new Entities.FileContent
        {
          ContentType = PngContentType, // PNG
          Data = normalizedBitmapMemoryStream.ToArray() // PNG data
        },
        FileContentLength = (int)normalizedBitmapMemoryStream.Length,
        PostProcessed = false
      };

      // Generate a raw poster bitmap to send back to the UI.
      using System.Drawing.Bitmap rawPosterBitmap = ScaleImage(rawBitmap, 300);
      using MemoryStream rawPosterMemoryStream = new MemoryStream();
      rawPosterBitmap.Save(rawPosterMemoryStream, ImageFormat.Png);
      byte[] rawPosterBinaryData = rawPosterMemoryStream.ToArray();
      int? rawPosterBitmapFormatId = GetBitmapFormatId("RawPoster");

      // Generate the raw bitmap poster entity that will be stored in the database.
      Entities.Bitmap rawPosterBitmapEntity = new Entities.Bitmap
      {
        ActualWidthInPixels = rawPosterBitmap.Width,
        ActualHeightInPixels = rawPosterBitmap.Height,
        BitmapFormatId = rawPosterBitmapFormatId, // Raw poster
        ContentType = PngContentType,
        FileContent = new Entities.FileContent
        {
          ContentType = PngContentType,
          Data = rawPosterBinaryData
        },
        FileContentLength = (int)rawPosterBinaryData.Length,
        PostProcessed = false
      };

      // Save the images entity with the attached bitmaps.
      Entities.Image newImageEntity = new Entities.Image
      {
        Bitmaps = new Entities.Bitmap[]
          {
            rawBitmapEntity,
            rawPosterBitmapEntity
          },
        OriginalFilename = filename,
        Text = null
      };
      Entities.CardSetImage cardSetImage = new Entities.CardSetImage()
      {
        CardSetGuid = cardSetGuid,
        Filename = filename,
        Image = newImageEntity
      };
      Context.CardSetImages.Add(cardSetImage);

      // Increase the number of images associated with the card-set.  We aren't trying to do a recompute because the adding of images is done
      // many times during the card-set designer and would slow the image insert needlessly.  We will perform a recompute on save of the card-set.
      cardSet.ImageCount += 1;

      // Save the changes.
      await Context.SaveChangesAsync();

      // Now generate a dataUrl from the raw poster and send it back to the client.
      string posterDataUrl = DataUrl.ConvertTo(rawPosterBinaryData);
      return new NewImageDetails()
      {
        Id = newImageEntity.Id,
        DataUrl = posterDataUrl
      };
    }

    /// <inheritdoc/>
    public async Task MoveToCardSetAsync(int id, string cardSetGuid)
    {
      Entities.Image image = await Context.Images
        .Include(_image => _image.CardSetImages)
        .Include(_image => _image.CardFaceImages)
        .SingleOrDefaultAsync(_image => _image.Id == id);
      if (image == null)
        throw new Exception($"Image#{id} does not exist.");

      Entities.CardSet targetCardSet = await Context.CardSets
        .SingleOrDefaultAsync(_cardSet => _cardSet.Guid == cardSetGuid);
      if (targetCardSet == null)
        throw new Exception($"Card-set#{cardSetGuid} does not exist.");
      //TODO: Need to fix MoveToCardSetAsync broken
      // Check to see if the image already belongs to the card-set.
      //if (image.CardSetImage)
      // Move the card-set image from the existing card-set.
     // image.CardSetImage.CardSetGuid = cardSetGuid;
      //image.CardFaceImages
      //Context.CardFaceImages.Remove(image.CardFaceImage); // Delete the CardFaceImage record.
    //  image.CardSetImage.CardSet = targetCardSet; // Update the CardSetImage record.
      
      await Context.SaveChangesAsync();
    }

    /// <inheritdoc/>
    public async Task<ImageDetails?> GetAsync(int id, string formatName)
    {
      int? bitmapFormatId = GetBitmapFormatId(formatName);

      Expression<Func<Entities.Bitmap, bool>> predicate;
      if (bitmapFormatId == null)
        predicate = (Entities.Bitmap _bitmapImage) => _bitmapImage.ImageId == id && !_bitmapImage.BitmapFormatId.HasValue;
      else
        predicate = (Entities.Bitmap _bitmapImage) => _bitmapImage.ImageId == id && _bitmapImage.BitmapFormatId.HasValue && _bitmapImage.BitmapFormatId.Value == bitmapFormatId;

      // Do not make the entity framework call asychronous.  A deficiency in EF causes it to be extremely slow for varbinary(max) columns with large 
      // amounts of data.
      Entities.Bitmap bitmap = await Context.Bitmaps
        .Include(_bitmap => _bitmap.Image)
        .OrderByDescending(_bitmap => _bitmap.PostProcessed)
        .FirstOrDefaultAsync(predicate);

      if (bitmap == null)
        return null;

      Entities.FileContent fileContent = await Context.FileContents
        .SingleAsync(_fileContent => _fileContent.Id == bitmap.FileContentId);

      return new ImageDetails()
      {
        ContentType = fileContent.ContentType,
        Data = fileContent.Data,
        Filename = bitmap.Image.OriginalFilename,
        Id = bitmap.Id,
        Text = bitmap.Image.Text
      };
    }

    /// <inheritdoc/>
    public async Task<ImageBrief> RecognizeTextAsync(int id, bool autoOrient)
    {
      return await ModifyImageAsync(id, (System.Drawing.Bitmap bitmap, Database.Entities.Image imageEntity) => {
        // We are going to need an OCR provider.
        OCR.Provider ocrProvider = new OCR.Provider();

        // Next we are going to populate a task list with asychronous OCR operations happening.  The rawSystemDrawingBitmap will be used to
        // clone temporary images for the asychronous operations.  The cloning operation should be the end of the rawSystemDrawingBitmap usage.
        List<Task<TextResults>> taskList = new List<Task<TextResults>>();

        // A non-auto-oriented request will have one task.  Lets load that now.
        using System.Drawing.Bitmap bitmapRotated0 = (System.Drawing.Bitmap)bitmap.Clone();
        Task<TextResults> task0 = Task.Run(() => ocrProvider.GetText(bitmapRotated0, System.Drawing.RotateFlipType.RotateNoneFlipNone));
        taskList.Add(task0);

        TextResults textResults;

        if (autoOrient)
        {
          // An auto-oriented request will need three more operatons.
          using System.Drawing.Bitmap bitmapRotated90 = (System.Drawing.Bitmap)bitmap.Clone();
          Task<TextResults> task90 = Task.Run(() => ocrProvider.GetText(bitmapRotated90, System.Drawing.RotateFlipType.Rotate90FlipNone));
          taskList.Add(task90);

          using System.Drawing.Bitmap bitmapRotated180 = (System.Drawing.Bitmap)bitmap.Clone();
          Task<TextResults> task180 = Task.Run(() => ocrProvider.GetText(bitmapRotated180, System.Drawing.RotateFlipType.Rotate180FlipNone));
          taskList.Add(task180);

          using System.Drawing.Bitmap bitmapRotated270 = (System.Drawing.Bitmap)bitmap.Clone();
          Task<TextResults> task270 = Task.Run(() => ocrProvider.GetText(bitmapRotated270, System.Drawing.RotateFlipType.Rotate270FlipNone));
          taskList.Add(task270);
          Task.WaitAll(taskList.ToArray());

          // Determine which one has the least spelling errors.
          double percentageValid0 = task0.Result.ValidPercentage;
          double percentageValid90 = task90.Result.ValidPercentage;
          double percentageValid180 = task180.Result.ValidPercentage;
          double percentageValid270 = task270.Result.ValidPercentage;
          if ((percentageValid270 > percentageValid180) && (percentageValid270 > percentageValid90) && (percentageValid270 > percentageValid0))
          {
            bitmap = (System.Drawing.Bitmap)bitmapRotated270.Clone();
            textResults = task270.Result;
          }
          else if ((percentageValid180 > percentageValid90) && (percentageValid180 > percentageValid0))
          {
            bitmap = (System.Drawing.Bitmap)bitmapRotated180.Clone();
            textResults = task180.Result;
          }
          else if (percentageValid90 > percentageValid0)
          {
            bitmap = (System.Drawing.Bitmap)bitmapRotated90.Clone();
            textResults = task90.Result;
          }
          else
          {
            bitmap = (System.Drawing.Bitmap)bitmapRotated0.Clone();
            textResults = task0.Result;
          }
        }
        else
        {
          // We are not modifying the bitmap.
          Task.WaitAll(taskList.ToArray());
          textResults = task0.Result;
        }

        // Save the text back into the image.
        imageEntity.Text = textResults.Text;
        return bitmap;
      });
    }

    /// <inheritdoc/>
    public async Task<ImageBrief> RotateLeftAsync(int id)
    {
      return await ModifyImageAsync(id, (System.Drawing.Bitmap bitmap, Database.Entities.Image imageEntity) => {
        bitmap.RotateFlip(System.Drawing.RotateFlipType.Rotate270FlipNone);
        return bitmap;
      });
    }

    /// <inheritdoc/>
    public async Task<ImageBrief> RotateRightAsync(int id)
    {
      return await ModifyImageAsync(id, (System.Drawing.Bitmap bitmap, Database.Entities.Image imageEntity) => {
        bitmap.RotateFlip(System.Drawing.RotateFlipType.Rotate90FlipNone);
        return bitmap;
      });
    }

    /// <inheritdoc/>
    public async Task<ImageBrief> Rotate180Async(int id)
    {
      return await ModifyImageAsync(id, (System.Drawing.Bitmap bitmap, Database.Entities.Image imageEntity) => {
        bitmap.RotateFlip(System.Drawing.RotateFlipType.Rotate180FlipNone);
        return bitmap;
      });
    }

    private int? GetBitmapFormatId(string name)
    {
      Entities.BitmapFormatName rawPosterBitmapFormatName = Context.BitmapFormatNames
        .SingleOrDefault(_bitmapFormatName => _bitmapFormatName.Name == name);
      if (rawPosterBitmapFormatName == null)
        throw new NotFoundException($"Raw poster bitmap format not found.");
      if (rawPosterBitmapFormatName.BitmapFormatId == null)
        throw new NotFoundException($"Raw poster bitmap format invalid.");
      return rawPosterBitmapFormatName.BitmapFormatId;
    }

    /// <inheritdoc/>
    public async Task<ImageBrief> RestoreAsync(int id)
    {
      // Now get the original bitmap so that we can generate the poster.
      Entities.Bitmap originalBitmapEntity = Context.Bitmaps
        .Include(_bitmap => _bitmap.FileContent)
        .SingleOrDefault(_bitmap => _bitmap.ImageId == id && _bitmap.BitmapFormatId == null && !_bitmap.PostProcessed);
      if (originalBitmapEntity == null)
        throw new Exception($"Image#{id} does not exist.");

      // Get all of the derived and post-processed bitmaps to be deleted.  We could include the image entity so that we have access
      // to the card-set but if there are no post-processed bitmaps, we would have to issue a separate request.
      Entities.Bitmap[] bitmapEntitiesToDelete = await Context.Bitmaps
        .Where(_bitmap => _bitmap.ImageId == id && (_bitmap.PostProcessed || _bitmap.BitmapFormatId.HasValue))
        .ToArrayAsync();
      Context.Bitmaps.RemoveRange(bitmapEntitiesToDelete);

      // Generate a raw poster bitmap.
      using MemoryStream originalBitmapMemoryStream = new MemoryStream(originalBitmapEntity.FileContent.Data);
      using System.Drawing.Bitmap originalBitmap = new System.Drawing.Bitmap(originalBitmapMemoryStream);
      using System.Drawing.Bitmap rawPosterBitmap = ScaleImage(originalBitmap, POSTER_WIDTH);
      using MemoryStream rawPosterMemoryStream = new MemoryStream();
      rawPosterBitmap.Save(rawPosterMemoryStream, ImageFormat.Png);
      int? rawPosterBitmapFormatId = GetBitmapFormatId("RawPoster");

      // Generate the raw bitmap poster entity that will be stored in the database.
      Entities.Bitmap rawPosterBitmapEntity = new Entities.Bitmap
      {
        ActualWidthInPixels = rawPosterBitmap.Width,
        ActualHeightInPixels = rawPosterBitmap.Height,
        BitmapFormatId = rawPosterBitmapFormatId, // Raw poster
        ContentType = PngContentType,
        FileContent = new Entities.FileContent
        {
          ContentType = PngContentType,
          Data = rawPosterMemoryStream.ToArray()
        },
        FileContentLength = (int)rawPosterMemoryStream.Length,
        ImageId = id,
        PostProcessed = false
      };

      // Add the raw poster to the database.
      Context.Bitmaps.Add(rawPosterBitmapEntity);

      // Get the card-set for the notification process.
      string cardSetGuid = Context.CardSetImages.Single(_cardSetImage => _cardSetImage.ImageId == id).CardSetGuid;

      await Context.SaveChangesAsync();

      return new ImageBrief()
      {
        CardSetGuid = cardSetGuid,
        Id = id
      };
    }

    /// <inheritdoc/>
    public async Task<ImageBrief> DeskewAsync(int id, int borderContrastPercentage, bool autoTrim)
    {
      if (borderContrastPercentage < 0 || borderContrastPercentage > 100)
        throw new Exception($"Deskew border contrast percentage is not in the range of 0-100.");

      // Compute the color tolerance for each color channel.
      double doubleBorderContrastPercentage = (double)borderContrastPercentage / 100;
      byte tolerance = Convert.ToByte(255 * doubleBorderContrastPercentage);

      // The deskew always happens on the raw image.
      await RestoreAsync(id); // We do not need the returned image-details.

      return await ModifyImageAsync(id, (System.Drawing.Bitmap bitmap, Database.Entities.Image imageEntity) => {
        ArgbImage image = ArgbImage.FromBitmap(bitmap);

        // Get the set of points bordering the edge of the image.
        SetOfPoints edgePoints = image.Rectangle.EdgePoints();

        // Compute the average color.
        ArgbColor average = edgePoints.Select((point) => image.Pixel[point.Y][point.X]).Average();

        // Build a color tester to test all of the pixels around the border for the average color with a tolerance specified by the IDE.
        ArgbDifferenceTestColor borderColorTest = new ArgbDifferenceTestColor(new ArgbColor(255, average.Red, average.Green, average.Blue), null, tolerance, tolerance, tolerance);
        ITestPixel borderTest = new TestPixel(new GetPixel<ArgbColor>(image), new ArgbDifferenceTestColor(new ArgbColor(255, average.Red, average.Green, average.Blue), null, tolerance, tolerance, tolerance));
        SetOfPoints[] shapes = Shapes.ExtractShapes(image.Rectangle, borderTest);

        if (shapes.Length == 0)
          return bitmap;
        else
        {
          // Sort the shapes for display.
          SetOfPoints detectedShape = shapes.OrderByDescending((setOfPoints) => setOfPoints.Count).First();

          LRTBPoints lrtbPoints = LRTBPoints.DetectEdges(image.Size, detectedShape);
          ScannedLine topBestLine = ScannedLine.Detect(lrtbPoints.TopPoints);
          ScannedLine bottomBestLine = ScannedLine.Detect(lrtbPoints.BottomPoints);
          ScannedLine leftBestLine = ScannedLine.Detect(lrtbPoints.LeftPoints);
          ScannedLine rightBestLine = ScannedLine.Detect(lrtbPoints.RightPoints);

          LineSegment topWindowLineSegment = topBestLine.LineFormula.ToLineSegment(image.Rectangle);
          LineSegment bottomWindowLineSegment = bottomBestLine.LineFormula.ToLineSegment(image.Rectangle);
          LineSegment leftWindowLineSegment = leftBestLine.LineFormula.ToLineSegment(image.Rectangle);
          LineSegment rightWindowLineSegment = rightBestLine.LineFormula.ToLineSegment(image.Rectangle);

          // Generate bounding line segments for the image.
          Quadrilateral quadrilateral = new Quadrilateral(topWindowLineSegment, bottomWindowLineSegment, leftWindowLineSegment, rightWindowLineSegment);

          if (autoTrim)
          {
            ITestColor isTransparentColorTester = new ArgbDifferenceTestColor(new ArgbColor(0, 0, 0, 0), 0, 255, 255, 255);
            ITestPixel isTransparentColorPixelTester = new TestPixel(new GetPixel<ArgbColor>(image), isTransparentColorTester);

            // Get the maximal-rectangle for the quadrilateral.
            ITestPixel setOfPointsPixelTester = new FuncTestPixel((Point point) => !detectedShape.Contains(point));
            quadrilateral = TrimLib.Trim(quadrilateral, setOfPointsPixelTester);
          }

          // Generate a new image.
          Size newSize = quadrilateral.MaximalRectangle();
          ArgbImage argb32BitImage = new ArgbImage(newSize);
          DeskewLib.Process(quadrilateral, newSize, new GetPixel<ArgbColor>(image), new PutPixel<ArgbColor>(argb32BitImage));

          // Convert image back to a system bitmap and update the bitmap reference.
          return argb32BitImage.ToBitmap();
        }
      });
    }

    private async Task<ImageBrief> ModifyImageAsync(int imageId, Func<System.Drawing.Bitmap, Database.Entities.Image, System.Drawing.Bitmap> action)
    {
      // Grab all of the bitmaps associated to the image.
      Entities.Bitmap[] bitmapEntities = Context.Bitmaps
        .Where(_bitmap => _bitmap.ImageId == imageId)
        .ToArray();

      // Delete all of the post-processed bitmaps.  We will be generating new ones.
      // We are keeping the original bitmap and all of the derived original bitmap formats.
      Entities.Bitmap[] bitmapsToRemove = bitmapEntities
        .Where(_bitmap => _bitmap.PostProcessed)
        .ToArray();
      Context.Bitmaps.RemoveRange(bitmapsToRemove);

      // Single out the bitmap to modify.  The preference is the post-processed bitmap so we sort on the post-processed to pull it first.
      Entities.Bitmap bitmapEntityToModify = bitmapEntities
        .OrderByDescending(_bitmap => _bitmap.PostProcessed)
        .First(_bitmap => _bitmap.BitmapFormatId == null);

      // Now we need the associated image and the file-contents of the bitmap.  We need another trip to the database.
      // A bug in EF causes this next call to be extremely slow if it is async.
      Entities.Bitmap bitmapEntity = Context.Bitmaps
        .Include(_bitmap => _bitmap.Image)
        .Include(_bitmap => _bitmap.Image.CardSetImages)
        .Include(_bitmap => _bitmap.FileContent)
        .Single(_bitmap => _bitmap.Id == bitmapEntityToModify.Id);

      // Convert the raw bitmap entity into a System.Drawing.Bitmap.
      using MemoryStream inStream = new MemoryStream(bitmapEntityToModify.FileContent.Data);
      using System.Drawing.Bitmap systemBitmapToModify = new System.Drawing.Bitmap(inStream);

      // Now have the parent method perform the modification.
      System.Drawing.Bitmap modifiedBitmap = action(systemBitmapToModify, bitmapEntityToModify.Image);

      // Now generate the bitmap entity to be resaved back into the database.
      using MemoryStream outStream = new MemoryStream();
      modifiedBitmap.Save(outStream, System.Drawing.Imaging.ImageFormat.Png);

      // Generate the post-processed bitmap entity that will be stored in the database.
      Entities.Bitmap modifiedBitmapEntity = new Entities.Bitmap
      {
        ActualWidthInPixels = modifiedBitmap.Width,
        ActualHeightInPixels = modifiedBitmap.Height,
        BitmapFormatId = null, // This is a post-processed original image.
        ContentType = PngContentType, // This is non-normalized data.
        FileContent = new Entities.FileContent
        {
          ContentType = PngContentType, // PNG
          Data = outStream.ToArray() // PNG data
        },
        FileContentLength = (int)outStream.Length, // This is non-normalized data.
        ImageId = imageId, // This links the bitmap to the image and satisfies the FK.
        PostProcessed = true
      };

      // Now generate a poster for the post-processed image.
      using System.Drawing.Bitmap posterBitmap = ScaleImage(modifiedBitmap, POSTER_WIDTH);
      using MemoryStream posterMemoryStream = new MemoryStream();
      posterBitmap.Save(posterMemoryStream, ImageFormat.Png);
      modifiedBitmap.Dispose(); // Manually dispose of the bitmap now that we have it saved.

      // Generate the raw bitmap poster entity that will be stored in the database.
      Entities.Bitmap posterBitmapEntity = new Entities.Bitmap
      {
        ActualWidthInPixels = posterBitmap.Width,
        ActualHeightInPixels = posterBitmap.Height,
        BitmapFormatId = GetBitmapFormatId("RawPoster"), // This is a poster of the post-processed image.
        ContentType = PngContentType, // This is non-normalized data.
        FileContent = new Entities.FileContent
        {
          ContentType = PngContentType,
          Data = posterMemoryStream.ToArray()
        },
        FileContentLength = (int)posterMemoryStream.Length, // This is non-normalized data.
        ImageId = imageId, // This links the bitmap to the image and satisfies the FK.
        PostProcessed = true
      };

      Context.Bitmaps.Add(modifiedBitmapEntity);
      Context.Bitmaps.Add(posterBitmapEntity);

      await Context.SaveChangesAsync();
      //TODO: Need to fix, SignalR ImageBrief broken
      return new ImageBrief()
      {
        CardSetGuid = "", //bitmapEntity.Image.CardSetImage.CardSetGuid,
        Id = imageId
      };
    }
  }
}
