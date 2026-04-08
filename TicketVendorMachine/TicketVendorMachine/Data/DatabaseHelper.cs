using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using TicketVendorMachine.Models;

namespace TicketVendorMachine.Data
{
    public class DatabaseHelper
    {
        private string connectionString =
            @"Server=.\MSSQLSERVER02;Database=TicketVendorMachineDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public List<Destination> GetDestinations()
        {
            List<Destination> list = new List<Destination>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Destinations";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new Destination
                    {
                        DestinationID = (int)reader["DestinationID"],
                        DestinationName = reader["DestinationName"].ToString(),
                        Fare = (decimal)reader["Fare"]
                    });
                }
            }

            return list;
        }
        public int InsertTransaction(int destinationId, string paymentMethod, string cardNumber, decimal amount, string status)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
            INSERT INTO Transactions (DestinationID, PaymentMethod, CardNumber, Amount, Status)
            OUTPUT INSERTED.TransactionID
            VALUES (@DestinationID, @PaymentMethod, @CardNumber, @Amount, @Status)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@DestinationID", destinationId);
                cmd.Parameters.AddWithValue("@PaymentMethod", paymentMethod);
                cmd.Parameters.AddWithValue("@CardNumber", (object)cardNumber ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Amount", amount);
                cmd.Parameters.AddWithValue("@Status", status);

                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }
        public void InsertTicket(int transactionId, string ticketCode)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
            INSERT INTO Tickets (TransactionID, TicketCode)
            VALUES (@TransactionID, @TicketCode)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TransactionID", transactionId);
                cmd.Parameters.AddWithValue("@TicketCode", ticketCode);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public DataTable GetTransactionsReport()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT t.TransactionID, d.DestinationName, t.PaymentMethod,
                   t.Amount, t.Status, t.CreatedAt
            FROM Transactions t
            JOIN Destinations d ON t.DestinationID = d.DestinationID
            ORDER BY t.TransactionID DESC";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                adapter.Fill(dt);
            }

            return dt;
        }
    }
}