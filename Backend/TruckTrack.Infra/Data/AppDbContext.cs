using Microsoft.EntityFrameworkCore;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Enums;

namespace TruckTrack.Infra.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        private const string DefaultPassword = "Pass@123";

        // Database Tables (DbSets)
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<User> Users => Set<User>();
        public DbSet<PasswordResetToken> PasswordResetTokens => Set<PasswordResetToken>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Truck> Trucks => Set<Truck>();
        public DbSet<Zone> Zones => Set<Zone>();
        public DbSet<Trip> Trips => Set<Trip>();
        public DbSet<TripStop> TripStops => Set<TripStop>();
        public DbSet<LocationPing> LocationPings => Set<LocationPing>();
        public DbSet<Alert> Alerts => Set<Alert>();
        public DbSet<Notification> Notifications => Set<Notification>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Apply all IEntityTypeConfiguration classes from TruckTrack.Infra
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            optionsBuilder.UseSeeding((context, _) =>
            {
                SeedData(context);
            });

            optionsBuilder.UseAsyncSeeding(async (context, _, cancellationToken) =>
            {
                await SeedDataAsync(context, cancellationToken);
            });
        }

        private static void SeedData(DbContext context)
        {
            if (context.Set<User>().FirstOrDefault(u => u.Email == "admin@trucktrack.jo") is not null)
            {
                return;
            }

            string passwordHash = BCrypt.Net.BCrypt.HashPassword(DefaultPassword);
            var anchorDate = new DateTime(2026, 12, 8, 12, 0, 0, DateTimeKind.Utc);
            var baseCreatedDate = anchorDate.AddDays(-45);

            var users = new List<User>
            {
                new()
                {
                    FullName = "System Admin",
                    Email = "admin@trucktrack.jo",
                    PasswordHash = passwordHash,
                    PhoneNumber = "+962790000001",
                    IsActive = true,
                    MustChangePassword = false,
                    RoleId = 1,
                    CreatedAt = baseCreatedDate
                },
                new()
                {
                    FullName = "Sara Al-Khatib",
                    Email = "dispatcher1@trucktrack.jo",
                    PasswordHash = passwordHash,
                    PhoneNumber = "+962790000002",
                    IsActive = true,
                    MustChangePassword = false,
                    RoleId = 2,
                    CreatedAt = baseCreatedDate
                },
                new()
                {
                    FullName = "Rami Haddadin",
                    Email = "dispatcher2@trucktrack.jo",
                    PasswordHash = passwordHash,
                    PhoneNumber = "+962790000003",
                    IsActive = true,
                    MustChangePassword = false,
                    RoleId = 2,
                    CreatedAt = baseCreatedDate
                },
                new()
                {
                    FullName = "Ahmad Mansour",
                    Email = "driver1@trucktrack.jo",
                    PasswordHash = passwordHash,
                    PhoneNumber = "+962790000004",
                    LicenceNumber = "JO-DRV-1001",
                    LicenceExpiry = new DateTime(2029, 6, 15, 0, 0, 0, DateTimeKind.Utc),
                    IsActive = true,
                    MustChangePassword = false,
                    RoleId = 3,
                    CreatedAt = baseCreatedDate
                },
                new()
                {
                    FullName = "Khaled Obeidat",
                    Email = "driver2@trucktrack.jo",
                    PasswordHash = passwordHash,
                    PhoneNumber = "+962790000005",
                    LicenceNumber = "JO-DRV-1002",
                    LicenceExpiry = new DateTime(2028, 11, 20, 0, 0, 0, DateTimeKind.Utc),
                    IsActive = true,
                    MustChangePassword = false,
                    RoleId = 3,
                    CreatedAt = baseCreatedDate
                },
                new()
                {
                    FullName = "Omar Al-Zoubi",
                    Email = "driver3@trucktrack.jo",
                    PasswordHash = passwordHash,
                    PhoneNumber = "+962790000006",
                    LicenceNumber = "JO-DRV-1003",
                    LicenceExpiry = new DateTime(2030, 3, 10, 0, 0, 0, DateTimeKind.Utc),
                    IsActive = true,
                    MustChangePassword = false,
                    RoleId = 3,
                    CreatedAt = baseCreatedDate
                },
                new()
                {
                    FullName = "Tariq Al-Momani",
                    Email = "driver4@trucktrack.jo",
                    PasswordHash = passwordHash,
                    PhoneNumber = "+962790000007",
                    LicenceNumber = "JO-DRV-1004",
                    LicenceExpiry = new DateTime(2029, 9, 1, 0, 0, 0, DateTimeKind.Utc),
                    IsActive = true,
                    MustChangePassword = false,
                    RoleId = 3,
                    CreatedAt = baseCreatedDate
                },
                new()
                {
                    FullName = "Yousef Abu-Ruman",
                    Email = "driver5@trucktrack.jo",
                    PasswordHash = passwordHash,
                    PhoneNumber = "+962790000008",
                    LicenceNumber = "JO-DRV-1005",
                    LicenceExpiry = new DateTime(2028, 8, 25, 0, 0, 0, DateTimeKind.Utc),
                    IsActive = true,
                    MustChangePassword = false,
                    RoleId = 3,
                    CreatedAt = baseCreatedDate
                },
                new()
                {
                    FullName = "Zaid Al-Majali",
                    Email = "driver6@trucktrack.jo",
                    PasswordHash = passwordHash,
                    PhoneNumber = "+962790000009",
                    LicenceNumber = "JO-DRV-1006",
                    LicenceExpiry = new DateTime(2030, 1, 18, 0, 0, 0, DateTimeKind.Utc),
                    IsActive = true,
                    MustChangePassword = false,
                    RoleId = 3,
                    CreatedAt = baseCreatedDate
                }
            };

            context.Set<User>().AddRange(users);

            var customers = new List<Customer>
            {
                new() { Name = "Jordan Logistics & Trade Co.", Phone = "+96265510011", Email = "orders@jordanlogistics.jo", IsActive = true },
                new() { Name = "Amman Fresh Markets", Phone = "+96265520022", Email = "supply@ammanfresh.jo", IsActive = true },
                new() { Name = "Aqaba Industrial Supplies", Phone = "+96232010033", Email = "receiving@aqabaindustrial.jo", IsActive = true },
                new() { Name = "Irbid Cold Storage & Foods", Phone = "+96227240044", Email = "dispatch@irbidcold.jo", IsActive = true },
                new() { Name = "Zarqa Construction Materials", Phone = "+96253980055", Email = "logistics@zarqabuild.jo", IsActive = true },
                new() { Name = "Dead Sea Pharma Distributors", Phone = "+96265850066", Email = "warehouse@deadseapharma.jo", IsActive = true }
            };

            context.Set<Customer>().AddRange(customers);
            context.SaveChanges();

            var zones = new List<Zone>
            {
                new() { Name = "Sahab Central Warehouse", Type = ZoneType.Warehouse, Latitude = 31.8706, Longitude = 36.0048, RadiusMeters = 350 },
                new() { Name = "Zarqa Free Zone Depot", Type = ZoneType.Warehouse, Latitude = 32.0836, Longitude = 36.1950, RadiusMeters = 400 },
                new() { CustomerId = customers[0].Id, Name = "Abdali Distribution Hub", Type = ZoneType.Delivery, Latitude = 31.9628, Longitude = 35.9082, RadiusMeters = 200 },
                new() { CustomerId = customers[1].Id, Name = "Khalda Retail Branch", Type = ZoneType.Delivery, Latitude = 31.9965, Longitude = 35.8504, RadiusMeters = 150 },
                new() { CustomerId = customers[2].Id, Name = "Aqaba Port Terminal Gate", Type = ZoneType.Delivery, Latitude = 29.5150, Longitude = 35.0020, RadiusMeters = 300 },
                new() { CustomerId = customers[3].Id, Name = "Irbid Northern Hub", Type = ZoneType.Delivery, Latitude = 32.5568, Longitude = 35.8469, RadiusMeters = 220 },
                new() { CustomerId = customers[4].Id, Name = "Zarqa Industrial Yard", Type = ZoneType.Delivery, Latitude = 32.0608, Longitude = 36.0942, RadiusMeters = 250 },
                new() { CustomerId = customers[5].Id, Name = "Sweimeh Medical Storage", Type = ZoneType.Delivery, Latitude = 31.7683, Longitude = 35.5881, RadiusMeters = 180 },
                new() { Name = "Downtown Amman Restricted Zone", Type = ZoneType.Restricted, Latitude = 31.9516, Longitude = 35.9333, RadiusMeters = 250 },
                new() { Name = "Royal Palaces Perimeter Restricted", Type = ZoneType.Restricted, Latitude = 31.9690, Longitude = 35.9360, RadiusMeters = 300 }
            };

            context.Set<Zone>().AddRange(zones);

            var trucks = new List<Truck>
            {
                new() { PlateNumber = "50-10001", Model = "Mercedes-Benz Actros 2024", CapacityTons = 18.5m, Status = TruckStatus.OnTrip },
                new() { PlateNumber = "50-10002", Model = "Volvo FH16 2023", CapacityTons = 22.0m, Status = TruckStatus.OnTrip },
                new() { PlateNumber = "50-10003", Model = "MAN TGX 2023", CapacityTons = 16.0m, Status = TruckStatus.Available },
                new() { PlateNumber = "50-10004", Model = "Scania R500 2022", CapacityTons = 20.0m, Status = TruckStatus.Available },
                new() { PlateNumber = "50-10005", Model = "DAF XF 480 2022", CapacityTons = 19.0m, Status = TruckStatus.Available },
                new() { PlateNumber = "50-10006", Model = "Iveco S-Way 2021", CapacityTons = 15.0m, Status = TruckStatus.Maintenance }
            };

            context.Set<Truck>().AddRange(trucks);
            context.SaveChanges();

            var drivers = users.Where(u => u.RoleId == 3).ToList();
            var dispatchers = users.Where(u => u.RoleId == 2).ToList();
            var warehouses = zones.Where(z => z.Type == ZoneType.Warehouse).ToList();
            var deliveryZones = zones.Where(z => z.Type == ZoneType.Delivery).ToList();
            var downtownRestricted = zones.First(z => z.Name == "Downtown Amman Restricted Zone");

            var allStatuses = new[]
            {
                TripStatus.Completed,
                TripStatus.Completed,
                TripStatus.Delivered,
                TripStatus.InTransit,
                TripStatus.Dispatched,
                TripStatus.Planned,
                TripStatus.Cancelled
            };

            for (int i = 1; i <= 50; i++)
            {
                var customer = customers[(i - 1) % customers.Count];
                var deliveryZone = deliveryZones[(i - 1) % deliveryZones.Count];
                var warehouseZone = warehouses[i % warehouses.Count];
                var driver = drivers[(i - 1) % drivers.Count];

                TripStatus status = i switch
                {
                    1 => TripStatus.InTransit,
                    2 => TripStatus.InTransit,
                    _ => allStatuses[(i - 1) % allStatuses.Length]
                };

                var truck = status == TripStatus.InTransit
                    ? trucks[(i % 2 == 1) ? 0 : 1]
                    : trucks[((i - 1) % 3) + 2];

                int daysAgo = (i * 29) / 50;
                var plannedStart = anchorDate.AddDays(-daysAgo).AddHours(-(i % 6));
                if (status is TripStatus.Planned or TripStatus.Dispatched)
                {
                    plannedStart = anchorDate.AddHours((i % 12) + 1);
                }
                var expectedArrival = plannedStart.AddHours(4);

                DateTime? startedAt = null;
                DateTime? deliveredAt = null;
                DateTime? completedAt = null;

                if (status is TripStatus.InTransit or TripStatus.Delivered or TripStatus.Completed)
                {
                    startedAt = plannedStart.AddMinutes(10);
                }
                if (status is TripStatus.Delivered or TripStatus.Completed)
                {
                    deliveredAt = plannedStart.AddHours(3).AddMinutes(30);
                }
                if (status == TripStatus.Completed)
                {
                    completedAt = plannedStart.AddHours(4);
                }

                string hexToken = $"{i:X8}A1B2C3D4E5F60718293A4B5C6D7E8F90{(i * 7919):X8}1122334455667788";

                var trip = new Trip
                {
                    Reference = $"TRP-2026-{i:D3}",
                    CustomerId = customer.Id,
                    TruckId = truck.Id,
                    DriverId = driver.Id,
                    CustomerName = customer.Name,
                    CustomerPhone = customer.Phone,
                    CustomerEmail = customer.Email,
                    PlannedStart = plannedStart,
                    ExpectedArrival = expectedArrival,
                    StartedAt = startedAt,
                    DeliveredAt = deliveredAt,
                    CompletedAt = completedAt,
                    Status = status,
                    TrackingToken = hexToken
                };

                context.Set<Trip>().Add(trip);
                context.SaveChanges();

                context.Set<TripStop>().AddRange(
                    new TripStop
                    {
                        TripId = trip.Id,
                        ZoneId = warehouseZone.Id,
                        Sequence = 1,
                        ArrivedAt = startedAt?.AddMinutes(5)
                    },
                    new TripStop
                    {
                        TripId = trip.Id,
                        ZoneId = deliveryZone.Id,
                        Sequence = 2,
                        ArrivedAt = deliveredAt,
                        ReceiverName = (status is TripStatus.Delivered or TripStatus.Completed) ? $"Receiver #{i}" : null
                    });

                if (startedAt.HasValue)
                {
                    double baseLat = 31.8800 + (i % 10) * 0.012;
                    double baseLng = 35.9100 + (i % 8) * 0.015;
                    double speed1 = 65.0 + (i % 20);
                    double speed2 = (i % 3 == 0) ? 98.5 : 74.0;

                    context.Set<LocationPing>().AddRange(
                        new LocationPing
                        {
                            TripId = trip.Id,
                            Latitude = baseLat,
                            Longitude = baseLng,
                            SpeedKmh = speed1,
                            RecordedAt = startedAt.Value.AddMinutes(30)
                        },
                        new LocationPing
                        {
                            TripId = trip.Id,
                            Latitude = baseLat + 0.025,
                            Longitude = baseLng - 0.018,
                            SpeedKmh = speed2,
                            RecordedAt = startedAt.Value.AddHours(1)
                        });

                    if (i % 3 == 0)
                    {
                        context.Set<Alert>().Add(new Alert
                        {
                            TripId = trip.Id,
                            Type = AlertType.Speeding,
                            Message = $"Speeding detected: {speed2:F1} km/h exceeded 90 km/h limit on {trip.Reference}.",
                            Latitude = baseLat + 0.025,
                            Longitude = baseLng - 0.018,
                            Status = status == TripStatus.InTransit ? AlertStatus.Open : AlertStatus.Resolved,
                            CreatedAt = startedAt.Value.AddHours(1)
                        });
                    }
                    else if (i % 7 == 0)
                    {
                        context.Set<Alert>().Add(new Alert
                        {
                            TripId = trip.Id,
                            Type = AlertType.RestrictedZone,
                            Message = $"Truck entered {downtownRestricted.Name} on {trip.Reference}.",
                            Latitude = downtownRestricted.Latitude,
                            Longitude = downtownRestricted.Longitude,
                            Status = status == TripStatus.InTransit ? AlertStatus.Acknowledged : AlertStatus.Resolved,
                            CreatedAt = startedAt.Value.AddMinutes(45)
                        });
                    }
                }
            }

            var firstDriver = drivers.First();
            var firstDispatcher = dispatchers.First();
            var secondDispatcher = dispatchers.Skip(1).FirstOrDefault() ?? firstDispatcher;

            context.Set<Notification>().AddRange(
                new Notification
                {
                    UserId = firstDriver.Id,
                    Title = "Trip Dispatched",
                    Message = "Trip TRP-2026-001 has been assigned to you.",
                    Link = "/trips/1",
                    IsRead = true,
                    CreatedAt = anchorDate.AddHours(-3)
                },
                new Notification
                {
                    UserId = firstDispatcher.Id,
                    Title = "Speeding Alert",
                    Message = "Speeding alert triggered on trip TRP-2026-003.",
                    Link = "/alerts/1",
                    IsRead = false,
                    CreatedAt = anchorDate.AddHours(-1)
                },
                new Notification
                {
                    UserId = secondDispatcher.Id,
                    Title = "Restricted Zone Entry",
                    Message = "Truck entered restricted zone on trip TRP-2026-007.",
                    Link = "/alerts/2",
                    IsRead = false,
                    CreatedAt = anchorDate.AddMinutes(-30)
                });

            context.SaveChanges();
        }

        private static async Task SeedDataAsync(DbContext context, CancellationToken cancellationToken)
        {
            if (await context.Set<User>().FirstOrDefaultAsync(u => u.Email == "admin@trucktrack.jo", cancellationToken) is not null)
            {
                return;
            }

            string passwordHash = BCrypt.Net.BCrypt.HashPassword(DefaultPassword);
            var anchorDate = new DateTime(2026, 12, 8, 12, 0, 0, DateTimeKind.Utc);
            var baseCreatedDate = anchorDate.AddDays(-45);

            var users = new List<User>
            {
                new()
                {
                    FullName = "System Admin",
                    Email = "admin@trucktrack.jo",
                    PasswordHash = passwordHash,
                    PhoneNumber = "+962790000001",
                    IsActive = true,
                    MustChangePassword = false,
                    RoleId = 1,
                    CreatedAt = baseCreatedDate
                },
                new()
                {
                    FullName = "Sara Al-Khatib",
                    Email = "dispatcher1@trucktrack.jo",
                    PasswordHash = passwordHash,
                    PhoneNumber = "+962790000002",
                    IsActive = true,
                    MustChangePassword = false,
                    RoleId = 2,
                    CreatedAt = baseCreatedDate
                },
                new()
                {
                    FullName = "Rami Haddadin",
                    Email = "dispatcher2@trucktrack.jo",
                    PasswordHash = passwordHash,
                    PhoneNumber = "+962790000003",
                    IsActive = true,
                    MustChangePassword = false,
                    RoleId = 2,
                    CreatedAt = baseCreatedDate
                },
                new()
                {
                    FullName = "Ahmad Mansour",
                    Email = "driver1@trucktrack.jo",
                    PasswordHash = passwordHash,
                    PhoneNumber = "+962790000004",
                    LicenceNumber = "JO-DRV-1001",
                    LicenceExpiry = new DateTime(2029, 6, 15, 0, 0, 0, DateTimeKind.Utc),
                    IsActive = true,
                    MustChangePassword = false,
                    RoleId = 3,
                    CreatedAt = baseCreatedDate
                },
                new()
                {
                    FullName = "Khaled Obeidat",
                    Email = "driver2@trucktrack.jo",
                    PasswordHash = passwordHash,
                    PhoneNumber = "+962790000005",
                    LicenceNumber = "JO-DRV-1002",
                    LicenceExpiry = new DateTime(2028, 11, 20, 0, 0, 0, DateTimeKind.Utc),
                    IsActive = true,
                    MustChangePassword = false,
                    RoleId = 3,
                    CreatedAt = baseCreatedDate
                },
                new()
                {
                    FullName = "Omar Al-Zoubi",
                    Email = "driver3@trucktrack.jo",
                    PasswordHash = passwordHash,
                    PhoneNumber = "+962790000006",
                    LicenceNumber = "JO-DRV-1003",
                    LicenceExpiry = new DateTime(2030, 3, 10, 0, 0, 0, DateTimeKind.Utc),
                    IsActive = true,
                    MustChangePassword = false,
                    RoleId = 3,
                    CreatedAt = baseCreatedDate
                },
                new()
                {
                    FullName = "Tariq Al-Momani",
                    Email = "driver4@trucktrack.jo",
                    PasswordHash = passwordHash,
                    PhoneNumber = "+962790000007",
                    LicenceNumber = "JO-DRV-1004",
                    LicenceExpiry = new DateTime(2029, 9, 1, 0, 0, 0, DateTimeKind.Utc),
                    IsActive = true,
                    MustChangePassword = false,
                    RoleId = 3,
                    CreatedAt = baseCreatedDate
                },
                new()
                {
                    FullName = "Yousef Abu-Ruman",
                    Email = "driver5@trucktrack.jo",
                    PasswordHash = passwordHash,
                    PhoneNumber = "+962790000008",
                    LicenceNumber = "JO-DRV-1005",
                    LicenceExpiry = new DateTime(2028, 8, 25, 0, 0, 0, DateTimeKind.Utc),
                    IsActive = true,
                    MustChangePassword = false,
                    RoleId = 3,
                    CreatedAt = baseCreatedDate
                },
                new()
                {
                    FullName = "Zaid Al-Majali",
                    Email = "driver6@trucktrack.jo",
                    PasswordHash = passwordHash,
                    PhoneNumber = "+962790000009",
                    LicenceNumber = "JO-DRV-1006",
                    LicenceExpiry = new DateTime(2030, 1, 18, 0, 0, 0, DateTimeKind.Utc),
                    IsActive = true,
                    MustChangePassword = false,
                    RoleId = 3,
                    CreatedAt = baseCreatedDate
                }
            };

            await context.Set<User>().AddRangeAsync(users, cancellationToken);

            var customers = new List<Customer>
            {
                new() { Name = "Jordan Logistics & Trade Co.", Phone = "+96265510011", Email = "orders@jordanlogistics.jo", IsActive = true },
                new() { Name = "Amman Fresh Markets", Phone = "+96265520022", Email = "supply@ammanfresh.jo", IsActive = true },
                new() { Name = "Aqaba Industrial Supplies", Phone = "+96232010033", Email = "receiving@aqabaindustrial.jo", IsActive = true },
                new() { Name = "Irbid Cold Storage & Foods", Phone = "+96227240044", Email = "dispatch@irbidcold.jo", IsActive = true },
                new() { Name = "Zarqa Construction Materials", Phone = "+96253980055", Email = "logistics@zarqabuild.jo", IsActive = true },
                new() { Name = "Dead Sea Pharma Distributors", Phone = "+96265850066", Email = "warehouse@deadseapharma.jo", IsActive = true }
            };

            await context.Set<Customer>().AddRangeAsync(customers, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);

            var zones = new List<Zone>
            {
                new() { Name = "Sahab Central Warehouse", Type = ZoneType.Warehouse, Latitude = 31.8706, Longitude = 36.0048, RadiusMeters = 350 },
                new() { Name = "Zarqa Free Zone Depot", Type = ZoneType.Warehouse, Latitude = 32.0836, Longitude = 36.1950, RadiusMeters = 400 },
                new() { CustomerId = customers[0].Id, Name = "Abdali Distribution Hub", Type = ZoneType.Delivery, Latitude = 31.9628, Longitude = 35.9082, RadiusMeters = 200 },
                new() { CustomerId = customers[1].Id, Name = "Khalda Retail Branch", Type = ZoneType.Delivery, Latitude = 31.9965, Longitude = 35.8504, RadiusMeters = 150 },
                new() { CustomerId = customers[2].Id, Name = "Aqaba Port Terminal Gate", Type = ZoneType.Delivery, Latitude = 29.5150, Longitude = 35.0020, RadiusMeters = 300 },
                new() { CustomerId = customers[3].Id, Name = "Irbid Northern Hub", Type = ZoneType.Delivery, Latitude = 32.5568, Longitude = 35.8469, RadiusMeters = 220 },
                new() { CustomerId = customers[4].Id, Name = "Zarqa Industrial Yard", Type = ZoneType.Delivery, Latitude = 32.0608, Longitude = 36.0942, RadiusMeters = 250 },
                new() { CustomerId = customers[5].Id, Name = "Sweimeh Medical Storage", Type = ZoneType.Delivery, Latitude = 31.7683, Longitude = 35.5881, RadiusMeters = 180 },
                new() { Name = "Downtown Amman Restricted Zone", Type = ZoneType.Restricted, Latitude = 31.9516, Longitude = 35.9333, RadiusMeters = 250 },
                new() { Name = "Royal Palaces Perimeter Restricted", Type = ZoneType.Restricted, Latitude = 31.9690, Longitude = 35.9360, RadiusMeters = 300 }
            };

            await context.Set<Zone>().AddRangeAsync(zones, cancellationToken);

            var trucks = new List<Truck>
            {
                new() { PlateNumber = "50-10001", Model = "Mercedes-Benz Actros 2024", CapacityTons = 18.5m, Status = TruckStatus.OnTrip },
                new() { PlateNumber = "50-10002", Model = "Volvo FH16 2023", CapacityTons = 22.0m, Status = TruckStatus.OnTrip },
                new() { PlateNumber = "50-10003", Model = "MAN TGX 2023", CapacityTons = 16.0m, Status = TruckStatus.Available },
                new() { PlateNumber = "50-10004", Model = "Scania R500 2022", CapacityTons = 20.0m, Status = TruckStatus.Available },
                new() { PlateNumber = "50-10005", Model = "DAF XF 480 2022", CapacityTons = 19.0m, Status = TruckStatus.Available },
                new() { PlateNumber = "50-10006", Model = "Iveco S-Way 2021", CapacityTons = 15.0m, Status = TruckStatus.Maintenance }
            };

            await context.Set<Truck>().AddRangeAsync(trucks, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);

            var drivers = users.Where(u => u.RoleId == 3).ToList();
            var dispatchers = users.Where(u => u.RoleId == 2).ToList();
            var warehouses = zones.Where(z => z.Type == ZoneType.Warehouse).ToList();
            var deliveryZones = zones.Where(z => z.Type == ZoneType.Delivery).ToList();
            var downtownRestricted = zones.First(z => z.Name == "Downtown Amman Restricted Zone");

            var allStatuses = new[]
            {
                TripStatus.Completed,
                TripStatus.Completed,
                TripStatus.Delivered,
                TripStatus.InTransit,
                TripStatus.Dispatched,
                TripStatus.Planned,
                TripStatus.Cancelled
            };

            for (int i = 1; i <= 50; i++)
            {
                var customer = customers[(i - 1) % customers.Count];
                var deliveryZone = deliveryZones[(i - 1) % deliveryZones.Count];
                var warehouseZone = warehouses[i % warehouses.Count];
                var driver = drivers[(i - 1) % drivers.Count];

                TripStatus status = i switch
                {
                    1 => TripStatus.InTransit,
                    2 => TripStatus.InTransit,
                    _ => allStatuses[(i - 1) % allStatuses.Length]
                };

                var truck = status == TripStatus.InTransit
                    ? trucks[(i % 2 == 1) ? 0 : 1]
                    : trucks[((i - 1) % 3) + 2];

                int daysAgo = (i * 29) / 50;
                var plannedStart = anchorDate.AddDays(-daysAgo).AddHours(-(i % 6));
                if (status is TripStatus.Planned or TripStatus.Dispatched)
                {
                    plannedStart = anchorDate.AddHours((i % 12) + 1);
                }
                var expectedArrival = plannedStart.AddHours(4);

                DateTime? startedAt = null;
                DateTime? deliveredAt = null;
                DateTime? completedAt = null;

                if (status is TripStatus.InTransit or TripStatus.Delivered or TripStatus.Completed)
                {
                    startedAt = plannedStart.AddMinutes(10);
                }
                if (status is TripStatus.Delivered or TripStatus.Completed)
                {
                    deliveredAt = plannedStart.AddHours(3).AddMinutes(30);
                }
                if (status == TripStatus.Completed)
                {
                    completedAt = plannedStart.AddHours(4);
                }

                string hexToken = $"{i:X8}A1B2C3D4E5F60718293A4B5C6D7E8F90{(i * 7919):X8}1122334455667788";

                var trip = new Trip
                {
                    Reference = $"TRP-2026-{i:D3}",
                    CustomerId = customer.Id,
                    TruckId = truck.Id,
                    DriverId = driver.Id,
                    CustomerName = customer.Name,
                    CustomerPhone = customer.Phone,
                    CustomerEmail = customer.Email,
                    PlannedStart = plannedStart,
                    ExpectedArrival = expectedArrival,
                    StartedAt = startedAt,
                    DeliveredAt = deliveredAt,
                    CompletedAt = completedAt,
                    Status = status,
                    TrackingToken = hexToken
                };

                await context.Set<Trip>().AddAsync(trip, cancellationToken);
                await context.SaveChangesAsync(cancellationToken);

                await context.Set<TripStop>().AddRangeAsync(
                    new[]
                    {
                        new TripStop
                        {
                            TripId = trip.Id,
                            ZoneId = warehouseZone.Id,
                            Sequence = 1,
                            ArrivedAt = startedAt?.AddMinutes(5)
                        },
                        new TripStop
                        {
                            TripId = trip.Id,
                            ZoneId = deliveryZone.Id,
                            Sequence = 2,
                            ArrivedAt = deliveredAt,
                            ReceiverName = (status is TripStatus.Delivered or TripStatus.Completed) ? $"Receiver #{i}" : null
                        }
                    },
                    cancellationToken);

                if (startedAt.HasValue)
                {
                    double baseLat = 31.8800 + (i % 10) * 0.012;
                    double baseLng = 35.9100 + (i % 8) * 0.015;
                    double speed1 = 65.0 + (i % 20);
                    double speed2 = (i % 3 == 0) ? 98.5 : 74.0;

                    await context.Set<LocationPing>().AddRangeAsync(
                        new[]
                        {
                            new LocationPing
                            {
                                TripId = trip.Id,
                                Latitude = baseLat,
                                Longitude = baseLng,
                                SpeedKmh = speed1,
                                RecordedAt = startedAt.Value.AddMinutes(30)
                            },
                            new LocationPing
                            {
                                TripId = trip.Id,
                                Latitude = baseLat + 0.025,
                                Longitude = baseLng - 0.018,
                                SpeedKmh = speed2,
                                RecordedAt = startedAt.Value.AddHours(1)
                            }
                        },
                        cancellationToken);

                    if (i % 3 == 0)
                    {
                        await context.Set<Alert>().AddAsync(
                            new Alert
                            {
                                TripId = trip.Id,
                                Type = AlertType.Speeding,
                                Message = $"Speeding detected: {speed2:F1} km/h exceeded 90 km/h limit on {trip.Reference}.",
                                Latitude = baseLat + 0.025,
                                Longitude = baseLng - 0.018,
                                Status = status == TripStatus.InTransit ? AlertStatus.Open : AlertStatus.Resolved,
                                CreatedAt = startedAt.Value.AddHours(1)
                            },
                            cancellationToken);
                    }
                    else if (i % 7 == 0)
                    {
                        await context.Set<Alert>().AddAsync(
                            new Alert
                            {
                                TripId = trip.Id,
                                Type = AlertType.RestrictedZone,
                                Message = $"Truck entered {downtownRestricted.Name} on {trip.Reference}.",
                                Latitude = downtownRestricted.Latitude,
                                Longitude = downtownRestricted.Longitude,
                                Status = status == TripStatus.InTransit ? AlertStatus.Acknowledged : AlertStatus.Resolved,
                                CreatedAt = startedAt.Value.AddMinutes(45)
                            },
                            cancellationToken);
                    }
                }
            }

            var firstDriver = drivers.First();
            var firstDispatcher = dispatchers.First();
            var secondDispatcher = dispatchers.Skip(1).FirstOrDefault() ?? firstDispatcher;

            await context.Set<Notification>().AddRangeAsync(
                new[]
                {
                    new Notification
                    {
                        UserId = firstDriver.Id,
                        Title = "Trip Dispatched",
                        Message = "Trip TRP-2026-001 has been assigned to you.",
                        Link = "/trips/1",
                        IsRead = true,
                        CreatedAt = anchorDate.AddHours(-3)
                    },
                    new Notification
                    {
                        UserId = firstDispatcher.Id,
                        Title = "Speeding Alert",
                        Message = "Speeding alert triggered on trip TRP-2026-003.",
                        Link = "/alerts/1",
                        IsRead = false,
                        CreatedAt = anchorDate.AddHours(-1)
                    },
                    new Notification
                    {
                        UserId = secondDispatcher.Id,
                        Title = "Restricted Zone Entry",
                        Message = "Truck entered restricted zone on trip TRP-2026-007.",
                        Link = "/alerts/2",
                        IsRead = false,
                        CreatedAt = anchorDate.AddMinutes(-30)
                    }
                },
                cancellationToken);

            await context.SaveChangesAsync(cancellationToken);
        }
    }
}