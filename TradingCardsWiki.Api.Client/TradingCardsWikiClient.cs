using Microsoft.AspNetCore.Http.Connections.Client;
using Microsoft.AspNetCore.SignalR.Client;
using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using TradingCardsWiki.Api.Client;
using TradingCardsWiki.Api.Models;

namespace TradingCardsWiki.Api
{

  /// <summary>
  /// Represents a Client interface that can be used to communicate with the TradingCardsWiki application.
  /// </summary>
  public class TradingCardsWikiClient
  {
    #region Constructors
    /// <summary>
    /// Instantiate a new Client interface to communicate with the TradingCardsWiki application.
    /// </summary>
    /// <param name="client">Provide an instance to an HttpClient to be used to communicate.</param>
    public TradingCardsWikiClient(HttpClient client, string serverUri = "www.tradingcards.wiki")
    {
      HttpClient = client;
      BaseAddress = new Uri(serverUri.EndsWith("/") ? serverUri : $"{serverUri}/");
    }
    public TradingCardsWikiClient(HttpClient client)
    {
      HttpClient = client;
      BaseAddress = client.BaseAddress;
    }
    #endregion

    #region Private & Protected
    public HttpClient HttpClient { get; }
    private string? _jwt;
    protected Uri BaseAddress { get; }
    protected HubConnection? HubConnection { get; private set; }
    #endregion

    #region Events
    public event EventHandler<SiteStatusEnum>? SiteStatusChanged;
    public event EventHandler<Exception>? ConnectionClosed;
    public event EventHandler<Exception>? Reconnecting;
    public event EventHandler<string>? Reconnected;

    public ConnectionStateEnum ConnectionState
    {
      get {
        if (HubConnection == null)
          return ConnectionStateEnum.Disconnected;
        else
        {
          switch (HubConnection.State)
          {
            case HubConnectionState.Connected:
              return ConnectionStateEnum.Connected;
            case HubConnectionState.Connecting:
              return ConnectionStateEnum.Connecting;
            case HubConnectionState.Disconnected:
              return ConnectionStateEnum.Disconnected;
            default:
              return ConnectionStateEnum.Disconnected;
          }
        }
      }
    }

    public string? ConnectionId
    {
      get
      {
        return HubConnection?.ConnectionId;
      }
    }

    private void AttachSignalRHandlers()
    {
      if (HubConnection != null)
      {
        HubConnection.On<SiteStatusEnum>("StatusUpdated", (siteStatus) =>
        {
          SiteStatusChanged?.Invoke(this, siteStatus);
        });
        HubConnection.Closed += HubConnection_Closed;
        HubConnection.Reconnected += HubConnection_Reconnected;
        HubConnection.Reconnecting += HubConnection_Reconnecting;
      }
    }

    private async Task<Exception> HubConnection_Reconnecting(Exception arg)
    {
      Reconnecting?.Invoke(this, arg);
      return arg;
    }

    private async Task<string> HubConnection_Reconnected(string arg)
    {
      Reconnected?.Invoke(this, arg);
      return arg;
    }

    private async Task<Exception> HubConnection_Closed(Exception arg)
    {
      ConnectionClosed?.Invoke(this, arg);
      return arg;
    }

    public async Task<bool> ConnectAsync()
    {
      HubConnection = new HubConnectionBuilder()
          .WithUrl(GetResourceUrl("/hub"))
          .Build();
      await HubConnection.StartAsync();

      AttachSignalRHandlers();
      return true;
    }
    public async Task<bool> ConnectAsync(Action<HttpConnectionOptions> httpConnectionOptions)
    {
      HubConnection = new HubConnectionBuilder()
          .WithUrl(GetResourceUrl("/hub"), options => httpConnectionOptions(options))
          .Build();
      await HubConnection.StartAsync();
      AttachSignalRHandlers();

      return true;
    }

    public async Task DisconnectAsync()
    {
      if (HubConnection != null)
        await HubConnection.StopAsync();
    }
    #endregion

    #region Alerts
    public async Task PostAlertAsync(PostAlert postAlert)
    {
      HttpResponseMessage response = await PostAsync(GetResourceUrl("/api/alerts"), postAlert);
      ProcessResponse(response);
    }
    #endregion

    #region Card Checklists Collection
    public async Task PutCardChecklistAsync(string cardGuid, PutChecklist[] putChecklists)
    {
      HttpResponseMessage response = await PutAsync(GetResourceUrl($"/api/cards/{cardGuid}/checklists"), putChecklists);
      ProcessResponse(response);
    }
    #endregion

    #region Card-Sets Collection
    public async Task<GetCardSetSummary[]> GetCardSetsAsync()
    {
      HttpResponseMessage response = await GetAsync(GetResourceUrl($"/api/card-sets"));
      return await ProcessResponseAsync<GetCardSetSummary[]>(response);
    }

    public async Task<string> PostCardSetAsync(int releaseId)
    {
      HttpResponseMessage response = await PostAsync("api/card-sets", new PostCardSet()
      {
        ReleaseId = releaseId
      });
      return await ProcessResponseAsync<string>(response);
    }
    #endregion

    #region Card-Set
    public async Task<GetCardSetDetails> GetCardSetAsync(string guid)
    {
      HttpResponseMessage response = await GetAsync(GetResourceUrl($"/api/card-sets/{guid}"));
      return await ProcessResponseAsync<GetCardSetDetails>(response);
    }

    public async Task<GetCardSetDetails> PutCardSetAsync(string guid, PutCardSet putCardSet)
    {
      HttpResponseMessage response = await PutAsync(GetResourceUrl($"/api/card-sets/{guid}"), putCardSet);
      return await ProcessResponseAsync<GetCardSetDetails>(response);
    }

    public async Task DeleteCardSetAsync(string guid)
    {
      HttpResponseMessage response = await DeleteAsync(GetResourceUrl($"/api/card-sets/{guid}"));
      ProcessResponse(response);
    }

    #endregion

    #region Card-Set Images Collection
    public async Task<PostImageDetails> PostImageAsync(string cardSetGuid, PostImage postImage)
    {
      HttpResponseMessage response = await PostAsync(GetResourceUrl($"/api/card-sets/{cardSetGuid}/images"), postImage);
      return await ProcessResponseAsync<PostImageDetails>(response);
    }

    #endregion

    #region Card-Set Checklists Collection
    public async Task PutCardSetChecklistAsync(string cardSetGuid, PutChecklist[] putChecklists)
    {
      HttpResponseMessage response = await PutAsync(GetResourceUrl($"/api/card-sets/{cardSetGuid}/checklists"), putChecklists);
      ProcessResponse(response);
    }
    #endregion

    #region Card Sizes Collection
    public async Task<GetCardSizeDetails[]> GetCardSizesAsync()
    {
      HttpResponseMessage response = await GetAsync(GetResourceUrl($"/api/card-sizes"));
      return await ProcessResponseAsync<GetCardSizeDetails[]>(response);
    }
    public async Task<GetCardSizeDetails> PostCardSizeAsync(PostCardSize postCardSize)
    {
      HttpResponseMessage response = await PostAsync(GetResourceUrl($"api/card-sizes"), postCardSize);
      return await ProcessResponseAsync<GetCardSizeDetails>(response);
    }
    #endregion

    #region Card Size
    public async Task<GetCardSizeDetails> PutCardSizeAsync(int id, PutCardSize putCardSize)
    {
      HttpResponseMessage response = await PutAsync(GetResourceUrl($"/api/card-sizes/{id}"), putCardSize);
      return await ProcessResponseAsync<GetCardSizeDetails>(response);
    }
    public async Task DeleteCardSizeAsync(int id)
    {
      HttpResponseMessage response = await DeleteAsync(GetResourceUrl($"/api/card-sizes/{id}"));
      ProcessResponse(response);
    }
    #endregion

    #region Genres Collection
    public async Task<GetGenreDetails[]> GetGenresAsync()
    {
      HttpResponseMessage response = await GetAsync(GetResourceUrl($"/api/genres"));
      return await ProcessResponseAsync<GetGenreDetails[]>(response);
    }
    public async Task<GetGenreDetails> PostGenreAsync(PostGenre postGenre)
    {
      HttpResponseMessage response = await PostAsync(GetResourceUrl($"api/genres"), postGenre);
      return await ProcessResponseAsync<GetGenreDetails>(response);
    }
    #endregion

    #region Genre
    public async Task<GetGenreDetails> PutGenreAsync(int id, PutGenre putGenre)
    {
      HttpResponseMessage response = await PutAsync(GetResourceUrl($"/api/genres/{id}"), putGenre);
      return await ProcessResponseAsync<GetGenreDetails>(response);
    }
    public async Task DeleteGenreAsync(int id)
    {
      HttpResponseMessage response = await DeleteAsync(GetResourceUrl($"/api/genres/{id}"));
      ProcessResponse(response);
    }
    #endregion

    #region Image Bitmap
    public async Task GetImageAsync(int id, string bitmapFormat)
    {
      HttpResponseMessage response = await GetAsync(GetResourceUrl($"/api/images/{id}/formats/{bitmapFormat}"));
      ProcessResponse(response);
    }
    #endregion

    #region Image Details
    public async Task<GetImageDetails> GetImageDetailsAsync(int id, string bitmapFormat)
    {
      HttpResponseMessage response = await GetAsync(GetResourceUrl($"/api/images/{id}/formats/{bitmapFormat}/details"));
      return await ProcessResponseAsync<GetImageDetails>(response);
    }
    #endregion

    #region Image
    public async Task CopyImageAsync(int id, CopyImage copyImage)
    {
      HttpResponseMessage response = await PutAsync(GetResourceUrl($"/api/images/{id}"), copyImage);
      ProcessResponse(response);
    }
    #endregion

    #region Image Text
    public async Task<GetImageDetails> GetImageTextAsync(int id)
    {
      HttpResponseMessage response = await GetAsync(GetResourceUrl($"/api/images/{id}/text"));
      return await ProcessResponseAsync<GetImageDetails>(response);
    }
    #endregion

    #region Oriented Image
    public async Task<GetImageDetails> GetOrientedImageAsync(int id)
    {
      HttpResponseMessage response = await GetAsync(GetResourceUrl($"/api/images/{id}/oriented"));
      return await ProcessResponseAsync<GetImageDetails>(response);
    }
    #endregion

    #region Clockwise Rotated Image
    public async Task<GetImageDetails> GetRotatedClockwiseImageAsync(int id)
    {
      HttpResponseMessage response = await GetAsync(GetResourceUrl($"/api/images/{id}/rotated-cw"));
      return await ProcessResponseAsync<GetImageDetails>(response);
    }
    #endregion

    #region Counter-Clockwise Rotated Image
    public async Task<GetImageDetails> GetRotatedCounterClockwiseImageAsync(int id)
    {
      HttpResponseMessage response = await GetAsync(GetResourceUrl($"/api/images/{id}/rotated-ccw"));
      return await ProcessResponseAsync<GetImageDetails>(response);
    }
    #endregion

    #region 180-Degree Rotated Image
    public async Task<GetImageDetails> GetRotated180ImageAsync(int id)
    {
      HttpResponseMessage response = await GetAsync(GetResourceUrl($"/api/images/{id}/rotated-180"));
      return await ProcessResponseAsync<GetImageDetails>(response);
    }
    #endregion

    #region Raw Image
    public async Task<GetImageDetails> GetRawImageAsync(int id)
    {
      HttpResponseMessage response = await GetAsync(GetResourceUrl($"/api/images/{id}/raw"));
      return await ProcessResponseAsync<GetImageDetails>(response);
    }
    #endregion

    #region Manufacturers Collection
    public async Task<GetManufacturerDetails[]> GetManufacturersAsync()
    {
      HttpResponseMessage response = await GetAsync(GetResourceUrl($"/api/manufacturers"));
      return await ProcessResponseAsync<GetManufacturerDetails[]>(response);
    }
    public async Task<GetManufacturerDetails> PostManufacturerAsync(PostManufacturer postManufacturer)
    {
      HttpResponseMessage response = await PostAsync(GetResourceUrl($"api/manufacturers"), postManufacturer);
      return await ProcessResponseAsync<GetManufacturerDetails>(response);
    }
    #endregion

    #region Manufacturer
    public async Task<GetManufacturerDetails> PutManufacturerAsync(int id, PutManufacturer putManufacturer)
    {
      HttpResponseMessage response = await PutAsync(GetResourceUrl($"/api/manufacturers/{id}"), putManufacturer);
      return await ProcessResponseAsync<GetManufacturerDetails>(response);
    }
    public async Task DeleteManufacturerAsync(int id)
    {
      HttpResponseMessage response = await DeleteAsync(GetResourceUrl($"/api/manufacturers/{id}"));
      ProcessResponse(response);
    }
    #endregion

    #region Releases Collection
    public async Task<GetReleaseSummary[]> GetReleasesAsync()
    {
      HttpResponseMessage response = await GetAsync(GetResourceUrl($"/api/releases"));
      return await ProcessResponseAsync<GetReleaseSummary[]>(response);
    }
    public async Task<GetReleaseSummary> PostReleaseAsync(PostRelease postRelease)
    {
      HttpResponseMessage response = await PostAsync(GetResourceUrl("api/releases"), postRelease);
      return await ProcessResponseAsync<GetReleaseSummary>(response);
    }
    #endregion

    #region Release
    public async Task<GetReleaseDetails> GetReleaseAsync(int id)
    {
      HttpResponseMessage response = await GetAsync(GetResourceUrl($"/api/releases/{id}"));
      return await ProcessResponseAsync<GetReleaseDetails>(response);
    }

    public async Task<GetReleaseDetails> PutReleaseAsync(int id, PutRelease putRelease)
    {
      HttpResponseMessage response = await PutAsync(GetResourceUrl($"/api/releases/{id}"), putRelease);
      return await ProcessResponseAsync<GetReleaseDetails>(response);
    }

    public async Task DeleteReleaseAsync(int id)
    {
      HttpResponseMessage response = await DeleteAsync(GetResourceUrl($"/api/releases/{id}"));
      ProcessResponse(response);
    }
    #endregion

    #region Release Checklists Collection
    public async Task<GetCardSetChecklist[]> GetReleaseChecklistsAsync(int id)
    {
      HttpResponseMessage response = await GetAsync(GetResourceUrl($"/api/releases/{id}/checklists"));
      return await ProcessResponseAsync<GetCardSetChecklist[]>(response);
    }
    #endregion

    #region Status
    public async Task<SiteStatusEnum> GetStatusAsync()
    {
      HttpResponseMessage response = await GetAsync(GetResourceUrl($"/api/status"));
      return await ProcessResponseAsync<SiteStatusEnum>(response);
    }
    #endregion

    #region Accounts Collection
    public async Task<string[]> RegisterAccountAsync(PostAccount postAccount)
    {
      HttpResponseMessage response = await PostAsync(GetResourceUrl("/api/accounts"), postAccount);
      return await ProcessResponseAsync<string[]>(response);
    }
    #endregion

    #region Account Password
    public async Task GetAccountRecoveryTokenAsync(string emailAddress)
    {
      HttpResponseMessage response = await GetAsync(GetResourceUrl($"/api/accounts/{emailAddress}/password"));
      ProcessResponse(response);
    }
    public async Task ResetPasswordAsync(string emailAddress, ResetPassword resetPassword)
    {
      HttpResponseMessage response = await PostAsync(GetResourceUrl($"/api/accounts/{emailAddress}/password"), resetPassword);
      ProcessResponse(response);
    }
    public async Task ChangePasswordAsync(string emailAddress, ChangePassword changePassword)
    {
      HttpResponseMessage response = await PutAsync(GetResourceUrl($"/api/accounts/{emailAddress}/password"), changePassword);
      ProcessResponse(response);
    }
    #endregion

    #region Account Authentication
    public async Task LoginAsync(string username, string password)
    {
      HttpResponseMessage response = await PostAsync(GetResourceUrl($"/api/accounts/{username}/authentication"), new PostAuthentication()
      {
        Password = password
      });
      LoginResponse loginResponse = await ProcessResponseAsync<LoginResponse>(response);

      _jwt = loginResponse.JwtToken;
    }
    public void Logout()
    {
      _jwt = null;
    }
    public bool IsLoggedIn
    {
      get
      {
        return _jwt != null;
      }
    }

    #endregion

    #region Account Verification
    public async Task GetAccountVerificationAsync(string emailAddress)
    {
      HttpResponseMessage response = await GetAsync(GetResourceUrl($"/api/accounts/{emailAddress}/verification"));
      ProcessResponse(response);
    }
    public async Task VerifyAccountAsync(string emailAddress, VerifyAccount verifyAccount)
    {
      HttpResponseMessage response = await PutAsync(GetResourceUrl($"/api/accounts/{emailAddress}/verification"), verifyAccount);
      ProcessResponse(response);
    }
    #endregion

    #region Supporting Routines
    public async Task<HttpResponseMessage> GetAsync(string url)
    {
      RefreshHeaders();
      HttpResponseMessage response = await HttpClient.GetAsync(url);
      return response;
    }

    public async Task<HttpResponseMessage> DeleteAsync(string url)
    {
      RefreshHeaders();
      return await HttpClient.DeleteAsync(url);
    }

    public async Task<HttpResponseMessage> PostAsync(string url, object data)
    {
      string jsonData = JsonSerializer.Serialize(data);
      StringContent stringConent = new StringContent(jsonData, UnicodeEncoding.UTF8, "application/json");

      RefreshHeaders();
      return await HttpClient.PostAsync(url, stringConent);
    }

    public async Task<HttpResponseMessage> PutAsync(string url, object data)
    {
      string jsonData = JsonSerializer.Serialize(data);
      StringContent stringConent = new StringContent(jsonData, UnicodeEncoding.UTF8, "application/json");

      RefreshHeaders();
      return await HttpClient.PutAsync(url, stringConent);
    }

    protected async Task<T> DeserializeAsync<T>(HttpResponseMessage response)
    {
      string responseString = await response.Content.ReadAsStringAsync();
      try
      {
        return JsonSerializer.Deserialize<T>(responseString, new JsonSerializerOptions()
        {
          PropertyNameCaseInsensitive = true
        });
      }
      catch(Exception ex)
      {
        throw new Exception("Unable to deserialize response.  An invalid JSON response was received.", ex);
      }
    }

    protected void ProcessResponse(HttpResponseMessage response)
    {
      if (response.StatusCode == HttpStatusCode.Conflict)
        throw new ConflictStatusCode();
      if (response.StatusCode == HttpStatusCode.ServiceUnavailable)
        throw new ServiceUnavailableStatusCode();
      if (response.StatusCode == HttpStatusCode.MethodNotAllowed)
        throw new MethodNotAllowedStatusCode();
      if (response.StatusCode == HttpStatusCode.BadRequest)
        throw new BadRequestStatusCode();
      if (response.StatusCode == HttpStatusCode.Forbidden)
        throw new ForbiddenStatusCode();
      if (response.StatusCode == HttpStatusCode.NotFound)
        throw new NotFoundStatusCode();
      if (response.StatusCode == HttpStatusCode.Unauthorized)
        throw new UnauthorizedStatusCode();
      if (!response.IsSuccessStatusCode)
        throw new UnexpectedResponseStatusCode(response);
    }

    protected async Task<T> ProcessResponseAsync<T>(HttpResponseMessage response)
    {
      ProcessResponse(response);

      T returnValue = await DeserializeAsync<T>(response);
      if (returnValue == null)
        throw new InvalidServerResponseStatusCode();
      return returnValue;
    }

    protected void RefreshHeaders()
    {
      HttpClient.DefaultRequestHeaders.Remove("Authorization");
      if (IsLoggedIn)
        HttpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_jwt}");

      HttpClient.DefaultRequestHeaders.Remove("signal-r-connection-id");
      if (HubConnection != null && HubConnection.State == HubConnectionState.Connected)
        HttpClient.DefaultRequestHeaders.Add("signal-r-connection-id", HubConnection.ConnectionId);
    }

    protected string GetResourceUrl(string endPoint)
    {
      if (String.IsNullOrEmpty(endPoint))
        throw new ArgumentNullException(nameof(endPoint));

      if (endPoint.StartsWith("/"))
        endPoint = endPoint.Substring(1);
      if (!endPoint.EndsWith("/"))
        endPoint = $"{endPoint}/";
      return $"{BaseAddress}{endPoint}";
    }
    #endregion
  }
}