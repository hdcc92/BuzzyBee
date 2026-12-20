using System.Data.SQLite;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(policyBuilder =>
    policyBuilder.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()
    )
);

var app = builder.Build();
app.UseHttpsRedirection();
app.UseCors();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseSwagger();
app.UseSwaggerUI();

string dbPath = app.Configuration["DB_PATH"]
    ?? Path.Combine(app.Environment.ContentRootPath, "highscores.db");
Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);

string dataSourceName = $"Data Source={dbPath}";
using var con = new SQLiteConnection(dataSourceName);
con.Open();

string sqlCreate = """
    CREATE TABLE IF NOT EXISTS highscores
        (name TEXT, score INTEGER);
""";

using var cmdCREATE = new SQLiteCommand(sqlCreate, con);
cmdCREATE.ExecuteNonQuery();

app.MapGet("/api/highscores", () => {
    using var con = new SQLiteConnection(dataSourceName);
    con.Open();

    string sqlSELECT = "SELECT * FROM highscores";
    using var cmdSELECT = new SQLiteCommand(sqlSELECT, con);
    using var resultSELECT = cmdSELECT.ExecuteReader();

    var results = new List<Highscore>(); 

    while (resultSELECT.Read())
    {
        var nextJob = new Highscore(
            Convert.ToString(resultSELECT.GetValue(0)) ?? "",
            resultSELECT.GetInt32(1)
        );

        results.Add(nextJob);
    }

    return results;
}
);

app.MapPost("/api/highscores", (Highscore highscores) => {
    using var con = new SQLiteConnection(dataSourceName);
    con.Open();

    string sqlInsert = $"INSERT INTO highscores (name, score) VALUES (@name, @score)";


    using var cmdINSERT = new SQLiteCommand(sqlInsert, con);
    cmdINSERT.Parameters.AddWithValue("@name", highscores.name);
    cmdINSERT.Parameters.AddWithValue("@score", highscores.score);
    cmdINSERT.ExecuteNonQuery();

    return highscores;
});

app.Run();

record Highscore(string name, int score);
