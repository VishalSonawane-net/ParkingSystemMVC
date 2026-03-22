namespace ParkingSystemMVC.Data
{
    using ParkingSystemMVC.Models;
    using System.Data;
    using System.Data.SqlClient;
    using System.Collections.Generic;
    //using Microsoft.Data.SqlClient;

    public class DBHelper
    {
        private readonly string _connectionString;

        public DBHelper(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection");
        }

        public void AddVehicle(Parking p)
        {
            using SqlConnection con = new SqlConnection(_connectionString);

            SqlCommand cmd = new SqlCommand("sp_AddVehicle", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@VehicleNumber", p.VehicleNumber);
            cmd.Parameters.AddWithValue("@VehicleType", p.VehicleType);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        public List<Parking> GetAll()
        {
            List<Parking> list = new List<Parking>();

            using SqlConnection con = new SqlConnection(_connectionString);

            SqlCommand cmd = new SqlCommand("sp_GetAllVehicles", con);
            cmd.CommandType = CommandType.StoredProcedure;

            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new Parking
                {
                    Id = (int)reader["Id"],
                    VehicleNumber = reader["VehicleNumber"].ToString(),
                    VehicleType = reader["VehicleType"].ToString(),
                    EntryTime = (DateTime)reader["EntryTime"],
                    ExitTime = reader["ExitTime"] as DateTime?,
                    Charges = reader["Charges"] as decimal?
                });
            }

            return list;
        }

        public void ExitVehicle(int id)
        {
            using SqlConnection con = new SqlConnection(_connectionString);

            SqlCommand cmd = new SqlCommand("sp_ExitVehicle", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Id", id);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        public Dashboard GetDashboard()
        {
            Dashboard d = new Dashboard();

            using SqlConnection con = new SqlConnection(_connectionString);

            SqlCommand cmd = new SqlCommand("sp_GetDashboardData", con);
            cmd.CommandType = CommandType.StoredProcedure;

            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                d.TotalVehicles = (int)reader["TotalVehicles"];
                d.TotalEarnings = (decimal)reader["TotalEarnings"];
                d.ActiveVehicles = (int)reader["ActiveVehicles"];
            }

            return d;
        }
        public EarningReport GetReportByDays(int days)
        {
            EarningReport r = new EarningReport();

            using SqlConnection con = new SqlConnection(_connectionString);

            SqlCommand cmd = new SqlCommand("sp_GetEarningsByDays", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Days", days);

            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                r.TotalVehicles = (int)reader["TotalVehicles"];
                r.TotalEarnings = reader["TotalEarnings"] != DBNull.Value
                    ? (decimal)reader["TotalEarnings"]
                    : 0;
            }

            return r;
        }
    }
}
