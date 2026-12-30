using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TradingCardsWiki.Api;
using TradingCardsWiki.Api.Models;

namespace TradingCardsWiki.SampleClient
{
  public partial class Client : Form
  {
    TradingCardsWikiClient client = null;
    string url;

    public Client(string url)
    {
      this.url = url;
      InitializeComponent();
    }

    private void Form1_Load(object sender, EventArgs e)
    {
      this.Text = url;
      HttpClient httpClient = new HttpClient();
      client = new TradingCardsWikiClient(httpClient, url);
      client.SiteStatusChanged += Client_SiteStatusChanged;
      client.ConnectionClosed += HubConnection_Closed;
      client.Reconnected += HubConnection_Reconnected;
      client.Reconnecting += HubConnection_Reconnecting;
      Connect();
      SiteStatusEnum status = Task.Run(() => client.GetStatusAsync()).Result;

      RefreshSiteStatus(status);
    }

    private void Connect()
    {
      Task t = Task.Run(() => client.ConnectAsync());
      t.Wait();
      RefreshSignalRState();
    }

    private void RefreshSignalRState()
    {
      Invoke(new MethodInvoker(() =>
      {
        signalRConnectionState.Text = client.ConnectionState.ToString();
        connectionIdLabel.Text = client.ConnectionId?.ToString();
      }));
    }
    private void HubConnection_Reconnecting(object sender, Exception arg)
    {
      RefreshSignalRState();
    }

    private void HubConnection_Reconnected(object sender, string arg)
    {
      RefreshSignalRState();
    }

    private void HubConnection_Closed(object sender, Exception arg)
    {
      RefreshSignalRState();
    }

    private void RefreshSiteStatus(SiteStatusEnum siteStatus)
    {
      siteStatusLabel.Invoke(new MethodInvoker(() =>
      {
        siteStatusLabel.Text = siteStatus.ToString();
      }));
    }

    private void Client_SiteStatusChanged(object sender, SiteStatusEnum siteStatus)
    {
      RefreshSiteStatus(siteStatus);
    }

    private async void connectButton_Click(object sender, EventArgs e)
    {
      Connect();
    }

    private async void button2_Click(object sender, EventArgs e)
    {
      await client.DisconnectAsync();
    }
  }
}
