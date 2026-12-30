using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TradingCardsWiki.SampleClient
{
  public partial class Login : Form
  {
    List<Form> forms = new List<Form>();

    public Login()
    {
      InitializeComponent();
    }

    private void button1_Click(object sender, EventArgs e)
    {
      Client form = new Client(textBox1.Text);
      forms.Add(form);
      form.Show();
    }

    private void Login_FormClosing(object sender, FormClosingEventArgs e)
    {
      foreach (Client form in forms)
        form.Close();
    }
  }
}
