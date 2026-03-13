using System;
using Npgsql;

namespace Infrastructure;

public class DbContext
{
    string connString = "Host=localhost;Port=5432;Database=testdb;Username=postgres;Password=maradona@$$34";
    public NpgsqlConnection GetConnection() => new NpgsqlConnection(connString);
}
