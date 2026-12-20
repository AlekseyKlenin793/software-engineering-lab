using System;

namespace PartsUnlimitedWebsite
{
    public partial class DefaultPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                WelcomeLabel.Text = SiteInfo.GetWelcomeMessage();
            }
        }
    }
}
