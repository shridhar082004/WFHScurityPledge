using System;
using WFHSecurityPledgeAPI.DataAccess;
using WFHSecurityPledgeAPI.Models;

namespace WFHSecurityPledgeAPI.BusinessLogic
{
    public class SecurityPledgeManager
    {
        private readonly SecurityPledgeRepository _repo;

        public SecurityPledgeManager(SecurityPledgeRepository repo)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
        }

        // Business rule: spid must be > 0
        public SecurityPledgeDetails? GetDetails(int spid)
        {
            if (spid <= 0) throw new ArgumentException("spid must be greater than zero", nameof(spid));
            return _repo.GetDetailsBySpid(spid);
        }

        // Business rule: instanceId must be > 0
        public bool UpdateEmployeeAgreement(EmpInputRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            if (request.InstanceID <= 0) throw new ArgumentException("InstanceID must be greater than zero", nameof(request.InstanceID));

            // additional business rule example: cannot set EmpIsAgree to false if some other flag (example)
            // (No extra rule for now, just forward to repo)
            var rows = _repo.UpdateEmpInput(request.InstanceID, request.IsAgree);
            return rows > 0;
        }

        public bool UpdateRmAgreement(RmInputRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            if (request.InstanceID <= 0) throw new ArgumentException("InstanceID must be greater than zero", nameof(request.InstanceID));
            if (request.RMMEmpID <= 0) throw new ArgumentException("RMMEmpID must be greater than zero", nameof(request.RMMEmpID));

            var rows = _repo.UpdateRmInput(request.InstanceID, request.RMMEmpID, request.IsAgree, request.IsRMRBSAgree);
            return rows > 0;
        }
    }
}
