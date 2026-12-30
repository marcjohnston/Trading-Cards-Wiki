using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using TradingCardsWiki.Providers.CardSets;
using TradingCardsWiki.Providers.Images;
using TradingCardsWiki.Providers.Logging;
using TradingCardsWiki.Providers.Profiling;
using TradingCardsWiki.www.SiteStatus;
using TradingCardsWiki.Api.Models;

namespace TradingCardsWiki.www.Controllers
{
  /// <summary>
  /// Represents a controller for managing card-set resources.
  /// </summary>
  [Route("api/card-sets")]
  public class CardSetImagesController : RestController
  {
    private readonly ICardSetsProvider CardSetsProvider; // This is a scope service that is consumed by the CardSetService.
    private readonly IImagesProvider ImagesProvider;

    /// <summary>
    /// Instantiates a new card-set controller.
    /// </summary>
    /// <param name="cardSetsProvider"></param>
    /// <param name="siteStatusProvider"></param>
    /// <param name="profilingProvider"></param>
    /// <param name="loggingProvider"></param>
    /// <param name="imagesProvider"></param>
    public CardSetImagesController(ICardSetsProvider cardSetsProvider,
      IImagesProvider imagesProvider,
      ISiteStatusSetting siteStatusProvider,
      IProfilingProvider profilingProvider,
      ILoggingProvider loggingProvider) : base(siteStatusProvider, loggingProvider, profilingProvider)
    {
      CardSetsProvider = cardSetsProvider;
      ImagesProvider = imagesProvider;
    }

    /// <summary>
    /// Adds a new image associated with a cardset.
    /// </summary>
    /// <param name="guid"></param>
    /// <param name="postImage"></param>
    /// <returns></returns>
    [HttpPost]
    [Authorize(Policy = "PostCardSetImage")]
    [Route("{guid}/images")]
    [Produces("application/json")]
    public async Task<ActionResult<PostImageDetails>> PostImageAsync([FromRoute] string guid, [FromBody] PostImage postImage)
    {
      return await ProcessAsync(true, nameof(PostImageAsync), nameof(CardSetImagesController), (Func<Task<ActionResult<PostImageDetails>>>)(async () =>
      {
        if (postImage == null)
          return base.BadRequest("The image to post was not supplied or parse correctly.");

        string ownerUserName = await CardSetsProvider.GetOwnerUserNameAsync(guid);
        string? currentUserName = GetOwnerName(User);
        if (currentUserName == null || ownerUserName != currentUserName)
          return base.StatusCode((int)HttpStatusCode.Forbidden);

        NewImageDetails newImageDetails = await ImagesProvider.AddAsync(guid, postImage.DataUrl, postImage.Filename);
        PostImageDetails postImageDetails = new PostImageDetails()
        {
          Id = newImageDetails.Id,
          DataUrl = newImageDetails.DataUrl
        };
        return base.Ok(postImageDetails);
      }));
    }
  }
}
