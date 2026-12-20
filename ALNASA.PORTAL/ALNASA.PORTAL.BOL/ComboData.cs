using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALNASA.PORTAL.BOL
{
    public class ComboData
    {
        public string id
        {
            get; set;
        }

        public string text
        {
            get; set;
        }

        public string disabled
        {
            get { return ""; }
        }

        public string Other
        {
            get; set;
        }

        public string val1 { get; set; }
        public string val2 { get; set; }
        public string val3 { get; set; }
        public string val4 { get; set; }
    }
}
