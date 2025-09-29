using System;
using System.Data;
using Microsoft.Data.SqlClient;
using WFHSecurityPledgeAPI.Models;

namespace WFHSecurityPledgeAPI.DataAccess
{
    public class SecurityPledgeRepository
    {
        private readonly string _connectionString;

        public SecurityPledgeRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new ArgumentNullException(nameof(configuration));
        }

        public SecurityPledgeDetails? GetDetailsBySpid(int spid)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("WFHSecurityPledge_GetDetails", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.Add(new SqlParameter("@SPID", SqlDbType.Int) { Value = spid });

            conn.Open();
            using var rdr = cmd.ExecuteReader();
            if (!rdr.Read()) return null;

            var model = new SecurityPledgeDetails
            {
                InstanceID = rdr.IsDBNull(rdr.GetOrdinal("InstanceID")) ? 0L : Convert.ToInt64(rdr["InstanceID"]),
                WFStatus = rdr.IsDBNull(rdr.GetOrdinal("WFStatus")) ? string.Empty : rdr["WFStatus"].ToString() ?? string.Empty,
                EmpIsAgree = rdr.IsDBNull(rdr.GetOrdinal("EmpIsAgree")) ? (bool?)null : Convert.ToBoolean(rdr["EmpIsAgree"]),
                RMIsAgree = rdr.IsDBNull(rdr.GetOrdinal("RMIsAgree")) ? (bool?)null : Convert.ToBoolean(rdr["RMIsAgree"]),
                RMRBSIsAgree = rdr.IsDBNull(rdr.GetOrdinal("RMRBSIsAgree")) ? (bool?)null : Convert.ToBoolean(rdr["RMRBSIsAgree"]),
                PledgeDesc = rdr.IsDBNull(rdr.GetOrdinal("PledgeDesc")) ? string.Empty : rdr["PledgeDesc"].ToString() ?? string.Empty
            };

            return model;
        }

        public int UpdateEmpInput(long instanceId, bool isAgree)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("WFHSecurityPledge_InsertUpdate_EmpInput", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.Add(new SqlParameter("@InstanceID", SqlDbType.BigInt) { Value = instanceId });
            cmd.Parameters.Add(new SqlParameter("@IsAgree", SqlDbType.Bit) { Value = isAgree });

            conn.Open();
            return cmd.ExecuteNonQuery();
        }

        public int UpdateRmInput(long instanceId, int rmmEmpId, bool isAgree, bool? isRmrbsAgree)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("WFHSecurityPledge_InsertUpdate_RMInput", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.Add(new SqlParameter("@InstanceID", SqlDbType.BigInt) { Value = instanceId });
            cmd.Parameters.Add(new SqlParameter("@RMMEmpID", SqlDbType.Int) { Value = rmmEmpId });
            cmd.Parameters.Add(new SqlParameter("@IsAgree", SqlDbType.Bit) { Value = isAgree });
            var p = new SqlParameter("@IsRMRBSAgree", SqlDbType.Bit)
            {
                Value = isRmrbsAgree.HasValue ? (object)isRmrbsAgree.Value : DBNull.Value
            };
            cmd.Parameters.Add(p);

            conn.Open();
            return cmd.ExecuteNonQuery();
        }
    }
}
