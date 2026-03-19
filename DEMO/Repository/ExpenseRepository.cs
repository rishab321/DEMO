using Dapper;
using DEMO.Model;
using Microsoft.Data.SqlClient;
using Npgsql;
using System.Data;

namespace DEMO.Repository
{
    public class ExpenseRepository
    {
        private readonly string _connectionString;

        public ExpenseRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

            private IDbConnection CreateConnection()
         => new NpgsqlConnection(_connectionString);

        public async Task<IEnumerable<Expense>> GetAllAsync()
        {
            var query = @"SELECT id, title, amount, expense_date AS ExpenseDate 
                      FROM demo_expenses";

            using var connection = CreateConnection();
            return await connection.QueryAsync<Expense>(query);
        }

        // ✅ GET BY ID
        public async Task<Expense> GetByIdAsync(int id)
        {
            var query = @"SELECT id, title, amount, expense_date AS ExpenseDate 
                      FROM demo_expenses 
                      WHERE id = @Id";

            using var connection = CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<Expense>(query, new { Id = id });
        }

        // ✅ CREATE
        public async Task<int> CreateAsync(Expense expense)
        {
            var query = @"
            INSERT INTO demo_expenses (title, amount, expense_date)
            VALUES (@Title, @Amount, @ExpenseDate)
            RETURNING id;
        ";

            using var connection = CreateConnection();
            return await connection.ExecuteScalarAsync<int>(query, expense);
        }
    }
}
