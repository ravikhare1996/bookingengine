using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ALNASA.PORTAL.UI.Controllers;
using Newtonsoft.Json;
using ALNASA.PORTAL.BLL;
using ALNASA.PORTAL.BLL.Portal;
using ALNASA.PORTAL.BOL;

namespace ALNASA.PORTAL.UI.Areas.Portal.Controllers
{
    [Area("Portal")]
    public class AgentQueueController : BaseController
    {
        // GET: Portal/AgentQueue
        public ActionResult AgentQueue()
        {
            //UserPrivileges userPrivilege = this.UserPrivileges.Where(u=>u.Action == "Agent").Single();
            ViewBag.Permissions = "111111111111111";// userPrivilege.Permissions;
            ViewBag.CompanyId = this.CompanyId;
            ViewBag.Language = this.CurrentLanguage;

            return View();
        }

        public string GetAgentRegistrationInfo(int agentId)
        {
            return JsonConvert.SerializeObject(new BLL.Portal.Agent().GetDataById(agentId));
        }

        public string UpdateAgentRegistration(int agentId, int statusId)
        {
            Agent agentBLL = new Agent();
            QueryResult queryResult = agentBLL.UpdateAgentRegistration(agentId, statusId, this.UserId);

            return JsonConvert.SerializeObject(queryResult);
        }
    }
}