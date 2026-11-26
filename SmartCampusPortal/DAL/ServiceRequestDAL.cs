using Microsoft.Data.SqlClient;
using SmartCampusPortal.Models;

namespace SmartCampusPortal.DAL
{
    public class ServiceRequestDAL
    {
        private readonly string _connectionString;

        public ServiceRequestDAL(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("CampusConnection")
                ?? throw new InvalidOperationException("Connection string 'CampusConnection' not found.");
        }

        // Get all requests
        public List<ServiceRequest> GetAll()
        {
            List<ServiceRequest> list = new List<ServiceRequest>();
            using SqlConnection con = new SqlConnection(_connectionString);
            string query = "SELECT RequestId, StudentName, Department, ServiceType, Description, Priority, Status, RequestDate FROM ServiceRequests ORDER BY RequestId DESC";
            using SqlCommand cmd = new SqlCommand(query, con);
            con.Open();
            using SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(MapReader(dr));
            }
            return list;
        }

        // Get single request by ID
        public ServiceRequest? GetById(int id)
        {
            using SqlConnection con = new SqlConnection(_connectionString);
            string query = "SELECT RequestId, StudentName, Department, ServiceType, Description, Priority, Status, RequestDate FROM ServiceRequests WHERE RequestId = @RequestId";
            using SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@RequestId", id);
            con.Open();
            using SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                return MapReader(dr);
            }
            return null;
        }

        // Insert new request
        public void Insert(ServiceRequest request)
        {
            using SqlConnection con = new SqlConnection(_connectionString);
            string query = @"
                INSERT INTO ServiceRequests
                    (StudentName, Department, ServiceType, Description, Priority, Status)
                VALUES
                    (@StudentName, @Department, @ServiceType, @Description, @Priority, @Status)";
            using SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@StudentName", request.StudentName);
            cmd.Parameters.AddWithValue("@Department", request.Department);
            cmd.Parameters.AddWithValue("@ServiceType", request.ServiceType);
            cmd.Parameters.AddWithValue("@Description", request.Description);
            cmd.Parameters.AddWithValue("@Priority", string.IsNullOrWhiteSpace(request.Priority) ? "Medium" : request.Priority);
            cmd.Parameters.AddWithValue("@Status", "Pending");
            con.Open();
            cmd.ExecuteNonQuery();
        }

        // Update request status
        public bool UpdateStatus(int id, string status)
        {
            using SqlConnection con = new SqlConnection(_connectionString);
            string query = @"
                UPDATE ServiceRequests
                SET Status = @Status
                WHERE RequestId = @RequestId";
            using SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Status", status);
            cmd.Parameters.AddWithValue("@RequestId", id);
            con.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        private static ServiceRequest MapReader(SqlDataReader dr)
        {
            return new ServiceRequest
            {
                RequestId = Convert.ToInt32(dr["RequestId"]),
                StudentName = dr["StudentName"].ToString() ?? string.Empty,
                Department = dr["Department"].ToString() ?? string.Empty,
                ServiceType = dr["ServiceType"].ToString() ?? string.Empty,
                Description = dr["Description"].ToString() ?? string.Empty,
                Priority = dr["Priority"].ToString() ?? string.Empty,
                Status = dr["Status"].ToString() ?? string.Empty,
                RequestDate = Convert.ToDateTime(dr["RequestDate"])
            };
        }
    }
}
