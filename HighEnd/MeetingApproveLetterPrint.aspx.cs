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
using System.IO;
using ThoughtWorks.QRCode.Codec;
using ThoughtWorks.QRCode.Codec.Data;
using ThoughtWorks.QRCode.Codec.Util;
using System.Drawing;

public partial class HighEnd_MeetingApproveLetterPrint : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    
    HighEndBAL objHighEndBAL = null;
    HelperBAL objHelperBAL = null;
    PreauthClaimsBAL objPreAuthClaims = new PreauthClaimsBAL();
    BanksBAL objBanksBAL = null;
    string defaultlogo = "../images_hcon/tamilnadu5.gif";
    string defaultStyle = "../stylesync.css";
    int w0 = 150;
    UploadLogoStyleBAL objUploadLogo = new UploadLogoStyleBAL();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS

    protected void Page_Load(object sender, EventArgs e)
    {
        objHelperBAL = new HelperBAL();
        objBanksBAL = new BanksBAL();
        objHighEndBAL =new HighEndBAL();
        DataTable dt=null;

        if (Session["userid"] == null || Session["AuthToken"] == null || Request.Cookies["AuthToken"] == null)
        {
            Response.Redirect(logoutUrlSession);
        }
        else if (Session["AuthToken"] != null && Request.Cookies["AuthToken"] != null && !Session["AuthToken"].ToString().Equals(Request.Cookies["AuthToken"].Value))
        {
            Response.Redirect(logoutUrlSession);
        }
        else if (!objUserBAL.isPageExits(Session["entitytype"].ToString(), Session["userrole"].ToString(), System.IO.Path.GetFileName(Request.Path)))
        {
            Response.Redirect(logoutUrl);
        }
        else
        {
            if (!IsPostBack)
            {

                lblGovtName.Text = "GOVERNMENT OF TAMIL NADU";
                lblSchemeName.Text = "TAMIL NADU HEALTH SYSTEMS PROJECT";
                lblFromAddress.Text = "From";
                lblToAddress.Text = "To";
                lblSir.Text = "Sir,";
                lblSubject.Text = "Sub:";
                lblRef.Text = "Ref:";

                if (Request.QueryString["meetingId"] != null && Request.QueryString["lettertype"] != null)
                {
                    string meetingId = QueryStringModule.DecryptParam("meetingId", Request.QueryString["meetingId"].ToString());
                    string tpaCode = Session["entitytype"].ToString().Equals("T") ? Session["entitycode"].ToString() : QueryStringModule.DecryptParam("entitycode", Request.QueryString["entitycode"].ToString());
                    string letterType = QueryStringModule.DecryptParam("lettertype", Request.QueryString["lettertype"].ToString());

                    if (letterType.ToLower() == "uiic")
                    {
                        string pdAppDate = Request.QueryString["pdApprovedDate"] != null ? QueryStringModule.DecryptParam("pdApprovedDate", Request.QueryString["pdApprovedDate"].ToString()) : string.Empty;
                        dt = objHighEndBAL.GetHighEnd_LetterFormat(tpaCode, letterType, meetingId, string.Empty);

                        if (dt.Rows.Count > 0)
                        {
                            DataRow drow = dt.Rows[0];
                            txtFromAddress.Text = Server.HtmlDecode(drow["FROM_ADDRESS"].ToString());
                            txtToAddress.Text = Server.HtmlDecode(drow["TO_ADDRESS"].ToString());
                            txtRocNo.Text = Server.HtmlDecode(drow["ROCNO"].ToString()) + " " + pdAppDate; 
                            txtSubject.Text = Server.HtmlDecode(drow["SUBJECT"].ToString());
                            txtRef.Text = Server.HtmlDecode(drow["REF"].ToString());
                            txtContent.Text = Server.HtmlDecode(drow["CONTENT"].ToString());

                            fillPatientDetails(meetingId, letterType, pdAppDate);          
                        }
                    }
                    else if (letterType.ToLower() == "hospital" && Request.QueryString["hospCode"] != null)
                    {
                        //string hospCode = Request.QueryString["hospCode"].ToString();
			            string hospCode = QueryStringModule.DecryptParam("hospCode", Request.QueryString["hospCode"].ToString());
                        string pdApprovedDate = Request.QueryString["pdApprovedDate"] != null ?  QueryStringModule.DecryptParam("pdApprovedDate", Request.QueryString["pdApprovedDate"].ToString()) : string.Empty;

                        dt = objHighEndBAL.GetHighEnd_LetterFormat(tpaCode, letterType, meetingId, hospCode);

                        if (dt.Rows.Count > 0)
                        {
                            DataRow drow = dt.Rows[0];
                            txtFromAddress.Text = Server.HtmlDecode(drow["FROM_ADDRESS"].ToString());
                            txtToAddress.Text = Server.HtmlDecode(drow["TO_ADDRESS"].ToString());
                            txtRocNo.Text = Server.HtmlDecode(drow["ROCNO"].ToString()) + " " + pdApprovedDate;
                            txtSubject.Text = Server.HtmlDecode(drow["SUBJECT"].ToString());
                            txtRef.Text = Server.HtmlDecode(drow["REF"].ToString());
                            txtContent.Text = Server.HtmlDecode(drow["CONTENT"].ToString());
                            string meetingDate = drow["COMMITTEE_MEETING_DATE"].ToString();

                            fillPatientDetails(meetingId, letterType, pdApprovedDate);

                            //string strQRCODE_NAME = letterType + "_MeetingId_" + meetingId + "_" + pdApprovedDate.Replace('/', '_') + ".jpg";
                            //string QRloc = ConfigurationManager.AppSettings["QR_Images_HighEnd"] + "\\" + strQRCODE_NAME;
                            //if (File.Exists(QRloc))
                            //{
                            //    Img_QrCode.Src = "/preauthfiles/QR_Images_HighEnd/" + strQRCODE_NAME + "";
                            //}
                            //else
                            //{
                            //    string letterContent = letterType + "|" + meetingId + "|MeetingDate:" + meetingDate + "|ApprovedDate:" + pdApprovedDate;
                            //    CreateQrCode(letterType, meetingId, pdApprovedDate, letterContent);
                            //}

                            
                        }
                    }
                    else if (letterType.ToLower() == "patient")
                    {
                        lblGovtName.Text = "தமிழ் நாடு அரசு";
                        lblSchemeName.Text = "தமிழ் நாடு சுகாதாரத் திட்டம்";
                        lblFromAddress.Text = "அனுப்புனர்";
                        lblToAddress.Text = "பெறுநர்";
                        lblSir.Text = "அய்யா/அம்மையீர்,";
                        lblSubject.Text = "பொருள்:";
                        lblRef.Text = "பார்வை:";

                        dt = objHighEndBAL.GetHighEnd_LetterFormat(tpaCode, letterType, meetingId, string.Empty);

                        if (dt.Rows.Count > 0)
                        {
                            DataRow drow = dt.Rows[0];
                            txtFromAddress.Text = Server.HtmlDecode(drow["FROM_ADDRESS"].ToString());
                            txtToAddress.Text = Server.HtmlDecode(drow["TO_ADDRESS"].ToString());
                            txtRocNo.Text = Server.HtmlDecode(drow["ROCNO"].ToString());
                            txtSubject.Text = Server.HtmlDecode(drow["SUBJECT"].ToString());
                            txtRef.Text = Server.HtmlDecode(drow["REF"].ToString());
                            txtContent.Text = Server.HtmlDecode(drow["CONTENT"].ToString());

                            fillPatientDetails(meetingId, letterType, string.Empty);
                        }
                    }

                }

                #region LOGO
                try
                {
                    string logostr = defaultlogo;
                    if (logostr.Length > 3)
                    {
                        string imageloc = Server.MapPath("~/images_hcon") + "/" + logostr;
                        if (File.Exists(imageloc))
                        {
                            payerlogo.Src = "../images_hcon/" + logostr;
                            System.Drawing.Image Image1 = System.Drawing.Image.FromFile(imageloc);
                            double h1 = Image1.PhysicalDimension.Height;
                            double w1 = Image1.PhysicalDimension.Width;

                            double ratio = h1 / w1;

                            if (w1 > w0)
                            {
                                w1 = w0;
                                h1 = ratio * w0;
                            }
                            if (h1 > w0)
                            {
                                h1 = w0;
                                w1 = 1 / ratio * w0;
                            }

                            payerlogo.Width = Convert.ToInt32(w1);
                            payerlogo.Height = Convert.ToInt32(h1);
                        }
                        else
                        {
                            payerlogo.Visible = false;
                        }

                    }


                }
                finally
                {
                    if (dt != null) { dt.Dispose(); }
                }
                #endregion
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.print();", true);

            }
        }
    }

    private void fillPatientDetails(string meetingId, string reportType, string pdApprovedDate)
    {

        string userrole = Convert.ToString(Session["userRole"]);
        string userid = Convert.ToString(Session["userid"]);
        string entitytype = Session["entitytype"].ToString();
        string entitycode = string.Empty;
        string hospcode = string.Empty;

        if (entitytype == "H")
        {
            hospcode = Convert.ToString(Session["entitycode"]);
        }
        else
        {
            entitycode = Convert.ToString(Session["entitycode"]);
        }

        objHighEndBAL = new HighEndBAL();
        DataTable dt = objHighEndBAL.GetHighEnd_MeetingList(meetingId, reportType, pdApprovedDate, userrole, userid, entitycode, hospcode);

        string meetingDate = string.Empty;
        string pacakge = string.Empty;

        if (dt.Rows.Count > 0)
        {
            DataRow drow = dt.Rows[0];
            meetingDate = drow["COMMITTEE_MEETING_DATE1"].ToString();
            pacakge = drow["PACKAGE_PRO"].ToString();
        }

        if (reportType.ToLower() == "patient")
        {
            string refno = QueryStringModule.DecryptParam("REFNO", Request.QueryString["REFNO"].ToString());
            DataTable dtHeldAt = dt.DefaultView.ToTable(true, "MEETING_HELDAT");
            foreach (DataRow drow in dtHeldAt.Rows)
            {
                DataView dv = new DataView(dt);
                dv.RowFilter = " MEETING_HELDAT = '" + drow["MEETING_HELDAT"].ToString() + "' and REFNO='" + refno + "'";
                if (dv.ToTable().Rows.Count > 0)
                {
                    txtToAddress.Text = txtToAddress.Text + "<br>" + dv.ToTable().Rows[0]["PATIENT_NAME"].ToString();
                    txtToAddress.Text = txtToAddress.Text + "<br>" + dv.ToTable().Rows[0]["ADDRESS"].ToString();
                    txtToAddress.Text = txtToAddress.Text + "<br>URN: " + dv.ToTable().Rows[0]["PR_TPAID"].ToString();
                    txtToAddress.Text = txtToAddress.Text + "<br>Committee Reference No: " + dv.ToTable().Rows[0]["REFNO"].ToString();
                    txtRocNo.Text = txtRocNo.Text + " " + dv.ToTable().Rows[0]["PD_APPROVED_DATE"].ToString();
                }
            }
        }

        if (reportType.ToLower() == "uiic")
        {
            //GVDisease.DataSource = dt;
            //GVDisease.DataBind();

            DataTable dtHeldAt = dt.DefaultView.ToTable(true, "MEETING_HELDAT");
            foreach(DataRow drow in dtHeldAt.Rows)
            {
                pnlHospital.Controls.Add(new LiteralControl("<br />"));

                Label lblHeldAt = new Label();
                lblHeldAt.Text = "PATIENT DETAILS OF " + pacakge + " COMMITTEE MEETING HELD AT :" + drow["MEETING_HELDAT"].ToString() + " ON " + meetingDate;
                pnlHospital.Controls.Add(lblHeldAt);
                lblHeldAt.Font.Bold = true;


                DataView dv = new DataView(dt);
                dv.RowFilter = " MEETING_HELDAT = '" + drow["MEETING_HELDAT"].ToString() + "'";


                GridView GV_Hosp = new GridView();
                GV_Hosp.Width = Unit.Percentage(100);
                GV_Hosp.HeaderStyle.CssClass = "headerContent2";
                GV_Hosp.AlternatingRowStyle.BackColor = System.Drawing.Color.GhostWhite;
                GV_Hosp.AutoGenerateColumns = false;

                BoundField b = new BoundField();
                b.DataField = "REFNO";
                b.HeaderText = @"RefNo";
                GV_Hosp.Columns.Add(b);

                b = new BoundField();
                b.DataField = "PATIENT_NAME";
                b.HeaderText = @"Patient Name";
                GV_Hosp.Columns.Add(b);

                b = new BoundField();
                b.DataField = "HOSPNAME";
                b.HeaderText = @"Name of the Hospital";
                GV_Hosp.Columns.Add(b);


                //arun
                if (!(pacakge.Equals("CM0397 : COCHLEAR IMPLANT SURGERY < 6YEARS") || pacakge.Equals("CM0398 : AUDITORY BRAIN STEM IMPLANT <6YEARS") || pacakge.Equals("CM0520 A : BONE MARROW / STEM CELL TRANSPLANTATION (ALLOGENIC)") || pacakge.Equals("CM0520 B : BONE MARROW / STEM CELL TRANSPLANTATION (AUTOLOGOUS -LYMPHOMA)") || pacakge.Equals("CM0520 C : BONE MARROW / STEM CELL TRANSPLANTATION (ON (AUTOLOGOUS -MYELOMA)") || pacakge.Equals("CM0520 D : BONE MARROW / STEM CELL TRANSPLANTATION (AUTOLOGOUS - NEUROBLASTOMA)")))
                {
                    b = new BoundField();
                    b.DataField = "TRANSPLANT_TYPE";
                    b.HeaderText = @"TRANSPLANT_TYPE";
                    GV_Hosp.Columns.Add(b);
                }

                b = new BoundField();
                b.DataField = "PACKAGE_RATE";
                b.HeaderText = @"Package Cost/Case (including with one year follow up)";
                GV_Hosp.Columns.Add(b);


                GV_Hosp.DataSource = dv.ToTable();
                GV_Hosp.DataBind();

                pnlHospital.Controls.Add(GV_Hosp);
            }
	   /*
            //Hospital Details
            DataTable dtH = objHighEndBAL.GetHighEnd_MeetingList(meetingId, "hospital");
            //GV_Hospital.DataSource = dtH;
            //GV_Hospital.DataBind();


            DataTable dtHeldAt_Hosp = dtH.DefaultView.ToTable(true, "MEETING_HELDAT");
            foreach (DataRow drow in dtHeldAt_Hosp.Rows)
            {
                pnlHospital.Controls.Add(new LiteralControl("<br />"));
                pnlHospital.Controls.Add(new LiteralControl("<br />"));

                Label lblHeldAt = new Label();
                lblHeldAt.Text = "HOSPITAL DETAILS OF " + pacakge + " COMMITTEE MEETING HELD AT :" + drow["MEETING_HELDAT"].ToString() + " ON " + meetingDate;
                lblHeldAt.Font.Bold = true;
                pnlHospital.Controls.Add(lblHeldAt);

                DataView dv = new DataView(dtH);
                dv.RowFilter = " MEETING_HELDAT = '" + drow["MEETING_HELDAT"].ToString() + "'";

                GridView GV_Hosp = new GridView();
                GV_Hosp.Width = Unit.Percentage(100);
                GV_Hosp.HeaderStyle.CssClass = "headerContent2";
                GV_Hosp.AlternatingRowStyle.BackColor = System.Drawing.Color.GhostWhite;
                GV_Hosp.AutoGenerateColumns = false;

                BoundField b = new BoundField();
                b.DataField = "HOSPNAME";
                b.HeaderText = @"Name of the Hospitals";
                GV_Hosp.Columns.Add(b);

                b = new BoundField();
                b.DataField = "NoOfPatient";
                b.HeaderText = @"Total No of cases approved by the Technical Committee Meeting";
                GV_Hosp.Columns.Add(b);

                b = new BoundField();
                b.DataField = "PACKAGE_RATE";
                b.HeaderText = @"Package Cost/Case (including with one year follow up)";
                GV_Hosp.Columns.Add(b);

                GV_Hosp.DataSource = dv.ToTable();
                GV_Hosp.DataBind();

                pnlHospital.Controls.Add(GV_Hosp);
            }*/

            
        }

        if (reportType.ToLower() == "hospital")
        {
            string hospCode = QueryStringModule.DecryptParam("hospCode", Request.QueryString["hospCode"].ToString());
            DataView dv = new DataView(dt);
            dv.RowFilter = " HOSP_CODE = '" + hospCode + "'";

            //GV_Hospital.DataSource = dv;
            //GV_Hospital.DataBind();



            DataTable dtHeldAt = dt.DefaultView.ToTable(true, "MEETING_HELDAT");
            foreach (DataRow drow in dtHeldAt.Rows)
            {
                pnlHospital.Controls.Add(new LiteralControl("<br />"));

                Label lblHeldAt = new Label();
                lblHeldAt.Text = "PATIENT DETAILS OF " + pacakge + " COMMITTEE MEETING HELD AT :" + drow["MEETING_HELDAT"].ToString() + " ON " + meetingDate;
                pnlHospital.Controls.Add(lblHeldAt);
                lblHeldAt.Font.Bold = true;

                dt = objHighEndBAL.GetHighEnd_MeetingList(meetingId, "patient", pdApprovedDate, userrole, userid, entitycode, hospcode);
                dv = new DataView(dt);
                dv.RowFilter = " MEETING_HELDAT = '" + drow["MEETING_HELDAT"].ToString() + "' and HOSP_CODE='" + hospCode +"'";


                GridView GV_Hosp = new GridView();
                GV_Hosp.Width = Unit.Percentage(100);
                GV_Hosp.HeaderStyle.CssClass = "headerContent2";
                GV_Hosp.AlternatingRowStyle.BackColor = System.Drawing.Color.GhostWhite;
                GV_Hosp.AutoGenerateColumns = false;

                BoundField b = new BoundField();
                b.DataField = "REFNO";
                b.HeaderText = @"RefNo";
                GV_Hosp.Columns.Add(b);

                b = new BoundField();
                b.DataField = "PATIENT_NAME";
                b.HeaderText = @"Patient Name";
                GV_Hosp.Columns.Add(b);

                b = new BoundField();
                b.DataField = "HOSPNAME";
                b.HeaderText = @"Name of the Hospital";
                GV_Hosp.Columns.Add(b);

                if (!(pacakge.Equals("CM0397 : COCHLEAR IMPLANT SURGERY < 6YEARS") || pacakge.Equals("CM0398 : AUDITORY BRAIN STEM IMPLANT <6YEARS") || pacakge.Equals("CM0520 A : BONE MARROW / STEM CELL TRANSPLANTATION (ALLOGENIC)") || pacakge.Equals("CM0520 B : BONE MARROW / STEM CELL TRANSPLANTATION (AUTOLOGOUS -LYMPHOMA)") || pacakge.Equals("CM0520 C : BONE MARROW / STEM CELL TRANSPLANTATION (ON (AUTOLOGOUS -MYELOMA)") || pacakge.Equals("CM0520 D : BONE MARROW / STEM CELL TRANSPLANTATION (AUTOLOGOUS - NEUROBLASTOMA)")))
                {
                    b = new BoundField();
                    b.DataField = "TRANSPLANT_TYPE";
                    b.HeaderText = @"Transplant Type";
                    GV_Hosp.Columns.Add(b);
                }

                b = new BoundField();
                b.DataField = "PACKAGE_RATE";
                b.HeaderText = @"Package Cost/Case (including with one year follow up)";
                GV_Hosp.Columns.Add(b);


                GV_Hosp.DataSource = dv.ToTable();
                GV_Hosp.DataBind();

                pnlHospital.Controls.Add(GV_Hosp);
            }
        }

    }

    private void CreateQrCode(string letterType, string meetingId,  string pdApprovedDate, string letterContent)
    {
        QRCodeEncoder qrCodeEncoder = null;
        try
        {
            string SaveLocation = "";
            string SaveLocationDir = ConfigurationManager.AppSettings["QRImages_HighEnd"] + "\\";

            //objMemberBAL = new MemberBAL();
            qrCodeEncoder = new QRCodeEncoder();
            string encoding = "Byte";
            if (encoding == "Byte")
            {
                qrCodeEncoder.QRCodeEncodeMode = QRCodeEncoder.ENCODE_MODE.BYTE;
            }
            else if (encoding == "AlphaNumeric")
            {
                qrCodeEncoder.QRCodeEncodeMode = QRCodeEncoder.ENCODE_MODE.ALPHA_NUMERIC;
            }
            else if (encoding == "Numeric")
            {
                qrCodeEncoder.QRCodeEncodeMode = QRCodeEncoder.ENCODE_MODE.NUMERIC;
            }

            try
            {
                int scale = 4;
                qrCodeEncoder.QRCodeScale = scale;
            }
            catch (Exception ex)
            {
                //MessageBox.Show("Invalid size!");
                return;
            }
            try
            {
                int version = 7;
                qrCodeEncoder.QRCodeVersion = version;
            }
            catch (Exception ex)
            {
                //MessageBox.Show("Invalid version !");
            }

            string errorCorrect = "M";
            if (errorCorrect == "L")
                qrCodeEncoder.QRCodeErrorCorrect = QRCodeEncoder.ERROR_CORRECTION.L;
            else if (errorCorrect == "M")
                qrCodeEncoder.QRCodeErrorCorrect = QRCodeEncoder.ERROR_CORRECTION.M;
            else if (errorCorrect == "Q")
                qrCodeEncoder.QRCodeErrorCorrect = QRCodeEncoder.ERROR_CORRECTION.Q;
            else if (errorCorrect == "H")
                qrCodeEncoder.QRCodeErrorCorrect = QRCodeEncoder.ERROR_CORRECTION.H;

            System.Drawing.Image image;
            string strData = letterContent;
            string FileName = letterType + "_MeetingId_" + meetingId + "_" + pdApprovedDate.Replace('/', '_') + ".jpg";
            SaveLocation = SaveLocationDir + FileName;
            //String data = txtEncodeData.Text;
            Bitmap objBitmap = qrCodeEncoder.Encode(strData);
            image = (System.Drawing.Image)objBitmap;
            image.Save(SaveLocation);
            Img_QrCode.Src = "/preauthfiles/QR_Images_HighEnd/" + FileName + "";
            //QrCode.Image = image;
            //objMemberBAL.UpadteQR_Image(memberId, FileName);
        }
        catch (Exception Ex)
        {
            throw;
        }
        finally
        {
            if (qrCodeEncoder != null) qrCodeEncoder = null;
            //if (objMemberBAL != null) objMemberBAL = null;
        }
    }

    #endregion

  

}
