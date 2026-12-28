using System.Text.Json;
using System.Diagnostics;

var json = new JsonSerializerOptions { IncludeFields = true, IgnoreReadOnlyProperties = true };
var catalog = JsonSerializer.Deserialize<Catalog>(File.ReadAllText("catalog.json"), json);
var users = new Dictionary<string, Player>();
const string save = "wins.json";
var scores = File.Exists(save) ? JsonSerializer.Deserialize<Dictionary<string,int>>(File.ReadAllText(save)) : new();
var clock = Stopwatch.StartNew();
var app = WebApplication.CreateBuilder(args).Build();

void Tick(long now)
{
    foreach (var p in users.Values)
    {
        if (now - p.seen > 4000) p.queue = null;
        var match = p.match;
        if (match == null || match.game.Finished) continue;
        var pair = match.players;
        for (int i = 0; i < 2; i++)
            if (now - pair[i].seen > 4000 || pair[i].quit)
                match.game.fighters[i].health = 0;
        if (match.game.Finished)
            foreach (var fighter in match.game.fighters) { fighter.damageTaken = 0; fighter.last = Move.None; }
        if (!match.game.Finished && now >= match.end)
        {
            match.game.Resolve(pair[0].choice, pair[1].choice);
            pair[0].choice = pair[1].choice = Move.None;
            match.end = now + Duel.AnimationMs + match.game.duration + Duel.ClashMs;
        }
        if (!match.game.Finished) continue;
        for (int i = 0; i < 2; i++)
        {
            if (match.game.fighters[i].health > 0)
                scores[pair[i].token] = scores.GetValueOrDefault(pair[i].token) + 1;
        }
        File.WriteAllText(save + ".tmp", JsonSerializer.Serialize(scores));
        File.Move(save + ".tmp", save, true);
    }
    foreach (var key in users.Where(x => now - x.Value.seen > 60000).Select(x => x.Key).ToArray())
        users.Remove(key);
}

app.MapPost("/play", async (HttpContext context) =>
{
    Request r = await JsonSerializer.DeserializeAsync<Request>(context.Request.Body, json);
    if (r == null) return Results.BadRequest();
    lock (users)
    {
        long now = clock.ElapsedMilliseconds;
        Tick(now);
        string token = Guid.TryParseExact(r.token, "N", out var id) ? id.ToString("N") : Guid.NewGuid().ToString("N");
        if (!users.TryGetValue(token, out var p)) users[token] = p = new Player { token = token };
        p.seen = now;
        if (r.command == "quit")
        {
            p.queue = null;
            p.quit = true;
            Tick(now);
        }
        if (r.command == "join" && (p.match == null || p.match.game.Finished))
        {
            string code = r.code ?? "";
            if (code.Length != 0 && (code.Length != 5 || !code.All(char.IsAsciiDigit))) return Results.BadRequest();
            var fighter = catalog.Create(r.hero, r.gear, scores.GetValueOrDefault(token));
            if (fighter == null) return Results.BadRequest();
            p.match = null;
            p.fighter = fighter;
            p.queue = code;
            p.quit = false;
            p.choice = Move.None;
            var candidates = users.Values.Where(x => x != p && x.queue == code).ToArray();
            if (candidates.Length > 0)
            {
                var other = candidates[Random.Shared.Next(candidates.Length)];
                p.queue = other.queue = null;
                p.match = other.match = new Match {
                    players = new[] { other, p }, end = now + 2450 + Duel.ClashMs,
                    game = new Duel { fighters = new[] { other.fighter, p.fighter } }
                };
            }
        }
        var m = p.match;
        if (m != null && !m.game.Finished && r.round == m.game.round &&
            r.command == "poll" && p.choice == Move.None && Duel.CanChoose(m.end - now) && p.fighter.Allows(r.move) && r.move != Move.None)
            p.choice = r.move;
        var response = new Snapshot { token = token, wins = scores.GetValueOrDefault(token),
            duel = m?.game, remaining = m == null ? 0 : (int)(m.end - now),
            seat = m?.players[1] == p ? 1 : 0 };
        return Results.Text(JsonSerializer.Serialize(response, json), "application/json");
    }
});
using var timer = new Timer(_ => { lock (users) Tick(clock.ElapsedMilliseconds); }, null, 50, 50);
app.Run();

class Player
{
    public string token, queue;
    public long seen;
    public bool quit;
    public Move choice;
    public Fighter fighter;
    public Match match;
}
class Match
{
    public Player[] players;
    public Duel game;
    public long end;
}
