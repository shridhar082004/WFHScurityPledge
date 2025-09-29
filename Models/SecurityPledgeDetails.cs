namespace WFHSecurityPledgeAPI.Models
{
    public class SecurityPledgeDetails
    {
        // InstanceID is BIGINT in SPs → use long
        public long InstanceID { get; set; }
        public string WFStatus { get; set; } = string.Empty;
        public bool? EmpIsAgree { get; set; }
        public bool? RMIsAgree { get; set; }
        public bool? RMRBSIsAgree { get; set; }
        public string PledgeDesc { get; set; } = string.Empty;

        // Optional placeholder fields (SP does not currently return these)
        public string EmployeeName { get; set; } = string.Empty;
        public string EmployeeID { get; set; } = string.Empty;
    }

    public class EmpInputRequest
    {
        public long InstanceID { get; set; }
        public bool IsAgree { get; set; }
    }

    public class RmInputRequest
    {
        public long InstanceID { get; set; }
        public int RMMEmpID { get; set; }
        public bool IsAgree { get; set; }
        public bool? IsRMRBSAgree { get; set; }
    }
}
