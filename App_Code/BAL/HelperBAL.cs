using System;
using System.Data;
using System.Collections;
using System.Web.UI.WebControls;
using System.Web;
using System.Net.Mail;
using System.Net;
using Encrypt;
using System.Net.Mime;
using System.Text;
using System.Configuration;
using System.Text.RegularExpressions;
using System.Globalization;

public class HelperBAL
{
    #region PRIVATE FIELDS
    SMSEmailFooterMsgBAL ObjSmsEmailBAl = new SMSEmailFooterMsgBAL();
    HelperDAL objHelperDAL = new HelperDAL();
    public static string bsiStrDate = "01/12/2018";
    public static double bsiPolicySum = 100000;
    #endregion

    #region CONSTRUCTOR
    public HelperBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public bool CheckBlackList(string inputstr)
    {
        string[] blacklist = new string[] { "'", "--", ";", "<", "/>", "/*", "*/","__" };
        bool retval = false;
        for (int i = 0; i < blacklist.Length; i++)
        {
            if (inputstr.Contains(blacklist[i].ToString()))
            {
                retval = true;
                break;
            }
        }
        return retval;
    }
    public void InsertEmailAuditTrail(string entitycode, string userid, string hospCode, string emailmessage, string refno, string tpa_status, string tran_Type, string enableStatus)
    {
        HelperDAL ObjHelperDAL = new HelperDAL();
        int hospCode_length = hospCode.Length;
        string response = string.Empty;
        string stauts = "unsend";
        try
        {
            ObjHelperDAL.InsertEmailAuditTrail(entitycode, refno, hospCode, emailmessage, stauts, userid, tpa_status, tran_Type, response, enableStatus);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    public DataTable getMailMIS(string entitycode, string provider, string zone, string calender1, string calender2)
    {
        HelperDAL ObjHelperDAL = new HelperDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjHelperDAL.getMailMIS(entitycode, provider, zone, calender1, calender2);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    public void EmailGenerator(string to, string cc, string subject, string message)
    {
        string SMTPAdd = ConfigurationManager.AppSettings["SMTP"];
        int SMTPPort = Convert.ToInt16(ConfigurationManager.AppSettings["SMTPPort"]);
        
        string fromID = ConfigurationManager.AppSettings["fromMailID"];
        string CredentialReq = ConfigurationManager.AppSettings["Credential-req"];
        
        string loginID = ConfigurationManager.AppSettings["Credential-ID"]; 
        string loginPwd = ConfigurationManager.AppSettings["Credential-PWD"];
        string enableSSL = ConfigurationManager.AppSettings["SSL"];
        
        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        string cacheKey = "EntitySMSMsg_" + entitycode;
        if (HttpRuntime.Cache[cacheKey] == null)
        {
            ObjSmsEmailBAl.CreateEntitySMSMessageCache(entitycode);
        }
        DataTable dt = (DataTable)HttpRuntime.Cache[cacheKey];
        if (Convert.ToString(dt.Rows[0].ItemArray.GetValue(1)).Length > 2)
        {
            int index = message.IndexOf("\nPOWERED BY ");
            if (index > 0)
            {
                string hspower = message.Substring(index);
                message = message.Substring(0, index) + "\n" + Convert.ToString(dt.Rows[0].ItemArray.GetValue(1)) + hspower;
            }
        }

        MailMessage mail = new MailMessage();
        mail.From = new MailAddress(fromID);
        mail.To.Add(to);
        if (cc.Length > 3)
        {
            mail.CC.Add(cc);
        }
        mail.Subject = subject;
        mail.Body = message;

        SmtpClient smtp = new SmtpClient(SMTPAdd, SMTPPort);
        if (CredentialReq.ToUpper() == "YES")
        {
            smtp.Credentials = new NetworkCredential(loginID, loginPwd);
        }
        if (enableSSL.ToUpper() == "YES")
        {
            smtp.EnableSsl = true;
        }
        try
        {
            smtp.Send(mail);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void EmailAttachGenerator(string to, string cc, string subject, string message, string[] file)
    {
        int filesLen = 0;
        string SMTPAdd = ConfigurationManager.AppSettings["SMTP"];
        int SMTPPort = Convert.ToInt16(ConfigurationManager.AppSettings["SMTPPort"]);
        string fromID = ConfigurationManager.AppSettings["fromMailID"];
        string CredentialReq = ConfigurationManager.AppSettings["Credential-req"];
        string loginID = ConfigurationManager.AppSettings["Credential-ID"];
        string loginPwd = ConfigurationManager.AppSettings["Credential-PWD"];
        string enableSSL = ConfigurationManager.AppSettings["SSL"];
        
        MailMessage mail = new MailMessage();
        mail.From = new MailAddress(fromID);
        mail.To.Add(to);
        if (cc.Length > 3)
        {
            mail.CC.Add(cc);
        }
        mail.Subject = subject;
        mail.Body = message;

        Attachment data = null;
        ContentDisposition disposition = null;
        if (file != null)
        {
            filesLen = file.Length;
        }
        for (int i = 0; i < filesLen; i++)
        {
            data = new Attachment(file[i], MediaTypeNames.Application.Octet);
            disposition = data.ContentDisposition;
            disposition.CreationDate = System.IO.File.GetCreationTime(file[i]);
            disposition.ModificationDate = System.IO.File.GetLastWriteTime(file[i]);
            disposition.ReadDate = System.IO.File.GetLastAccessTime(file[i]);
            mail.Attachments.Add(data);
        }

        SmtpClient smtp = new SmtpClient(SMTPAdd, SMTPPort);
        if (CredentialReq.ToUpper() == "YES")
        {
            smtp.Credentials = new NetworkCredential(loginID, loginPwd);
        }
        if (enableSSL.ToUpper() == "YES")
        {
            smtp.EnableSsl = true;
        }

        try
        {
            smtp.Send(mail);
            if (filesLen >0)
            {
                data.Dispose();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public ListItem[] GetCity()
    {
        /*ListItem[] City = new ListItem[645];
        City[0] = new ListItem("Select Your City ");
        City[1] = new ListItem("Abohar");
        City[2] = new ListItem("Abu Road");
        City[3] = new ListItem("Adilabad");
        City[4] = new ListItem("Ariyalur");
        City[5] = new ListItem("Agartala");
        City[6] = new ListItem("Ahmedabad");
        City[7] = new ListItem("Ahmedabad");
        City[8] = new ListItem("Ahmednagar");
        City[9] = new ListItem("Aizwal");
        City[10] = new ListItem("Ajmer");
        City[11] = new ListItem("Ajjampura");
        City[12] = new ListItem("Akola");
        City[13] = new ListItem("Aligarh");
        City[14] = new ListItem("Allahabad");
        City[15] = new ListItem("Alala");
        City[16] = new ListItem("Alwar");
        City[17] = new ListItem("Ambala");
        City[18] = new ListItem("Amber");
        City[19] = new ListItem("Amravati");
        City[20] = new ListItem("Amreli");
        City[21] = new ListItem("Amritsar");
        City[22] = new ListItem("Anakapalle");
        City[23] = new ListItem("Anand");
        City[24] = new ListItem("Anantapur");
        City[25] = new ListItem("Anklesvar");
        City[26] = new ListItem("Anuppur");
        City[27] = new ListItem("Araria");
        City[28] = new ListItem("Arcot");
        City[29] = new ListItem("Arrah");
        City[30] = new ListItem("Aruppukkottai");
        City[31] = new ListItem("Asansol");
        City[32] = new ListItem("Ashok Nagar");
        City[33] = new ListItem("Aurangabad");
        City[34] = new ListItem("Auroville");
        City[35] = new ListItem("Ayodhya");
        City[36] = new ListItem("Azamgarh");
        City[37] = new ListItem("Baharampur");
        City[38] = new ListItem("Bahraich");
        City[39] = new ListItem("Balaghat");
        City[40] = new ListItem("Balasore");
        City[41] = new ListItem("Ballia");
        City[42] = new ListItem("Balrampur");
        City[43] = new ListItem("Banda");
        City[44] = new ListItem("Banga");
        City[45] = new ListItem("Bangalore");
        City[46] = new ListItem("Banganapalle");
        City[47] = new ListItem("Banswara");
        City[48] = new ListItem("Banur");
        City[49] = new ListItem("Bardhaman");
        City[50] = new ListItem("Bareilly");
        City[51] = new ListItem("Baripada");
        City[52] = new ListItem("Barmer");
        City[53] = new ListItem("Barrackpur");
        City[54] = new ListItem("Barwani");
        City[55] = new ListItem("Banswara");
        City[56] = new ListItem("Beawar");
        City[57] = new ListItem("Belgaum");
        City[58] = new ListItem("Bellary");
        City[59] = new ListItem("Betul");
        City[60] = new ListItem("Bhagalpur");
        City[61] = new ListItem("Bhandara");
        City[62] = new ListItem("Bharatpur");
        City[63] = new ListItem("Bharuch");
        City[64] = new ListItem("Bhavnagar");
        City[65] = new ListItem("Bhilai Nagar");
        City[66] = new ListItem("Bhind");
        City[67] = new ListItem("Bhiwandi");
        City[68] = new ListItem("Bhopal");
        City[69] = new ListItem("Bhubaneshwar");
        City[70] = new ListItem("Bhuj");
        City[71] = new ListItem("Bidar");
        City[72] = new ListItem("Bihar Sharif");
        City[73] = new ListItem("Bijapur");
        City[74] = new ListItem("Bijnaur");
        City[75] = new ListItem("Bikaner");
        City[76] = new ListItem("Bilaspur");
        City[77] = new ListItem("Bilaspur");
        City[78] = new ListItem("Bilgha");
        City[79] = new ListItem("Bodh Gaya");
        City[80] = new ListItem("Bokaro Steel City");
        City[81] = new ListItem("Buldana");
        City[82] = new ListItem("Burhanpur");
        City[83] = new ListItem("Buxar");
        City[84] = new ListItem("Bulandshahr ");
        City[85] = new ListItem("Barh");
        City[86] = new ListItem("Calicut");
        City[87] = new ListItem("Cambay");
        City[88] = new ListItem("Chamoli Gopeshwar");
        City[89] = new ListItem("Champawat");
        City[90] = new ListItem("Chamrajnagar");
        City[91] = new ListItem("Chandannagar");
        City[92] = new ListItem("Chandigarh");
        City[93] = new ListItem("Chapra");
        City[94] = new ListItem("Charkhari");
        City[95] = new ListItem("Chandrapur");
        City[96] = new ListItem("Chengalpattu");
        City[97] = new ListItem("Chennai");
        City[98] = new ListItem("Chhatarpur");
        City[99] = new ListItem("Chhindwara");
        City[100] = new ListItem("Chikmagalur");
        City[101] = new ListItem("Chiplun");
        City[102] = new ListItem("Chitradurga");
        City[103] = new ListItem("Chitrakoot Dham Karwi");
        City[104] = new ListItem("Chittoor");
        City[105] = new ListItem("Coimbatore");
        City[106] = new ListItem("Contai");
        City[107] = new ListItem("Coonoor");
        City[108] = new ListItem("Cuddalore");
        City[109] = new ListItem("Cuddapah");
        City[110] = new ListItem("Cuttack");
        City[111] = new ListItem("Dabra");
        City[112] = new ListItem("Dadra");
        City[113] = new ListItem("Dahod");
        City[114] = new ListItem("Dakshineswar");
        City[115] = new ListItem("Daltonganj");
        City[116] = new ListItem("Daman");
        City[117] = new ListItem("Damoh");
        City[118] = new ListItem("Darbhanga");
        City[119] = new ListItem("Darjeeling");
        City[120] = new ListItem("Datia");
        City[121] = new ListItem("Davanagere");
        City[122] = new ListItem("Dehgam");
        City[123] = new ListItem("Dehradun");
        City[124] = new ListItem("Deoghar");
        City[125] = new ListItem("Dewas");
        City[126] = new ListItem("Delhi");
        City[127] = new ListItem("Dhar");
        City[128] = new ListItem("Dharampur");
        City[129] = new ListItem("Dharamsala");
        City[130] = new ListItem("Dharwad");
        City[131] = new ListItem("Dholka");
        City[132] = new ListItem("Dhule");
        City[133] = new ListItem("Dhulian");
        City[134] = new ListItem("Dispur");
        City[135] = new ListItem("Dindigul");
        City[136] = new ListItem("Diu");
        City[137] = new ListItem("Dombivli");
        City[138] = new ListItem("Dumdum");
        City[139] = new ListItem("Durg");
        City[140] = new ListItem("Durgapur");
        City[141] = new ListItem("Dwarka");
        City[142] = new ListItem("Ernakulam");
        City[143] = new ListItem("Erode");
        City[144] = new ListItem("Etah");
        City[145] = new ListItem("Etawah");
        City[146] = new ListItem("Faizabad");
        City[147] = new ListItem("Faridabad");
        City[148] = new ListItem("Faridkot");
        City[149] = new ListItem("Farrukhabad");
        City[150] = new ListItem("Fatehgarh");
        City[151] = new ListItem("Fatehpur Sikri");
        City[152] = new ListItem("Ferozepur");
        City[153] = new ListItem("Firozabad  ");
        City[154] = new ListItem("Greater Noida");
        City[155] = new ListItem("Gwalior");
        City[156] = new ListItem("Gadchiroli");
        City[157] = new ListItem("Gandhinagar");
        City[158] = new ListItem("Gangtok");
        City[159] = new ListItem("Ganjam");
        City[160] = new ListItem("Garcha");
        City[161] = new ListItem("Gaya");
        City[162] = new ListItem("Ghaziabad");
        City[163] = new ListItem("Ghazipur");
        City[164] = new ListItem("Goa Velha");
        City[165] = new ListItem("Godhra");
        City[166] = new ListItem("Gondiya");
        City[167] = new ListItem("Gorakhpur");
        City[168] = new ListItem("Gulbarga");
        City[169] = new ListItem("Gumla");
        City[170] = new ListItem("Guna");
        City[171] = new ListItem("Gundlupet");
        City[172] = new ListItem("Guntur");
        City[173] = new ListItem("Gurgaon");
        City[174] = new ListItem("Guwahati");
        City[175] = new ListItem("Gudarlur");
        City[176] = new ListItem("Hoshiarpur");
        City[177] = new ListItem("Haldia");
        City[178] = new ListItem("Haldwani");
        City[179] = new ListItem("Hamirpur");
        City[180] = new ListItem("Hamirpur");
        City[181] = new ListItem("Hanumangarh");
        City[182] = new ListItem("Howrah");
        City[183] = new ListItem("Harda");
        City[184] = new ListItem("Harsawa");
        City[185] = new ListItem("Haridwar");
        City[186] = new ListItem("Hubli");
        City[187] = new ListItem("Hassan");
        City[188] = new ListItem("Hastinapur");
        City[189] = new ListItem("Hathras");
        City[190] = new ListItem("Himatnagar");
        City[191] = new ListItem("Hisar");
        City[192] = new ListItem("Hansi");
        City[193] = new ListItem("Hyderabad");
        City[194] = new ListItem("Indore");
        City[195] = new ListItem("Irinjalakuda");
        City[196] = new ListItem("Jabalpur");
        City[197] = new ListItem("Jaipur");
        City[198] = new ListItem("Jais");
        City[199] = new ListItem("Jaisalmer");
        City[200] = new ListItem("Jalandhar");
        City[201] = new ListItem("Jalgaon");
        City[202] = new ListItem("Jagraon");
        City[203] = new ListItem("Jammu");
        City[204] = new ListItem("Jamnagar");
        City[205] = new ListItem("Jamshedpur");
        City[206] = new ListItem("Jaunpur");
        City[207] = new ListItem("Jhabua");
        City[208] = new ListItem("Jhalawar");
        City[209] = new ListItem("Jhansi");
        City[210] = new ListItem("Jhunjhunu");
        City[211] = new ListItem("Jodhpur");
        City[212] = new ListItem("Jorhat");
        City[213] = new ListItem("Junagadh");
        City[214] = new ListItem("Kakinada");
        City[215] = new ListItem("Kalimpong");
        City[216] = new ListItem("Kalwa");
        City[217] = new ListItem("Kalyan-Dombivali");
        City[218] = new ListItem("Kalyani");
        City[219] = new ListItem("Kanauj");
        City[220] = new ListItem("Kancheepuram");
        City[221] = new ListItem("Kandla");
        City[222] = new ListItem("Kangazha");
        City[223] = new ListItem("Kannur");
        City[224] = new ListItem("Kanpur");
        City[225] = new ListItem("Kanyakumari");
        City[226] = new ListItem("Karaikal");
        City[227] = new ListItem("Karaikudi");
        City[228] = new ListItem("Karimnagar");
        City[229] = new ListItem("Karjat");
        City[230] = new ListItem("Karnal");
        City[231] = new ListItem("Karur");
        City[232] = new ListItem("Karwar");
        City[233] = new ListItem("Kavaratti");
        City[234] = new ListItem("Khammam");
        City[235] = new ListItem("Khandwa");
        City[236] = new ListItem("Kharagpur");
        City[237] = new ListItem("Khargone");
        City[238] = new ListItem("Kheda");
        City[239] = new ListItem("Khilchipur");
        City[240] = new ListItem("Khuldabad");
        City[241] = new ListItem("Kirandul");
        City[242] = new ListItem("Kochi");
        City[243] = new ListItem("Kohima");
        City[244] = new ListItem("Kolhapur");
        City[245] = new ListItem("Kolar");
        City[246] = new ListItem("Kolhapur");
        City[247] = new ListItem("Kolkata");
        City[248] = new ListItem("Kollam");
        City[249] = new ListItem("Konark");
        City[250] = new ListItem("Korba");
        City[251] = new ListItem("Kota");
        City[252] = new ListItem("Kotdwara");
        City[253] = new ListItem("Kothagudem");
        City[254] = new ListItem("Kottarakara");
        City[255] = new ListItem("Kottayam");
        City[256] = new ListItem("Kovilpatti");
        City[257] = new ListItem("Koyampattur");
        City[258] = new ListItem("Kozhencherry");
        City[259] = new ListItem("Kozhikode");
        City[260] = new ListItem("Kulpahar");
        City[261] = new ListItem("Kumbakonam");
        City[262] = new ListItem("Kumbhraj");
        City[263] = new ListItem("Kurnool");
        City[264] = new ListItem("Kushinagar");
        City[265] = new ListItem("Karamsad");
        City[266] = new ListItem("Lalitpur");
        City[267] = new ListItem("Leh");
        City[268] = new ListItem("Lucknow");
        City[269] = new ListItem("Ludhiana");
        City[270] = new ListItem("Madanapalle");
        City[271] = new ListItem("Madgaon");
        City[272] = new ListItem("Madikeri");
        City[273] = new ListItem("Madurai");
        City[274] = new ListItem("Mahabaleswar");
        City[275] = new ListItem("Mahe");
        City[276] = new ListItem("Mahoba");
        City[277] = new ListItem("Mahwa");
        City[278] = new ListItem("Majri");
        City[279] = new ListItem("Mandla");
        City[280] = new ListItem("Mandsaur");
        City[281] = new ListItem("Mangalagiri");
        City[282] = new ListItem("Mangalore");
        City[283] = new ListItem("Mapusa");
        City[284] = new ListItem("Marmagao");
        City[285] = new ListItem("Mathura");
        City[286] = new ListItem("Machilipatnam");
        City[287] = new ListItem("Meerut");
        City[288] = new ListItem("Mirzapur");
        City[289] = new ListItem("Mohali");
        City[290] = new ListItem("Moradabad");
        City[291] = new ListItem("Motihari");
        City[292] = new ListItem("Mount Abu");
        City[293] = new ListItem("Mullanpur");
        City[294] = new ListItem("Mumbai");
        City[295] = new ListItem("Mussoorie ");
        City[296] = new ListItem("Murwara");
        City[297] = new ListItem("Murshidabad");
        City[298] = new ListItem("Muzaffarnagar");
        City[299] = new ListItem("Muzaffarpur");
        City[300] = new ListItem("Mysore");
        City[301] = new ListItem("Mokama");
        City[302] = new ListItem("Nadiad");
        City[303] = new ListItem("Nagapattinam");
        City[304] = new ListItem("Nagarkurnool");
        City[305] = new ListItem("Nagercoil");
        City[306] = new ListItem("Nagina");
        City[307] = new ListItem("Nagpur");
        City[308] = new ListItem("Nainital");
        City[309] = new ListItem("Nalgonda");
        City[310] = new ListItem("Nanded");
        City[311] = new ListItem("Nandyal");
        City[312] = new ListItem("Nandurbar");
        City[313] = new ListItem("Narasaraopet");
        City[314] = new ListItem("Narsimhapur");
        City[315] = new ListItem("Narsinghgarh");
        City[316] = new ListItem("Nashik");
        City[317] = new ListItem("Navi Mumbai");
        City[318] = new ListItem("Navsari");
        City[319] = new ListItem("Nawalgarh");
        City[320] = new ListItem("Neemuch");
        City[321] = new ListItem("Nellore");
        City[322] = new ListItem("New Guntur");
        City[323] = new ListItem("Nizamabad");
        City[324] = new ListItem("NOIDA");
        City[325] = new ListItem("Nanital");
        City[326] = new ListItem("Nurmaha");
        City[327] = new ListItem("Ootacamund");
        City[328] = new ListItem("Ongole");
        City[329] = new ListItem("Orai");
        City[330] = new ListItem("Osmanabad");
        City[331] = new ListItem("Palanpur");
        City[332] = new ListItem("Panaji");
        City[333] = new ListItem("Panchkula");
        City[334] = new ListItem("Pandharpur");
        City[335] = new ListItem("Panipat");
        City[336] = new ListItem("Panna");
        City[337] = new ListItem("Pasla");
        City[338] = new ListItem("Patan");
        City[339] = new ListItem("Pathankot");
        City[340] = new ListItem("Patiala");
        City[341] = new ListItem("Patna");
        City[342] = new ListItem("Pimpri");
        City[343] = new ListItem("Ponda");
        City[344] = new ListItem("Pondicherry");
        City[345] = new ListItem("Porbandar");
        City[346] = new ListItem("Port Blair");
        City[347] = new ListItem("Pune");
        City[348] = new ListItem("Puri");
        City[349] = new ListItem("Pushkar");
        City[350] = new ListItem("Palgha");
        City[351] = new ListItem("Punalur");
        City[352] = new ListItem("Quilon");
        City[353] = new ListItem("Raichur");
        City[354] = new ListItem("Raigarh");
        City[355] = new ListItem("Raisen");
        City[356] = new ListItem("Raipur");
        City[357] = new ListItem("Rajgarh");
        City[358] = new ListItem("Rajnandgaon");
        City[359] = new ListItem("Ramanathapuram");
        City[360] = new ListItem("Rameshwaram");
        City[361] = new ListItem("Rampur");
        City[362] = new ListItem("Ratangarh");
        City[363] = new ListItem("Ratlam");
        City[364] = new ListItem("Ratnagiri");
        City[365] = new ListItem("Raurkela");
        City[366] = new ListItem("Rae Bareli");
        City[367] = new ListItem("Sagars");
        City[368] = new ListItem("Salem");
        City[369] = new ListItem("Samastipur");
        City[370] = new ListItem("Sanawad");
        City[371] = new ListItem("Sangli");
        City[372] = new ListItem("Sathyamangalam");
        City[373] = new ListItem("Satara");
        City[374] = new ListItem("Satna");
        City[375] = new ListItem("Saharanpur");
        City[376] = new ListItem("Sehore");
        City[377] = new ListItem("Seoni");
        City[378] = new ListItem("Shajapur");
        City[379] = new ListItem("Shegaon");
        City[380] = new ListItem("Sheopur");
        City[381] = new ListItem("Shillong");
        City[382] = new ListItem("Shivpuri");
        City[383] = new ListItem("Shivani");
        City[384] = new ListItem("Sholapur");
        City[385] = new ListItem("Siddipet");
        City[386] = new ListItem("Sikar");
        City[387] = new ListItem("Silchar");
        City[388] = new ListItem("Silvassa");
        City[389] = new ListItem("Sindhanur");
        City[390] = new ListItem("Shimla");
        City[391] = new ListItem("Shimoga");
        City[392] = new ListItem("Shirala");
        City[393] = new ListItem("Siliguri");
        City[394] = new ListItem("Singrauli");
        City[395] = new ListItem("Sirohi");
        City[396] = new ListItem("Sironj");
        City[397] = new ListItem("Sitamarhi");
        City[398] = new ListItem("Sitapur");
        City[399] = new ListItem("Siwan");
        City[400] = new ListItem("Sonipat");
        City[401] = new ListItem("Sriganganagar");
        City[402] = new ListItem("Srikakulam");
        City[403] = new ListItem("Srinagar");
        City[404] = new ListItem("Surat");
        City[405] = new ListItem("Surendranagar");
        City[406] = new ListItem("Tamluk");
        City[407] = new ListItem("Tenali");
        City[408] = new ListItem("Thane");
        City[409] = new ListItem("Thanjavur");
        City[410] = new ListItem("Thathawata");
        City[411] = new ListItem("Thiruvallur");
        City[412] = new ListItem("Thrikkannamangal");
        City[413] = new ListItem("Thrissur");
        City[414] = new ListItem("Thoothukudi");
        City[415] = new ListItem("Tirupattur");
        City[416] = new ListItem("Tiruchirappalli");
        City[417] = new ListItem("Tirunelveli");
        City[418] = new ListItem("Tirupathi");
        City[419] = new ListItem("Tirupur");
        City[420] = new ListItem("Tikamgarh");
        City[421] = new ListItem("Thiruvananthapuram");
        City[422] = new ListItem("Udaipur Rajasthan");
        City[423] = new ListItem("Udaipur in Tripura");
        City[424] = new ListItem("Udhampur");
        City[425] = new ListItem("Udupi");
        City[426] = new ListItem("Udhagamandalam");
        City[427] = new ListItem("Ujjain");
        City[428] = new ListItem("Ulhasnagar");
        City[429] = new ListItem("Unnao");
        City[430] = new ListItem("Vadodara");
        City[431] = new ListItem("Vallabh Vidhyanagar");
        City[432] = new ListItem("Valsad");
        City[433] = new ListItem("Vandavasi");
        City[434] = new ListItem("Vapi");
        City[435] = new ListItem("Varanasi");
        City[436] = new ListItem("Vasai");
        City[437] = new ListItem("Vasco da Gama");
        City[438] = new ListItem("Vellore");
        City[439] = new ListItem("Vidisha");
        City[440] = new ListItem("Vijayawada");
        City[441] = new ListItem("Viluppuram");
        City[442] = new ListItem("Virar");
        City[443] = new ListItem("Visakhapatnam");
        City[444] = new ListItem("Vizianagaram");
        City[445] = new ListItem("Virudhachalam");
        City[446] = new ListItem("Vyara");
        City[447] = new ListItem("Warangal");
        City[448] = new ListItem("Wardha");
        City[449] = new ListItem("Wani");
        City[450] = new ListItem("Yavatmal");
        City[451] = new ListItem("Yanam");
        City[452] = new ListItem("Yamuna Nagar");
        City[453] = new ListItem("Hosur");

        City[454] = new ListItem("Afzalpur");
        City[455] = new ListItem("Aland");
        City[456] = new ListItem("Alur");
        City[457] = new ListItem("Anekal");
        City[458] = new ListItem("Ankola");
        City[459] = new ListItem("Arkalgud");
        City[460] = new ListItem("Arsikere");
        City[461] = new ListItem("Athni");
        City[462] = new ListItem("Aurad");
        City[463] = new ListItem("Badami");
        City[464] = new ListItem("Bagalkot");
        City[465] = new ListItem("Bagepalli");
        City[466] = new ListItem("Bailahongal");
        City[467] = new ListItem("Bangarapet");
        City[468] = new ListItem("Bantwal");
        City[469] = new ListItem("Basavakalyan");
        City[470] = new ListItem("Basavana Bagevadi");
        City[471] = new ListItem("Beltangadi");
        City[472] = new ListItem("Belur");
        City[473] = new ListItem("Bhadravati");
        City[474] = new ListItem("Bhalki");
        City[475] = new ListItem("Bhatkal");
        City[476] = new ListItem("Bidadi");
        City[477] = new ListItem("Brahmavar");
        City[478] = new ListItem("Bilgi");
        City[479] = new ListItem("Byadgi");
        City[480] = new ListItem("Challakere");
        City[481] = new ListItem("Chamrajnagar");
        City[482] = new ListItem("Channagiri");
        City[483] = new ListItem("Channapatna");
        City[484] = new ListItem("Channarayapattana");
        City[485] = new ListItem("Chik Ballapur");
        City[486] = new ListItem("Chiknayakanhalli");
        City[487] = new ListItem("Chikodi");
        City[488] = new ListItem("Chincholi");
        City[489] = new ListItem("Chintamani");
        City[490] = new ListItem("Chitapur");
        City[491] = new ListItem("Dandeli");
        City[492] = new ListItem("Deralakatte");
        City[493] = new ListItem("Devadurga");
        City[494] = new ListItem("Devanhalli");
        City[495] = new ListItem("Dod Ballapur");
        City[496] = new ListItem("Gangawati");
        City[497] = new ListItem("Gadag");
        City[498] = new ListItem("Gunlupet");
        City[499] = new ListItem("Ghataprabha");
        City[500] = new ListItem("Gauribidanur");
        City[501] = new ListItem("Gokak");
        City[502] = new ListItem("Gubbi");
        City[503] = new ListItem("Gudibanda");
        City[504] = new ListItem("Gundlupet");
        City[505] = new ListItem("H.D Kote");
        City[506] = new ListItem("Haliyal");
        City[507] = new ListItem("Hangal");
        City[508] = new ListItem("Harihar");
        City[509] = new ListItem("Harpanahalli");
        City[510] = new ListItem("Haveri");
        City[511] = new ListItem("Heggadadevanakote");
        City[512] = new ListItem("Hirekerur");
        City[513] = new ListItem("Hiriyur");
        City[514] = new ListItem("Holalkere");
        City[515] = new ListItem("Holenarsipur");
        City[516] = new ListItem("Homnabad");
        City[517] = new ListItem("Honavar");
        City[518] = new ListItem("Honnali");
        City[519] = new ListItem("Hoovina Hadagalli");
        City[520] = new ListItem("Hosanagara");
        City[521] = new ListItem("Hosdurga");
        City[522] = new ListItem("Hoskote");
        City[523] = new ListItem("Hospet");
        City[524] = new ListItem("Hukkeri");
        City[525] = new ListItem("Hungund");
        City[526] = new ListItem("Hunsur");
        City[527] = new ListItem("Harogere");
        City[528] = new ListItem("Hinkal");
        City[529] = new ListItem("Honnavar");
        City[530] = new ListItem("Hulkoti");
        City[531] = new ListItem("Indi");
        City[532] = new ListItem("Jagalur");
        City[533] = new ListItem("Jamkhandi");
        City[534] = new ListItem("Jevargi");
        City[535] = new ListItem("Joida");
        City[536] = new ListItem("Kadur");
        City[537] = new ListItem("Kalghatgi");
        City[538] = new ListItem("Kampli");
        City[539] = new ListItem("Kanakapura");
        City[540] = new ListItem("Karkal");
        City[541] = new ListItem("Karki");
        City[542] = new ListItem("Kodagu");
        City[543] = new ListItem("Khanapur");
        City[544] = new ListItem("Kollegal");
        City[545] = new ListItem("Koppa");
        City[546] = new ListItem("Koppal");
        City[547] = new ListItem("Koratagere");
        City[548] = new ListItem("Krishnarajanagar");
        City[549] = new ListItem("Krishnarajpet");
        City[550] = new ListItem("Kudligi");
        City[551] = new ListItem("Kumta");
        City[552] = new ListItem("Kundapura");
        City[553] = new ListItem("Kundgol");
        City[554] = new ListItem("Kunigal");
        City[555] = new ListItem("Kushtagi");
        City[556] = new ListItem("Lingsugur");
        City[557] = new ListItem("Munolli");
        City[558] = new ListItem("Moodbidri");
        City[559] = new ListItem("Mahalingapur");
        City[560] = new ListItem("Maddur");
        City[561] = new ListItem("Madhugiri");
        City[562] = new ListItem("Madikeri");
        City[563] = new ListItem("Magadi");
        City[564] = new ListItem("Malavalli");
        City[565] = new ListItem("Malur");
        City[566] = new ListItem("Mandya");
        City[567] = new ListItem("Manvi");
        City[568] = new ListItem("Molakalmuru");
        City[569] = new ListItem("Muddebihal");
        City[570] = new ListItem("Mudhol");
        City[571] = new ListItem("Mudigere");
        City[572] = new ListItem("Mulbagal");
        City[573] = new ListItem("Mundargi");
        City[574] = new ListItem("Mundgod");
        City[575] = new ListItem("Navanagar");
        City[576] = new ListItem("Nipani");
        City[577] = new ListItem("Nagamangala");
        City[578] = new ListItem("Nanjangud");
        City[579] = new ListItem("Narasimharajapura");
        City[580] = new ListItem("Nargund");
        City[581] = new ListItem("Navalgund");
        City[582] = new ListItem("Nelmangala");
        City[583] = new ListItem("Pandavapura");
        City[584] = new ListItem("Pavagada");
        City[585] = new ListItem("Piriyapatna");
        City[586] = new ListItem("Puttur");
        City[587] = new ListItem("Ramanagaram");
        City[588] = new ListItem("Ramdurg");
        City[589] = new ListItem("Ranibennur");
        City[590] = new ListItem("Raibag");
        City[591] = new ListItem("Ron");
        City[592] = new ListItem("Sidlingapura");
        City[593] = new ListItem("Sagar");
        City[594] = new ListItem("Sakleshpur");
        City[595] = new ListItem("Sanduru");
        City[596] = new ListItem("Saundatti");
        City[597] = new ListItem("Savanur");
        City[598] = new ListItem("Sedam");
        City[599] = new ListItem("Shahpur");
        City[600] = new ListItem("Shiggaon");
        City[601] = new ListItem("Shikaripura");
        City[602] = new ListItem("Shirhatti");
        City[603] = new ListItem("Shorapur");
        City[604] = new ListItem("Shrirangapattana");
        City[605] = new ListItem("Siddapur");
        City[606] = new ListItem("Sidlaghatta");
        City[607] = new ListItem("Sindgi");
        City[608] = new ListItem("Sindhnur");
        City[609] = new ListItem("Sira");
        City[610] = new ListItem("Sirsi");
        City[611] = new ListItem("Siruguppa");
        City[612] = new ListItem("Somvarpet");
        City[613] = new ListItem("Sorab");
        City[614] = new ListItem("Sringeri");
        City[615] = new ListItem("Srinivaspur");
        City[616] = new ListItem("Sulya");
        City[617] = new ListItem("Tarikere");
        City[618] = new ListItem("Tiptur");
        City[619] = new ListItem("Tirthahalli");
        City[620] = new ListItem("Tirumakudal-Narsipur");
        City[621] = new ListItem("Tumkur");
        City[622] = new ListItem("Turuvekere");
        City[623] = new ListItem("Ujire");
        City[624] = new ListItem("Uttarhalli");
        City[625] = new ListItem("Virajpet");
        City[626] = new ListItem("Yadgir");
        City[627] = new ListItem("Yelandur");
        City[628] = new ListItem("Yelbarga");
        City[629] = new ListItem("Yellapur");

        City[630] = new ListItem("Ariyalur");
        City[631] = new ListItem("Dharmapuri");
        City[632] = new ListItem("Krishnagiri");
        City[633] = new ListItem("Namakkal");
        City[634] = new ListItem("Nilgiris");
        City[635] = new ListItem("Perambalur");
        City[636] = new ListItem("Pudukkottai");
        City[637] = new ListItem("Sivagangai");
        City[638] = new ListItem("Theni");
        City[639] = new ListItem("Tiruvannamalai");
        City[640] = new ListItem("Tiruvarur");
        City[641] = new ListItem("Tuticorin");
        City[642] = new ListItem("Virudunagar");
        City[643] = new ListItem("Trichy");
	City[644] = new ListItem("Kerala");*/

        ListItem[] City = new ListItem[39];
        City[0] = new ListItem("Select Your District", "0");
        City[1] = new ListItem("ARIYALUR", "17");
        City[2] = new ListItem("CHENNAI", "2");
        City[3] = new ListItem("COIMBATORE", "12");
        City[4] = new ListItem("CUDDALORE", "18");
        City[5] = new ListItem("DHARMAPURI", "5");
        City[6] = new ListItem("DINDIGUL", "13");
        City[7] = new ListItem("ERODE", "10");
        City[8] = new ListItem("KANCHEEPURAM", "3");
        City[9] = new ListItem("KANYAKUMARI", "30");
        City[10] = new ListItem("KARUR", "14");
        City[11] = new ListItem("KRISHNAGIRI", "31");
        City[12] = new ListItem("MADURAI", "24");
        City[13] = new ListItem("NAGAPATTINAM", "19");
        City[14] = new ListItem("NAMAKKAL", "9");
        City[15] = new ListItem("PERAMBALUR", "16");
        City[16] = new ListItem("PUDUKOTTAI", "22");
        City[17] = new ListItem("RAMANATHAPURAM", "27");
        City[18] = new ListItem("SALEM", "8");
        City[19] = new ListItem("SIVAGANGAI", "23");
        City[20] = new ListItem("THANJAVUR", "21");
        City[21] = new ListItem("THE NILGIRIS", "11");
        City[22] = new ListItem("THENI", "25");
        City[23] = new ListItem("TIRUVALLUR", "1");
        City[24] = new ListItem("TIRUCHIRAPALLI", "15");
        City[25] = new ListItem("TIRUNELVELI", "29");
        City[26] = new ListItem("TIRUPPUR", "32");
        City[27] = new ListItem("TIRUVANNAMALAI", "6");
        City[28] = new ListItem("TIRUVARUR", "20");
        City[29] = new ListItem("TUTICORIN", "28");
        City[30] = new ListItem("VELLORE", "4");
        City[31] = new ListItem("VILLUPURAM", "7");
        City[32] = new ListItem("VIRUDHUNAGAR", "26");
        City[33] = new ListItem("RANIPET", "33");
        City[34] = new ListItem("TIRUPATTUR", "34");
        City[35] = new ListItem("KALLAKURICHI", "35");
        City[36] = new ListItem("MAYILADUTHURAI", "36");
        City[37] = new ListItem("CHENGALPET", "37");
        City[38] = new ListItem("TENKASI", "38");

        return City;
    }

    public ListItem[] GetIndustry()
    {

        ListItem[] Industry = new ListItem[45];
        Industry[0] = new ListItem("Select Industry");
        Industry[1] = new ListItem("Accounting-Tax/Consulting");
        Industry[2] = new ListItem("Advertising/PR/Event Management");
        Industry[3] = new ListItem("Agriculture/Forestry/Fishing");
        Industry[4] = new ListItem("Apparel/Garments");
        Industry[5] = new ListItem("Architecture/Interior Design");
        Industry[6] = new ListItem("Automobiles/Auto Component/Auto Ancillary");
        Industry[7] = new ListItem("Banking/Biotechnology/Pharmaceutical/Medicine");
        Industry[8] = new ListItem("CRM/CallCentres/BPO/ITES/Med.Trans");
        Industry[9] = new ListItem("Catering/Food Services/Restaurant");
        Industry[10] = new ListItem("Construction/Cement/Metal/Steel/Iron");
        Industry[11] = new ListItem("Consulting Services");
        Industry[12] = new ListItem("Consumer Durables/FMCG");
        Industry[13] = new ListItem("Defence");
        Industry[14] = new ListItem("Educational/Training");
        Industry[15] = new ListItem("Engineering/Projects");
        Industry[16] = new ListItem("Export/Import/Merchandising");
        Industry[17] = new ListItem("Fashion/Modelling");
        Industry[18] = new ListItem("Financial Services/Stockbroking");
        Industry[19] = new ListItem("Gems & Jewellery");
        Industry[20] = new ListItem("Government Sector");
        Industry[21] = new ListItem("Healthcare");
        Industry[22] = new ListItem("Hotel/Travel/Tourism/Airlines/Hospitality");
        Industry[23] = new ListItem("IT-Hardware/Networking");
        Industry[24] = new ListItem("IT-Software");
        Industry[25] = new ListItem("Internet/Dot com/ISP");
        Industry[26] = new ListItem("Law/Legal Firms");
        Industry[27] = new ListItem("Logistics/Freight Forward/Distribution/Courier");
        Industry[28] = new ListItem("Manufacturing/Industrial");
        Industry[29] = new ListItem("Marine/Aviation/Military/Mining/Shipping");
        Industry[30] = new ListItem("NGO/Social Services");
        Industry[31] = new ListItem("Petrochemicals");
        Industry[32] = new ListItem("Petroleum/Oil and Gas/Power");
        Industry[33] = new ListItem("Printing/Packaging");
        Industry[34] = new ListItem("Projects/Infrastructure/Power/Energy");
        Industry[35] = new ListItem("Real Estate");
        Industry[36] = new ListItem("Recruitment/Placement Agencies");
        Industry[37] = new ListItem("Research/Surveyor/MR");
        Industry[38] = new ListItem("Retailing");
        Industry[39] = new ListItem("Security/Law Enforcement");
        Industry[40] = new ListItem("Software Services");
        Industry[41] = new ListItem("Sports/Recreation");
        Industry[42] = new ListItem("Telecom");
        Industry[43] = new ListItem("Warehousing");
        Industry[44] = new ListItem("Others");

        return Industry;
    }

    public ListItem[] GetBloodGroup()
    {
        ListItem[] Bgroup = new ListItem[9];

        Bgroup[0] = new ListItem("Select");
        Bgroup[1] = new ListItem("A+");
        Bgroup[2] = new ListItem("A-");
        Bgroup[3] = new ListItem("B+");
        Bgroup[4] = new ListItem("B-");
        Bgroup[5] = new ListItem("O+");
        Bgroup[6] = new ListItem("O-");
        Bgroup[7] = new ListItem("AB+");
        Bgroup[8] = new ListItem("AB-");
        return Bgroup;

    }

    public ListItem[] GetEducationGeneral()
    {
        ListItem[] Education = new ListItem[42];
        Education[0] = new ListItem("Select", "0");
        Education[1] = new ListItem("X /Secondary School", "1");
        Education[2] = new ListItem("XII Standard(Higher Secondary)", "2");
        Education[3] = new ListItem("B.A", "3");
        Education[4] = new ListItem("B.Arch", "4");
        Education[5] = new ListItem("B.B.A", "5");
        Education[6] = new ListItem("B.Com", "6");
        Education[7] = new ListItem("B.Ed", "7");
        Education[8] = new ListItem("B.Pharma", "8");
        Education[9] = new ListItem("B.Plan", "9");
        Education[10] = new ListItem("B.Sc", "10");
        Education[11] = new ListItem("B.E/B.Tech", "11");
        Education[12] = new ListItem("BCA", "12");
        Education[13] = new ListItem("BDS", "13");
        Education[14] = new ListItem("BGL", "14");
        Education[15] = new ListItem("BHM", "15");
        Education[16] = new ListItem("BVSC", "16");
        Education[17] = new ListItem("CA", "17");
        Education[18] = new ListItem("CS", "18");
        Education[19] = new ListItem("Diploma PG", "19");
        Education[20] = new ListItem("ICWA", "20");
        Education[21] = new ListItem("Integrated PG", "21");
        Education[22] = new ListItem("ITI", "22");
        Education[23] = new ListItem("LLB", "23");
        Education[24] = new ListItem("LLM", "24");
        Education[25] = new ListItem("M.A", "25");
        Education[26] = new ListItem("M.Arch", "26");
        Education[27] = new ListItem("M.Com", "27");
        Education[28] = new ListItem("M.Ed", "28");
        Education[29] = new ListItem("M.Pharma", "29");
        Education[30] = new ListItem("M.Sc", "30");
        Education[31] = new ListItem("M.Tech", "31");
        Education[32] = new ListItem("MBA/PGDM", "32");
        Education[33] = new ListItem("MBBS", "33");
        Education[34] = new ListItem("MCA", "34");
        Education[35] = new ListItem("MCM", "35");
        Education[36] = new ListItem("MPHIL", "36");
        Education[37] = new ListItem("MS", "37");
        Education[38] = new ListItem("MVSC", "38");
        Education[39] = new ListItem("PG Diploma", "39");
        Education[40] = new ListItem("Ph.D/Doctorate", "40");
        Education[41] = new ListItem("Others", "41");
        return Education;
    }

    public ListItem[] GetHigherEducationGeneral()
    {
        ListItem[] PgCourse = new ListItem[20];

        PgCourse[0] = new ListItem("Select");
        PgCourse[1] = new ListItem("CA");
        PgCourse[2] = new ListItem("CS");
        PgCourse[3] = new ListItem("Doctorate (PhD)");
        PgCourse[4] = new ListItem("ICWA");
        PgCourse[5] = new ListItem("Integrated PG");
        PgCourse[6] = new ListItem("LLM/ML");
        PgCourse[7] = new ListItem("M.A");
        PgCourse[8] = new ListItem("M.Arch");
        PgCourse[9] = new ListItem("M.Com");
        PgCourse[10] = new ListItem("M.Ed");
        PgCourse[11] = new ListItem("M.Pharma");
        PgCourse[12] = new ListItem("M.Sc");
        PgCourse[13] = new ListItem("M.E/M.Tech");
        PgCourse[14] = new ListItem("MBA/PGDM");
        PgCourse[15] = new ListItem("MCA");
        PgCourse[16] = new ListItem("MD/MS");
        PgCourse[17] = new ListItem("MDS");
        PgCourse[18] = new ListItem("PGDCA");
        PgCourse[19] = new ListItem("Others");
        return PgCourse;

    }

    public ListItem[] GetCountryName()
    {
        ListItem[] CountryName = new ListItem[235];

        CountryName[0] = new ListItem("Select");
        CountryName[1] = new ListItem("Afghanistan");
        CountryName[2] = new ListItem("Algeria");
        CountryName[3] = new ListItem("American Samoa");
        CountryName[4] = new ListItem("Andorra");
        CountryName[5] = new ListItem("Angola");
        CountryName[6] = new ListItem("Anguilla");
        CountryName[7] = new ListItem("Antarctica");
        CountryName[8] = new ListItem("Antigua And Barbuda");
        CountryName[9] = new ListItem("Argentina");
        CountryName[10] = new ListItem("Armenia");
        CountryName[11] = new ListItem("Aruba");
        CountryName[12] = new ListItem("Australia");
        CountryName[13] = new ListItem("Austria");
        CountryName[14] = new ListItem("Azerbaijan");
        CountryName[15] = new ListItem("Bahamas");
        CountryName[16] = new ListItem("Bahrain");
        CountryName[17] = new ListItem("Bangladesh");
        CountryName[18] = new ListItem("Barbados");
        CountryName[19] = new ListItem("Belarus");
        CountryName[20] = new ListItem("Belgium");
        CountryName[21] = new ListItem("Belize");
        CountryName[22] = new ListItem("Benin");
        CountryName[23] = new ListItem("Bermuda");
        CountryName[24] = new ListItem("Bhutan");
        CountryName[25] = new ListItem("Bolivia");
        CountryName[26] = new ListItem("Bosnia");
        CountryName[27] = new ListItem("Botswana");
        CountryName[28] = new ListItem("Brazil");
        CountryName[29] = new ListItem("British Indian Ocean");
        CountryName[30] = new ListItem("Brunei Darussalam");
        CountryName[31] = new ListItem("Bulgaria");
        CountryName[32] = new ListItem("Burkina");
        CountryName[33] = new ListItem("Burundi");
        CountryName[34] = new ListItem("Cambodia");
        CountryName[35] = new ListItem("Cameroon");
        CountryName[36] = new ListItem("Canada");
        CountryName[37] = new ListItem("Cape");
        CountryName[38] = new ListItem("Cayman Islands");
        CountryName[39] = new ListItem("Central African Republic");
        CountryName[40] = new ListItem("Chad");
        CountryName[41] = new ListItem("Chile");
        CountryName[42] = new ListItem("China");
        CountryName[43] = new ListItem("Christmas Island");
        CountryName[44] = new ListItem("Cocos");
        CountryName[45] = new ListItem("Colombia");
        CountryName[46] = new ListItem("Comoros");
        CountryName[47] = new ListItem("Congo");
        CountryName[48] = new ListItem("Cook Islands");
        CountryName[49] = new ListItem("Costa Rica");
        CountryName[50] = new ListItem("Cote D'Ivoire");
        CountryName[51] = new ListItem("Croatia (Local Name: Hrvatska)");
        CountryName[52] = new ListItem("Cuba");
        CountryName[53] = new ListItem("Cyprus");
        CountryName[54] = new ListItem("Czech Republic");
        CountryName[55] = new ListItem("Denmark");
        CountryName[56] = new ListItem("Djibouti");
        CountryName[57] = new ListItem("Dominica");
        CountryName[58] = new ListItem("Dominican Republic");
        CountryName[59] = new ListItem("East Timor");
        CountryName[60] = new ListItem("Ecuador");
        CountryName[61] = new ListItem("Egypt");
        CountryName[62] = new ListItem("El Salvador");
        CountryName[63] = new ListItem("Equatorial Guinea");
        CountryName[64] = new ListItem("Eritrea");
        CountryName[65] = new ListItem("Estonia");
        CountryName[66] = new ListItem("Ethiopia");
        CountryName[67] = new ListItem("Falkland Islands (Malvinas)");
        CountryName[68] = new ListItem("Fiji");
        CountryName[69] = new ListItem("Finland");
        CountryName[70] = new ListItem("France");
        CountryName[71] = new ListItem("French Guiana");
        CountryName[72] = new ListItem("French Polynesia");
        CountryName[73] = new ListItem("French Southern Territories");
        CountryName[74] = new ListItem("Gabon");
        CountryName[75] = new ListItem("Gambia");
        CountryName[76] = new ListItem("Georgia");
        CountryName[77] = new ListItem("Germany");
        CountryName[78] = new ListItem("Ghana");
        CountryName[79] = new ListItem("Gibraltar");
        CountryName[80] = new ListItem("Greece");
        CountryName[81] = new ListItem("Greenland");
        CountryName[82] = new ListItem("Grenada");
        CountryName[83] = new ListItem("Guadeloupe");
        CountryName[84] = new ListItem("Guam");
        CountryName[85] = new ListItem("Guatemala");
        CountryName[86] = new ListItem("Guinea");
        CountryName[87] = new ListItem("Guinea-Bissau");
        CountryName[88] = new ListItem("Guyana");
        CountryName[89] = new ListItem("Haiti");
        CountryName[90] = new ListItem("Heard And Mc Donald Islands");
        CountryName[91] = new ListItem("Holy See (Vatican City State");
        CountryName[91] = new ListItem("Honduras");
        CountryName[92] = new ListItem("Hong Kong");
        CountryName[93] = new ListItem("Hungary");
        CountryName[94] = new ListItem("IceLand");
        CountryName[95] = new ListItem("India");
        CountryName[96] = new ListItem("Indonesia");
        CountryName[97] = new ListItem("Iran");
        CountryName[98] = new ListItem("Iraq");
        CountryName[99] = new ListItem("Ireland");
        CountryName[100] = new ListItem("Israel");
        CountryName[101] = new ListItem("Italy");
        CountryName[102] = new ListItem("Jamaica");
        CountryName[103] = new ListItem("Japan");
        CountryName[104] = new ListItem("Jordan");
        CountryName[105] = new ListItem("Kazakhstan");
        CountryName[106] = new ListItem("Kenya");
        CountryName[107] = new ListItem("Kiribati");
        CountryName[108] = new ListItem("Korea, Dem People'S Republic");
        CountryName[109] = new ListItem("Korea, Republic Of");
        CountryName[110] = new ListItem("Kuwait");
        CountryName[111] = new ListItem("Kyrgyzstan");
        CountryName[112] = new ListItem("Lao People'S Dem Republic");
        CountryName[113] = new ListItem("Latvia");
        CountryName[114] = new ListItem("Lebanon");
        CountryName[115] = new ListItem("Lesotho");
        CountryName[116] = new ListItem("Liberia");
        CountryName[117] = new ListItem("Libyan Arab Jamahiriya");
        CountryName[118] = new ListItem("Liechtenstein");
        CountryName[119] = new ListItem("Lithuania");
        CountryName[120] = new ListItem("Luxembourg");
        CountryName[121] = new ListItem("Macau");
        CountryName[122] = new ListItem("Macedonia");
        CountryName[123] = new ListItem("Madagascar");
        CountryName[124] = new ListItem("Malawi");
        CountryName[125] = new ListItem("Malaysia");
        CountryName[126] = new ListItem("Maldives");
        CountryName[127] = new ListItem("Mali");
        CountryName[128] = new ListItem("Malta");
        CountryName[129] = new ListItem("Marshall Islands");
        CountryName[130] = new ListItem("Martinique");
        CountryName[131] = new ListItem("Mauritania");
        CountryName[132] = new ListItem("Mauritius");
        CountryName[133] = new ListItem("Mayotte");
        CountryName[134] = new ListItem("Mexico");
        CountryName[135] = new ListItem("Micronesia, Federated Statesy");
        CountryName[136] = new ListItem("Moldova, Republic Of");
        CountryName[137] = new ListItem("Monaco");
        CountryName[138] = new ListItem("Mongolia");
        CountryName[139] = new ListItem("Montserrat");
        CountryName[140] = new ListItem("Morocco");
        CountryName[141] = new ListItem("Mozambique");
        CountryName[142] = new ListItem("Myanmar");
        CountryName[143] = new ListItem("Namibia");
        CountryName[144] = new ListItem("Nauru");
        CountryName[145] = new ListItem("Nepal");
        CountryName[146] = new ListItem("Netherlands");
        CountryName[147] = new ListItem("Netherlands Ant Illes");
        CountryName[148] = new ListItem("New Caledonia");
        CountryName[149] = new ListItem("New Zealand");
        CountryName[150] = new ListItem("Nicaragua");
        CountryName[151] = new ListItem("Niger");
        CountryName[152] = new ListItem("Nigeria");
        CountryName[153] = new ListItem("Niue");
        CountryName[154] = new ListItem("Norfolk Island");
        CountryName[155] = new ListItem("Northern Mariana Islands");
        CountryName[156] = new ListItem("Norway");
        CountryName[157] = new ListItem("Oman");
        CountryName[158] = new ListItem("Pakistan");
        CountryName[159] = new ListItem("Palau");
        CountryName[160] = new ListItem("Panama");
        CountryName[161] = new ListItem("Papua New Guinea");
        CountryName[162] = new ListItem("Paraguay");
        CountryName[163] = new ListItem("Peru");
        CountryName[164] = new ListItem("Philippines");
        CountryName[165] = new ListItem("Pitcairn");
        CountryName[166] = new ListItem("Poland");
        CountryName[167] = new ListItem("Portugal");
        CountryName[168] = new ListItem("Puerto Rico");
        CountryName[169] = new ListItem("Qatar");
        CountryName[170] = new ListItem("Reunion");
        CountryName[171] = new ListItem("Romania");
        CountryName[172] = new ListItem("Russian Federation");
        CountryName[173] = new ListItem("Rwanda");
        CountryName[174] = new ListItem("Saint K Itts And Nevis");
        CountryName[175] = new ListItem("Saint Lucia");
        CountryName[176] = new ListItem("Saint Vincent, The Grenadines");
        CountryName[177] = new ListItem("Samoa");
        CountryName[178] = new ListItem("San Marino");
        CountryName[179] = new ListItem("Sao Tome And Principe");
        CountryName[180] = new ListItem("Saudi Arabia");
        CountryName[181] = new ListItem("Senegal");
        CountryName[182] = new ListItem("Seychelles");
        CountryName[183] = new ListItem("Sierra Leone");
        CountryName[184] = new ListItem("Singapore");
        CountryName[185] = new ListItem("Slovakia (Slovak Republic");
        CountryName[186] = new ListItem("Slovenia");
        CountryName[187] = new ListItem("Solomon Islands");
        CountryName[188] = new ListItem("Somalia");
        CountryName[189] = new ListItem("South Africa");
        CountryName[190] = new ListItem("South Georgia , S Sandwich Is");
        CountryName[191] = new ListItem("Spain");
        CountryName[192] = new ListItem("SriLanka");
        CountryName[193] = new ListItem("St.Helena");
        CountryName[194] = new ListItem("St.Pierre And Miquelon");
        CountryName[195] = new ListItem("Sudan");
        CountryName[196] = new ListItem("Suriname");
        CountryName[197] = new ListItem("Svalbard, Jan Mayen Islands");
        CountryName[198] = new ListItem("Sw Aziland");
        CountryName[199] = new ListItem("Sweden");
        CountryName[200] = new ListItem("Switzerland");
        CountryName[201] = new ListItem("Syrian Arab Republic");
        CountryName[202] = new ListItem("Taiwan");
        CountryName[203] = new ListItem("ajikistan");
        CountryName[204] = new ListItem("Tanzania, United Republic Of");
        CountryName[205] = new ListItem("Thailand");
        CountryName[206] = new ListItem("Togo");
        CountryName[207] = new ListItem("Tokelau");
        CountryName[208] = new ListItem("Tonga");
        CountryName[209] = new ListItem("Trinidad And Tobago");
        CountryName[210] = new ListItem("Tunisia");
        CountryName[211] = new ListItem("Turkey");
        CountryName[212] = new ListItem("Turkmenistan");
        CountryName[213] = new ListItem("Turks And Caicos Islands");
        CountryName[214] = new ListItem("Tuvalu");
        CountryName[215] = new ListItem("Uganda");
        CountryName[216] = new ListItem("Ukraine");
        CountryName[217] = new ListItem("United Arab Emirates");
        CountryName[218] = new ListItem("United Kingdom");
        CountryName[219] = new ListItem("United States");
        CountryName[220] = new ListItem("United States Minor Is");
        CountryName[221] = new ListItem("Uruguay");
        CountryName[222] = new ListItem("Uzbekistan");
        CountryName[223] = new ListItem("Vanuatu");
        CountryName[224] = new ListItem("Venezuela");
        CountryName[225] = new ListItem("Viet Nam");
        CountryName[226] = new ListItem("Virgin Islands (British)");
        CountryName[227] = new ListItem("Virgin Islands (U.S.)");
        CountryName[228] = new ListItem("Wallis And Futuna Islands");
        CountryName[229] = new ListItem("Western Sahara");
        CountryName[230] = new ListItem("Yemen");
        CountryName[231] = new ListItem("Yugoslavia");
        CountryName[232] = new ListItem("Zaire");
        CountryName[233] = new ListItem("Zambia");
        CountryName[234] = new ListItem("Zimbabwe");

        return CountryName;
    }

    public ListItem[] GetProfession()
    {
        ListItem[] Profession = new ListItem[19];

        Profession[0] = new ListItem("Select");
        Profession[1] = new ListItem("Agriculture");
        Profession[2] = new ListItem("Arts");
        Profession[3] = new ListItem("Constrution");
        Profession[4] = new ListItem("Consumer Goods");
        Profession[5] = new ListItem("Corporate Services");
        Profession[6] = new ListItem("Education");
        Profession[7] = new ListItem("Finance");
        Profession[8] = new ListItem("Government");
        Profession[9] = new ListItem("High Tech");
        Profession[10] = new ListItem("Legal");
        Profession[11] = new ListItem("Manufacturing");
        Profession[12] = new ListItem("Media");
        Profession[13] = new ListItem("Medical and Health Care");
        Profession[14] = new ListItem("Non-Profit");
        Profession[15] = new ListItem("Recreation,travel and Entertainment");
        Profession[16] = new ListItem("Scientific");
        Profession[17] = new ListItem("Service Industry");
        Profession[18] = new ListItem("Transportation");

        return Profession;

    }

    public string EncryptPassword(string password)
    {
        FE_Symmetric encryptedPasswordObject = new FE_Symmetric();
        string key = password;
        string inputPassword = password;
        string encryptedPassword = encryptedPasswordObject.EncryptData(key, inputPassword);
        return encryptedPassword;
    }

    public ListItem[] GetTaxType()
    {
        ListItem[] Tax = new ListItem[11];
        Tax[0] = new ListItem("Select Tax Type", "0");
        Tax[1] = new ListItem("Value Added Tax(VAT)", "V");
        Tax[2] = new ListItem("Central Sales Tax(CST)", "C");
        Tax[3] = new ListItem("Service Tax(SET)", "S");
        Tax[4] = new ListItem("Basic Excise Duty(BED)", "B");
        Tax[5] = new ListItem("Additional Excise Duty(AED)", "A");
        Tax[6] = new ListItem("Education Cess(ECS)", "E");
        Tax[7] = new ListItem("Import Duty(IMD)", "I");
        Tax[8] = new ListItem("Special Import Duty(SID)", "D");
        Tax[9] = new ListItem("Goods and Services Tax(GST)", "G");
        Tax[10] = new ListItem("Other Duty(OTH)", "O");
        return Tax;
    }

    public ListItem[] GetTDSType()
    {
        ListItem[] TDS = new ListItem[9];
        TDS[0] = new ListItem("Select TDS Type", "0");
        TDS[1] = new ListItem("TDS On Salaries", "TS");
        TDS[2] = new ListItem("TDS On Rent", "TR");
        TDS[3] = new ListItem("TDS On Profession", "TP");
        TDS[4] = new ListItem("TDS On Commission", "TC");
        TDS[5] = new ListItem("TDS On Contractors", "TT");
        TDS[6] = new ListItem("TDS On Interest", "TI");
        TDS[7] = new ListItem("Surcharge", "SC");
        TDS[8] = new ListItem("Education Cess", "EC");
        return TDS;
    }

    public ListItem[] GetDCTestMedicalSpeciality()
    {
        ListItem[] MedicalSpeciality = new ListItem[27];
        MedicalSpeciality[0] = new ListItem("Select Speciality", "0");
        MedicalSpeciality[1] = new ListItem("CARDIOLOGY", "1");
        MedicalSpeciality[2] = new ListItem("DERMATOLOGY", "2");
        MedicalSpeciality[3] = new ListItem("ENDOCRINOLOGY", "3");
        MedicalSpeciality[4] = new ListItem("GASTROENTEROLOGY", "4");
        MedicalSpeciality[5] = new ListItem("GENETICS", "5");
        MedicalSpeciality[6] = new ListItem("GYANECOLOGY", "6");
        MedicalSpeciality[7] = new ListItem("HAMETOLOGY", "7");
        MedicalSpeciality[8] = new ListItem("INFECTIOUS DISEASE", "8");
        MedicalSpeciality[9] = new ListItem("NEPHROLOGY/UROLOGY", "9");
        MedicalSpeciality[10] = new ListItem("NEUROLOGY", "10");
        MedicalSpeciality[11] = new ListItem("ONCOLOGY", "11");
        MedicalSpeciality[12] = new ListItem("RHEUMATOLOGY", "12");
        MedicalSpeciality[13] = new ListItem("PSYCHIATRY", "13");
        MedicalSpeciality[14] = new ListItem("INTERNAL MEDICINE", "14");
        MedicalSpeciality[15] = new ListItem("PEDIATRICS", "15");
        MedicalSpeciality[16] = new ListItem("OPTHALMOLOGY", "16");
        MedicalSpeciality[17] = new ListItem("DIABETOLOGY", "17");
        MedicalSpeciality[18] = new ListItem("PULMONOLOGY", "18");
        MedicalSpeciality[19] = new ListItem("BONE/JOINTS", "19");
        MedicalSpeciality[20] = new ListItem("MRI", "20");
        MedicalSpeciality[21] = new ListItem("CT SCAN", "21");
        MedicalSpeciality[22] = new ListItem("TMT", "22");
        MedicalSpeciality[23] = new ListItem("MAMMOGRAPHY", "23");
        MedicalSpeciality[24] = new ListItem("LAB", "24");
        MedicalSpeciality[25] = new ListItem("ULTRASOUND", "25");
        MedicalSpeciality[26] = new ListItem("OTHERS", "26");
        return MedicalSpeciality;
    }

    public ListItem[] GetMedicalSpeciality1()
    {
        ListItem[] MedicalSpeciality = new ListItem[29];
        MedicalSpeciality[0] = new ListItem("Select Speciality", "0");
        MedicalSpeciality[1] = new ListItem("ANAESTHESIOLOGY", "1");
        MedicalSpeciality[2] = new ListItem("CARDIOLOGY", "2");
        MedicalSpeciality[3] = new ListItem("DENTISTRY", "3");
        MedicalSpeciality[4] = new ListItem("DERMATOLOGY", "4");
        MedicalSpeciality[5] = new ListItem("GYANECOLOGY & OBSTETRICS", "5");
        MedicalSpeciality[6] = new ListItem("GASTROENTEROLOGY", "6");
        MedicalSpeciality[7] = new ListItem("GENERAL SURGERY", "7");
        MedicalSpeciality[8] = new ListItem("NEUROLOGY", "8");
        MedicalSpeciality[9] = new ListItem("ONCOLOGY", "9");
        MedicalSpeciality[10] = new ListItem("OPTHALMOLOGY", "10");
        MedicalSpeciality[11] = new ListItem("ORTHOPEDICS", "11");
        MedicalSpeciality[12] = new ListItem("OTORHINOLARYNGOLOGY", "12");
        MedicalSpeciality[13] = new ListItem("PATHOLOGY", "13");
        MedicalSpeciality[14] = new ListItem("PLASTIC SURGERY", "14");
        MedicalSpeciality[15] = new ListItem("PSYCHIATRY", "15");
        MedicalSpeciality[16] = new ListItem("PEDIATRICS", "16");
        MedicalSpeciality[17] = new ListItem("PHYSICAL MEDICINE & REHABILITATION", "17");
        MedicalSpeciality[18] = new ListItem("RADIOLOGY", "18");
        MedicalSpeciality[19] = new ListItem("UROLOGY", "19");
        MedicalSpeciality[20] = new ListItem("INTERNAL MEDICINE", "20");
        MedicalSpeciality[21] = new ListItem("NUTRITION AND DIETICS", "24");

        MedicalSpeciality[22] = new ListItem("DIRECT", "25");
        MedicalSpeciality[23] = new ListItem("CARDIO THORACIC", "26");
        MedicalSpeciality[24] = new ListItem("ENT", "27");
        MedicalSpeciality[25] = new ListItem("NEPHROLOGY", "28");
        MedicalSpeciality[26] = new ListItem("PULMONOLOGY", "29");
        MedicalSpeciality[27] = new ListItem("PHYSIOTHERAPY", "30");
        MedicalSpeciality[28] = new ListItem("DIABETOLOGY", "31");

        return MedicalSpeciality;
    }

    public ListItem[] GetCategory()
    {
        ListItem[] MedicalSpeciality = new ListItem[14];
        MedicalSpeciality[0] = new ListItem("Select Category", "0");
        MedicalSpeciality[1] = new ListItem("CARDIOLOGY AND CARDIO THORACIC SURGERY", "1");
        MedicalSpeciality[2] = new ListItem("E.N.T", "2");
        MedicalSpeciality[3] = new ListItem("GASTRO ENTEROLOGY", "3");
        MedicalSpeciality[4] = new ListItem("HAEMATOLOGY", "4");
        MedicalSpeciality[5] = new ListItem("NEPHROLOGY / UROLOGY", "5");
        MedicalSpeciality[6] = new ListItem("NEUROLOGY", "6");
        MedicalSpeciality[7] = new ListItem("ONCOLOGY", "7");
        MedicalSpeciality[8] = new ListItem("OPTHALMOLOGY", "8");
        MedicalSpeciality[9] = new ListItem("ORTHOPAEDIC SURGERY", "9");
        MedicalSpeciality[10] = new ListItem("PLASTIC AND FACIO MAXILLIARY", "10");
        MedicalSpeciality[11] = new ListItem("THORACIC", "11");
        MedicalSpeciality[12] = new ListItem("VASCULAR SURGERY", "12");
        MedicalSpeciality[13] = new ListItem("OTHERS", "13");

        return MedicalSpeciality;
    }

    public ListItem[] GetSpeciality()
    {
        ListItem[] Speciality = new ListItem[55];
        Speciality[0] = new ListItem("Select Speciality", "0");
        Speciality[1] = new ListItem("Advanced specialized surgeries on Brain and spinal cord including");
        Speciality[2] = new ListItem("Amputation of legs, arms, toes and foot");
        Speciality[3] = new ListItem("Angioplasty and PTCA Stent");
        Speciality[4] = new ListItem("Arthroscopic repair of ligaments");
        Speciality[5] = new ListItem("Balloon Valvuloplasty");
        Speciality[6] = new ListItem("cerebrovascular surgery and surgeries involving base of the skull and ");
        Speciality[7] = new ListItem("Chemotherapy for treatment of malignancies");
        Speciality[8] = new ListItem("Chemotherapy for treatment of malignancies");
        Speciality[9] = new ListItem("Coronary By-pass surgery");
        Speciality[10] = new ListItem("Correction of Cleft lip and Cleft palate");
        Speciality[11] = new ListItem("Correction of Congenital heart diseases");
        Speciality[12] = new ListItem("Correction of Congenital heart diseases");
        Speciality[13] = new ListItem("Correction of Corrosive strictures of Gl tract");
        Speciality[14] = new ListItem("Correction of major strictures restricting body movements");
        Speciality[15] = new ListItem("Embolectomies for Peripheral artery embolism");
        Speciality[16] = new ListItem("Emergency life saving surgeries on Brain and spinal Cord");
        Speciality[17] = new ListItem("Enhanced External Counter Pulsation Therapy (EECP)");
        Speciality[18] = new ListItem("Functional Endoscopic Sinus Surgery");
        Speciality[19] = new ListItem("Hip replacement");
        Speciality[20] = new ListItem("Inter-vertebral disc proplapes related surgeries");
        Speciality[21] = new ListItem("Keratoplasty (Corneal Grafting)");
        Speciality[22] = new ListItem("Knee replacement");
        Speciality[23] = new ListItem("Laparoscopic cholecystectomy");
        Speciality[24] = new ListItem("Laser treatment for Retinopathies");
        Speciality[25] = new ListItem("Linear Accelerator Therapy (for Senile Macular Degeneration)");
        Speciality[26] = new ListItem("Lithotripsy");
        Speciality[27] = new ListItem("Major Surgeries requiring in-patient care due to accidents and other trauma");
        Speciality[28] = new ListItem("Management of Cerebro-vascular accidents (Stroke)");
        Speciality[29] = new ListItem("Management of Coma, Meningitis and Encephalitis");
        Speciality[30] = new ListItem("Management of Guillian Barre Syndrome");
        Speciality[31] = new ListItem("Mastoidectomy");
        Speciality[32] = new ListItem("Nephrectomies");
        Speciality[33] = new ListItem("Permanent and temporary Pacemaker implantation");
        Speciality[34] = new ListItem("Radiation treatment of malignancies");
        Speciality[35] = new ListItem("Renal transplantation");
        Speciality[36] = new ListItem("Stapedectomy");
        Speciality[37] = new ListItem("steriotactic surgeries");
        Speciality[38] = new ListItem("Surgeries for correction of fractures of bones and joints");
        Speciality[39] = new ListItem("Surgeries for Prostate gland problems");
        Speciality[40] = new ListItem("Surgeries for repair of Aneurysm");
        Speciality[41] = new ListItem("Surgeries of Gall bladder, Liver and Pancreas");
        Speciality[42] = new ListItem("Surgery and other procedures for detachment of Retina");
        Speciality[43] = new ListItem("Surgery for congenital malformations including Hydrocephalus");
        Speciality[44] = new ListItem("Surgery for Glaucoma");
        Speciality[45] = new ListItem("Surgery for Intractable Epilepsy");
        Speciality[46] = new ListItem("Surgery for lung abscess, pleural effusion and pneumothorax");
        Speciality[47] = new ListItem("Surgical corrections of congenital deformities");
        Speciality[48] = new ListItem("Surgical Management of all malignant tumors");
        Speciality[49] = new ListItem("Thyroid Surgery");
        Speciality[50] = new ListItem("Treatment of acute burns and complications");
        Speciality[51] = new ListItem("Treatment of Thalassemia and Sickle cell anemia");
        Speciality[52] = new ListItem("Valve Repair");
        Speciality[53] = new ListItem("Valve replacement");
        Speciality[54] = new ListItem("Vitrectomy");
        return Speciality;
    }

    public ListItem[] LabEntitySubType()
    {
        ListItem[] Type = new ListItem[3];
        Type[0] = new ListItem("Select Type", "0");
        Type[1] = new ListItem("Lab", "L");
        Type[2] = new ListItem("Vendor", "V");
        return Type;
    }

    public ListItem[] GetSecurityQuestion()
    {
        ListItem[] SecurityQuestion = new ListItem[8];
        SecurityQuestion[0] = new ListItem("Select One", "0");
        SecurityQuestion[1] = new ListItem("What was the name of your first school?", "1");
        SecurityQuestion[2] = new ListItem("What was your phone number?", "2");
        SecurityQuestion[3] = new ListItem("What is your library card number?", "3");
        SecurityQuestion[4] = new ListItem("Who was your childhood hero?", "4");
        SecurityQuestion[5] = new ListItem("What is your favourite sports team?", "5");
        SecurityQuestion[6] = new ListItem("What is your pet's name?", "6");
        SecurityQuestion[7] = new ListItem("Whats your favorite color ?", "7");
        return SecurityQuestion;
    }

    public ListItem[] Filltable()
    {
        ListItem[] Filltable = new ListItem[20];
        Filltable[0] = new ListItem("Select Table Name");
        Filltable[1] = new ListItem("BROWSER");
        Filltable[2] = new ListItem("CLAIMSBROWSER");
        Filltable[3] = new ListItem("CLAIMSHISTORYTABLE");
        Filltable[4] = new ListItem("EXTENDED_CLAIMS");
        Filltable[5] = new ListItem("HOSPDETAILS");
        Filltable[6] = new ListItem("PATIENTINFODETAILS");
        Filltable[7] = new ListItem("PATIENTMEDIDETAIL");
        Filltable[8] = new ListItem("TPACLAIMSINFO");
        Filltable[9] = new ListItem("TPADETAILS");
        Filltable[10] = new ListItem("PPN_PATADDINFO");
        Filltable[11] = new ListItem("CGHS_CLAIM_VALID");
        Filltable[12] = new ListItem("CGHS_PREAUTH_VALID");
        Filltable[13] = new ListItem("PAYER_MEMBDEMOGRAPHIC");
        Filltable[14] = new ListItem("PAYER_MEMBDEPENDANT");
        Filltable[15] = new ListItem("PAYER_MEMBNOMINEE");
        Filltable[16] = new ListItem("PAYER_MEMBPOLICY");
        Filltable[17] = new ListItem("PAYER_MEMBPREMIUM");
        Filltable[18] = new ListItem("CLAIM_REIMBURSE");
        Filltable[19] = new ListItem("PAYER_MEMEBRPOLICY_INFO");
        return Filltable;

    }

    public ListItem[] GetAgeGroup()
    {
        ListItem[] AgeGroup = new ListItem[9];
        AgeGroup[0] = new ListItem("All");
        AgeGroup[1] = new ListItem("0-10");
        AgeGroup[2] = new ListItem("10-20");
        AgeGroup[3] = new ListItem("20-30");
        AgeGroup[4] = new ListItem("30-40");
        AgeGroup[5] = new ListItem("40-50");
        AgeGroup[6] = new ListItem("50-60");
        AgeGroup[7] = new ListItem("60-70");
        AgeGroup[8] = new ListItem("70+");
        return AgeGroup;
    }

    public ListItem[] GetCustomerIdcard()
    {
        ListItem[] IDCard = new ListItem[8];
        IDCard[0] = new ListItem("Select Card", "0");
        IDCard[1] = new ListItem("PAN CARD", "1");
        IDCard[2] = new ListItem("PASSPORT", "2");
        IDCard[3] = new ListItem("DRIVING LICENCE", "3");
        IDCard[4] = new ListItem("VOTER ID", "4");
        IDCard[5] = new ListItem("STUDENT ID", "5");
        IDCard[6] = new ListItem("EMPLOYEE ID", "6");
        IDCard[7] = new ListItem("RATION CARD NO", "7");
        return IDCard;
    }

    public ListItem[] GetMaritalStatus()
    {
        ListItem[] ms = new ListItem[6];
        ms[0] = new ListItem("Select", "0");
        ms[1] = new ListItem("Single");
        ms[2] = new ListItem("Married");
        ms[3] = new ListItem("Divorced");
        ms[4] = new ListItem("Widowed");
        ms[5] = new ListItem("Separated");

        return ms;
    }

    public ListItem[] GetRelation()
    {
        ListItem[] relation = new ListItem[25];
        relation[0] = new ListItem("Select Relation", "0");
        relation[1] = new ListItem("Aunt", "E");
        relation[2] = new ListItem("Brother", "Y");
        relation[3] = new ListItem("Brother-In-Law", "R");
        relation[4] = new ListItem("Daughter", "D");
        relation[5] = new ListItem("Daughter-In-Law", "J");
        relation[6] = new ListItem("Father", "F");
        relation[7] = new ListItem("Father-In-Law", "Q");
        relation[8] = new ListItem("Grand Daughter", "V");
        relation[9] = new ListItem("Grand Father", "L");
        relation[10] = new ListItem("Grand Mother", "G");
        relation[11] = new ListItem("Grand Son", "T");
        relation[12] = new ListItem("Husband", "H");
        relation[13] = new ListItem("Mother", "O");
        relation[14] = new ListItem("Mother-In-Law", "P");
        relation[15] = new ListItem("Neice", "A");
        relation[16] = new ListItem("Nephew", "B");
        relation[17] = new ListItem("Self/Employee", "M");
        relation[18] = new ListItem("Sister", "Z");
        relation[19] = new ListItem("Sister-In-Law", "U");
        relation[20] = new ListItem("Son", "S");
        relation[21] = new ListItem("Son-In-Law", "K");
        relation[22] = new ListItem("Uncle", "C");
        relation[23] = new ListItem("Wife", "W");
        relation[24] = new ListItem("Others", "X");

        return relation;
    }

    public ListItem[] GetPaymentMethod()
    {
        ListItem[] Payment = new ListItem[6];
        Payment[0] = new ListItem("Cash");
        Payment[1] = new ListItem("Cheque");
        Payment[2] = new ListItem("Direct Debit");
        Payment[3] = new ListItem("EFT/RTGS");
        Payment[4] = new ListItem("Credit Card");
        Payment[5] = new ListItem("Debit Card");

        return Payment;
    }

    public bool GetYeshswiniTPACode(string entitycodeY)
    {
        string[] tpacode = { "T_15020", "T_15080" };
        bool ret_value = false;
        for (int i = 0; i < tpacode.Length; i++)
        {
            if (entitycodeY == tpacode[i])
            {
                ret_value = true;
                break;
            }
        }
        return ret_value;
    }

    public ListItem[] GetAccType()
    {
        ListItem[] AccType = new ListItem[3];

        AccType[0] = new ListItem("Select Account Type", "0");
        AccType[1] = new ListItem("Current", "11");
        AccType[2] = new ListItem("Savings", "10");
        return AccType;
    }

    public string DataTable2ExcelString(System.Data.DataTable oDt)
    {
        StringBuilder sbTop = new StringBuilder();
        sbTop.Append("<html xmlns:o=\"urn:schemas-microsoft-com:office:office\" xmlns:x=\"urn:schemas-microsoft-com:office:excel\" ");//excel sheet line
        sbTop.Append("<xml><x:ExcelWorkbook><x:ExcelWorksheets><x:ExcelWorksheet><x:Name>" + oDt.TableName + "</x:Name><x:WorksheetOptions>");
        sbTop.Append("<x:ProtectStructure>False</x:ProtectStructure><x:ProtectWindows>False</x:ProtectWindows></x:ExcelWorkbook></xml>");
        sbTop.Append("<![endif]--></head><body><table>");
        string bottom = "</table></body></html>";
        StringBuilder sb = new StringBuilder();
        //Header
        sb.Append("<tr style='font-weight:bold'>");
        for (int i = 0; i < oDt.Columns.Count; i++)
        {
            sb.Append("<td>" + oDt.Columns[i].ColumnName + "</td>");
        }
        sb.Append("</tr>");
        //Items 
        double number;
        for (int x = 0; x < oDt.Rows.Count; x++)
        {
            if (x % 2 == 0)
            {
                //sb.Append("<tr style='background-color:#e0e4ee'>");
                sb.Append("<tr>");
            }
            else
            {
                sb.Append("<tr>");
            }
            for (int i = 0; i < oDt.Columns.Count; i++)
            {
                if (double.TryParse(oDt.Rows[x][i].ToString(), out number))
                {
                    if (Convert.ToString(oDt.Rows[x][i]).Length > 10) //Why we are checking for length > 15//Beacuse after 15 digit xls Will Concate multiple '0'
                    {
                        sb.Append("<td>" + "`" + oDt.Rows[x][i] + "</td>");//adding apostrophe to convert as string 
                    }
                    else
                    {
                        sb.Append("<td>" + oDt.Rows[x][i] + "</td>");
                    }
                }
                else
                {
                    sb.Append("<td>" + oDt.Rows[x][i] + "</td>");
                }
            }
            sb.Append("</tr>");
        }
        string SSxml = sbTop.ToString() + sb.ToString() + bottom;
        return SSxml;
    }

	
    public string GetApprovalForm(string TPACode, string status)
    {
        switch (TPACode)
        {
            case "TTKBNG":
            case "TTKCHE":
            case "TTK001":
                return "AuthorizationLetter_ttk.aspx";

            case "RAKSHA":
                return "AuthorizationLetter_Raksha.aspx";

            case "MEDSAVE":
                return "AuthorizationLetter_Medsave.aspx";

            case "GENINS":
                return "AuthorizationLetter_genins.aspx";

            case "BAJAJALLIANZ":
                return "AuthorizationLetter_BajajAllianj.aspx";

            case "MEDIBNG":
                return "AuthorizationLetter_Mediassist.aspx";
            case "UHCTPA":
                if (status.Equals("DENIED"))
                {
                    return "Denied_UHCTPA.aspx";
                }
                else if (status.Equals("NEED MORE INFO"))
                {
                    return "NEEDINFO_UHCTPA.aspx";
                }
                else
                {
                    return "AuthorizationLetter_UHC.aspx";
                }
                break;
            case "DHS":
                return "AuthorizationLetter_DHS.aspx";
                break;
            case "FHP001":
                return "AuthorizationLetter_FHPL.aspx";
            case "CGHS01":
                return "AuthLetter_CGHS.aspx";
                break;
            case "EMTS01":
                return "AuthLetter_emsl.aspx";
                break;
            case "VIPL01":
                return "AuthLetter_vipul.aspx";
                break;
            case "ECHS01":
                return "AuthLetter_ECHS.aspx";
                break;
            case "ICILOM":
                if (status.Equals("DENIED"))
                {
                    return "Denied_ICILOM.aspx";
                }
                else if (status.Equals("NEED MORE INFO"))
                {
                    return "NEEDINFO_ICILOM.aspx";
                }
                else
                {
                    return "AuthLetter_ICI_Lom.aspx";
                }
                break;
            case "T_12860":
                return "AuthLetter_T_12860.aspx";
                break;
            //case "T_15020":
            //    return "AuthLetter_T_15020.aspx";
            //    break;
            default:
                return "AuthorizationLetter.aspx";

        }
    }

    public ListItem[] GetPresentIllnessCause()
    {
        ListItem[] IllnessCause = new ListItem[6];
        IllnessCause[0] = new ListItem("Alcohol", "0");
        IllnessCause[1] = new ListItem("Intentional self poisoning or injury", "1");
        IllnessCause[2] = new ListItem("Pregnancy related", "2");
        IllnessCause[3] = new ListItem("Drug/Substance abuse", "3");
        IllnessCause[4] = new ListItem("Road Traffic Accident ", "4");
        IllnessCause[5] = new ListItem("None of These", "5");

        //IllnessCause[1] = new ListItem("H.I.V", "1");
        //IllnessCause[2] = new ListItem("Congenital external disease", "2");
        //IllnessCause[3] = new ListItem("Infertility", "3");
        //IllnessCause[6] = new ListItem("Cosmetic Surgery", "6");
        //IllnessCause[7] = new ListItem("None of These", "7");
        return IllnessCause;
    }

    public ListItem[] GetTypeofAnesthesia()
    {
        ListItem[] Anesthesia = new ListItem[4];
        Anesthesia[0] = new ListItem("GA", "0");
        Anesthesia[1] = new ListItem("LA", "1");
        Anesthesia[2] = new ListItem("SA", "2");
        Anesthesia[3] = new ListItem("EA", "3");
        return Anesthesia;
    }

    public void GetCGHSECHSData()
    {
        HelperDAL ObjHelperDAL = new HelperDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjHelperDAL.GetCGHSECHSData();
            string cachekey = "AllCGHSData";
            HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            ObjHelperDAL = null;
        }
    }

    public DataTable GetDataTableGiveSql(string selectQuery)
    {
        HelperDAL ObjHelperDAL = new HelperDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjHelperDAL.GetDataTableGiveSql(selectQuery);
        }
        catch (Exception ex)
        {

            throw ex;
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
        return dt;
    }

    public ListItem[] GetTpastatus()
    {
        ListItem[] status = new ListItem[15];
        //status[0] = new ListItem("NEED MORE INFO", "1");
        status[0] = new ListItem("RAISE QUERY", "1");
        status[1] = new ListItem("APPROVED", "2");
        status[2] = new ListItem("REJECT", "3");
        status[3] = new ListItem("ENHANCED", "4");
        status[4] = new ListItem("RECOMMENDED", "5");
        status[5] = new ListItem("NOT ENTITLED", "6");
        status[6] = new ListItem("ACKNOWLEDGED", "7");
        status[7] = new ListItem("NO COMMENT", "8");

        status[8] = new ListItem("CASHLESS REQUEST", "9");
        status[9] = new ListItem("INFO SUBMITTED", "10");
        status[10] = new ListItem("CANCELLED", "11");

        status[11] = new ListItem("WAIT FOR PAYER APPROVAL", "12");
        status[12] = new ListItem("VALIDATED", "13");
        status[13] = new ListItem("ENHANCE-DENIED", "14");
        status[14] = new ListItem("EMERGENCY APPROVED", "15");
        return status;
    }

    public ListItem[] GetHospitalStatus()
    {
        ListItem[] status = new ListItem[10];
        status[0] = new ListItem("SUBMITTED", "1");
        status[1] = new ListItem("EMERGENCY", "2");
        status[2] = new ListItem("INFO SUBMITTED", "3");
        status[3] = new ListItem("ENHANCE", "4");
        status[4] = new ListItem("RECONSIDER", "5");
        status[5] = new ListItem("REFERRAL", "6");

        status[6] = new ListItem("ACCEPTED", "7");
        status[7] = new ListItem("NEED MORE INFO", "8");
        status[8] = new ListItem("DENIED", "9");
        status[9] = new ListItem("CANCEL", "10");
        return status;
    }

    public ListItem[] GetAllTpaHospitalStatus()
    {
        ListItem[] status = new ListItem[28];
        status[0] = new ListItem("SUBMITTED", "1");
        status[1] = new ListItem("EMERGENCY", "2");
        status[2] = new ListItem("INFO SUBMITTED", "3");
        status[3] = new ListItem("ENHANCE", "4");
        status[4] = new ListItem("RECONSIDER", "5");
        status[5] = new ListItem("REFERRAL", "6");

        status[6] = new ListItem("ACCEPTED", "7");
        status[7] = new ListItem("NEED MORE INFO", "8");
        status[8] = new ListItem("DENIED", "9");
        status[9] = new ListItem("CANCEL", "10");

        status[10] = new ListItem("NEED MORE INFO", "11");
        status[11] = new ListItem("APPROVED", "12");
        status[12] = new ListItem("DENIED", "13");
        status[13] = new ListItem("ENHANCED", "14");
        status[14] = new ListItem("RECOMMENDED", "15");
        status[15] = new ListItem("NOT ENTITLED", "16");
        status[16] = new ListItem("ACKNOWLEDGED", "17");
        status[17] = new ListItem("NO COMMENT", "18");

        status[18] = new ListItem("CASHLESS REQUEST", "19");
        status[19] = new ListItem("INFO SUBMITTED", "20");
        status[20] = new ListItem("CANCELLED", "21");

        status[21] = new ListItem("WAIT FOR PAYER APPROVAL", "22");
        status[22] = new ListItem("VALIDATED", "23");
        status[23] = new ListItem("ENHANCE-DENIED", "24");
        status[24] = new ListItem("EMERGENCY APPROVED", "25");
        status[25] = new ListItem("PRE-VALIDATED", "26");
        status[26] = new ListItem("APPROVED-CMO", "27");
        status[27] = new ListItem("APPROVED-CLAIMS HEAD", "28");

        return status;
    }

    //added by Nithya on 10-12-2013
    public ListItem[] GetAllPreAuthStatus()
    {
        ListItem[] status = new ListItem[18];

        status[0] = new ListItem("Select PreAuth Status");
        status[1] = new ListItem("EMERGENCY", "1");
        status[2] = new ListItem("SUBMITTED", "2");
        status[3] = new ListItem("INFO SUBMITTED", "3");
        status[4] = new ListItem("CANCEL", "4");
        status[5] = new ListItem("ENHANCE", "5");
        status[6] = new ListItem("RECONSIDER", "6");
        status[7] = new ListItem("VALIDATED", "7");
        status[8] = new ListItem("APPROVED", "8");
        status[9] = new ListItem("ENHANCED", "9");
        status[10] = new ListItem("DENIED", "10");
        status[11] = new ListItem("ENHANCE-DENIED", "11");
        status[12] = new ListItem("CANCELLED", "12");
        status[13] = new ListItem("REFERRAL", "13");
        status[14] = new ListItem("NEED MORE INFO", "14");
        status[15] = new ListItem("APPROVED-CMO", "15");
        status[16] = new ListItem("DENIED-CMO", "16");
        status[17] = new ListItem("CANCELLED-CLAIMSHEAD", "17");

        return status;
    }

    //added by Nithya on 10-12-2013
    public ListItem[] GetAllClaimsStatus()
    {
        ListItem[] status = new ListItem[14];

        status[0] = new ListItem("Select Claims Status");
        status[1] = new ListItem("SUBMITTED", "2");
        status[2] = new ListItem("INFO SUBMITTED", "3");
        status[3] = new ListItem("RECONSIDER", "6");
        status[4] = new ListItem("PRE-VALIDATED", "7");
        status[5] = new ListItem("APPROVED", "8");
        status[6] = new ListItem("DENIED", "10");
        status[7] = new ListItem("APPROVED-CLAIMS HEAD", "21");
        status[8] = new ListItem("DENIED-CLAIMS HEAD", "22");
        status[9] = new ListItem("NEED MORE INFO", "14");
        status[10] = new ListItem("NEED MORE INFO-CLAIMS HEAD", "23");
        status[11] = new ListItem("APPROVED-CMO", "15");
        status[12] = new ListItem("DENIED-CMO", "16");
        status[13] = new ListItem("REFERRAL", "24");

        return status;
    }

    public ListItem[] GetFMStatus()
    {
        ListItem[] FMStatus = new ListItem[4];

        FMStatus[0] = new ListItem("Select Status");
        FMStatus[1] = new ListItem("PAID");
        FMStatus[2] = new ListItem("UNPAID");
        FMStatus[3] = new ListItem("NEFT RETURN"); //new ListItem("CANCELLED");
        return FMStatus;
    }

    public DataTable GetRefNOValidatorID(string refno, string hid)
    {
        DataTable dt = null;
        HelperDAL HelperDAL = new HelperDAL();
        try
        {
            dt = HelperDAL.GetRefNOValidatorID(refno, hid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;

    }

    public ListItem[] GetTATPreauth()
    {
        ListItem[] TATPreauth = new ListItem[6];

        TATPreauth[0] = new ListItem("Select PreAuth TAT");
        TATPreauth[1] = new ListItem("0 to 2 hour", "0-2");
        TATPreauth[2] = new ListItem("2 to 4 hour", "2-4");
        TATPreauth[3] = new ListItem("4 to 6 hour", "4-6");
        TATPreauth[4] = new ListItem("6 to 10 hour", "6-10");
        TATPreauth[5] = new ListItem("> 10 hour", "10-1440");
        return TATPreauth;
    }

    public ListItem[] GetTATClaims()
    {
        ListItem[] GetTATClaims = new ListItem[6];

        GetTATClaims[0] = new ListItem("Select Claims TAT");
        GetTATClaims[1] = new ListItem("< 7 Days", "0-7");
        GetTATClaims[2] = new ListItem("7 to 15 Days", "7-15");
        GetTATClaims[3] = new ListItem("15 to 21 Days", "15-21");
        GetTATClaims[4] = new ListItem("21 to 30 Days", "21-30");
        GetTATClaims[5] = new ListItem("> 30 Days", "30-365");
        return GetTATClaims;
    }

    public ListItem[] GetQueryPending()
    {
        ListItem[] GetQueryPend = new ListItem[5];
        GetQueryPend[0] = new ListItem("Select");
        GetQueryPend[1] = new ListItem("1 to 2 Days", "1-2");
        GetQueryPend[2] = new ListItem("2 to 3 Days", "2-3");
        GetQueryPend[3] = new ListItem("3 to 5 Days", "3-5");
        GetQueryPend[4] = new ListItem("> 5 Days", "5-365");
        return GetQueryPend;
    }

    public ListItem[] GetCaste()
    {
        ListItem[] LeaveStatus = new ListItem[8];
        LeaveStatus[0] = new ListItem("Select", "0");
        LeaveStatus[1] = new ListItem("General");
        LeaveStatus[2] = new ListItem("OBC");
        LeaveStatus[3] = new ListItem("SC");
        LeaveStatus[4] = new ListItem("ST");
        LeaveStatus[5] = new ListItem("FC");
        LeaveStatus[6] = new ListItem("BC");
        LeaveStatus[7] = new ListItem("MBC");
        return LeaveStatus;
    }

    public ListItem[] GetMetroCity()
    {
        ListItem[] City = new ListItem[9];
        City[0] = new ListItem("HYDERABAD");
        City[1] = new ListItem("COIMBATORE");
        City[2] = new ListItem("BANGALORE");
        City[3] = new ListItem("CHENNAI");
        City[4] = new ListItem("DELHI");
        City[5] = new ListItem("PUNE");
        City[6] = new ListItem("KOLKATA");
        City[7] = new ListItem("MUMBAI");
        City[8] = new ListItem("MANGALORE");
        return City;
    }

    public string[] GetPPNInt()
    {
        string[] tpacode = { "UHCTPA", "DEMOTPA", "MEDIBNG" };
        return tpacode;
    }

    public ListItem[] GetEducation()
    {
        ListItem[] Education = new ListItem[19];
        Education[0] = new ListItem("Select");
        Education[1] = new ListItem("MBBS");
        Education[2] = new ListItem("BDS");
        Education[3] = new ListItem("BAMS");
        Education[4] = new ListItem("BHMS");
        Education[5] = new ListItem("BUMS");
        Education[6] = new ListItem("BNYS");
        Education[7] = new ListItem("BPT");
        Education[8] = new ListItem("MD");
        Education[9] = new ListItem("MS");
        Education[10] = new ListItem("M.Ch");
        Education[11] = new ListItem("DNB");
        Education[12] = new ListItem("Dip");
        Education[13] = new ListItem("DM");
        Education[14] = new ListItem("FCPS");
        Education[15] = new ListItem("MCPS");
        Education[16] = new ListItem("PhD");
        Education[17] = new ListItem("MPT");
        Education[18] = new ListItem("MDS");
        Education[18] = new ListItem("Others");
        return Education;
    }

    public ListItem[] GetHigherEducation()
    {
        ListItem[] HigherEducation = new ListItem[12];
        HigherEducation[0] = new ListItem("Select");
        HigherEducation[1] = new ListItem("MD");
        HigherEducation[2] = new ListItem("MS");
        HigherEducation[3] = new ListItem("M.Ch");
        HigherEducation[4] = new ListItem("DNB");
        HigherEducation[5] = new ListItem("Dip");
        HigherEducation[6] = new ListItem("DM");
        HigherEducation[7] = new ListItem("FCPS");
        HigherEducation[8] = new ListItem("MCPS");
        HigherEducation[9] = new ListItem("PhD");
        HigherEducation[10] = new ListItem("MPT");
        HigherEducation[11] = new ListItem("MDS");
        return HigherEducation;
    }

    public void EmailGenerator1(string sentas, string smtphost, int smtpport, string smtpuser, string smtppasswd, string to, string cc, string subject, string message)
    {
        MailMessage mail = new MailMessage();
        mail.From = new MailAddress(sentas);
        mail.To.Add(to);
        if (cc.Length > 3)
        {
            mail.CC.Add(cc);
        }
        mail.Subject = subject;
        mail.Body = message;

        SmtpClient smtp = new SmtpClient(smtphost, smtpport);
        smtp.Credentials = new NetworkCredential(smtpuser, smtppasswd);
        smtp.EnableSsl = true;
        try
        {
            smtp.Send(mail);
        }
        catch (Exception ex)
        {
            ex.ToString();
        }

    }

    public ListItem[] GetStateName()
    {
        ListItem[] StateName = new ListItem[35];
        StateName[0] = new ListItem("Select State");
        StateName[1] = new ListItem("ANDHRA PRADESH");
        StateName[2] = new ListItem("ARUNACHAL PRADESH");
        StateName[3] = new ListItem("ASSAM");
        StateName[4] = new ListItem("BIHAR");
        StateName[5] = new ListItem("CHHATTISGARH");
        StateName[6] = new ListItem("GUJARAT");
        StateName[7] = new ListItem("HARYANA");
        StateName[8] = new ListItem("HIMACHAL PRADESH");
        StateName[9] = new ListItem("JAMMU AND KASHMIR");
        StateName[10] = new ListItem("JHARKHAND");
        StateName[11] = new ListItem("KARNATAKA");
        StateName[12] = new ListItem("KERALA");
        StateName[13] = new ListItem("MADHYA PRADESH");
        StateName[14] = new ListItem("MAHARASHTRA");
        StateName[15] = new ListItem("MANIPUR");
        StateName[16] = new ListItem("MEGHALAYA");
        StateName[17] = new ListItem("MIZORAM");
        StateName[18] = new ListItem("NAGALAND");
        StateName[19] = new ListItem("ORISSA");
        StateName[20] = new ListItem("PUNJAB");
        StateName[21] = new ListItem("RAJASTHAN");
        StateName[22] = new ListItem("SIKKIM");
        StateName[23] = new ListItem("TAMIL NADU");
        StateName[24] = new ListItem("TRIPURA");
        StateName[25] = new ListItem("UTTAR PRADESH");
        StateName[26] = new ListItem("UTTRANCHAL");
        StateName[27] = new ListItem("WEST BENGAL");
        StateName[28] = new ListItem("ANDAMAN AND NICOBAR");
        StateName[29] = new ListItem("DADRA & NAGAR HAVELI");
        StateName[30] = new ListItem("DAMAN & DIU");
        StateName[31] = new ListItem("GOA");
        StateName[32] = new ListItem("LAKSHADWEEP");
        StateName[33] = new ListItem("PONDICHERRY");
        StateName[34] = new ListItem("CHANDIGARH");
        return StateName;
    }

    public ListItem[] GetHospitalType()
    {
        ListItem[] HospitalType = new ListItem[4];
        HospitalType[0] = new ListItem("Corporate", "1");
        HospitalType[1] = new ListItem("Government", "2");
        HospitalType[2] = new ListItem("Diagnostic", "3");
        HospitalType[3] = new ListItem("Pharmacy", "4");
        return HospitalType;
    }

    public ListItem[] GetGeneralDept()
    {
        ListItem[] Dept = new ListItem[41];
        Dept[0] = new ListItem("Select Department", "0");
        Dept[1] = new ListItem("Accounts & Finance", "1");
        Dept[2] = new ListItem("Customer Relations", "2");
        Dept[3] = new ListItem("Customer Technical Support", "3");
        Dept[4] = new ListItem("General Administration", "4");
        Dept[5] = new ListItem("House Keeping", "5");
        Dept[6] = new ListItem("Human Resource & Recruitment", "6");
        Dept[7] = new ListItem("Investor Relations", "7");
        Dept[8] = new ListItem("IT Administration", "8");
        Dept[9] = new ListItem("Legal", "9");
        Dept[10] = new ListItem("Marketing & Corporate Relations", "10");
        Dept[11] = new ListItem("Operations", "11");
        Dept[12] = new ListItem("Production/Engineering", "12");
        Dept[13] = new ListItem("Purchase, Supply-Chain", "13");
        Dept[14] = new ListItem("Research & Development", "14");
        Dept[15] = new ListItem("Sales & Business Development", "15");
        Dept[16] = new ListItem("Technology Hardware Development", "16");
        Dept[17] = new ListItem("Technology Software Development", "17");
        Dept[18] = new ListItem("Press Relations", "18");
        Dept[19] = new ListItem("Technical Maintenance", "19");
        Dept[20] = new ListItem("Insurance Operations", "20");
        Dept[21] = new ListItem("Top Management", "21");
        Dept[22] = new ListItem("Medical Services", "22");
        Dept[23] = new ListItem("Medical Services Planning and Commissioning", "23"); // New Departments: Cocoon
        Dept[24] = new ListItem("Operations and Strategy", "24");
        Dept[25] = new ListItem("Project Coordination", "25");
        Dept[26] = new ListItem("Project Planning and Budget", "26");
        Dept[27] = new ListItem("Project Execution", "27");
        Dept[28] = new ListItem("Protocols and Public Relations", "28");
        Dept[29] = new ListItem("Systems Protocol and IT", "29");
        Dept[30] = new ListItem("Clinical-Obs and  Gynae", "30");
        Dept[31] = new ListItem("Clinical-Emergency", "31");
        Dept[32] = new ListItem("Clinical-Neonatology", "32");
        Dept[33] = new ListItem("Clinical-Anesthesia", "33");
        Dept[34] = new ListItem("Clinical-Dermatology", "34");
        Dept[35] = new ListItem("Clinical-Dietetics", "35");
        Dept[36] = new ListItem("Nursing", "36");
        Dept[37] = new ListItem("Medical Technician", "37");
        Dept[38] = new ListItem("Facility Maintenance Services", "38");
        Dept[39] = new ListItem("Food and Beverage", "39");
        Dept[40] = new ListItem("Retail", "40");

        return Dept;
    }

    public ListItem[] GetEmployeeType()
    {
        ListItem[] EmpType = new ListItem[7];
        EmpType[0] = new ListItem("Full-Time Permanent", "0");
        EmpType[1] = new ListItem("Part-Time Permanent", "1");
        EmpType[2] = new ListItem("Full-Time Contract", "2");
        EmpType[3] = new ListItem("Part-Time Contract", "3");
        EmpType[4] = new ListItem("Full-Time Trainee", "4");
        EmpType[5] = new ListItem("Part-Time Trainee", "5");
        EmpType[6] = new ListItem("On Probation", "6");


        return EmpType;
    }

    public ListItem[] PanCardType()
    {
        ListItem[] Pan = new ListItem[3];
        Pan[0] = new ListItem("Permanent", "00");
        Pan[1] = new ListItem("Temporary", "01");
        Pan[2] = new ListItem("Corporate", "02");
        return Pan;
    }

    public ListItem[] GetPackagePriority()
    {
        ListItem[] PackagePriority = new ListItem[3];
        PackagePriority[0] = new ListItem(" Select Package Priority", "0");
        PackagePriority[1] = new ListItem("Planned");
        PackagePriority[2] = new ListItem("Emergency");
        return PackagePriority;
    }

    public ListItem[] GetEmploymentStatus()
    {
        ListItem[] EmploymentStatus = new ListItem[3];
        EmploymentStatus[0] = new ListItem(" Select Employment Status", "0");
        EmploymentStatus[1] = new ListItem("Employee");
        EmploymentStatus[2] = new ListItem("Ex-Employee");
        return EmploymentStatus;
    }

    public void GetStatus(string UserRole)
    {
        objHelperDAL = new HelperDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objHelperDAL.GetStatus(UserRole);
            string cachkey = "RequestStatus_" + UserRole;
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            objHelperDAL = null;
        }
    }

    public DataTable GetMedicalSpecialities()
    {
        DataTable dt = null;
        try
        {
            objHelperDAL = new HelperDAL();
            dt = objHelperDAL.GetMedicalSpecialities();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objHelperDAL != null)
            {
                objHelperDAL = null;
            }
        }
        return dt;
    }

    public ListItem[] GetInventoryItemType()
    {
        ListItem[] Ls = new ListItem[4];
        Ls[0] = new ListItem("Select Item Type");
        Ls[1] = new ListItem("LAB EQUIPMENT");
        Ls[2] = new ListItem("PROMOTIONAL MATERIALS");
        Ls[3] = new ListItem("GENERAL AND ADMINISTRATIVE");
        return Ls;
    }

    public int EmailGenerator_Platform(string to, string subject, string message,string Platform)
    {
        string emailsentas = "";
        string smtphost = "";
        int smtpport = 0;
        string smtpuser = "";
        string smtppass = "";
        string CredentialReq = "YES";
        string enableSSL = "YES";

        DataTable dt = null;
        string entitycode = HttpContext.Current.Session["entitycode"].ToString();

        string cachkey = entitycode + "_" + Platform + "_EmailSMS";
        if (HttpContext.Current.Cache[cachkey] == null)
        {
            CreatePayerEmailID_Cache(entitycode, Platform);
        }
        dt = (DataTable)HttpContext.Current.Cache[cachkey];
        if (dt != null)
        {
            emailsentas = Convert.ToString(dt.Rows[0]["ESENTAS"]);
            smtphost = Convert.ToString(dt.Rows[0]["SMTPHOST"]);
            smtpport = Convert.ToInt16(dt.Rows[0]["SMTPPORT"]);
            smtpuser = Convert.ToString(dt.Rows[0]["SMTPUSER"]);
            smtppass = Convert.ToString(dt.Rows[0]["SMTPPASS"]);
        }
        else
        {
            string cachkey1 = "HSPRINT_" + Platform + "_EmailSMS";
            if (HttpContext.Current.Cache[cachkey1] == null)
            {
                CreateHSPRINTEmailSms_Cache(Platform);
            }
            dt = (DataTable)HttpContext.Current.Cache[cachkey1];
            if (dt != null)
            {
                emailsentas = Convert.ToString(dt.Rows[0]["ESENTAS"]);
                smtphost = Convert.ToString(dt.Rows[0]["SMTPHOST"]);
                smtpport = Convert.ToInt16(dt.Rows[0]["SMTPPORT"]);
                smtpuser = Convert.ToString(dt.Rows[0]["SMTPUSER"]);
                smtppass = Convert.ToString(dt.Rows[0]["SMTPPASS"]);
            }
            else
            {
                emailsentas = ConfigurationManager.AppSettings["fromMailID"];
                smtphost = ConfigurationManager.AppSettings["SMTP"];
                smtpport = Convert.ToInt16(ConfigurationManager.AppSettings["SMTPPort"]);
                smtpuser = ConfigurationManager.AppSettings["Credential-ID"];
                smtppass = ConfigurationManager.AppSettings["Credential-PWD"];
                CredentialReq = ConfigurationManager.AppSettings["Credential-req"];
                enableSSL = ConfigurationManager.AppSettings["SSL"];
            }
        }
        
        int result = 0;
        MailMessage mail = new MailMessage();
        mail.From = new MailAddress(emailsentas);
        mail.To.Add(to);

        mail.Subject = subject;
        mail.Body = message;

        SmtpClient smtp = new SmtpClient(smtphost, smtpport);
        if (CredentialReq.ToUpper() == "YES")
        {
            smtp.Credentials = new NetworkCredential(smtpuser, smtppass);
        }
        if (enableSSL.ToUpper() == "YES")
        {
            smtp.EnableSsl = true;
        }

        try
        {
            smtp.Send(mail);
            result = 1;
        }
        catch (Exception ex)
        {
            result = 0;
        }
        finally
        {
        }
        return result;
    }

    public void CreateHSPRINTEmailSms_Cache(string Platform)
    {
        HelperDAL ObjHelperDAL = new HelperDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjHelperDAL.CreateHSPRINTEmailSms_Cache(Platform);
            if (dt.Rows.Count > 0)
            {
                string cachkey = "HSPRINT_" + Platform + "_EmailSMS";
                HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(100));
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            ObjHelperDAL = null;
        }
    }

    public void CreatePayerEmailID_Cache(string EntityCode, string Platform)
    {
        HelperDAL ObjHelperDAL = new HelperDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjHelperDAL.CreatePayerEmailID_Cache(EntityCode, Platform);
            if (dt.Rows.Count > 0)
            {
                string cachkey = EntityCode + "_" + Platform + "_EmailSMS";
                HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(100));
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            ObjHelperDAL = null;
        }
    }

    public void EmpanelmentProviders()
    {
        HelperDAL ObjHelperDAL = new HelperDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjHelperDAL.EmpanelmentProviders();
            if (dt.Rows.Count > 0)
            {
                string cachkey = "EmpanelmentProviders";
                HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromSeconds(30));
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            ObjHelperDAL = null;
        }
    }

    public void CreateHospAffPayerCache(string entitycode)
    {
        HelperDAL ObjHelperDAL = new HelperDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjHelperDAL.CreateHospAffPayerCache(entitycode);
            if (dt.Rows.Count > 0)
            {
                string cacheKey = entitycode + "_AFF";
                HttpRuntime.Cache.Insert(cacheKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            ObjHelperDAL = null;
        }
    }

    #region JobRolesByDepartment
    public ListItem[] GetJobRole(string value)
    {
        switch (value)
        {
            case "1":
                return JobRoles_1();
                break;
            case "2":
                return JobRoles_2();
                break;
            case "3":
                return JobRoles_3();
                break;
            case "4":
                return JobRoles_4();
                break;
            case "5":
                return JobRoles_5();
                break;
            case "6":
                return JobRoles_6();
                break;
            case "7":
                return JobRoles_7();
                break;
            case "8":
                return JobRoles_8();
                break;
            case "9":
                return JobRoles_9();
                break;

            case "10":
                return JobRoles_10();
                break;
            case "11":
                return JobRoles_11();
                break;
            case "12":
                return JobRoles_12();
                break;
            case "13":
                return JobRoles_13();
                break;
            case "14":
                return JobRoles_14();
                break;
            case "15":
                return JobRoles_15();
                break;
            case "16":
                return JobRoles_16();
                break;

            case "17":
                return JobRoles_17();
                break;
            case "18":
                return JobRoles_18();
                break;
            case "19":
                return JobRoles_19();
                break;
            case "20":
                return JobRoles_20();
                break;
            case "21":
                return JobRoles_21();
                break;
            case "22":
                return JobRoles_22();
                break;
            case "23":
                return JobRoles_23();
                break;
            case "24":
                return JobRoles_24();
                break;
            case "25":
                return JobRoles_25();
                break;
            case "26":
                return JobRoles_26();
                break;
            case "27":
                return JobRoles_27();
                break;
            case "28":
                return JobRoles_28();
                break;
            case "29":
                return JobRoles_29();
                break;
            case "30":
                return JobRoles_30();
                break;
            case "31":
                return JobRoles_31();
                break;

            case "32":
                return JobRoles_32();
                break;
            case "33":
                return JobRoles_33();
                break;
            case "34":
                return JobRoles_34();
                break;
            case "35":
                return JobRoles_35();
                break;
            case "36":
                return JobRoles_36();
                break;
            case "37":
                return JobRoles_37();
                break;
            case "38":
                return JobRoles_38();
                break;

            case "39":
                return JobRoles_39();
                break;
            case "40":
                return JobRoles_40();
                break;
            default:
                return GetDefaultJobRoles();
                break;
        }
    }

    public ListItem[] JobRoles_1()
    {
        ListItem[] Role = new ListItem[33];
        Role[0] = new ListItem("Accounts Exec./Accountant");
        Role[1] = new ListItem("Accounts Manager");
        Role[2] = new ListItem("Chartered Accountant");
        Role[3] = new ListItem("Cost Accountant");
        Role[4] = new ListItem("Financial Accountant");
        Role[5] = new ListItem("ICWA");
        Role[6] = new ListItem("Taxation(Direct) Manager");
        Role[7] = new ListItem("Taxation(Indirect) Manager");
        Role[8] = new ListItem("Credit / Control Executive");
        Role[9] = new ListItem("Credit / Control Manager");
        Role[10] = new ListItem("Finance / Budgeting Manager");
        Role[11] = new ListItem("Finance Exec");
        Role[12] = new ListItem("Financial Analyst");
        Role[13] = new ListItem("Manager - Finance");
        Role[14] = new ListItem("GM - Accounts");
        Role[15] = new ListItem("GM - Budget");
        Role[16] = new ListItem("GM - Finance");
        Role[17] = new ListItem("Head - Finance");
        Role[18] = new ListItem("Assistant Financial Analyst");
        Role[19] = new ListItem("Assistant Manager - Finance");
        Role[20] = new ListItem("Senior Financial Analyst");
        Role[21] = new ListItem("Senior Manager - Finance");
        Role[22] = new ListItem("Senior Manager - Accounts ");
        Role[23] = new ListItem("Senior Chartered Accountant");
        Role[24] = new ListItem("Senior Manager - Accounts and Finance");
        Role[25] = new ListItem("Manager - Accounts and Finance");
        Role[26] = new ListItem("Manager - Budget");
        Role[27] = new ListItem("Senior Manager - Budget");
        Role[28] = new ListItem("Assistant Manager - Accounts and Finance");
        Role[29] = new ListItem("Deputy Manager - Accounts and Finance");
        Role[30] = new ListItem("Senior Executive - Accounts and Finance");
        Role[31] = new ListItem("Junior Executive - Accounts and Finance");
        Role[32] = new ListItem("Trainee - Accounts and Finance");
        return Role;
    }
    public ListItem[] JobRoles_2()
    {
        ListItem[] Role = new ListItem[17];
        Role[0] = new ListItem("Customer Relations Manager");
        Role[1] = new ListItem("PR Manager");
        Role[2] = new ListItem("PR Executive");
        Role[3] = new ListItem("Senior PR  Manager");
        Role[4] = new ListItem("GM - Customer Relations");
        Role[5] = new ListItem("GM - PR");
        Role[6] = new ListItem("Head - PR");
        Role[7] = new ListItem("Deputy Manager-CRM");
        Role[8] = new ListItem("Assistant Manager-CRM");
        Role[9] = new ListItem("Assistant Manager-Value Add and Events");
        Role[10] = new ListItem("Senior Executive-CRM");
        Role[11] = new ListItem("Junior Executive-CRM");
        Role[12] = new ListItem("Trainee-CRM");
        Role[13] = new ListItem("Front Office Executive-CRM");
        Role[14] = new ListItem("Genie");
        Role[15] = new ListItem("Executive-CRM");
        Role[16] = new ListItem("Associate-CRM");
        return Role;
    }
    public ListItem[] JobRoles_3()
    {
        ListItem[] Role = new ListItem[6];
        Role[0] = new ListItem("Customer Support Engineer");
        Role[1] = new ListItem("GM-Tech. Support");
        Role[2] = new ListItem("Technical Support Manager");
        Role[3] = new ListItem("Head - Customer Support");
        Role[4] = new ListItem("AVP- IT Support");
        Role[5] = new ListItem("Assistant Manager - IT");
        return Role;
    }
    public ListItem[] JobRoles_4()
    {
        ListItem[] Role = new ListItem[9];
        Role[0] = new ListItem("Office Admin");
        Role[1] = new ListItem("General Administrator");
        Role[2] = new ListItem("Senior Office Admin");
        Role[3] = new ListItem("GM-Administration");
        Role[4] = new ListItem("Manager-Administration");
        Role[5] = new ListItem("Deputy Manager-Administration");
        Role[6] = new ListItem("Assistant Manager-Administration");
        Role[7] = new ListItem("Senior Executive-Administration");
        Role[8] = new ListItem("Junior Executive-Administration");
        return Role;
    }
    public ListItem[] JobRoles_5()
    {
        ListItem[] Role = new ListItem[8];

        Role[0] = new ListItem("Office Boy");
        Role[1] = new ListItem("Ward Boy");
        Role[2] = new ListItem("Cleaner");
        Role[3] = new ListItem("House keeping Incharge");
        Role[4] = new ListItem("Peon");
        Role[5] = new ListItem("Head Peon");
        Role[6] = new ListItem("Cook");
        Role[7] = new ListItem("Manager - House Keeping");
        return Role;
    }

    public ListItem[] JobRoles_6()
    {
        ListItem[] Role = new ListItem[27];
        Role[0] = new ListItem("HR Admin");
        Role[1] = new ListItem("Executive Secretary");
        Role[2] = new ListItem("Senior HR Manager");
        Role[3] = new ListItem("Trainee-HR");
        Role[4] = new ListItem("HR Executive");
        Role[5] = new ListItem("HR Manager");
        Role[6] = new ListItem("Industrial Relations/Personnel Manager");
        Role[7] = new ListItem("Management Trainee");
        Role[8] = new ListItem("Assistant HR Manager");
        Role[9] = new ListItem("External Consultant");
        Role[10] = new ListItem("Payroll/Compensation - Manager");
        Role[11] = new ListItem("Payroll/Compensation Executive");
        Role[12] = new ListItem("Receptionist/ Front Office Executive");
        Role[13] = new ListItem("Recruitment Manager");
        Role[14] = new ListItem("Training & Development - Head");
        Role[15] = new ListItem("Training & Development Executive");
        Role[16] = new ListItem("HR - Head");
        Role[17] = new ListItem("AVP - HR");
        Role[18] = new ListItem("VP - HR");
        Role[19] = new ListItem("GM - HR");
        Role[20] = new ListItem("Senior HR Executive");
        Role[21] = new ListItem("Assistant HR Executive");
        Role[22] = new ListItem("Recruitment Executive");
        Role[23] = new ListItem("Senior Recruitment Manager");
        Role[24] = new ListItem("Deputy Manager-HR");
        Role[25] = new ListItem("HR-Generalist");
        Role[26] = new ListItem("HR-Specialist");
        return Role;
    }
    public ListItem[] JobRoles_7()
    {
        ListItem[] Role = new ListItem[7];
        Role[0] = new ListItem("Investor Relations Manager");
        Role[1] = new ListItem("Investor PR Manager");
        Role[2] = new ListItem("Investor PR Executive");
        Role[3] = new ListItem("Senior Investor PR  Manager");
        Role[4] = new ListItem("GM - Investor Relations");
        Role[5] = new ListItem("Head - Investor Relations");
        Role[6] = new ListItem("AVP - Investor Relations");
        return Role;
    }
    public ListItem[] JobRoles_8()
    {
        ListItem[] Role = new ListItem[22];
        Role[0] = new ListItem("Database Administrator (DBA) -IT");
        Role[1] = new ListItem("Database Manager -IT");
        Role[2] = new ListItem("ERP, CRM - Functional Consultant -IT");
        Role[3] = new ListItem("ERP, CRM - Technical Consultant -IT");
        Role[4] = new ListItem("Manager-IT");
        Role[5] = new ListItem("Network Administrator");
        Role[6] = new ListItem("Manager EDP");
        Role[7] = new ListItem("Quality Assurance -IT Manager");
        Role[8] = new ListItem("Software Test Engineer");
        Role[9] = new ListItem("System Administrator");
        Role[10] = new ListItem("System Analyst/ Tech Architect -IT");
        Role[11] = new ListItem("Team Leader/ Technical Leader -IT");
        Role[12] = new ListItem("Technical Support Engineer");
        Role[13] = new ListItem("Web Master/ Web Site Manager");
        Role[14] = new ListItem("Senior Engineer -IT");
        Role[15] = new ListItem("Senior Support Engineer");
        Role[16] = new ListItem("Senior Web Master");
        Role[17] = new ListItem("Assistant Manager-IT");
        Role[18] = new ListItem("Deputy Manager-IT");
        Role[19] = new ListItem("Senior Executive-IT");
        Role[20] = new ListItem("Junior Executive-IT");
        Role[21] = new ListItem("Trainee-IT");
        return Role;
    }

    public ListItem[] JobRoles_9()
    {
        ListItem[] Role = new ListItem[13];

        Role[0] = new ListItem("Company Secretary");
        Role[1] = new ListItem("Trainee -Legal");
        Role[2] = new ListItem("Law Officer");
        Role[3] = new ListItem("Project Leader");
        Role[4] = new ListItem("Lawyer/ Attorney");
        Role[5] = new ListItem("Legal Advisor");
        Role[6] = new ListItem("Legal Assistant");
        Role[7] = new ListItem("Legal Consultant/ Solicitor");
        Role[8] = new ListItem("Legal Editor");
        Role[9] = new ListItem("Legal Head");
        Role[10] = new ListItem("Legal Services - Manager");
        Role[11] = new ListItem("Private Practitioner / Lawyer");
        Role[12] = new ListItem("Proof Reader (Law)");

        return Role;
    }

    public ListItem[] JobRoles_10()
    {
        ListItem[] Role = new ListItem[39];

        Role[0] = new ListItem("Account Manager - Direct Marketing");
        Role[1] = new ListItem("Brand Manager");
        Role[2] = new ListItem("Business Analyst");
        Role[3] = new ListItem("Business Consultant");
        Role[4] = new ListItem("Corporate Communications Manager");
        Role[5] = new ListItem("Corporate Communications Executive");
        Role[6] = new ListItem("Direct Marketing - Executive");
        Role[7] = new ListItem("Direct Marketing - Manager");
        Role[8] = new ListItem("Events/ Promotions Manager");
        Role[9] = new ListItem("Executive - Internet Marketing");
        Role[10] = new ListItem("GM-Marketing");
        Role[11] = new ListItem("GM-Business Alliances ");
        Role[12] = new ListItem("Market Research - Executive");
        Role[13] = new ListItem("Market Research - Manager");
        Role[14] = new ListItem("Marketing Manager");
        Role[15] = new ListItem("Trainee -Marketing");
        Role[16] = new ListItem("Market Research Executive");
        Role[17] = new ListItem("Market Research Manager");
        Role[18] = new ListItem("Manager - Media Buying");
        Role[19] = new ListItem("Manager - Media Planning");
        Role[20] = new ListItem("Other Advertising/ PR/ MR/DM");
        Role[21] = new ListItem("External Consultant");
        Role[22] = new ListItem("Product Manager/ Product Head");
        Role[23] = new ListItem("Public Relations - Executive");
        Role[24] = new ListItem("Telesales/Telemarketing Executive");
        Role[25] = new ListItem("Trainee - Business Development");
        Role[26] = new ListItem("VP-Marketing");
        Role[27] = new ListItem("VP-Business Alliances ");
        Role[28] = new ListItem("Senior Manager - Market Research");
        Role[29] = new ListItem("Market Research Manager");
        Role[30] = new ListItem("Executive - Media Buying");
        Role[31] = new ListItem("Executive - Media Planning");
        Role[32] = new ListItem("Other Marketing");
        Role[33] = new ListItem("GM-Business Development");
        Role[34] = new ListItem("Manager-Business Development");
        Role[35] = new ListItem("Deputy Manager-Business Development");
        Role[36] = new ListItem("Assistant Manager-Business Development");
        Role[37] = new ListItem("Senior Executive-Business Development");
        Role[38] = new ListItem("Junior Executive-Business Development");
        return Role;
    }
    public ListItem[] JobRoles_11()
    {
        ListItem[] Role = new ListItem[29];

        Role[0] = new ListItem("Operations -Head");
        Role[1] = new ListItem("Operations -GM");
        Role[2] = new ListItem("Operations Manager");
        Role[3] = new ListItem("Assistant Operations Manager");
        Role[4] = new ListItem("Senior Operations Manager");
        Role[5] = new ListItem("Operations -VP");
        Role[6] = new ListItem("Project Manager-Ops");
        Role[7] = new ListItem("Asst. Project Manager-Ops");
        Role[8] = new ListItem("Senior Project Manager-Ops");
        Role[9] = new ListItem("Asst. Manager-Ops");
        Role[10] = new ListItem("Manager-Ops");
        Role[11] = new ListItem("RCM-Asst. Manager");
        Role[12] = new ListItem("RCM-Executive");
        Role[13] = new ListItem("RCM-Manager");
        Role[14] = new ListItem("RCM-Senior Executive");
        Role[15] = new ListItem("Asst. Manager-Implementation");
        Role[16] = new ListItem("Senior Manager-Implementation");
        Role[17] = new ListItem("Manager-Implementation");
        Role[18] = new ListItem("GM-Implementation");
        Role[19] = new ListItem("Asst. Manager-Systems and Protocols");
        Role[20] = new ListItem("Senior Manager-Systems");
        Role[21] = new ListItem("Manager-Systems");
        Role[22] = new ListItem("GM-Planning");
        Role[23] = new ListItem("GM-Strategy");
        Role[24] = new ListItem("AGM-Planning");
        Role[25] = new ListItem("AGM-Strategy");
        Role[26] = new ListItem("GM-Products");
        Role[27] = new ListItem("GM-Planning and Strategy");
        Role[28] = new ListItem("Project Manager-Implementation");
        return Role;
    }

    public ListItem[] JobRoles_12()
    {
        ListItem[] Role = new ListItem[30];

        Role[0] = new ListItem("Design Engineer");
        Role[1] = new ListItem("Design Manager");
        Role[2] = new ListItem("Engineering Manager");
        Role[3] = new ListItem("Factory Head");
        Role[4] = new ListItem("Industrial Engineer");
        Role[5] = new ListItem("Product Development Executive");
        Role[6] = new ListItem("Product Development Manager");
        Role[7] = new ListItem("Production Manager");
        Role[8] = new ListItem("Project Manager-Production");
        Role[9] = new ListItem("Project Manager-Manufacturing");
        Role[10] = new ListItem("Project Manager-Maintenance");
        Role[11] = new ListItem("Service/Maintenance Supervisor");
        Role[12] = new ListItem("QA/QC Executive");
        Role[13] = new ListItem("QA/QC Manager");
        Role[14] = new ListItem("Workman/Foreman/Technician");
        Role[15] = new ListItem("Environment Engineer/Officer");
        Role[16] = new ListItem("Health-Officer");
        Role[17] = new ListItem("Health-Manager");
        Role[18] = new ListItem("Safety Officer ");
        Role[19] = new ListItem("Safety-Manager ");
        Role[20] = new ListItem("Head-Production");
        Role[21] = new ListItem("Head-Manufacturing");
        Role[22] = new ListItem("Head-Maintenance");
        Role[23] = new ListItem("Head-Regulatory Affairs");
        Role[24] = new ListItem("SBU Head");
        Role[25] = new ListItem("GM-Production");
        Role[26] = new ListItem("GM-Manufacturing");
        Role[27] = new ListItem("GM-Maintenance");
        Role[28] = new ListItem("GM-Regulatory Affairs");
        Role[29] = new ListItem("Profit Centre Head");
        return Role;
    }
    public ListItem[] JobRoles_13()
    {
        ListItem[] Role = new ListItem[17];

        Role[0] = new ListItem("Head - Procurement");
        Role[1] = new ListItem("GM - Procurement");
        Role[2] = new ListItem("Manager - Procurement");
        Role[3] = new ListItem("Assistant Manager - Procurement");
        Role[4] = new ListItem("Senior Manager - Procurement");
        Role[5] = new ListItem("VP - Procurement");
        Role[6] = new ListItem("AVP - Procurement");
        Role[7] = new ListItem("AGM - Procurement");
        Role[8] = new ListItem("GM-Materials");
        Role[9] = new ListItem("Manager-Purchase");
        Role[10] = new ListItem("Manager-Stores");
        Role[11] = new ListItem("Assistant Manager-Purchase");
        Role[12] = new ListItem("Assistant Manager-Supply Chain");
        Role[13] = new ListItem("Assistant Manager-Stores");
        Role[14] = new ListItem("In-Charge-Purchase");
        Role[15] = new ListItem("In-Charge-Stores");
        Role[16] = new ListItem("Pharmacist");
        return Role;
    }
    public ListItem[] JobRoles_14()
    {
        ListItem[] Role = new ListItem[9];

        Role[0] = new ListItem("Research Associate");
        Role[1] = new ListItem("Assitant Research Scientist");
        Role[2] = new ListItem("Assitant Scientific Manager");
        Role[3] = new ListItem("Scientific Manager");
        Role[4] = new ListItem("Senior Scientific Manager");
        Role[5] = new ListItem("Research Assistant");
        Role[6] = new ListItem("Technical Associate");
        Role[7] = new ListItem("Research Manager");
        Role[8] = new ListItem("Senior Research Scientist");

        return Role;
    }

    public ListItem[] JobRoles_15()
    {
        ListItem[] Role = new ListItem[35];

        Role[0] = new ListItem("Area Sales Manager");
        Role[1] = new ListItem("Branch Manager");
        Role[2] = new ListItem("Business Development Executive");
        Role[3] = new ListItem("Business Development Manager");
        Role[4] = new ListItem("Channel Sales Manager");
        Role[5] = new ListItem("Direct Sales Agent");
        Role[6] = new ListItem("International Business Dev. Manager");
        Role[7] = new ListItem("Key Accounts Manager");
        Role[8] = new ListItem("Medical Representative");
        Role[9] = new ListItem("National Sales Manager");
        Role[10] = new ListItem("Regional Sales Manager");
        Role[11] = new ListItem("Relationship Manager");
        Role[12] = new ListItem("Customer Accounts Manager");
        Role[13] = new ListItem("Business Analyst");
        Role[14] = new ListItem("Sales Executive");
        Role[15] = new ListItem("Sales Representative");
        Role[16] = new ListItem("Sales Promotion Manager");
        Role[17] = new ListItem("Trainee - Sales");
        Role[18] = new ListItem("Telesales/Telemarketing Executive");
        Role[19] = new ListItem("Head - Sales");
        Role[20] = new ListItem("GM - Sales");
        Role[21] = new ListItem("VP - Sales");
        Role[22] = new ListItem("AVP - Sales");
        Role[23] = new ListItem("Senior Manager - Sales");
        Role[24] = new ListItem("Senior Manager - BD");
        Role[25] = new ListItem("Senior Manager - Marketing");
        Role[26] = new ListItem("Senior Manager - Channel Sales");
        Role[27] = new ListItem("Assistant Manager - Sales");
        Role[28] = new ListItem("AGM - Sales");
        Role[29] = new ListItem("DGM - Sales");
        Role[30] = new ListItem("SVP - Sales");
        Role[31] = new ListItem("Territory  Manager - Sales");
        Role[32] = new ListItem("Lead Generator  - Sales");
        Role[33] = new ListItem("Senior Lead Generator  - Sales");
        Role[34] = new ListItem("Deputy Manager - Sales");

        return Role;
    }
    public ListItem[] JobRoles_16()
    {
        ListItem[] Role = new ListItem[24];

        Role[0] = new ListItem("Trainee-Hardware Development");
        Role[1] = new ListItem("Hardware Designer");
        Role[2] = new ListItem("Hardware Administrator");
        Role[3] = new ListItem("Project Leader-Hardware");
        Role[4] = new ListItem("Quality Assurance - Hardware");
        Role[5] = new ListItem("Hardware Test Engineer");
        Role[6] = new ListItem("System Administrator-Hardware");
        Role[7] = new ListItem("System Analyst-Hardware");
        Role[8] = new ListItem("Team Leader-Hardware");
        Role[9] = new ListItem("Technical Support Engineer-Hardware");
        Role[10] = new ListItem("Trainee-Hardware");
        Role[11] = new ListItem("Application Manager-Hardware");
        Role[12] = new ListItem("Customer Support Engineer-Hardware");
        Role[13] = new ListItem("Business Analyst-Hardware");
        Role[14] = new ListItem("Database Administrator (DBA)-Hardware");
        Role[15] = new ListItem("Database Architect/ Designer-Hardware");
        Role[16] = new ListItem("Hardware Engineer");
        Role[17] = new ListItem("Senior Hardware Engineer");
        Role[18] = new ListItem("Project Manager-Hardware");
        Role[19] = new ListItem("Assistant Hardware Engineer");
        Role[20] = new ListItem("Assistant Project Manager-Hardware");
        Role[21] = new ListItem("Assistant Project Leader-Hardware");
        Role[22] = new ListItem("Tech Architect-Hardware");
        Role[23] = new ListItem("Technical Leader-Hardware");
        return Role;
    }

    public ListItem[] JobRoles_17()
    {
        ListItem[] Role = new ListItem[62];

        Role[0] = new ListItem("Trainee-Software Development");
        Role[1] = new ListItem("Graphic Designer/ Animator");
        Role[2] = new ListItem("Network Administrator");
        Role[3] = new ListItem("Project Leader");
        Role[4] = new ListItem("Quality Assurance - Manager");
        Role[5] = new ListItem("Software Test Engineer");
        Role[6] = new ListItem("System Administrator");
        Role[7] = new ListItem("System Analyst");
        Role[8] = new ListItem("Team Leader");
        Role[9] = new ListItem("Technical Support Engineer");
        Role[10] = new ListItem("Trainee-QA");
        Role[11] = new ListItem("Web Master/ Web Site Manager");
        Role[12] = new ListItem("Customer Support Engineer");
        Role[13] = new ListItem("Business Analyst");
        Role[14] = new ListItem("Database Administrator (DBA)");
        Role[15] = new ListItem("Database Architect/ Designer");
        Role[16] = new ListItem("ERP, CRM - Functional Consultant");
        Role[17] = new ListItem("ERP, CRM - Technical Consultant");
        Role[18] = new ListItem("Software Engineer");
        Role[19] = new ListItem("Senior Software Engineer");
        Role[20] = new ListItem("Project Manager");
        Role[21] = new ListItem("Assistant Software Engineer");
        Role[22] = new ListItem("Assistant Project Manager");
        Role[23] = new ListItem("Assistant Project Leader");
        Role[24] = new ListItem("Asst. Technical Architect");
        Role[25] = new ListItem("Technical Architect");
        Role[26] = new ListItem("Senior Technical Architect");
        Role[27] = new ListItem("Chief Technical Architect");
        Role[28] = new ListItem("Principal Technical Architect");
        Role[29] = new ListItem("Chief Software Architect");
        Role[30] = new ListItem("AVP - Tech");
        Role[31] = new ListItem("Head - Tech");
        Role[32] = new ListItem("Database Architect");
        Role[33] = new ListItem("Senior Database Architect");
        Role[34] = new ListItem("Chief Database Architect");
        Role[35] = new ListItem("Principal Database Architect");
        Role[36] = new ListItem("Chief Solution Architect");
        Role[37] = new ListItem("QA Engineer");
        Role[38] = new ListItem("Senior QA Engineer");
        Role[39] = new ListItem("Application Engineer");
        Role[40] = new ListItem("Senior Application Engineer");
        Role[41] = new ListItem("Software Test Engineer");
        Role[42] = new ListItem("Asst. QA Lead");
        Role[43] = new ListItem("QA Lead");
        Role[44] = new ListItem("Senior QA Lead");
        Role[45] = new ListItem("Asst. Tech Lead");
        Role[46] = new ListItem("Senior Tech Lead");
        Role[47] = new ListItem("Tech Lead");
        Role[48] = new ListItem("Tech Writer");
        Role[49] = new ListItem("Asst. Tech Writer");
        Role[50] = new ListItem("Senior Tech Writer");
        Role[51] = new ListItem("Asst. System Analyst");
        Role[52] = new ListItem("Senior System Analyst");
        Role[53] = new ListItem("Functional Analyst");
        Role[54] = new ListItem("Asst. Functional Analyst");
        Role[55] = new ListItem("Senior Functional Analyst");
        Role[56] = new ListItem("Trainee-Software Engineer");
        Role[57] = new ListItem("Business Analyst - Technical");
        Role[58] = new ListItem("Senior Business Analyst - Technical");
        Role[59] = new ListItem("Manager-Functional");
        Role[60] = new ListItem("Project Manager-Functional");
        Role[61] = new ListItem("Project Manager-IT");
        return Role;
    }
    public ListItem[] JobRoles_18()
    {
        ListItem[] Role = new ListItem[3];
        Role[0] = new ListItem("Press Relations Manager");
        Role[1] = new ListItem("Senior Press Relations Manager");
        Role[2] = new ListItem("Press Relations Executive");
        return Role;
    }

    public ListItem[] JobRoles_19()
    {
        ListItem[] Role = new ListItem[5];
        Role[0] = new ListItem("Computer Technician");
        Role[1] = new ListItem("Power Technician");
        Role[2] = new ListItem("Radiology Machine Technician");
        Role[3] = new ListItem("Network Technician");
        Role[4] = new ListItem("Hardware Technician");

        return Role;
    }

    public ListItem[] JobRoles_20()
    {
        ListItem[] Role = new ListItem[18];

        Role[0] = new ListItem("Insurance Coordinator/helpdesk");
        Role[1] = new ListItem("Claims Validator");
        Role[2] = new ListItem("Claims Approver");
        Role[3] = new ListItem("Senior Validator");
        Role[4] = new ListItem("Senior Approver");
        Role[5] = new ListItem("Surveyor");
        Role[6] = new ListItem("Senior Surveyor");
        Role[7] = new ListItem("Policy Designer");
        Role[8] = new ListItem("Medical Officer-Health Insurance");
        Role[9] = new ListItem("Domain Specialist-Health Insurance");
        Role[10] = new ListItem("Senior Medical Officer-Health Insurance");
        Role[11] = new ListItem("Senior Domain Specialist-Health Insurance");
        Role[12] = new ListItem("Operations Manager-Health Insurance");
        Role[13] = new ListItem("Asst. Operations Manager-Health Insurance");
        Role[14] = new ListItem("Asst. Manager - Validation");
        Role[15] = new ListItem("Manager - Validation");
        Role[16] = new ListItem("Senior Manager - Validation");
        Role[17] = new ListItem("Team Lead - Domain Specialist");
        return Role;
    }

    public ListItem[] JobRoles_21()
    {
        ListItem[] Role = new ListItem[15];

        Role[0] = new ListItem("CEO");
        Role[1] = new ListItem("MD");
        Role[2] = new ListItem("Chief Information Officer");
        Role[3] = new ListItem("Director");
        Role[4] = new ListItem("Independent Director");
        Role[5] = new ListItem("President");
        Role[6] = new ListItem("CFO");
        Role[7] = new ListItem("Chief Legal Officer");
        Role[8] = new ListItem("President - HR");
        Role[9] = new ListItem("President - Technology");
        Role[10] = new ListItem("CTO");
        Role[11] = new ListItem("COO");
        Role[12] = new ListItem("Chief Marketing Officer");
        Role[13] = new ListItem("Chief Medical Officer");
        Role[14] = new ListItem("Executive Director");
        return Role;
    }

    public ListItem[] JobRoles_22()
    {
        ListItem[] Role = new ListItem[35];
        Role[0] = new ListItem("Accountant");
        Role[1] = new ListItem("Admin");
        Role[2] = new ListItem("Finance Manager");
        Role[3] = new ListItem("FrontDesk Executive");
        Role[4] = new ListItem("House Keeping Staff");
        Role[5] = new ListItem("Insurance Executive");
        Role[6] = new ListItem("IT Manager");
        Role[7] = new ListItem("Lab Clinician");
        Role[8] = new ListItem("Lab Technician");
        Role[9] = new ListItem("Nurse");
        Role[10] = new ListItem("Pharmacist");
        Role[11] = new ListItem("Ward Boy");
        Role[12] = new ListItem("Ward Manager");
        Role[13] = new ListItem("Administrative Officer");
        Role[14] = new ListItem("Business Development Executive");
        Role[15] = new ListItem("Driver");
        Role[16] = new ListItem("Front Office-Assistant");
        Role[17] = new ListItem("House Keeping Supervisor");
        Role[18] = new ListItem("HR Executive");
        Role[19] = new ListItem("IP Incharge");
        Role[20] = new ListItem("Maintenance Supervisor");
        Role[21] = new ListItem("Medical Co-ordinator & Medical Services");
        Role[22] = new ListItem("MRD Assistant");
        Role[23] = new ListItem("MRD Incharge");
        Role[24] = new ListItem("Nursing Superintendent");
        Role[25] = new ListItem("Office Assistant");
        Role[26] = new ListItem("OPD Incharge");
        Role[27] = new ListItem("Physiotherapist");
        Role[28] = new ListItem("Senior Staff Nurse");
        Role[29] = new ListItem("Staff Nurse");
        Role[30] = new ListItem("TPA Co-ordinator");
        Role[31] = new ListItem("Trainee-Nurse Assistant");
        Role[32] = new ListItem("Trainee-First AID Assistant");
        Role[33] = new ListItem("Trainee-Lab Technician");
        Role[34] = new ListItem("Trainee-Staff Nurse");
        return Role;
    }

    public ListItem[] JobRoles_23()
    {
        ListItem[] Role = new ListItem[4];
        Role[0] = new ListItem("Manager-Medical Services Planning");
        Role[1] = new ListItem("Assistant Manager-Medical Services Planning");
        Role[2] = new ListItem("Senior Executive-Medical Services Planning");
        Role[3] = new ListItem("Junior Executive-Medical Services Planning");
        return Role;
    }

    public ListItem[] JobRoles_24()
    {
        ListItem[] Role = new ListItem[5];
        Role[0] = new ListItem("GM-Operations and Strategy");
        Role[1] = new ListItem("Manager-Operations and Strategy");
        Role[2] = new ListItem("Deputy Manager-Operations and Strategy");
        Role[3] = new ListItem("Assistant Manager-Operations and Strategy");
        Role[4] = new ListItem("Senior Manager-Operations and Strategy");
        return Role;
    }

    public ListItem[] JobRoles_25()
    {
        ListItem[] Role = new ListItem[5];
        Role[0] = new ListItem("Manager-Project Coordination");
        Role[1] = new ListItem("Deputy Manager-Project Coordination");
        Role[2] = new ListItem("Assistant Manager-Project Coordination");
        Role[3] = new ListItem("Senior Executive-Project Coordination");
        Role[4] = new ListItem("Junior Executive-Project Coordination");
        return Role;
    }

    public ListItem[] JobRoles_26()
    {
        ListItem[] Role = new ListItem[5];
        Role[0] = new ListItem("Manager-Project Planning and Budget");
        Role[1] = new ListItem("Deputy Manager-Project Planning and Budget");
        Role[2] = new ListItem("Assistant Manager-Project Planning and Budget");
        Role[3] = new ListItem("Senior Executive-Project Planning and Budget");
        Role[4] = new ListItem("Junior Executive-Project Planning and Budget");
        return Role;
    }

    public ListItem[] JobRoles_27()
    {
        ListItem[] Role = new ListItem[5];
        Role[0] = new ListItem("Manager-Project Execution");
        Role[1] = new ListItem("Deputy Manager-Project Execution");
        Role[2] = new ListItem("Assistant Manager-Project Execution");
        Role[3] = new ListItem("Senior Executive-Project Execution");
        Role[4] = new ListItem("Junior Executive-Project Execution");
        return Role;
    }

    public ListItem[] JobRoles_28()
    {
        ListItem[] Role = new ListItem[6];
        Role[0] = new ListItem("Manager-Protocols and Public Relations");
        Role[1] = new ListItem("Deputy Manager-Protocols and Public Relations");
        Role[2] = new ListItem("Assistant Manager-Protocols and Public Relations");
        Role[3] = new ListItem("Senior Manager-Protocols and Public Relations");
        Role[4] = new ListItem("Senior Executive-Protocols and Public Relations");
        Role[5] = new ListItem("Junior Executive-Protocols and Public Relations");
        return Role;
    }

    public ListItem[] JobRoles_29()
    {
        ListItem[] Role = new ListItem[6];
        Role[0] = new ListItem("Manager-Systems Protocol and IT");
        Role[1] = new ListItem("Deputy Manager-Systems Protocol and IT");
        Role[2] = new ListItem("Assistant Manager-Systems Protocol and IT");
        Role[3] = new ListItem("Senior Manager-Systems Protocol and IT");
        Role[4] = new ListItem("Senior Executive-Systems Protocol and IT");
        Role[5] = new ListItem("Junior Executive-Systems Protocol and IT");
        return Role;
    }

    public ListItem[] JobRoles_30()
    {
        ListItem[] Role = new ListItem[6];
        Role[0] = new ListItem("Chief Consultant-Obs and Gynae");
        Role[1] = new ListItem("Associate Consultant-Obs and Gynae");
        Role[2] = new ListItem("Consultant-Obs and Gynae");
        Role[3] = new ListItem("Junior Consultant-Obs and Gynae");
        Role[4] = new ListItem("Senior Consultant-Obs and Gynae");
        Role[5] = new ListItem("Resident Doctor-Obs and Gynae");
        return Role;
    }

    public ListItem[] JobRoles_31()
    {
        ListItem[] Role = new ListItem[6];
        Role[0] = new ListItem("Chief Consultant-Emergency");
        Role[1] = new ListItem("Associate Consultant-Emergency");
        Role[2] = new ListItem("Consultant-Emergency");
        Role[3] = new ListItem("Junior Consultant-Emergency");
        Role[4] = new ListItem("Senior Consultant-Emergency");
        Role[5] = new ListItem("Resident Doctor-Emergency");
        return Role;
    }

    public ListItem[] JobRoles_32()
    {
        ListItem[] Role = new ListItem[6];
        Role[0] = new ListItem("Chief Consultant-Neonatology");
        Role[1] = new ListItem("Associate Consultant-Neonatology");
        Role[2] = new ListItem("Consultant-Neonatology");
        Role[3] = new ListItem("Junior Consultant-Neonatology");
        Role[4] = new ListItem("Senior Consultant-Neonatology");
        Role[5] = new ListItem("Resident Doctor-Neonatology");
        return Role;
    }

    public ListItem[] JobRoles_33()
    {
        ListItem[] Role = new ListItem[6];
        Role[0] = new ListItem("Chief Consultant-Anesthesia");
        Role[1] = new ListItem("Associate Consultant-Anesthesia");
        Role[2] = new ListItem("Consultant-Anesthesia");
        Role[3] = new ListItem("Junior Consultant-Anesthesia");
        Role[4] = new ListItem("Senior Consultant-Anesthesia");
        Role[5] = new ListItem("Resident Doctor-Anesthesia");
        return Role;
    }

    public ListItem[] JobRoles_34()
    {
        ListItem[] Role = new ListItem[6];
        Role[0] = new ListItem("Chief Consultant-Dermatology");
        Role[1] = new ListItem("Associate Consultant-Dermatology");
        Role[2] = new ListItem("Consultant-Dermatology");
        Role[3] = new ListItem("Junior Consultant-Dermatology");
        Role[4] = new ListItem("Senior Consultant-Dermatology");
        Role[5] = new ListItem("Resident Doctor-Dermatology");
        return Role;
    }

    public ListItem[] JobRoles_35()
    {
        ListItem[] Role = new ListItem[5];
        Role[0] = new ListItem("Chief Dietician");
        Role[1] = new ListItem("Associate Dietician");
        Role[2] = new ListItem("Dietician");
        Role[3] = new ListItem("Junior Dietician");
        Role[4] = new ListItem("Senior Dietician");
        return Role;
    }

    public ListItem[] JobRoles_36()
    {
        ListItem[] Role = new ListItem[6];
        Role[0] = new ListItem("Manager-Nursing");
        Role[1] = new ListItem("Nursing Supervisor");
        Role[2] = new ListItem("Staff Nurse");
        Role[3] = new ListItem("Nurse");
        Role[4] = new ListItem("Senior Nurse");
        Role[5] = new ListItem("Trainee-Nurse");
        return Role;
    }

    public ListItem[] JobRoles_37()
    {
        ListItem[] Role = new ListItem[4];
        Role[0] = new ListItem("Senior Technician-Medical");
        Role[1] = new ListItem("Junior Technician-Medical");
        Role[2] = new ListItem("Technician-Medical");
        Role[3] = new ListItem("Trainee-Technician-Medical");
        return Role;
    }

    public ListItem[] JobRoles_38()
    {
        ListItem[] Role = new ListItem[19];
        Role[0] = new ListItem("Manager-Facilities");
        Role[1] = new ListItem("Supervisor-Engineering");
        Role[2] = new ListItem("Manager-BME");
        Role[3] = new ListItem("Assistant Manager-BME");
        Role[4] = new ListItem("Senior Executive-BME");
        Role[5] = new ListItem("Electrician");
        Role[6] = new ListItem("AC Operator");
        Role[7] = new ListItem("Plumber");
        Role[8] = new ListItem("Painter");
        Role[9] = new ListItem("Gas Technician");
        Role[10] = new ListItem("Staff");
        Role[11] = new ListItem("Supervisor-Housekeeping");
        Role[12] = new ListItem("Executive House Keeping");
        Role[13] = new ListItem("Housekeeping Cleaners");
        Role[14] = new ListItem("Supervisor-Security");
        Role[15] = new ListItem("Head Guard");
        Role[16] = new ListItem("Guard");
        Role[17] = new ListItem("Driver-Valet Parking");
        Role[18] = new ListItem("Driver-Ambulance");
        return Role;
    }

    public ListItem[] JobRoles_39()
    {
        ListItem[] Role = new ListItem[6];
        Role[0] = new ListItem("Manager-F and B");
        Role[1] = new ListItem("Supervisor-Kitchen");
        Role[2] = new ListItem("Supervisor-Cafe and Canteen");
        Role[3] = new ListItem("Staff-F and B");
        Role[4] = new ListItem("Stewarts");
        Role[5] = new ListItem("Trainee-F and B");
        return Role;
    }

    public ListItem[] JobRoles_40()
    {
        ListItem[] Role = new ListItem[7];
        Role[0] = new ListItem("Manager-Retail");
        Role[1] = new ListItem("Deputy Manager-Retail");
        Role[2] = new ListItem("Assistant Manager-Retail");
        Role[3] = new ListItem("Senior Manager-Retail");
        Role[4] = new ListItem("Senior Executive-Retail");
        Role[5] = new ListItem("Junior Executive-Retail");
        Role[6] = new ListItem("Trainee-Retail");
        return Role;
    }

    public ListItem[] GetDefaultJobRoles()
    {
        ListItem[][] LIArray = new ListItem[][] { JobRoles_1(), JobRoles_2(), JobRoles_3(), JobRoles_4(), JobRoles_5(), JobRoles_6(), JobRoles_7(), JobRoles_8(), JobRoles_9(), JobRoles_10(), JobRoles_11(), JobRoles_12(), JobRoles_13(), JobRoles_14(), JobRoles_15(), JobRoles_16(), JobRoles_17(), JobRoles_18(), JobRoles_19(), JobRoles_20(), JobRoles_21(), JobRoles_22(), JobRoles_23(), JobRoles_24(), JobRoles_25(), JobRoles_26(), JobRoles_27(), JobRoles_28(), JobRoles_29(), JobRoles_30(), JobRoles_31(), JobRoles_32(), JobRoles_33(), JobRoles_34(), JobRoles_35(), JobRoles_36(), JobRoles_37(), JobRoles_38(), JobRoles_39(), JobRoles_40() };
        int LIArrCnt = LIArray.Length;
        int[] IndexArr = new int[LIArrCnt];
        int total_cnt = 0;
        int i;

        //Create Total Items Count and Start Indices
        for (i = 0; i < LIArrCnt; i++)
        {
            total_cnt = total_cnt + LIArray[i].Length;
            if (i == 0)
            {
                IndexArr[i] = 0;
            }
            else
            {
                IndexArr[i] = IndexArr[i - 1] + LIArray[i - 1].Length;
            }
        }

        //Merge ListITems
        ListItem[] LI = new ListItem[total_cnt];
        for (i = 0; i < LIArrCnt; i++)
        {
            LIArray[i].CopyTo(LI, IndexArr[i]);
        }

        //Remove Duplicate Items
        ArrayList AList = new ArrayList();
        for (i = 0; i < total_cnt; i++)
        {
            if (!AList.Contains(LI[i].ToString()))
            {
                AList.Add(LI[i].ToString());
            }
        }

        //Sort items in ArrayList
        AList.Sort();
        total_cnt = AList.Count;
        LI = new ListItem[total_cnt];
        for (i = 0; i < total_cnt; i++)
        {
            LI[i] = new ListItem(Convert.ToString(AList[i]));
        }

        return LI;
    }
    #endregion

    public ListItem[] GetAffClaimReImburser()
    {
        ListItem[] ClaimReImb = new ListItem[2];

        ClaimReImb[0] = new ListItem("Select Payer", "0");
        ClaimReImb[1] = new ListItem("DEMO TPA", "DEMOTPA");
        return ClaimReImb;
    }

    public ListItem[] GetReImbursementStatus()
    {
        ListItem[] ReImbursement = new ListItem[8];
        ReImbursement[0] = new ListItem("Select Status");
        ReImbursement[1] = new ListItem("SUBMITTED");
        ReImbursement[2] = new ListItem("APPROVED");
        ReImbursement[3] = new ListItem("DENIED");
        ReImbursement[4] = new ListItem("RECONSIDER");
        ReImbursement[5] = new ListItem("NEED MORE INFO");
        ReImbursement[6] = new ListItem("INFO SUBMITTED");
        ReImbursement[7] = new ListItem("CANCELLED");

        return ReImbursement;
    }


    public void EmailAttachGenerator(string to, string cc, string subject, string message, string attachfile)
    {
        string SMTPAdd = ConfigurationManager.AppSettings["SMTP"];
        int SMTPPort = Convert.ToInt16(ConfigurationManager.AppSettings["SMTPPort"]);
        string fromID = ConfigurationManager.AppSettings["fromMailID"];
        string CredentialReq = ConfigurationManager.AppSettings["Credential-req"];
        string loginID = ConfigurationManager.AppSettings["Credential-ID"];
        string loginPwd = ConfigurationManager.AppSettings["Credential-PWD"];
        string enableSSL = ConfigurationManager.AppSettings["SSL"];

        MailMessage mail = new MailMessage();
        mail.From = new MailAddress(fromID);        
        mail.To.Add(to);
        if (cc.Length > 3)
        {
            mail.CC.Add(cc);
        }
        mail.Subject = subject;
        mail.Body = message;

        Attachment data = null;
        ContentDisposition disposition = null;

        //for (int i = 0; i < file.Length; i++)
        //{
        data = new Attachment(attachfile, MediaTypeNames.Application.Octet);
        disposition = data.ContentDisposition;
        disposition.CreationDate = System.IO.File.GetCreationTime(attachfile);
        disposition.ModificationDate = System.IO.File.GetLastWriteTime(attachfile);
        disposition.ReadDate = System.IO.File.GetLastAccessTime(attachfile);
        mail.Attachments.Add(data);
        //}

        SmtpClient smtp = new SmtpClient(SMTPAdd, SMTPPort);
        if (CredentialReq.ToUpper() == "YES")
        {
            smtp.Credentials = new NetworkCredential(loginID, loginPwd);
        }
        if (enableSSL.ToUpper() == "YES")
        {
            smtp.EnableSsl = true;
        }

        try
        {
            smtp.Send(mail);
            data.Dispose();
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    #region OfflinePreAuth
    public ListItem[] PlatformCode()
    {
        ListItem[] PlatformCode = new ListItem[12];
        PlatformCode[0] = new ListItem("All", "0");
        PlatformCode[1] = new ListItem("PreAuth");
        PlatformCode[2] = new ListItem("Claims");
        PlatformCode[3] = new ListItem("ReImbursement");
        PlatformCode[4] = new ListItem("PrePolicy");
        PlatformCode[5] = new ListItem("HRM");
        PlatformCode[6] = new ListItem("hComm EMR");
        PlatformCode[7] = new ListItem("Payer Member");
        PlatformCode[8] = new ListItem("Payer EFT");
        PlatformCode[9] = new ListItem("Payer Agent");
        PlatformCode[10] = new ListItem("HealthCamp");
        PlatformCode[11] = new ListItem("Empanelment");
        return PlatformCode;
    }

    public void SMSGenerator(string smsid, string smshost, int smsport, string smsuserid, string smspass, string smsmobile, string subj1)
    {
        int mobileno_length = smsmobile.Length;
        string tomobile = "91" + smsmobile.Substring(mobileno_length - 10, 10);

        UriBuilder urlBuilder = new UriBuilder();
        string cdmacode = tomobile.Substring(0, 4);
        urlBuilder.Host = smshost;
        urlBuilder.Port = smsport;
        string user = smsuserid;
        string password = smspass;
        string PhoneNumber = tomobile;
        string Text = subj1;
        string Sender = smsid;

        urlBuilder.Query = string.Format("user=" + user + "&password=" + password + "&PhoneNumber=" + PhoneNumber + "&Text=" + Text + "&Sender=" + Sender);
        try
        {
            HttpWebRequest httpReq = (HttpWebRequest)WebRequest.Create(new Uri(urlBuilder.ToString(), false));
            HttpWebResponse httpResponse = (HttpWebResponse)(httpReq.GetResponse());
        }
        catch (Exception ex)
        {
            throw ex;
        }

    }


    #endregion


    public ListItem[] GetSpecialMISType()
    {
        ListItem[] MISType = new ListItem[4];
        MISType[0] = new ListItem("Hospital & Location MIS", "0");
        MISType[1] = new ListItem("Package MIS", "1");
        MISType[2] = new ListItem("Zone MIS", "2");
        MISType[3] = new ListItem("Consolidated MIS", "3");
        //MISType[4] = new ListItem("Package MIS", "4");
        //MISType[5] = new ListItem("Speciality MIS", "5");
        //MISType[6] = new ListItem("Zone MIS", "6");      
        return MISType;
    }

    public ListItem[] GetPreauthRequestType()
    {
        ListItem[] LiReqType = new ListItem[2];
        LiReqType[0] = new ListItem("SUBMITTED", "SUBMITTED");
        LiReqType[1] = new ListItem("EMERGENCY", "EMERGENCY");
        return LiReqType;
    }

    public ListItem[] GetDischargeType()
    {
        ListItem[] LiDisType = new ListItem[5];
        LiDisType[0] = new ListItem("Select Discharge Type", "");
        LiDisType[1] = new ListItem("Absconding");
        LiDisType[2] = new ListItem("Discharged Against Medical Advice");
        LiDisType[3] = new ListItem("Discharged");
        LiDisType[4] = new ListItem("Death");
        return LiDisType;
    }

    public string GetOPApprovalForm(string TPACode, string status)        // For out patient module
    {
        switch (TPACode)
        {
            case "TTKBNG":
            case "TTKCHE":
            case "TTK001":
            default:
                return "OP_AuthorizationLetter.aspx";
        }
    }
    #endregion


    public DataTable getMasterTypeDate(string entitycode, string entityType, string MasterType)
    {
        HelperDAL ObjHelperDAL = new HelperDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjHelperDAL.getMasterTypeDate(entitycode,entityType,MasterType);            
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {           
            ObjHelperDAL = null;
        }

        return dt;
    }

    public ListItem[] GetAllHighEndStatus()
    {
        ListItem[] status = new ListItem[56];

        status[0] = new ListItem("Select Status", "0");

        status[1] = new ListItem("SUBMITTED", "1");
        status[2] = new ListItem("INFO SUBMITTED", "2");
        status[3] = new ListItem("RECONSIDER", "3");
        status[4] = new ListItem("VALIDATED", "4");
        status[5] = new ListItem("PENDING", "5");
        status[6] = new ListItem("APPROVED", "6");
        status[7] = new ListItem("DENIED", "7");


        status[8] = new ListItem("PENDING-CONSULTANT1", "8");
        status[9] = new ListItem("APPROVED-CONSULTANT1", "9");
        status[10] = new ListItem("DENIED-CONSULTANT1", "10");

        status[11] = new ListItem("PENDING-CONSULTANT2", "11");
        status[12] = new ListItem("APPROVED-CONSULTANT2", "12");
        status[13] = new ListItem("DENIED-CONSULTANT2", "13");

        status[14] = new ListItem("PENDING-CONSULTANT3", "14");
        status[15] = new ListItem("APPROVED-CONSULTANT3", "15");
        status[16] = new ListItem("DENIED-CONSULTANT3", "16");

        status[17] = new ListItem("PENDING-UIIC PM", "17");
        status[18] = new ListItem("APPROVED-UIIC PM", "18");
        status[19] = new ListItem("DENIED-UIIC PM", "19");

        status[20] = new ListItem("PENDING-MO", "20");
        status[21] = new ListItem("APPROVED-MO", "21");
        status[22] = new ListItem("DENIED-MO", "22");

        status[23] = new ListItem("PENDING-CAO", "23");
        status[24] = new ListItem("APPROVED-CAO", "24");
        status[25] = new ListItem("DENIED-CAO", "25");

        status[26] = new ListItem("PENDING-DD", "26");
        status[27] = new ListItem("APPROVED-DD", "27");
        status[28] = new ListItem("DENIED-DD", "28");

        status[29] = new ListItem("PENDING-AD", "29");
        status[30] = new ListItem("APPROVED-AD", "30");
        status[31] = new ListItem("DENIED-AD", "31");

        status[32] = new ListItem("PENDING-DRO", "32");
        status[33] = new ListItem("APPROVED-DRO", "33");
        status[34] = new ListItem("DENIED-DRO", "34");

        status[35] = new ListItem("PENDING-FA", "35");
        status[36] = new ListItem("APPROVED-FA", "36");
        status[37] = new ListItem("DENIED-FA", "37");

        status[38] = new ListItem("PENDING-PD", "38");
        status[39] = new ListItem("APPROVED-PD", "39");
        status[40] = new ListItem("DENIED-PD", "40");

        status[41] = new ListItem("PENDING-JD", "41");
        status[42] = new ListItem("APPROVED-JD", "42");
        status[43] = new ListItem("DENIED-JD", "43");

        status[44] = new ListItem("PENDING-CONSULTANT4", "44");
        status[45] = new ListItem("APPROVED-CONSULTANT4", "45");
        status[46] = new ListItem("DENIED-CONSULTANT4", "46");

        status[47] = new ListItem("PENDING-CONSULTANT5", "47");
        status[48] = new ListItem("APPROVED-CONSULTANT5", "48");
        status[49] = new ListItem("DENIED-CONSULTANT5", "49");

        status[50] = new ListItem("PENDING-CONSULTANT6", "50");
        status[51] = new ListItem("APPROVED-CONSULTANT6", "51");
        status[52] = new ListItem("DENIED-CONSULTANT6", "52");

        status[53] = new ListItem("PENDING-VALIDATOR", "53");

        status[54] = new ListItem("PENDING-DCMO", "54");
        status[55] = new ListItem("VALIDATED-DCMO", "55");

        return status;
    }

    public DataTable GetTriggerPackage(string entitycode, string packageType,string procedureName)
    {        
        HelperDAL ObjHelperDAL = new HelperDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjHelperDAL.GetTriggerPackage(entitycode, packageType, procedureName);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            ObjHelperDAL = null;
        }
        return dt;
    }
    public bool checkCharWithSpace(string input)
    {
        return Regex.IsMatch(input, @"^[a-zA-Z\s]+$");
    }

    public bool checkSpecialChar(string input)
    {
        string[] blacklist = new string[] { "'", "--", ";", "<", "/>", "/*", "*/", "__" , ">"};
        bool retval = true;
        for (int i = 0; i < blacklist.Length; i++)
        {
            if (input.Contains(blacklist[i].ToString()))
            {
                return false;
            }
        }
        if (retval)
        {
            retval = Regex.IsMatch(input, @"^[a-zA-Z\s0-9,-.:{}|_ ?\/&%+=@#!+$^*()\[\]]+$");
        }
        return retval;
    }

    //public bool checkFormInput(string input)
    //{
    //    string str = "<";
    //    string str1 = "/>";
    //    string str2 = "--";
    //    string str3 = ";";
    //    string str4 = "__";
    //    if ((input.IndexOf(str) >= 0) || (input.IndexOf(str1) >= 0) || (input.IndexOf(str2) >= 0) || (input.IndexOf(str3) >= 0) || (input.IndexOf(str4) >= 0))
    //    {
    //        return false;
    //    }
    //    return true;
    //}

    public bool checkDate(string input)
    {
        if (input.Length == 10)
        {
            string format = "dd/MM/yyyy";
            DateTime aDate;
            if (DateTime.TryParseExact(input, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out aDate))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        else
        {
            return false;
        }       
    }

    public bool checkNumeric(string input)
    {
        //foreach (char c in checkvalue)
        //{
        //    if (!char.IsDigit(c) && c != '.')
        //    {
        //        return false;
        //    }
        //}

        //return true;
        return Regex.IsMatch(input, @"^[6-9]\d{9}$");
        // return Regex.IsMatch(input, @"^[0-9]+$");
    }

    public bool checkRefNo(string input)
    {
        string[] blacklist = new string[] { "'", "--", ";", "<", "/>", "/*", "*/", "__" , ">"};
        bool retval = true;
        for (int i = 0; i < blacklist.Length; i++)
        {
            if (input.Contains(blacklist[i].ToString()))
            {
                retval = false;
                break;
            }
        }
        if (retval)
        {
            retval = Regex.IsMatch(input, @"^[a-zA-Z0-9_]+$");
        }
        return retval;
    }
    public  bool IsEmail(string Email)
    {
        string strRegex = @"^([a-zA-Z0-9_\-\.]+)@((\[[0-9]{1,3}" +
            @"\.[0-9]{1,3}\.[0-9]{1,3}\.)|(([a-zA-Z0-9\-]+\" +
            @".)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\]?)$";
        Regex re = new Regex(strRegex);
        if (re.IsMatch(Email))
            return (true);
        else
            return (false);
    }

    public string SpecialCharacterErrorMsg()
    {
        //string str = "Please Remove Special Characters (',--,;,<,/>,/*,*/,__,>)";
 	string str = "Please Remove Special Characters < \\' -- ; /> /* */ __ > ";
        return str;
    }

    public bool checkPanCard(string input)
    {
        bool s = Regex.IsMatch(input, @"^([a-zA-Z]){5}([0-9]){4}([a-zA-Z]){1}");
        return s;
    }

    public ListItem[] GetState()
    {
        ListItem[] status = new ListItem[2];

        status[0] = new ListItem("SELECT","SELECT");
        status[1] = new ListItem("MIZORAM", "MIZORAM");
        //status[2] = new ListItem("KARNATAKA", "KARNATAKA");
        //status[3] = new ListItem("KERALA", "KERALA");
        //status[4] = new ListItem("PONDICHERRY", "PONDICHERRY");
        //status[5] = new ListItem("TAMILNADU", "TAMILNADU");
        //status[6] = new ListItem("TELANGANA", "TELANGANA");

        return status;
    }

    public ListItem[] GetDistrict(string state)
    {
        ListItem[] status = new ListItem[1];        

        if (state == "ANDHRA PRADESH")
        {
            status = new ListItem[2];
            status[0] = new ListItem("SELECT", "SELECT");
            status[1] = new ListItem("CHITTOOR", "CHITTOOR");
        }
        else if (state == "KARNATAKA")
        {
            status = new ListItem[2];
            status[0] = new ListItem("SELECT", "SELECT");
            status[1] = new ListItem("BANGALORE", "BANGALORE");
        }
        else if (state == "KERALA")
        {
            status = new ListItem[7];
            status[0] = new ListItem("SELECT", "SELECT");
            status[1] = new ListItem("ERNAKULAM", "ERNAKULAM");
            status[2] = new ListItem("KOLLAM", "KOLLAM");
            status[3] = new ListItem("KOTTAYAM", "KOTTAYAM");
            status[4] = new ListItem("PALAKKAD", "PALAKKAD");
            status[5] = new ListItem("THIRUVANANTHAPURAM", "THIRUVANANTHAPURAM");
            status[6] = new ListItem("WAYANAD", "WAYANAD");
        }
        else if (state == "PONDICHERRY")
        {
            status = new ListItem[3];
            status[0] = new ListItem("SELECT", "SELECT");
            status[1] = new ListItem("KARAIKAL", "KARAIKAL");
            status[2] = new ListItem("PONDICHERRY", "PONDICHERRY");
        }
        else if (state == "TELANGANA")
        {
            status = new ListItem[2];
            status[0] = new ListItem("SELECT", "SELECT");
            status[1] = new ListItem("HYDERABAD", "HYDERABAD");
        }
        else if (state == "MIZORAM")
        {
            status = new ListItem[9];
            status[0] = new ListItem("SELECT", "SELECT");
            status[1] = new ListItem("AIZAWL", "AIZAWL");
            status[2] = new ListItem("KOLASIB", "KOLASIB");
            status[3] = new ListItem("KHAWZAWL", "KHAWZAWL");
            status[4] = new ListItem("CHAMPHAI", "CHAMPHAI");
            status[5] = new ListItem("SERCHHIP", "SERCHHIP");
            status[6] = new ListItem("LAWNGTLAI", "LAWNGTLAI");
            status[7] = new ListItem("SIAHA", "SIAHA");
            status[8] = new ListItem("TUIPANG", "TUIPANG");
        }
        else
        {
            status[0] = new ListItem("SELECT", "SELECT");
        }

        return status;
    }

    public ListItem[] GetEmpanelStatus()
    {
        ListItem[] Status = new ListItem[7];
        Status[0] = new ListItem("Select", "0");
        Status[1] = new ListItem("EMPANELLED");
        Status[2] = new ListItem("DE-EMPANELLED");
        Status[3] = new ListItem("SUSPENDED");
        Status[4] = new ListItem("REVOKE");
        Status[5] = new ListItem("RE-EMPANELLED");
        Status[6] = new ListItem("WARNING");
        return Status;
    }

    public ListItem[] GetSpecialityType()
    {
        ListItem[] Status = new ListItem[3];
        Status[0] = new ListItem("Select", "0");
        Status[1] = new ListItem("SINGLE");
        Status[2] = new ListItem("MULTI");
        return Status;
    }

    public ListItem[] GetHospitalSubType()
    {
        ListItem[] Status = new ListItem[9];
        Status[0] = new ListItem("Select", "0");
        //Status[1] = new ListItem("District Hospital", "DH");
        Status[1] = new ListItem("Private", "Pvt");
        Status[2] = new ListItem("Sub-district Hospital", "SDH");
        Status[3] = new ListItem("District Hospital", "DH");
        Status[4] = new ListItem("Medical College Hospital", "MCH");
        Status[5] = new ListItem("PHC", "PHC");
        Status[6] = new ListItem("Super Specialty Hospital", "SSH");
        Status[7] = new ListItem("MCH-Attached Institution", "MAI");
        Status[8] = new ListItem("CHC", "CHC");

        return Status;
    }

    public ListItem[] GetDeEmpanelStatus()
    {
        ListItem[] Status = new ListItem[6];
        Status[0] = new ListItem("Select", "0");
        Status[1] = new ListItem("MEDICAL CAMP NOT DONE");
        Status[2] = new ListItem("VIGILANCE");
        Status[3] = new ListItem("LOW PERFORMANCE");
        Status[4] = new ListItem("NABH ACCREDITATION");
        Status[5] = new ListItem("OTHERS");
        return Status;
    }

    public ListItem[] GetSuspendedStatus()
    {
        ListItem[] Status = new ListItem[6];
        Status[0] = new ListItem("Select", "0");
        Status[1] = new ListItem("MONEY COLLECTION");
        Status[2] = new ListItem("M&M");
        Status[3] = new ListItem("NABH ACCREDITATION");
        Status[4] = new ListItem("GLOW BOARD");
        Status[5] = new ListItem("OTHERS");
        return Status;
    }

    public bool checkFloat(string input)
    {
        return Regex.IsMatch(input, @"^[0-9]*(?:\.[0-9][0-9])?$");
    }

    public ListItem[] GetExpenditureClosingBalancePurpose()
    {
        ListItem[] AccType = new ListItem[6];

        AccType[0] = new ListItem("Select", "0");
        AccType[1] = new ListItem("Main / Claim receiving", "11");
        AccType[2] = new ListItem("Incentive", "12");
        AccType[3] = new ListItem("Consumables", "13");
        AccType[4] = new ListItem("Infrastructure", "14");
        AccType[5] = new ListItem("Others", "15");
        return AccType;
    }


    public void EmailGenerator_MIS_TN(string to, string cc, string subject, string message)
    {
        string SMTPAdd = ConfigurationManager.AppSettings["mis_tn_SMTP"];
        int SMTPPort = Convert.ToInt16(ConfigurationManager.AppSettings["mis_tn_SMTPPort"]);
        string CredentialReq = ConfigurationManager.AppSettings["mis_tn_Credential-req"];
        string fromID = ConfigurationManager.AppSettings["mis_tn_fromMailID"];
        string loginID = ConfigurationManager.AppSettings["mis_tn_Credential-ID"];
        string loginPwd = ConfigurationManager.AppSettings["mis_tn_Credential-PWD"];
        string enableSSL = ConfigurationManager.AppSettings["mis_tn_SSL"];

        MailMessage mail = new MailMessage();
        mail.From = new MailAddress(fromID);
        mail.To.Add(to);
        if (cc.Length > 3)
        {
            mail.CC.Add(cc);
        }
        mail.Subject = subject;
        mail.Body = message;

        SmtpClient smtp = new SmtpClient(SMTPAdd, SMTPPort);
        if (CredentialReq.ToUpper() == "YES")
        {
            smtp.Credentials = new NetworkCredential(loginID, loginPwd);
        }
        if (enableSSL.ToUpper() == "YES")
        {
            smtp.EnableSsl = true;
        }
        try
        {
            smtp.Send(mail);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public ListItem[] GetNoofStay()
    {
        ListItem[] Status = new ListItem[15];
        Status[0] = new ListItem("Select", "0");
        Status[1] = new ListItem("1");
        Status[2] = new ListItem("2");
        Status[3] = new ListItem("3");
        Status[4] = new ListItem("4");
        Status[5] = new ListItem("5");
        Status[6] = new ListItem("6");
        Status[7] = new ListItem("7");
        Status[8] = new ListItem("8");
        Status[9] = new ListItem("9");
        Status[10] = new ListItem("10");
        Status[11] = new ListItem("11");
        Status[12] = new ListItem("12");
        Status[13] = new ListItem("13");
        Status[14] = new ListItem("14");
        return Status;
    }
}
