using byMarc.NetStandard2.Library.DataUrl;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Threading.Tasks;
using TradingCardsWiki.Api.Models;
using TradingCardsWiki.Providers.Images;
using TradingCardsWiki.Providers.Logging;
using TradingCardsWiki.Providers.Profiling;
using TradingCardsWiki.www.Hubs;
using TradingCardsWiki.www.PushNotifications;
using TradingCardsWiki.www.SiteStatus;

namespace TradingCardsWiki.www.Controllers.ImagesController
{
  /// <summary>
  /// Represents a controller for managing image resources.
  /// </summary>
  [Route("api/images")]
  public class ImagesController : RestController
  {
    private readonly IImagesProvider ImagesProvider;
    private readonly IHubContext<SignalRMessageHub, ISignalRMessageHub> SignalRMessageHub;
    private readonly IPushNotificationsService PushNotificationsService;

    /// <summary>
    /// Instantiates a new images controller.
    /// </summary>
    /// <param name="provider"></param>
    /// <param name="pushNotificationsService"></param>
    /// <param name="siteStatusProvider"></param>
    /// <param name="profilingProvider"></param>
    /// <param name="loggingProvider"></param>
    /// <param name="signalRMessageHub"></param>
    public ImagesController(IImagesProvider provider,
      IPushNotificationsService pushNotificationsService,
      IHubContext<SignalRMessageHub, ISignalRMessageHub> signalRMessageHub,
      ISiteStatusSetting siteStatusProvider,
      IProfilingProvider profilingProvider,
      ILoggingProvider loggingProvider) : base(siteStatusProvider, loggingProvider, profilingProvider)
    {
      ImagesProvider = provider;
      SignalRMessageHub = signalRMessageHub;
      PushNotificationsService = pushNotificationsService;
    }

    /// <summary>
    /// Writes an image in a specified format directly to the response.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="bitmapFormat"></param>
    /// <returns></returns>
    [HttpGet]
    [AllowAnonymous]
    [Route("{id:int}/formats/{bitmapFormat}/")]
    [Produces("application/json")]
    public async Task<ActionResult> GetAsync([FromRoute] int id, [FromRoute] string bitmapFormat)
    {
      return await ProcessAnonymousAsync(true, false, nameof(GetAsync), nameof(ImagesController), async () =>
      {
        ImageDetails? getImage = await ImagesProvider.GetAsync(id, bitmapFormat);
        if (getImage == null)
          return NotFound();
        else
          return File(getImage.Data, getImage.ContentType, getImage.Filename);
      });
    }

    /// <summary>
    /// Returns a single image in a specified format.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="bitmapFormat"></param>
    /// <returns></returns>
    [HttpGet]
    [AllowAnonymous]
    [Route("{id:int}/formats/{bitmapFormat}/details")]
    [Produces("application/json")]
    public async Task<ActionResult<GetImageDetails>> GetDetailsAsync([FromRoute] int id, [FromRoute] string bitmapFormat)
    {
      return await ProcessAnonymousAsync<GetImageDetails>(true, false, nameof(GetDetailsAsync), nameof(ImagesController), async () =>
      {
        ImageDetails? image = await ImagesProvider.GetAsync(id, bitmapFormat);
        if (image == null)
          return NotFound();
        else
        {
          return new GetImageDetails()
          {
            DataUrl = DataUrl.ConvertTo(image.Data),
            ContentType = image.ContentType,
            Filename = image.Filename,
            Text = image.Text
          };
        }
      });
    }


    [HttpPut]
    [Authorize(Policy = "PutImage")]
    [Route("{id}")]
    [Produces("application/json")]
    public async Task<ActionResult> CopyImageAsync([FromRoute] int id, [FromBody] CopyImage moveImageRequest) // TODO: cardSetId is NOT optional and should not be in a query
    {
      // TODO: Revisions and garbage collection renders this no longer needed
      //return await ProcessAsync(true, nameof(MoveToCardSetAsync), nameof(ImagesController), async () =>
      //{
      //  if (moveImageRequest == null)
      //    return BadRequest("The image to move request was not supplied or parse correctly.");
      //  else
      //  {
      //    await ImagesProvider.MoveToCardSetAsync(id, moveImageRequest.CardSetGuid);
          return Ok();
      //  }
      //});
    }

    /// <summary>
    /// Performs text-recognition on an image resource.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpGet]
    [Authorize(Policy = "RecognizeImageText")]
    [Route("{id}/text")]
    [Produces("application/json")]
    public async Task<ActionResult<string>> RecognizeTextAsync([FromRoute] int id)
    {
      return await ProcessAsync<string>(true, nameof(RecognizeTextAsync), nameof(ImagesController), async () =>
      {
        ImageBrief imageDetails = await ImagesProvider.RecognizeTextAsync(id, false);
        PushNotificationsService.EventTriggered(SignalRMessageHub, new ImageUpdatedEventData()
        {
          CardSetGuid = imageDetails.CardSetGuid,
          ImageId = imageDetails.Id
        });
        return Ok();
      });
    }

    /// <summary>
    /// Performs automatic image rotation based on best text-recognition results.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpGet]
    [Authorize(Policy = "AutoOrientImage")]
    [Route("{id}/oriented")]
    [Produces("application/json")]
    public async Task<ActionResult<string>> AutoOrientAsync([FromRoute] int id)
    {
      return await ProcessAsync<string>(true, nameof(AutoOrientAsync), nameof(ImagesController), async () =>
      {
        ImageBrief imageDetails = await ImagesProvider.RecognizeTextAsync(id, true);
        PushNotificationsService.EventTriggered(SignalRMessageHub, new ImageUpdatedEventData()
        {
          CardSetGuid = imageDetails.CardSetGuid,
          ImageId = imageDetails.Id
        });
        return Ok();
      });
    }

    /// <summary>
    /// Rotates an image clockwise by 90 degrees.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpGet]
    [Authorize(Policy = "RotateImageClockwise")]
    [Route("{id}/rotated-cw")]
    [Produces("application/json")]
    public async Task<ActionResult> RotateRightAsync([FromRoute] int id)
    {
      return await ProcessAsync(true, nameof(RotateRightAsync), nameof(ImagesController), async () =>
      {
        ImageBrief imageDetails = await ImagesProvider.RotateRightAsync(id);
        PushNotificationsService.EventTriggered(SignalRMessageHub, new ImageUpdatedEventData()
        {
          CardSetGuid = imageDetails.CardSetGuid,
          ImageId = imageDetails.Id
        });
        return Ok();
      });
    }

    /// <summary>
    /// Rotates an image counter-clockwise by 90 degrees.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpGet]
    [Authorize(Policy = "RotateImageCounterClockwise")]
    [Route("{id}/rotated-ccw")]
    [Produces("application/json")]
    public async Task<ActionResult> RotateLeftAsync([FromRoute] int id)
    {
      return await ProcessAsync(true, nameof(RotateLeftAsync), nameof(ImagesController), async () =>
      {
        ImageBrief imageDetails = await ImagesProvider.RotateLeftAsync(id);
        PushNotificationsService.EventTriggered(SignalRMessageHub, new ImageUpdatedEventData()
        {
          CardSetGuid = imageDetails.CardSetGuid,
          ImageId = imageDetails.Id
        });
        return Ok();
      });
    }

    /// <summary>
    /// Rotates an image 180 degrees.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpGet]
    [Authorize(Policy = "RotateImage180")]
    [Route("{id}/rotated-180")]
    [Produces("application/json")]
    public async Task<ActionResult> Rotate180Async([FromRoute] int id)
    {
      return await ProcessAsync(true, nameof(Rotate180Async), nameof(ImagesController), async () =>
      {
        ImageBrief imageDetails = await ImagesProvider.Rotate180Async(id);
        PushNotificationsService.EventTriggered(SignalRMessageHub, new ImageUpdatedEventData()
        {
          CardSetGuid = imageDetails.CardSetGuid,
          ImageId = imageDetails.Id
        });
        return Ok();
      });
    }

    /// <summary>
    /// Restores the original unmodified image.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpGet]
    [Authorize(Policy = "RestoreImage")]
    [Route("{id}/raw")]
    [Produces("application/json")]
    public async Task<ActionResult> RestoreAsync([FromRoute] int id)
    {
      return await ProcessAsync(true, nameof(RestoreAsync), nameof(ImagesController), async () =>
      {
        ImageBrief imageDetails = await ImagesProvider.RestoreAsync(id);
        PushNotificationsService.EventTriggered(SignalRMessageHub, new ImageUpdatedEventData()
        {
          CardSetGuid = imageDetails.CardSetGuid,
          ImageId = imageDetails.Id
        });
        return Ok();
      });
    }

    /// <summary>
    /// Performs a deskew operation on the image.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="borderContrastPercentage"></param>
    /// <param name="autoTrim"></param>
    /// <returns></returns>
    [HttpPatch]
    [Authorize(Policy = "DeskewImage")]
    [Route("{id}/deskew")]
    [Produces("application/json")]
    public async Task<ActionResult> DeskewAsync([FromRoute] int id, [FromQuery] int? borderContrastPercentage, [FromQuery] bool? autoTrim)
    {
      return await ProcessAsync(true, nameof(DeskewAsync), nameof(ImagesController), async () =>
      {
        if (!borderContrastPercentage.HasValue)
          borderContrastPercentage = 70;
        if (!autoTrim.HasValue)
          autoTrim = true;

        ImageBrief imageDetails = await ImagesProvider.DeskewAsync(id, borderContrastPercentage.Value, autoTrim.Value);
        PushNotificationsService.EventTriggered(SignalRMessageHub, new ImageUpdatedEventData()
        {
          CardSetGuid = imageDetails.CardSetGuid,
          ImageId = imageDetails.Id
        });
        return Ok();
      });
    }
  }
}