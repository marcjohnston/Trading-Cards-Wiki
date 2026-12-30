using Microsoft.EntityFrameworkCore.Design;
using System.Linq;

namespace TradingCardsWiki.Database.DesignTimeServices
{
    public class CustomPluralizer : IPluralizer
    {
        private Inflection[] inflections = {
            new Inflection { plural = "AspNetUsers", singular = "AspNetUser" },
            new Inflection { plural = "Bitmaps", singular = "Bitmap" },
            new Inflection { plural = "BitmapFormats", singular = "BitmapFormat" },
            new Inflection { plural = "BitmapFormatNames", singular = "BitmapFormatName" },
            new Inflection { plural = "CardFaceImages", singular = "CardFaceImage" },
            new Inflection { plural = "CardFaces", singular = "CardFace" },
            new Inflection { plural = "Cards", singular = "Card" },
            new Inflection { plural = "CardChecklists", singular = "CardChecklist" },
            new Inflection { plural = "CardSetImages", singular = "CardSetImage" },
            new Inflection { plural = "CardSetRevisions", singular = "CardSetRevision" },
            new Inflection { plural = "CardSets", singular = "CardSet" },
            new Inflection { plural = "CardSetChecklists", singular = "CardSetChecklist" },
            new Inflection { plural = "CardSizes", singular = "CardSize" },
            new Inflection { plural = "Days", singular = "Day" },
            new Inflection { plural = "FileContents", singular = "FileContent" },
            new Inflection { plural = "Genres", singular = "Genre" },
            new Inflection { plural = "ImageFrames", singular = "ImageFrame" },
            new Inflection { plural = "Images", singular = "Image" },
            new Inflection { plural = "ImagePostProcessingQueue", singular = "ImagePostProcessingQueueItem" },
            new Inflection { plural = "LogEntries", singular = "LogEntry" },
            new Inflection { plural = "Checklists", singular = "Checklist" },
            new Inflection { plural = "Manufacturers", singular = "Manufacturer" },
            new Inflection { plural = "Months", singular = "Month" },
            new Inflection { plural = "Parallels", singular = "Parallel" },
            new Inflection { plural = "ProfilerEntries", singular = "ProfilerEntry" },
            new Inflection { plural = "ReleaseGenres", singular = "ReleaseGenre" },
            new Inflection { plural = "Releases", singular = "Release" },
            new Inflection { plural = "Settings", singular = "Setting" },
            new Inflection { plural = "Users", singular = "User" },
            new Inflection { plural = "Years", singular = "Year" }
        };

        public string Pluralize(string identifier)
        {
            Inflection inflection = inflections.SingleOrDefault(_inflection => identifier == _inflection.singular);
            return inflection == null ? identifier : inflection.plural;
        }

        public string Singularize(string identifier)
        {
            Inflection inflection = inflections.SingleOrDefault(_inflection => identifier == _inflection.plural);
            return inflection == null ? identifier : inflection.singular;
        }
    }
}
