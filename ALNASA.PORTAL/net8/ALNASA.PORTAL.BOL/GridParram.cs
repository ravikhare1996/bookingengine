using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALNASA.PORTAL.BOL
{
    public class GridParram
    {
        public string FunctionDetails
        {
            get;set;
        }

        public int StartIndex
        {
            get; set;
        }

        public int EndIndex
        {
            get; set;
        }

        public string OrderByColumn
        {
            get; set;
        }

        public string WhereColumn
        {
            get; set;
        }

        public string SearchValue
        {
            get; set;
        }

        public int Flag
        {
            get; set;
        }

    }
}
