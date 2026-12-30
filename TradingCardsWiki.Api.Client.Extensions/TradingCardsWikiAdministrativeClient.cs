using System.Net.Http;
using System.Threading.Tasks;
using TradingCardsWiki.Api.Models;

namespace TradingCardsWiki.Api
{
  public class TradingCardsWikiAdministrativeClient : TradingCardsWikiClient
  {
    #region Constructors
    public TradingCardsWikiAdministrativeClient(HttpClient client, string baseEndPoint) : base(client, baseEndPoint)
    {
    }

    public TradingCardsWikiAdministrativeClient(HttpClient client) : base(client)
    {
    }
    #endregion

    #region Sessions Collection
    public async Task<string[]> GetSessionsAsync()
    {
      HttpResponseMessage response = await GetAsync(GetResourceUrl($"/api/sessions"));
      return await ProcessResponseAsync<string[]>(response);
    }
    #endregion

    #region Monitors Collection
    public async Task<GetMonitorDetails[]> GetMonitorsAsync()
    {
      HttpResponseMessage response = await GetAsync(GetResourceUrl($"/api/monitors"));
      return await ProcessResponseAsync<GetMonitorDetails[]>(response);
    }
    #endregion

    #region Rights Collection
    public async Task<GetRight[]> GetRightsAsync()
    {
      HttpResponseMessage response = await GetAsync(GetResourceUrl($"/api/rights"));
      return await ProcessResponseAsync<GetRight[]>(response);
    }
    #endregion

    #region Roles Collection
    public async Task<GetRole[]> GetRolesAsync()
    {
      HttpResponseMessage response = await GetAsync(GetResourceUrl($"/api/roles"));
      return await ProcessResponseAsync<GetRole[]>(response);
    }
    public async Task<GetRole> PostRoleAsync(PostRole postRole)
    {
      HttpResponseMessage response = await PostAsync(GetResourceUrl($"/api/roles"), postRole);
      return await ProcessResponseAsync<GetRole>(response);
    }
    #endregion

    #region Role
    public async Task<GetReleaseDetails> PutRoleAsync(string name, PutRole putRole)
    {
      HttpResponseMessage response = await PutAsync(GetResourceUrl($"/api/roles/{name}"), putRole);
      return await ProcessResponseAsync<GetReleaseDetails>(response);
    }
    public async Task DeleteRoleAsync(string name)
    {
      HttpResponseMessage response = await DeleteAsync(GetResourceUrl($"/api/roles/{name}"));
      ProcessResponse(response);
    }
    #endregion

    #region Settings Collection
    public async Task<GetSetting[]> GetSettingsAsync()
    {
      HttpResponseMessage response = await GetAsync(GetResourceUrl($"/api/settings"));
      return await ProcessResponseAsync<GetSetting[]>(response);
    }
    #endregion

    #region Setting
    public async Task<GetSetting> GetSettingAsync(string name)
    {
      HttpResponseMessage response = await GetAsync(GetResourceUrl($"/api/settings/{name}"));
      return await ProcessResponseAsync<GetSetting>(response);
    }
    public async Task<GetSetting> PutSettingAsync(string name, PutSetting putSetting)
    {
      HttpResponseMessage response = await PutAsync(GetResourceUrl($"/api/settings/{name}"), putSetting);
      return await ProcessResponseAsync<GetSetting>(response);
    }
    #endregion

    #region Accounts Collection
    public async Task<GetAccount[]> GetAccountsAsync()
    {
      HttpResponseMessage response = await GetAsync(GetResourceUrl($"/api/accounts"));
      return await ProcessResponseAsync<GetAccount[]>(response);
    }
    #endregion

    #region Account
    public async Task DeleteAccountAsync(string emailAddress)
    {
      HttpResponseMessage response = await DeleteAsync(GetResourceUrl($"/api/accounts/{emailAddress}"));
      ProcessResponse(response);
    }
    #endregion

    #region Account Outbox Collection
    public async Task PostAccountEmailAsync(string emailAddress, PostAccountEmail postAccountEmail)
    {
      HttpResponseMessage response = await PostAsync(GetResourceUrl($"/api/accounts/{emailAddress}/outbox"), postAccountEmail);
      ProcessResponse(response);
    }
    #endregion

    #region Account Roles Collection
    public async Task<string[]> GetAccountRolesAsync(string emailAddress)
    {
      HttpResponseMessage response = await GetAsync(GetResourceUrl($"/api/accounts/{emailAddress}/roles"));
      return await ProcessResponseAsync<string[]>(response);
    }
    public async Task PutAccountRolesAsync(string emailAddress, string[] roleNames)
    {
      HttpResponseMessage response = await PutAsync(GetResourceUrl($"/api/accounts/{emailAddress}/roles"), roleNames);
      ProcessResponse(response);
    }
    #endregion

    #region Account Rights Collection
    public async Task<string[]> GetAccountRightsAsync(string emailAddress)
    {
      HttpResponseMessage response = await GetAsync(GetResourceUrl($"/api/accounts/{emailAddress}/rights"));
      return await ProcessResponseAsync<string[]>(response);
    }
    public async Task PutAccountRightsAsync(string emailAddress, string[] rights)
    {
      HttpResponseMessage response = await PutAsync(GetResourceUrl($"/api/accounts/{emailAddress}/rights"), rights);
      ProcessResponse(response);
    }
    #endregion

    #region Status
    public async Task PutStatusAsync(SiteStatusEnum status)
    {
      HttpResponseMessage response = await PutAsync("/api/status", new PutStatus()
      {
        Mode = (int)status
      });
      ProcessResponse(response);
    }
    #endregion
  }
}
