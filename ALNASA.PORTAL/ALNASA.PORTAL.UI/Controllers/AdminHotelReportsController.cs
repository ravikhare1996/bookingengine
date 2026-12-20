using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ALNASA.PORTAL.BOL.Admin;

namespace ALNASA.PORTAL.UI.Controllers
{
    public class AdminHotelReportsController : BaseController
    {
        public ActionResult SyncReport()
        {
            return AuthorizeReport("SyncReport");
        }

        public ActionResult BookingReport()
        {
            return AuthorizeReport("BookingReport");
        }

        private ActionResult AuthorizeReport(string action)
        {
            var privilege = UserPrivileges == null
                ? null
                : UserPrivileges.FirstOrDefault(p => p.Action == action);

            if (!HotelReportAccess.CanView(Session, action))
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden);
            }

            ViewBag.Permissions = privilege == null ? "1" : privilege.Permissions;
            return PartialView(action);
        }
    }

    // Per-user grants avoid changing the shared agent role or agent profile behavior.
    public static class HotelReportAccess
    {
        public static bool CanView(System.Web.SessionState.HttpSessionState session, string action)
        {
            if (session == null || session["UserId"] == null
                || (action != "SyncReport" && action != "BookingReport"))
                return false;

            var privileges = session["UserPrivileges"] as List<UserPrivileges>;
            if (privileges != null && privileges.Any(p => p.Action == action
                && !string.IsNullOrEmpty(p.Permissions) && p.Permissions.StartsWith("1")))
                return true;

            int userId, companyId;
            if (!int.TryParse(Convert.ToString(session["UserId"]), out userId) || userId <= 0
                || !int.TryParse(Convert.ToString(session["CompanyId"]), out companyId) || companyId <= 0)
                return false;

            var identity = companyId + ":" + userId;
            return (ConfigurationManager.AppSettings["HotelReportUserGrants"] ?? "")
                .Split(',').Any(grant => grant.Trim() == identity);
        }
    }
}
