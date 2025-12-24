using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using bcrypto = Org.BouncyCastle.X509;
public partial class CGHS_AadhaarAuthTesting : System.Web.UI.Page
{
    PreauthDraftBAL objPreauthDraftBAL = null;
    NewEntityBAL objNewEntityBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    protected void Page_Load(object sender, EventArgs e)
    {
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
                GetAffiliatedProvider();
            }
        }
    }
    protected void BtnAadhaar_ServerClick(object sender, EventArgs e)
    {
        objPreauthDraftBAL = new PreauthDraftBAL();
        try
        {
            if (hidAadhaar.Value.Trim().Length == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Valid Aadhaar ID.');", true);
            }
            else if (DdlProvider.SelectedIndex == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select Payer.');", true);
            }
            else
            {
                string Cachkey = "AADHAAR_AUTH_INFO";
                if (Cache[Cachkey] == null)
                {
                    DataTable dtInfo = new DataTable();
                    dtInfo = objPreauthDraftBAL.GetAadhaarAuthInfo();
                    Cache.Insert(Cachkey, dtInfo, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
                }

                DataTable dt = (DataTable)Cache[Cachkey];
                if (dt.Rows.Count > 0)
                {
                    string uid = hidAadhaar.Value.Trim();
                    string rc = dt.Rows[0]["RC"].ToString();
                    string tid = dt.Rows[0]["TID"].ToString();
                    string ac = dt.Rows[0]["AC"].ToString();
                    string sa = dt.Rows[0]["SA"].ToString();
                    string ver = dt.Rows[0]["VER"].ToString();
                    string txn = dt.Rows[0]["TXN"].ToString().ToUpper().Equals("CURRENT DATE") ? DateTime.Now.ToString("yyyyMMddHHmmssfff") : dt.Rows[0]["TXN"].ToString();
                    string lk = dt.Rows[0]["LK"].ToString();
                    //string pip = "10.249.34.250";

                    string pi = "n";
                    string pa = "n";
                    string pfa = "n";
                    string bio = "y";
                    string bt = "FMR";
                    string pin = "n";
                    string otp = "n";

                    string udc = hidUDC.Value;
                    string rdsId = hidrdsIdAVDM.Value;
                    string rdsVer = hidrdsVerAVDM.Value;
                    string dpId = hiddpAVDM.Value;
                    string dc = hiddcAVDM.Value;
                    string mi = hidmiAVDM.Value;
                    string mc = hidmcAVDM.Value;

                    string ci = hidCI.Value;
                    string SessionKey = hidSessionKey.Value;
                    string Hmac = hidHMAC.Value;
                    string dType = hidDtype.Value == "0" ? "X" : "P";
                    string pid = hidPIDdata.Value;

                    StringBuilder strXml = new StringBuilder();
                    strXml.AppendFormat("<Auth uid=\"{0}\" rc=\"{1}\" tid=\"{2}\" ac=\"{3}\" sa=\"{4}\" ver=\"{5}\" txn=\"{6}\" lk=\"{7}\" >", uid, rc, tid, ac, sa, ver, txn, lk);
                    strXml.AppendFormat("<Uses pi=\"{0}\" pa=\"{1}\" pfa=\"{2}\" bio=\"{3}\" bt=\"{4}\" pin=\"{5}\" otp=\"{6}\"/>", pi, pa, pfa, bio, bt, pin, otp);
                    strXml.AppendFormat("<Meta rdsId=\"{0}\" rdsVer=\"{1}\" dpId=\"{2}\" dc=\"{3}\" mi=\"{4}\" mc=\"{5}\" />", rdsId, rdsVer, dpId, dc, mi, mc);
                    strXml.AppendFormat("<Skey ci=\"{0}\">", ci);
                    strXml.Append(SessionKey);
                    strXml.Append("</Skey>");
                    strXml.AppendFormat("<Hmac>{0}</Hmac>", Hmac);
                    strXml.AppendFormat(" <Data type=\"" + dType + "\">{0}</Data>", pid);
                    strXml.Append("</Auth>");

                    XmlDocument doc = new XmlDocument();
                    doc.LoadXml(strXml.ToString());

                    string certificatePath = Server.MapPath("~/SSL_CTR_FILE") + "/" + dt.Rows[0]["SSL_CERTIFICATE_NAME"].ToString();
                    X509Certificate2 cert = new X509Certificate2(File.ReadAllBytes(certificatePath), dt.Rows[0]["SSL_CERTIFICATE_PASSWORD"].ToString());
                    SignedXmlWithCertification(doc, cert);

                    string SignedXML = doc.InnerXml.ToString();
                    txtAadhaarData.InnerText = HttpUtility.HtmlEncode(SignedXML);

                    string AuthURL = dt.Rows[0]["AUTH_URL"].ToString();
                    //AuthURL += ac + "/";
                    //AuthURL += "0/";
                    //AuthURL += "0/";
                    //AuthURL += lk;

                    bool isCallSuccess = false;
                    string res = "";
                    res = CallAuthService(AuthURL, SignedXML, ref isCallSuccess);
                    if (!isCallSuccess)
                    {
                        return;
                    }
                    else
                    {
                        //Response.Write(HttpUtility.HtmlEncode(res));

                        txtAadhaarResponse_Xml.InnerText = HttpUtility.HtmlEncode(res);

                        XmlReader xReader = XmlReader.Create(new StringReader(res));
                        while (xReader.Read())
                        {
                            if (xReader.Name == "AuthRes")
                            {
                                string Value = xReader.GetAttribute("ret");
                                hidAadhaarResponse_Status.Value = Value;
                                hidAadhaarResponse_ErrorCode.Value = xReader.GetAttribute("err");

                                string AuthCachkey = "AADHAAR_AUTH_ERROR_CODES";
                                if (Cache[AuthCachkey] == null)
                                {
                                    DataTable dtError = new DataTable();
                                    dtError = objPreauthDraftBAL.GetAadhaarAuthErrorCodes();
                                    Cache.Insert(AuthCachkey, dtError, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
                                }

                                DataTable dtErr = (DataTable)Cache[AuthCachkey];
                                DataView dv = new DataView(dtErr);
                                dv.RowFilter = " AADHAAR_AUTH_ERROR_CODE = '" + hidAadhaarResponse_ErrorCode.Value + "'";
                                string errorDesc = string.Empty;
                                if (dv.Count > 0)
                                {
                                    DataTable dtDesc = dv.ToTable();
                                    errorDesc = dtDesc.Rows.Count > 0 ? dtDesc.Rows[0]["AADHAAR_AUTH_ERROR_DESCRIPTION"].ToString() : string.Empty;
                                }

                                if (Value.ToUpper().Equals("N"))
                                {
                                    string error = xReader.GetAttribute("err");
                                    error += ":" + errorDesc;
                                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Authentication failed Error : " + error + "');", true);
                                }
                                else if (Value.ToUpper().Equals("Y"))
                                {
                                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Authentication Success');", true);
                                }

                                //save 
                                HttpRequest currentRequest = HttpContext.Current.Request;
                                string IPADDRESS = currentRequest.ServerVariables["HTTP_X_FORWARDED_FOR"];
                                if (IPADDRESS == null || IPADDRESS.ToLower() == "unknown")
                                    IPADDRESS = currentRequest.ServerVariables["REMOTE_ADDR"];
                                string FLAG = "Y";
                                string REMARKS = string.Empty;
                                string SERIALNO = hidSerialNumber.Value;
                                string RESPONSE_ERRORCODE = hidAadhaarResponse_ErrorCode.Value;
                                string RESPONSE_STATUS = hidAadhaarResponse_Status.Value;
                                string RESPONSE_XML = HttpUtility.HtmlDecode(txtAadhaarResponse_Xml.InnerText);
                                string HOSPCODE = Convert.ToString(Session["entitycode"]);
                                string USERID = Convert.ToString(Session["userid"]);
                                string ENTITYCODE = DdlProvider.SelectedItem.Value;
                                objPreauthDraftBAL.SaveAadhaarAuthDeviceTesting(HOSPCODE, USERID, FLAG, REMARKS, IPADDRESS, SERIALNO, RESPONSE_ERRORCODE, RESPONSE_STATUS, RESPONSE_XML, ENTITYCODE, uid);

                                break;
                            }
                        }
                    }
                }
                else
                {
                    lblMsg.Text = "Aadhaar setting not found. Please check with IT Team";
                }
            }
        }
        catch (Exception ex)
        {
            lblMsg.Text = ex.ToString();
        }
    }


    private string CallAuthService(string url, string xml, ref bool isCallSuccess)
    {
        isCallSuccess = false;
        try
        {
            WebClient WC = new WebClient();
            WC.Headers["Content-type"] = "text/xml";
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback
           (
              delegate { return true; }
           );
            byte[] resbytes = WC.UploadData(url, "POST", Encoding.Default.GetBytes(xml));
            isCallSuccess = true;
            return Encoding.Default.GetString(resbytes);
        }
        catch (Exception ex)
        {
            lblMsg.Text = ex.ToString();
            isCallSuccess = false;
            return null;
        }
    }

    private static void SignedXmlWithCertification(XmlDocument doc,X509Certificate2 cert)
    {
        try
        {
            SignedXml singedXml = new SignedXml(doc);
            singedXml.SigningKey = cert.PrivateKey;

            Reference reference = new Reference();
            reference.Uri = "";

            reference.AddTransform(new XmlDsigEnvelopedSignatureTransform());
            singedXml.AddReference(reference);

            KeyInfo keyinfo = new KeyInfo();
            keyinfo.AddClause(new KeyInfoX509Data(cert));

            singedXml.KeyInfo = keyinfo;
            singedXml.ComputeSignature();

            XmlElement xmlSign = singedXml.GetXml();
            doc.DocumentElement.AppendChild(doc.ImportNode(xmlSign, true));
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }


    private void GetAffiliatedProvider()
    {
        DataTable getAffTPAdT = null;
        objNewEntityBAL = new NewEntityBAL();
        try
        {
            string entitycode = Session["entitycode"].ToString();
            string keyEntityCodeCahe = entitycode + "_AFF";

            if (Cache[keyEntityCodeCahe] == null)
            {
                getAffTPAdT = objNewEntityBAL.getaffTPA(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffTPAdT, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
            }
            getAffTPAdT = new DataTable();
            getAffTPAdT = (DataTable)Cache[keyEntityCodeCahe];
            DdlProvider.DataSource = getAffTPAdT;
            DdlProvider.DataTextField = Convert.ToString(getAffTPAdT.Columns[1]);
            DdlProvider.DataValueField = Convert.ToString(getAffTPAdT.Columns[0]);
            DdlProvider.DataBind();
            DdlProvider.Items.Insert(0, "Select TPA");
            DdlProvider.Items[0].Value = "0";
            DdlProvider.SelectedIndex = 0;

            if (DdlProvider.Items.Count < 3)
            {
                DdlProvider.ClearSelection();
                DdlProvider.Enabled = false;
                DdlProvider.SelectedIndex = 1;
            }
        }
        finally
        {
            if (getAffTPAdT != null) getAffTPAdT.Dispose();
            objNewEntityBAL = null;
        }
    }
}
