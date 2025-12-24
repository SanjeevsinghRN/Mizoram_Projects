using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class hr_hrDocs : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    DocsBAL objDocsBAL = null;
    MemberBAL objMemberBAL = null;
    #endregion

    #region PRIVATE EVENTS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                LBLMessage.Text = "";
                if (!IsPostBack)
                {
                    if (Request.QueryString["memberid"] != null)
                    {
                        FillMemberDetails();
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            LBLMessage.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LBLMessage.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
    }

    protected void BtnUpload_Click(object sender, EventArgs e)
    {
        string member = Convert.ToString(Request.QueryString["memberid"]);
        int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
        string SaveLocation = ConfigurationManager.AppSettings["PayerMemberLocation"] + "\\";
        string filename = "";
        string fremarks = "";
        objDocsBAL = new DocsBAL();
        try
        {
            if (File0.HasFile)
            {
                member = Convert.ToString(Request.QueryString["memberid"]);
                filename = System.IO.Path.GetFileName(File0.PostedFile.FileName);
                if (filename.Contains("&"))
                {
                    filename = filename.Replace("&", "_");
                }
                if (filename.Contains("'"))
                {
                    filename = filename.Replace("'", "_");
                }
                filename = member + filename;
                if ((File0.PostedFile.ContentLength > 0) && (File0.PostedFile.ContentLength < UploadFileMaxSize))
                {
                    SaveLocation = SaveLocation + filename;
                    File0.PostedFile.SaveAs(SaveLocation);
                    fremarks = txtremark0.Text.Trim();
                    for (int i = 0; i < GVUploadedFiles.Rows.Count; i++)
                    {
                        GridViewRow row = GVUploadedFiles.Rows[i];
                        filename = filename + "|" + row.Cells[0].Text.Replace("&nbsp;", "").Trim();
                        fremarks = fremarks + "|" + row.Cells[1].Text.Replace("&nbsp;", "").Trim();
                    }
                    objDocsBAL.uploadMedicalDocs(filename, fremarks, member);
                   
                    LBLMessage.Text = " File " + File0.FileName + " is Uploaded !!";
                    FillMemberDetails();
                    txtremark0.Text = "";
                }
                else
                {
                    LBLMessage.Text = " File " + File0.FileName + " Cannot be Uploaded...Size Should be Less Than 5MB !!";
                }
            }
        }
        catch (HttpException ex)
        {
            LBLMessage.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LBLMessage.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
        finally
        {
            objDocsBAL = null;
        }
    }
    
    protected void GVUploadedFiles_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string fixedpath = ConfigurationManager.AppSettings["PayerMemberLocation"] + "\\";
            string buff = GVUploadedFiles.SelectedRow.Cells[0].Text;
            string path = fixedpath + buff;
            System.IO.FileInfo file = new System.IO.FileInfo(path);
            if (file.Exists)
            {
                Response.Clear();
                Response.AddHeader("Content-Disposition", "attachment; filename=" + file.Name);
                Response.AddHeader("Content-Length", file.Length.ToString());
                Response.ContentType = "application/octet-stream";
                Response.TransmitFile(file.FullName);
                Response.End();
            }
            else
            {
                LBLMessage.Text = "This file does not exist.";
            }
        }
        catch (HttpException ex)
        {
            LBLMessage.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LBLMessage.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
    }
    
    protected void GVNominees_OnRowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        string member = Convert.ToString(Request.QueryString["memberid"]);
        bool emailsend = false;
        int flag = 1;
        string file = "";
        string remarks = "";
        int cnt = GVUploadedFiles.Rows.Count;
        string filename = "";
        try
        {
            objDocsBAL = new DocsBAL(); 
            for (int j = 0; j < cnt; j++)
            {
                if (j != e.RowIndex)
                {
                    file = file + "|" + GVUploadedFiles.Rows[j].Cells[0].Text.Trim();
                    remarks = remarks + "|" + GVUploadedFiles.Rows[j].Cells[1].Text.Trim().Replace("&nbsp;", "");
                }
                else
                {
                    filename = GVUploadedFiles.Rows[j].Cells[0].Text.Trim();
                }
            }
            if (file.Length > 2)
            {
                file = file.Remove(0, 1); 
                remarks = remarks.Remove(0, 1);
            }
            
                objDocsBAL.uploadMedicalDocs(file, remarks, member);
                LBLMessage.Text = " Files " + filename + " has been deleted !!";
                FillMemberDetails();
        }
        catch (HttpException ex)
        {
            LBLMessage.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LBLMessage.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
    }
    
    protected void GVNominees_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton btn = (LinkButton)e.Row.Cells[3].Controls[0];
                string filename = e.Row.Cells[0].Text.Trim();
                btn.Attributes.Add("onclick", "javascript:return confirm('Are you sure you want to delete the File " + filename + " ?');");
            }
        }
        catch (HttpException ex)
        {
            LBLMessage.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LBLMessage.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void FillMemberDetails()
    {
        string member = Convert.ToString(Request.QueryString["memberid"]);
        string entitycode = Convert.ToString(Session["entitycode"]);
        DataTable MembDt = null;
        DataTable Filedt = null;
        try
        {
            MembDt = new DataTable();
            objDocsBAL = new DocsBAL();
            objMemberBAL = new MemberBAL();
            MembDt = objMemberBAL.FillMemberDemographicMedicalDeatails(member);
            if (MembDt.Rows.Count > 0)
            {
                DataRow membrow = MembDt.Rows[0];
                string uploadedfiles = membrow["REPORTFILE"].ToString().Trim();
                string fileremarks = membrow["FILEREM"].ToString().Trim();
                if (uploadedfiles.Length > 3)
                {
                    string[] upfiles = uploadedfiles.Split('|');
                    string[] remarks = fileremarks.Split('|');
                    Filedt = new DataTable();
                    Filedt.Columns.Add("FILENAME");
                    Filedt.Columns.Add("REMARKS");
                    for (int i = 0; i < upfiles.Length; i++)
                    {
                        DataRow newrow = Filedt.NewRow();
                        newrow["FILENAME"] = upfiles[i];
                        newrow["REMARKS"] = remarks[i];
                        Filedt.Rows.Add(newrow);
                    }
                    GVUploadedFiles.DataSource = Filedt;
                    GVUploadedFiles.DataBind();
                }
                else
                {
                    GVUploadedFiles.DataSource = "";
                    GVUploadedFiles.DataBind();
                }
            }
        }
        finally
        {
            if (MembDt != null) MembDt.Dispose();
            if (Filedt != null) Filedt.Dispose();
        }
    }
    #endregion
}
