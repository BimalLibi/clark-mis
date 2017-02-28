using ManufacturingInformationSystem.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Web;
using System.Web.Mvc;

namespace ManufacturingInformationSystem.UI.Helper
{
    public static class AccessModuleUtility
    {
        public static bool CheckHasAccess(string fieldName, Guid? createdUserId = null)
        {
            var access = false;
            var httpContext = HttpContext.Current;
            var _data = (ClaimsIdentity)httpContext.User.Identity;

            var userId = Guid.Parse(_data.Claims.Where(c => c.Type.Contains("UserId")).FirstOrDefault().Value);
            var roles = new List<string>();
            //var accessRoleModule = 

            switch (fieldName)
            {
                case "DateAcceptedRejected":
                    if (_data.HasClaim("Admin", "1") || _data.HasClaim("ECRCommittee", "1"))
                    {
                        access = true;
                    }
                    break;
                case "DateAssignedToEngineer":
                    if (_data.HasClaim("Admin", "1") || _data.HasClaim("ECRCommittee", "1"))
                    {
                        access = true;
                    }
                    break;
                case "DateReviewed":
                    if (_data.HasClaim("Admin", "1") || _data.HasClaim("ECRCommittee", "1"))
                    {
                        access = true;
                    }
                    break;
                case "ChiefEngineer":
                    if (_data.HasClaim("Admin", "1") || _data.HasClaim("ECRCommittee", "1"))
                    {
                        access = true;
                    }
                    break;
                case "AssignedEngineer":
                    if (_data.HasClaim("Admin", "1") || _data.HasClaim("ECRCommittee", "1") || _data.HasClaim("ChiefEngineer", "1"))
                    {
                        access = true;
                    }
                    break;
                case "ClosedDate":
                    if (_data.HasClaim("Admin", "1") || _data.HasClaim("ECRCommittee", "1"))
                    {
                        access = true;
                    }
                    break;
                case "EngineeringStartDate":
                    if (_data.HasClaim("Engineer", "1") || _data.HasClaim("ChiefEngineer", "1"))
                    {
                        access = true;
                    }
                    break;
                case "ECRScheduledCompletionDate":
                    if (_data.HasClaim("ChiefEngineer", "1"))
                    {
                        access = true;
                    }
                    break;
                case "ECRHRRequired":
                    if (_data.HasClaim("ChiefEngineer", "1"))
                    {
                        access = true;
                    }
                    break;
                case "ECRType":
                    if (_data.HasClaim("Admin", "1") || _data.HasClaim("ECRCommittee", "1") || createdUserId == userId)
                    {
                        access = false;
                    }
                    break;
                case "SQNumber":
                    if (_data.HasClaim("Admin", "1") || _data.HasClaim("ECRCommittee", "1") || createdUserId == userId)
                    {
                        access = true;
                    }
                    break;
                case "ESQLeadTimeType":
                    if (_data.HasClaim("Admin", "1") || _data.HasClaim("ECRCommittee", "1") || createdUserId == userId)
                    {
                        access = true;
                    }
                    break;
                case "ESQLeadTime":
                    if (_data.HasClaim("Admin", "1") || _data.HasClaim("ECRCommittee", "1") || createdUserId == userId)
                    {
                        access = true;
                    }
                    break;
                case "CorrectiveActionNumber":
                    if (createdUserId == userId)
                    {
                        access = true;
                    }
                    break;
                case "ECOEffectivityDate":
                    if (_data.HasClaim("ECOEffectivity", "1"))
                    {
                        access = true;
                    }

                    break;
                default:
                    access = true;
                    break;
            }

            return access;
        }
    }
}