using MOBOT.BHL.Server;
using MOBOT.BHLImport.Server;
using System;
using System.Configuration;
using System.Web;

namespace MOBOT.BHL.AdminWeb
{
    public partial class QueueForHarvest : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblError.Visible = false;
            lblError.Text = "";
            txtTitleID.Enabled = chkNoMarcOk.Checked;
        }

        protected void btnQueue_Click(object sender, EventArgs e)
        {
            if (validate())
            {
                BHLImportProvider service = new BHLImportProvider();

                int userId = Helper.GetCurrentUserUID(new HttpRequestWrapper(Request));
                string[] wsResult = service.IAItemQueueForDownload(txtIdentifier.Text, ConfigurationManager.AppSettings["LocalFileFolder"], chkNoMarcOk.Checked, txtTitleID.Text.Trim(), userId);
                lblError.Text = wsResult[1];
                if (wsResult[0] == "true")
                    lblError.ForeColor = System.Drawing.Color.Black;
                else
                    lblError.ForeColor = System.Drawing.Color.Red;
                lblError.Visible = true;
            }
        }

        private bool validate()
        {
            bool flag = false;
            if (txtIdentifier.Text.Trim().Length == 0)
            {
                flag = true;
                lblError.Text = "Please specify an Internet Archive identifier.";
            }

            if (chkNoMarcOk.Checked && !flag)
            {
                string titleID = txtTitleID.Text.Trim();
                int titleIdInt = 0;
                if (!Int32.TryParse(titleID, out titleIdInt))
                {
                    flag = true;
                    lblError.Text += "<br />Please specify a valid Title ID.";
                }
                else
                {
                    BHLProvider provider = new BHLProvider();
                    if (provider.TitleSelectAuto(titleIdInt) == null)
                    {
                        flag = true;
                        lblError.Text += "<br />Title ID not found.";
                    }
                }
            }

            if (flag)
            {
                lblError.ForeColor = System.Drawing.Color.Red;
                lblError.Visible = true;
            }
            return !flag;
        }

    }
}