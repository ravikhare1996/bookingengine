using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.HR
{
    public class tEmployeeDocuments
    {
        public tEmployeeDocuments() {
            this.New = false;
            this.Deleted = false;
        }
        public int EDID { get; set; }

        public int EmployeeId { get; set; }

        public int DocumentTypeId { get; set; }
        public string DocumentType { get; set; }

        public string ExpiryDate { get; set; }

        public string DocumentPath { get; set; }

        public bool New { get; set; }
        public bool Deleted { get; set; }

    }
}
