using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

public partial class LabSync_EmpanelAffiliationControl : System.Web.UI.Page
{
    HospitalEmpanelmentBAL objHospitalEmpanelmentBAL = null;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('LoginSync.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
        }

        else
        {
            if (!IsPostBack)
            {
                GetAutoAffiliation();
            }
        }
    }
    protected void BtnReRequest_Click(object sender, EventArgs e)
    {
        string entitycode = string.Empty;
        string userid= string.Empty;
        string msg = "Automatic";

        int is_auto = 1;
        
        try
        {
            entitycode = Convert.ToString(Session["entitycode"]);
            userid = Convert.ToString(Session["userid"]);
            if (rbListIsAutoEntity.Items[1].Selected)
            {
                is_auto = 0;
                msg = "Manually";
            }
            objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
            objHospitalEmpanelmentBAL.InsertAutoEntityMaster(entitycode, is_auto, userid);
            divmessage.Attributes.Add("class", "alert alert-success"); LblIsEntityAuto.Text = "Payer Provider affiliation has been saved " + msg;
        }
        catch (HttpException Ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); LblIsEntityAuto.Text = "There seems to be Network Exception. Please inform the IT Team!! " + Ex.ToString();
        }
        catch (Exception Ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); LblIsEntityAuto.Text = "There seems to be an Exception. Please inform the IT Team!! " + Ex.ToString();
        }
    }

    private void GetAutoAffiliation()
    {
        Boolean IsAutoAffliation;
        string entitycode=string.Empty;
        try
        {
            entitycode = Convert.ToString(Session["entitycode"]);
            objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
            IsAutoAffliation = objHospitalEmpanelmentBAL.GetAutoAffiliation(entitycode);
            if (IsAutoAffliation)
            {
                rbListIsAutoEntity.Items[0].Selected=true;
            }
            else
            {
                rbListIsAutoEntity.Items[1].Selected = true;
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }
}
