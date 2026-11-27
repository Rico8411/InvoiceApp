using InvoiceApp.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
namespace InvoiceApp.DataAccess
{
    internal class AuditLogRepository
    {
        public void Write(string action, string entity, int? entityId, string description, string oldValue=null, string newValue=null, int? userId=null, string username=null)
        {
            using (SqlConnection c=Database.OpenConnection())
            using (SqlCommand cmd=Database.CreateStoredProcedureCommand(c,"InsertAuditLog"))
            {
                cmd.Parameters.Add("@UserId",SqlDbType.Int).Value=userId.HasValue?(object)userId.Value:DBNull.Value;
                cmd.Parameters.Add("@Username",SqlDbType.NVarChar,100).Value=username ?? (CurrentUser.User != null ? CurrentUser.User.Username : "Unknown");
                cmd.Parameters.Add("@Action",SqlDbType.NVarChar,50).Value=action;
                cmd.Parameters.Add("@EntityName",SqlDbType.NVarChar,100).Value=entity;
                cmd.Parameters.Add("@EntityId",SqlDbType.Int).Value=entityId.HasValue?(object)entityId.Value:DBNull.Value;
                cmd.Parameters.Add("@Description",SqlDbType.NVarChar,500).Value=description ?? (object)DBNull.Value;
                cmd.Parameters.Add("@OldValue",SqlDbType.NVarChar,-1).Value=oldValue ?? (object)DBNull.Value;
                cmd.Parameters.Add("@NewValue",SqlDbType.NVarChar,-1).Value=newValue ?? (object)DBNull.Value;
                cmd.ExecuteNonQuery();
            }
        }
        public List<AuditLog> GetLogs(DateTime? fromDate, DateTime? toDate, string username, string entity)
        {
            var list=new List<AuditLog>();
            using(SqlConnection c=Database.OpenConnection())
            using(SqlCommand cmd=Database.CreateStoredProcedureCommand(c,"GetAuditLogs"))
            {
                cmd.Parameters.Add("@FromDate",SqlDbType.Date).Value=fromDate.HasValue?(object)fromDate.Value.Date:DBNull.Value;
                cmd.Parameters.Add("@ToDate",SqlDbType.Date).Value=toDate.HasValue?(object)toDate.Value.Date:DBNull.Value;
                cmd.Parameters.Add("@Username",SqlDbType.NVarChar,100).Value=string.IsNullOrWhiteSpace(username)?(object)DBNull.Value:username;
                cmd.Parameters.Add("@EntityName",SqlDbType.NVarChar,100).Value=string.IsNullOrWhiteSpace(entity)?(object)DBNull.Value:entity;
                using(SqlDataReader r=cmd.ExecuteReader()) while(r.Read()) list.Add(new AuditLog { LogId=Convert.ToInt64(r["LogId"]), Username=Convert.ToString(r["Username"]), Action=Convert.ToString(r["Action"]), EntityName=Convert.ToString(r["EntityName"]), EntityId=r["EntityId"]==DBNull.Value?(int?)null:Convert.ToInt32(r["EntityId"]), Description=Convert.ToString(r["Description"]), OldValue=Convert.ToString(r["OldValue"]), NewValue=Convert.ToString(r["NewValue"]), LogDate=Convert.ToDateTime(r["LogDate"]) });
            }
            return list;
        }
    }
}
