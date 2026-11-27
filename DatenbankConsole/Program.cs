using Npgsql;

// Construct CREATE TABLE statements
var statements = new List<string> {@"
    CREATE TABLE person(
        id INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
        name VARCHAR(255) NOT NULL UNIQUE,
        age int,
        thought varchar(200)
    )",

};


var connString = "Host=localhost,Port=5432;Username=Nirual09;Password=pwfsew;Database=postgres"; 
await using var conn = new NpgsqlConnection(connString);

await conn.OpenAsync();


try
{
    // Create a new data source
    using var dataSource =  NpgsqlDataSource.Create(connString);

    // Execute each CREATE TABLE statement
    foreach (var statement in statements)
    {
        await using var cmd = dataSource.CreateCommand(statement);
        await cmd.ExecuteNonQueryAsync();
    }

    Console.WriteLine("The tables have been created successfully.");

}
catch (NpgsqlException ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}