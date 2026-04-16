using System.Data;
using Microsoft.Data.SqlClient;

namespace Gr8FoodManagementSystem.Data;

public class DatabaseHelper
{
    private readonly string _connectionString;

    public DatabaseHelper(string connectionString)
    {
        _connectionString = connectionString;
    }

    public SqlConnection CreateConnection()
    {
        return new SqlConnection(_connectionString);
    }

    public DataTable ExecuteDataTable(string sql, params SqlParameter[] parameters)
    {
        using var connection = CreateConnection();
        using var command = CreateCommand(sql, connection, null, parameters);
        using var adapter = new SqlDataAdapter(command);
        var table = new DataTable();
        connection.Open();
        adapter.Fill(table);
        return table;
    }

    public int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
    {
        using var connection = CreateConnection();
        using var command = CreateCommand(sql, connection, null, parameters);
        connection.Open();
        return command.ExecuteNonQuery();
    }

    public object? ExecuteScalar(string sql, params SqlParameter[] parameters)
    {
        using var connection = CreateConnection();
        using var command = CreateCommand(sql, connection, null, parameters);
        connection.Open();
        return command.ExecuteScalar();
    }

    public T ExecuteInTransaction<T>(Func<SqlConnection, SqlTransaction, T> action)
    {
        using var connection = CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();

        try
        {
            var result = action(connection, transaction);
            transaction.Commit();
            return result;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void ExecuteInTransaction(Action<SqlConnection, SqlTransaction> action)
    {
        ExecuteInTransaction((connection, transaction) =>
        {
            action(connection, transaction);
            return true;
        });
    }

    public static SqlCommand CreateCommand(string sql, SqlConnection connection, SqlTransaction? transaction, params SqlParameter[] parameters)
    {
        var command = connection.CreateCommand();
        command.CommandText = sql;
        command.Transaction = transaction;

        if (parameters.Length > 0)
        {
            command.Parameters.AddRange(parameters);
        }

        return command;
    }
}
