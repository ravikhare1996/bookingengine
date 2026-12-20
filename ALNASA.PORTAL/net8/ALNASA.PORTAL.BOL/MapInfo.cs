using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALNASA.PORTAL.BOL
{
    public class MapInfo
    {
        public int Outlet_ID { get; set; }
        public string title { get; set; }
        public double lat { get; set; }
        public double lng { get; set; }
        public string type { get; set; }
        public string company { get; set; }
        public string owner { get; set; }
        public string description
        {
            get
            {
                return "<table cellspacing=\"2\" width=\"100% \" cellpadding=\"2\" style=\"font-family: Calibri Light; font-size: 9pt; font-weight: bold\">" +
                   "<tr><td colspan=\"2\" style=\"text-align: center; color: #FFFFFF; font-weight: 700; background-color: #333333;\">"+title+"</td></tr>" +
                   "<tr><td colspan=\"2\"><a style=\"font-style: italic; color: #0066FF; text-decoration: none;\" href=\"/Gate.aspx?cid=" + Outlet_ID+"\" Target=\"_search\">" +
                   "<I>Site Profile...</td></tr><tr><td colspan=\"2\" ><a style=\"font-style: italic; color: #0066FF; text-decoration: none;\" href=\"http://www.google.com/maps/place/" + lat+","+lng+"\" Target=\"_search\">View on Google Maps</a></td></tr></table>";
            }
        }
    }
}
