using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var config = LoadConfiguration();
using var httpClient = CreateHttpClient(config.BaseUrl);

Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine("============================================================");
Console.WriteLine("       TruckTrack GPS Simulator (.NET Console App)          ");
Console.WriteLine("============================================================");
Console.ResetColor();
Console.WriteLine($"API Base URL : {config.BaseUrl}");
Console.WriteLine($"Driver Email : {config.DriverEmail}");
Console.WriteLine($"Trip ID      : {config.DefaultTripId}");
Console.WriteLine($"Ping Interval: {config.IntervalSeconds} seconds\n");

// 1. Authenticate driver to obtain JWT token
string? token = await AuthenticateDriverAsync(httpClient, config);
if (string.IsNullOrWhiteSpace(token))
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("[ERROR] Authentication failed. Make sure TruckTrack.API is running and seeded.");
    Console.ResetColor();
    return;
}

httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("[OK] Driver authenticated successfully. JWT token acquired.\n");
Console.ResetColor();

// 2. Allow user to pick route or run all prepared routes sequentially
Console.WriteLine("Select Simulation Scenario:");
Console.WriteLine("  [1] Route 1: Sahab Warehouse -> Abdali Hub (Includes SPEEDING > 90 km/h)");
Console.WriteLine("  [2] Route 2: Sahab Warehouse -> Downtown Amman (Includes RESTRICTED ZONE entry)");
Console.WriteLine("  [3] Run All Routes Sequentially (Full Demo)");
Console.Write("\nChoice [1-3] (default 3): ");
var choice = Console.ReadLine()?.Trim();

var routesToRun = choice switch
{
    "1" => new List<SimulationRoute> { PreparedRoutes.GetSpeedingRoute(config.DefaultTripId) },
    "2" => new List<SimulationRoute> { PreparedRoutes.GetRestrictedZoneRoute(config.DefaultTripId) },
    _ => new List<SimulationRoute>
    {
        PreparedRoutes.GetSpeedingRoute(config.DefaultTripId),
        PreparedRoutes.GetRestrictedZoneRoute(config.DefaultTripId)
    }
};

using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    cts.Cancel();
    Console.WriteLine("\n[INFO] Stopping simulation...");
};

// 3. Stream GPS pings every 2 seconds
foreach (var route in routesToRun)
{
    if (cts.Token.IsCancellationRequested) break;

    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine($"\n--- Starting: {route.Name} ({route.Waypoints.Count} waypoints) ---");
    Console.ResetColor();

    for (int i = 0; i < route.Waypoints.Count; i++)
    {
        if (cts.Token.IsCancellationRequested) break;

        var wp = route.Waypoints[i];
        var payload = new LocationPingRequest(
            TripId: route.TripId,
            Latitude: wp.Latitude,
            Longitude: wp.Longitude,
            SpeedKmh: wp.SpeedKmh,
            RecordedAt: DateTime.UtcNow
        );

        await SendPingAsync(httpClient, config.PingEndpoint, payload, i + 1, route.Waypoints.Count, wp.Note, cts.Token);

        if (i < route.Waypoints.Count - 1)
        {
            await Task.Delay(TimeSpan.FromSeconds(config.IntervalSeconds), cts.Token);
        }
    }
}

Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine("\n============================================================");
Console.WriteLine("       GPS Simulation Completed!                            ");
Console.WriteLine("============================================================");
Console.ResetColor();

// ---------------- Helper Methods & Models ----------------

static SimulatorConfig LoadConfiguration()
{
    var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
    if (!File.Exists(path))
    {
        return new SimulatorConfig();
    }

    using var doc = JsonDocument.Parse(File.ReadAllText(path));
    if (!doc.RootElement.TryGetProperty("ApiSettings", out var section))
    {
        return new SimulatorConfig();
    }

    return new SimulatorConfig
    {
        BaseUrl = section.TryGetProperty("BaseUrl", out var b) ? b.GetString() ?? "https://localhost:7001" : "https://localhost:7001",
        LoginEndpoint = section.TryGetProperty("LoginEndpoint", out var l) ? l.GetString() ?? "/api/auth/login" : "/api/auth/login",
        PingEndpoint = section.TryGetProperty("PingEndpoint", out var p) ? p.GetString() ?? "/api/tracking/pings" : "/api/tracking/pings",
        DriverEmail = section.TryGetProperty("DriverEmail", out var e) ? e.GetString() ?? "driver1@trucktrack.jo" : "driver1@trucktrack.jo",
        DriverPassword = section.TryGetProperty("DriverPassword", out var pw) ? pw.GetString() ?? "Pass@123" : "Pass@123",
        DefaultTripId = section.TryGetProperty("DefaultTripId", out var t) ? t.GetInt32() : 1,
        IntervalSeconds = section.TryGetProperty("IntervalSeconds", out var iv) ? iv.GetInt32() : 2
    };
}

static HttpClient CreateHttpClient(string baseUrl)
{
    var handler = new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
    };

    return new HttpClient(handler)
    {
        BaseAddress = new Uri(baseUrl.TrimEnd('/')),
        Timeout = TimeSpan.FromSeconds(15)
    };
}

static async Task<string?> AuthenticateDriverAsync(HttpClient client, SimulatorConfig config)
{
    try
    {
        var loginPayload = new { Email = config.DriverEmail, Password = config.DriverPassword };
        var response = await client.PostAsJsonAsync(config.LoginEndpoint, loginPayload);

        if (!response.IsSuccessStatusCode)
        {
            var err = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"[AUTH ERROR] HTTP {(int)response.StatusCode}: {err}");
            return null;
        }

        var json = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        if (TryExtractToken(root, out var token)) return token;
        if (root.TryGetProperty("data", out var dataElem) && TryExtractToken(dataElem, out token)) return token;

        Console.WriteLine($"[AUTH ERROR] Token field not found in response: {json}");
        return null;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[CONNECTION ERROR] Could not reach API at {config.BaseUrl}: {ex.Message}");
        return null;
    }
}

static bool TryExtractToken(JsonElement element, out string? token)
{
    foreach (var propName in new[] { "token", "Token", "accessToken", "AccessToken", "jwtToken" })
    {
        if (element.TryGetProperty(propName, out var prop) && prop.ValueKind == JsonValueKind.String)
        {
            token = prop.GetString();
            return !string.IsNullOrWhiteSpace(token);
        }
    }
    token = null;
    return false;
}

static async Task SendPingAsync(
    HttpClient client,
    string endpoint,
    LocationPingRequest payload,
    int step,
    int total,
    string note,
    CancellationToken ct)
{
    try
    {
        var response = await client.PostAsJsonAsync(endpoint, payload, ct);
        var timestamp = DateTime.Now.ToString("HH:mm:ss");

        if (response.IsSuccessStatusCode)
        {
            bool isAlertCase = note.Contains("SPEEDING", StringComparison.OrdinalIgnoreCase) ||
                               note.Contains("RESTRICTED", StringComparison.OrdinalIgnoreCase);

            Console.ForegroundColor = isAlertCase ? ConsoleColor.Red : ConsoleColor.Green;
            Console.WriteLine(
                $"[{timestamp}] Ping {step:D2}/{total:D2} | Lat: {payload.Latitude:F4}, Lng: {payload.Longitude:F4} | Speed: {payload.SpeedKmh,5:F1} km/h | {note}");
            Console.ResetColor();
        }
        else
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine($"[{timestamp}] Ping {step:D2}/{total:D2} FAILED (HTTP {(int)response.StatusCode}): {body}");
            Console.ResetColor();
        }
    }
    catch (OperationCanceledException)
    {
        // Graceful stop
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[ERROR] Failed to send ping {step}: {ex.Message}");
        Console.ResetColor();
    }
}

public sealed record SimulatorConfig
{
    public string BaseUrl { get; init; } = "https://localhost:7001";
    public string LoginEndpoint { get; init; } = "/api/auth/login";
    public string PingEndpoint { get; init; } = "/api/tracking/pings";
    public string DriverEmail { get; init; } = "driver1@trucktrack.jo";
    public string DriverPassword { get; init; } = "Pass@123";
    public int DefaultTripId { get; init; } = 1;
    public int IntervalSeconds { get; init; } = 2;
}

public sealed record LocationPingRequest(
    int TripId,
    double Latitude,
    double Longitude,
    double SpeedKmh,
    DateTime RecordedAt
);

public sealed record Waypoint(double Latitude, double Longitude, double SpeedKmh, string Note);

public sealed record SimulationRoute(string Name, int TripId, List<Waypoint> Waypoints);

public static class PreparedRoutes
{
    // Route 1: Sahab Central Warehouse (31.8706, 36.0048) -> Abdali Distribution Hub (31.9628, 35.9082)
    public static SimulationRoute GetSpeedingRoute(int tripId) => new(
        Name: "Sahab Warehouse -> Abdali Hub (Speeding Scenario)",
        TripId: tripId,
        Waypoints:
        [
            new(31.8706, 36.0048, 35.0, "Departing Sahab Central Warehouse"),
            new(31.8840, 35.9910, 62.0, "Normal highway cruising"),
            new(31.8995, 35.9750, 78.5, "Normal highway cruising"),
            new(31.9150, 35.9600, 108.5, "ALERT: SPEEDING (108.5 km/h)"),
            new(31.9280, 35.9460, 116.0, "ALERT: SPEEDING (116.0 km/h)"),
            new(31.9410, 35.9310, 72.0, "Decelerating to safe speed"),
            new(31.9540, 35.9180, 55.0, "Approaching Abdali District"),
            new(31.9628, 35.9082, 20.0, "Arrived at Abdali Distribution Hub")
        ]
    );

    // Route 2: Sahab Warehouse -> Downtown Amman Restricted Zone (31.9516, 35.9333)
    public static SimulationRoute GetRestrictedZoneRoute(int tripId) => new(
        Name: "Highway -> Downtown Amman Restricted Zone Scenario",
        TripId: tripId,
        Waypoints:
        [
            new(31.9220, 35.9620, 65.0, "Heading toward Central Amman"),
            new(31.9350, 35.9480, 58.0, "Approaching Downtown perimeter"),
            new(31.9460, 35.9380, 48.0, "Near Restricted Zone boundary"),
            new(31.9516, 35.9333, 42.0, "ALERT: ENTERED RESTRICTED ZONE (Downtown Amman)"),
            new(31.9522, 35.9328, 40.0, "ALERT: INSIDE RESTRICTED ZONE"),
            new(31.9590, 35.9210, 55.0, "Exited Restricted Zone -> Heading to Abdali"),
            new(31.9628, 35.9082, 15.0, "Arrived safely at destination")
        ]
    );
}