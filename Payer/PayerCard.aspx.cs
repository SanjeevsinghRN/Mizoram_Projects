using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.IO;
using System.Data;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html;
using iTextSharp.text.html.simpleparser;
using System.Drawing;
using System.Globalization;
using System.Threading;
using System.Resources;
using System.Data.OleDb;
using System.Configuration;
using System;
using ThoughtWorks.QRCode.Codec;
using ThoughtWorks.QRCode.Codec.Data;
using ThoughtWorks.QRCode.Codec.Util;

public partial class Payer_PayerCard : System.Web.UI.Page
{
    HelperBAL objHelperBAL = null;
    MemberBAL objMemberBAL = null;
    DownloadBAL fBAL = new DownloadBAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        objHelperBAL = new HelperBAL();
        objMemberBAL = new MemberBAL();
        DataTable dt = null;

        if (!IsPostBack)
        {
            if (Request.QueryString["memberid"] != null && Request.QueryString["urnno"] != null && Request.QueryString["entitycode"] != null)
            {

                string memberid = QueryStringModule.DecryptParam("memberid", Convert.ToString(Request.QueryString["memberid"]));
                string entitycode = QueryStringModule.DecryptParam("entitycode", Convert.ToString(Request.QueryString["entitycode"]));
                string urnno = QueryStringModule.DecryptParam("urnno", Convert.ToString(Request.QueryString["urnno"]));
                if (objHelperBAL.CheckBlackList(memberid))
                {
                    //invalid
                }
                else if (entitycode.Length > 0 && urnno.Length > 0)
                {
                    dt = new DataTable();
                    dt = objMemberBAL.GetMemberPrintCardData(urnno, entitycode);
                    if (dt.Rows.Count > 0)
                    {
                        objMemberBAL.InsertPayerECard(urnno, entitycode);

                        DataRow membrow = dt.Rows[0];
                        lblName.Text = membrow["APPLICANTNAME_V"].ToString();
                        lblAddress.Text = membrow["ADDRESS1_V"].ToString();
                        lblPolicyNo.Text = membrow["POLICYNO"].ToString();
                        string strDistrict = membrow["MEMB_DISTRICT"].ToString();
                        string strQRCODE_NAME = membrow["QRCODE_NAME"].ToString();
                        string strMEMBERNAME = membrow["MEMBERNAME"].ToString();
                        string membphoto = membrow["MEMB_PHOTO"].ToString();
                        //memberid = membrow["MEMBERID"].ToString();
                        bool isPhoto = false;
                        if (membphoto.Trim().Length > 3)
                        {
                                byte[] returnFile = fBAL.downloadFiles("ENROLLMENT", membrow["MEMB_PHOTO"].ToString());
                                if (returnFile != null)
                                {
                                    string base64 = Convert.ToBase64String(returnFile);
                                    string imgSrc = String.Format("data:image/gif;base64,{0}", base64);
                                    ImgMember.Src = imgSrc;
                                    isPhoto = true;
                                }                               
                        }
                        
                        if(isPhoto == false)
                        {
                            string isPhotoExist = getPhoto(lblPolicyNo.Text);
                            if (isPhotoExist.Length > 2)
                                ImgMember.Src = QueryStringModule.Encrypt("MemberImage.ashx?URN=" + lblPolicyNo.Text);
                            else
                                ImgMember.Visible = false;
                        }

                        //divMembdetails.InnerHtml =  membrow["ADDRESS1_V"].ToString();
                        //lblDistrict.Text= membrow["APPLICANTNAME_V"].ToString(); 
                        //LblMember.Text = membrow["membername"].ToString(); 
                        //LblMemId.Text = memberid;
                        //LblPayer.Text = membrow["entityname"].ToString();
                        //LbldateBirth.Text = membrow["DOB"].ToString();
                        //LblMemFatherHusband.Text = membrow["FATHER"].ToString();


                        //string payerlogo = membrow["LOGO"].ToString(); 

                        if (strQRCODE_NAME.Length == 0)
                        {
                            CreateQrCode(lblPolicyNo.Text, memberid, strDistrict, strMEMBERNAME);
                        }
                        else
                        {
                            string QRloc = ConfigurationManager.AppSettings["QR_Images"] + "\\" + strQRCODE_NAME;
                            if (File.Exists(QRloc))
                            {
                                Img_QrCode.Src = "/preauthfiles/QR_Images/" + strQRCODE_NAME + "";
                            }
                            else
                            {
                                CreateQrCode(lblPolicyNo.Text, memberid, strDistrict, strMEMBERNAME);
                            }

                        }


                        //if (payerlogo.Length > 3)
                        //{
                        //    string imageloc = "~/images_hcon\\" + payerlogo;
                        //    if (File.Exists(Server.MapPath(imageloc)))
                        //    {
                        //        ImgPayer.Src = "~/images_hcon/" + payerlogo + "";
                        //    }
                        //    else
                        //    {
                        //        ImgPayer.Visible = false;
                        //    }
                    }
                    //else
                    //{

                    //    ImgPayer.Visible = false;
                    //}

                    //        }
                    //        else
                    //        {

                    //        }
                    //    }

                }
                //else
                //{
                //    invalid
                //        }

            }

        }
    }

    private void CreateQrCode(string UrnNo, string memberId, string membDistrict, string memnName)
    {
        QRCodeEncoder qrCodeEncoder = null;
        try
        {
            string SaveLocation = "";
            string SaveLocationDir = ConfigurationManager.AppSettings["QRImages"] + "\\";

            objMemberBAL = new MemberBAL();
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
            string strData = "";
            strData = UrnNo + "|" + memnName + "|" + membDistrict;
            string FileName = UrnNo + "_" + memberId + ".jpg";
            SaveLocation = SaveLocationDir + FileName;
            //String data = txtEncodeData.Text;
            Bitmap objBitmap = qrCodeEncoder.Encode(strData);
            image = (System.Drawing.Image)objBitmap;
            image.Save(SaveLocation);
            Img_QrCode.Src = "/preauthfiles/QR_Images/" + FileName + "";
            //QrCode.Image = image;
            objMemberBAL.UpadteQR_Image(memberId, FileName);
        }
        catch (Exception Ex)
        {
            throw;
        }
        finally
        {
            if (qrCodeEncoder != null) qrCodeEncoder = null;
            if (objMemberBAL != null) objMemberBAL = null;
        }
    }

    private string getPhoto(string urn)
    {
        //string sql = "select familyphotograph from txnphotograph where URN=?";  
        //string sql = "select familyphotograph from MEMB_TXNPHOTOGRAPH where URN=?";

        OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
        string ImageData = null;
        OleDbCommand cmd = new OleDbCommand("USP_memberPhotograph", conn);
        cmd.CommandType = System.Data.CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@urn", urn);
        conn.Open();
        OleDbDataReader odr = cmd.ExecuteReader();
        if (odr.Read())
        {
            ImageData = Convert.ToString(odr["familyphotograph"]);
        }
        odr.Close();
        cmd.Dispose();
        conn.Close();
        conn.Dispose();
        return ImageData;
    }
}