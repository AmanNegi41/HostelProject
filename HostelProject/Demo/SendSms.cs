using System.Net;

namespace HostelProject.Demo
{
    public class SendSms
    {

        public void SendSMSToClient(string mobno, string msg)
        {
            string sURL;
            sURL = "http://api.msg91.com/api/sendhttp.php?sender=ALFAEX&route=4&mobiles=" + mobno + "&authkey=74938AZDI4uSD54f6ec46&country=91&message=" + msg;
            WebRequest req = HttpWebRequest.Create(sURL);
            WebResponse resp = req.GetResponse();
        }
    }
}