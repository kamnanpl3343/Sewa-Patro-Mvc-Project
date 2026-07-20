using Microsoft.Data.SqlClient;
using SewaPatra.Models;
using SewaPatra.Models.ReportModels;
using SewaPatra.Models.ReportModels;

namespace SewaPatra.DataAccess
{
    public class ReportRepository
    {
        private readonly string _connectionString;
        public ReportRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        public List<SewaPatraIssueRegister> GetSewaPatraIssueRegister()
        {
            List<SewaPatraIssueRegister> sewaPatraIssueRegister = new List<SewaPatraIssueRegister>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"SELECT TranId,Entered_Date As [Date], SPI.Donor As DonorId,DM.Name As DonorName,DMA.Area_name As DonorArea, SPI.Coordinator As CoordinatorId,CM.Name As CoordinatorName,CMA.Area_name As CoordinatorArea, 
                                    DonationBox As BoxId,Db.Box_Number As DonationBox,Issue_Date As IssueDate, Recurring, Due_Date As DueDate, Remarks 
                                    FROM SewaPatraIssue SPI
                                    INNER JOIN Donor_master DM ON DM.Id=SPI.Donor
                                    INNER Join Area_Master DMA ON DM.Area=DMA.Id
                                    INNER JOIN Coordinator_master CM ON CM.Id=SPI.Coordinator
                                    INNER JOIN Area_Master CMA ON CM.Area_Under=CMA.Id 
                                    INNER JOIN DonationBox DB ON Db.Id=SPI.DonationBox
                                    WHERE 1=1 ORDER BY Entered_Date";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        sewaPatraIssueRegister.Add(new SewaPatraIssueRegister
                        {
                            TranId = reader["TranId"].ToString(),
                            Date = Convert.ToDateTime(reader["Date"]).ToString("dd/MM/yyyy"),
                            DonorId = Convert.ToInt32(reader["DonorId"]),
                            DonorName = reader["DonorName"].ToString(),
                            DonorArea = reader["DonorArea"].ToString(),
                            CoordinatorId = Convert.ToInt32(reader["CoordinatorId"]),
                            CoordinatorName = reader["CoordinatorName"].ToString(),
                            CoordinatorArea = reader["CoordinatorArea"].ToString(),
                            BoxId = reader["BoxId"].ToString(),
                            DonationBox = reader["DonationBox"].ToString(),
                            IssueDate = Convert.ToDateTime(reader["IssueDate"]).ToString("dd/MM/yyyy"),
                            Recurring = reader["Recurring"].ToString(),
                            DueDate = Convert.ToDateTime(reader["DueDate"]).ToString("dd/MM/yyyy"),
                            Remarks = reader["Remarks"].ToString()
                        });
                    }
                }
            }
            return sewaPatraIssueRegister;
        }
        public List<SewaPatraReceiptRegister> GetSewaPatraReceiptRegister()
        {
            List<SewaPatraReceiptRegister> sewaPatraReceiptRegister = new List<SewaPatraReceiptRegister>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"SELECT SPR_TranId As TranId,Date As [Date], SPR.Donor As DonorId,DM.Name As DonorName,DMA.Area_name As DonorArea, SPR.Coordinator As CoordinatorId
                                    ,CM.Name As CoordinatorName,CMA.Area_name As CoordinatorArea,DonationBox As BoxId,Db.Box_Number As DonationBox,Receive_Date As ReceiveDate, Remarks 
                                    FROM SewaPatraReceipt SPR
                                    INNER JOIN Donor_master DM ON DM.Id=SPR.Donor
                                    INNER Join Area_Master DMA ON DM.Area=DMA.Id
                                    INNER JOIN Coordinator_master CM ON CM.Id=SPR.Coordinator
                                    INNER JOIN Area_Master CMA ON CM.Area_Under=CMA.Id 
                                    INNER JOIN DonationBox DB ON Db.Id=SPR.DonationBox
                                    WHERE 1=1 ORDER BY [Date]";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        sewaPatraReceiptRegister.Add(new SewaPatraReceiptRegister
                        {
                            TranId = reader["TranId"].ToString(),
                            Date = Convert.ToDateTime(reader["Date"]).ToString("dd/MM/yyyy"),
                            DonorId = Convert.ToInt32(reader["DonorId"]),
                            DonorName = reader["DonorName"].ToString(),
                            DonorArea = reader["DonorArea"].ToString(),
                            CoordinatorId = Convert.ToInt32(reader["CoordinatorId"]),
                            CoordinatorName = reader["CoordinatorName"].ToString(),
                            CoordinatorArea = reader["CoordinatorArea"].ToString(),
                            BoxId = reader["BoxId"].ToString(),
                            DonationBox = reader["DonationBox"].ToString(),
                            Receive_Date = Convert.ToDateTime(reader["ReceiveDate"]).ToString("dd/MM/yyyy"),
                            Remarks = reader["Remarks"].ToString()
                        });
                    }
                }
            }
            return sewaPatraReceiptRegister;
        }
        public List<SewaPatraDueReport> GetSewaPatraDueReport()
        {
            List<SewaPatraDueReport> sewaPatraDueReport = new List<SewaPatraDueReport>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"Select ROW_NUMBER() OVER (ORDER BY DonationBox) AS SNo,Db.Box_Number,SPI.Issue_Date As IssueDate,SPI.Due_Date As DueDate,DM.Name As Donor,
                                AM.Area_name As DonorArea,CM.Name As Coordinator
                                FROM SewaPatraIssue SPI
                                INNER JOIN DonationBox DB ON Db.Id=SPI.DonationBox
                                INNER JOIN Donor_master DM ON Dm.Id=SPI.Donor
                                INNER JOIN Coordinator_master CM ON CM.ID=SPI.Coordinator
                                INNER JOIN Area_Master AM ON Am.ID=Dm.Area
                                ORDER BY Due_Date DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        sewaPatraDueReport.Add(new SewaPatraDueReport
                        {
                            SNo = reader["SNo"].ToString(),
                            DonationBox = reader["Box_Number"].ToString(),
                            IssueDate = Convert.ToDateTime(reader["IssueDate"]).ToString("dd/MM/yyyy"),
                            DonorName = reader["Donor"].ToString(),
                            DonorArea = reader["DonorArea"].ToString(),
                            DueDate = Convert.ToDateTime(reader["DueDate"]).ToString("dd/MM/yyyy"),
                            Coordinator = reader["Coordinator"].ToString()
                        });
                    }
                }
            }
            return sewaPatraDueReport;
        }
    }
}