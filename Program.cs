using Microsoft.EntityFrameworkCore;
using AirbnbBookingApp.Data;
using AirbnbBookingApp.Models;
using AirbnbBookingApp.Helpers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Register DbContext with SQLite
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=aish_o_araam.db"));

// Session support for auth
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(8);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.Name = ".AishOAraam.Session";
});

var app = builder.Build();

// Database initialization and seeding
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    context.Database.EnsureCreated();

    // Seed default users if empty
    if (!context.Users.Any())
    {
        context.Users.AddRange(new List<User>
        {
            new User
            {
                FullName = "Maaz Khurram",
                Email = "maaz@aish-o-araam.com",
                PasswordHash = PasswordHasher.HashPassword("Admin@123"),
                CreatedAt = DateTime.UtcNow
            },
            new User
            {
                FullName = "Sarah Connor",
                Email = "sarah@aish-o-araam.com",
                PasswordHash = PasswordHasher.HashPassword("Sarah@123"),
                CreatedAt = DateTime.UtcNow
            },
            new User
            {
                FullName = "John Doe",
                Email = "john@aish-o-araam.com",
                PasswordHash = PasswordHasher.HashPassword("John@123"),
                CreatedAt = DateTime.UtcNow
            }
        });
        context.SaveChanges();
    }

    // Seed default properties if empty
    if (!context.Properties.Any())
    {
        var properties = new List<Property>
        {
            // Maaz's Properties (3 properties, HostId = 1)
            new Property { Title = "Modern Glass Villa", Location = "Bali, Indonesia", PricePerNight = 250, Rating = 4.95, ImageUrl = "https://images.unsplash.com/photo-1512917774080-9991f1c4c750?w=1200&q=80", Category = "Amazing Pools", Description = "Experience ultimate luxury in this stunning glass villa. Features a private infinity pool overlooking the ocean, floor-to-ceiling windows, and a chef-grade kitchen.", HostId = 1 },
            new Property { Title = "Cozy Alpine Cabin", Location = "Swiss Alps", PricePerNight = 180, Rating = 4.88, ImageUrl = "https://images.unsplash.com/photo-1542718610-a1d656d1884c?w=1200&q=80", Category = "Cabins", Description = "Escape to the mountains in this handcrafted log cabin. Perfect for winter retreats with a stone fireplace, cedar sauna, and breathtaking mountain views.", HostId = 1 },
            new Property { Title = "Luxury Penthouse", Location = "New York City", PricePerNight = 450, Rating = 4.98, ImageUrl = "https://images.unsplash.com/photo-1522708323590-d24dbb6b0267?w=1200&q=80", Category = "City Views", Description = "Stay in the heart of Manhattan. This penthouse features a private rooftop terrace, designer furniture, and panoramic views of the Empire State Building.", HostId = 1 },

            // Sarah's Properties (HostId = 2)
            new Property { Title = "Seaside Retreat", Location = "Santorini, Greece", PricePerNight = 320, Rating = 4.92, ImageUrl = "https://images.unsplash.com/photo-1499793983690-e29da59ef1c2?w=1200&q=80", Category = "Beachfront", Description = "Classic blue-and-white architecture meets modern comfort. Steps away from the volcanic beach with sunset views that will take your breath away.", HostId = 2 },
            new Property { Title = "Desert Oasis", Location = "Dubai, UAE", PricePerNight = 500, Rating = 4.99, ImageUrl = "https://images.unsplash.com/photo-1509233725247-49e657c54213?w=1200&q=80", Category = "Desert", Description = "A private villa in the dunes. Includes camel trekking experiences, a temperature-controlled pool, and 24/7 butler service under the starlit desert sky.", HostId = 2 },
            new Property { Title = "Historic Castle", Location = "Edinburgh, Scotland", PricePerNight = 600, Rating = 4.85, ImageUrl = "https://images.unsplash.com/photo-1533154683836-84ea7a0bc310?w=1200&q=80", Category = "Castles", Description = "Live like royalty in a 16th-century fortress. Features original stone walls, antique furnishings, and vast private grounds to explore.", HostId = 2 },
            new Property { Title = "Tropical Treehouse", Location = "Costa Rica", PricePerNight = 150, Rating = 4.91, ImageUrl = "https://images.unsplash.com/photo-1520250497591-112f2f40a3f4?w=1200&q=80", Category = "Treehouses", Description = "Nestled high in the jungle canopy. Wake up to the sounds of toucans and howler monkeys in this eco-friendly, solar-powered retreat.", HostId = 2 },
            new Property { Title = "Sunset Beach Cabana", Location = "Maldives", PricePerNight = 400, Rating = 4.97, ImageUrl = "https://images.unsplash.com/photo-1506929562872-bb421503ef21?w=1200&q=80", Category = "Beachfront", Description = "Stunning overwater bungalow with direct ocean access, glass floor panels, and a private lagoon deck.", HostId = 2 },
            new Property { Title = "Icelandic Lava Cabin", Location = "Vik, Iceland", PricePerNight = 190, Rating = 4.82, ImageUrl = "https://images.unsplash.com/photo-1504280390367-361c6d9f38f4?w=1200&q=80", Category = "Cabins", Description = "Modern black cabin built on an ancient lava field. Panoramic views of black sand beaches and glacier tongues.", HostId = 2 },
            new Property { Title = "Safari Tent", Location = "Maasai Mara, Kenya", PricePerNight = 350, Rating = 4.93, ImageUrl = "https://images.unsplash.com/photo-1533743983669-94fa5c4338ec?w=1200&q=80", Category = "Desert", Description = "Glamping tent with full luxury amenities. Watch wild elephants and giraffes roam from your private wooden deck.", HostId = 2 },
            new Property { Title = "Lakeside A-Frame", Location = "Oregon, USA", PricePerNight = 170, Rating = 4.79, ImageUrl = "https://images.unsplash.com/photo-1470770841072-f978cf4d019e?w=1200&q=80", Category = "Cabins", Description = "Classic A-frame design right on the lake. Features a private dock, kayaks, and a spacious wrap-around deck.", HostId = 2 },
            new Property { Title = "Cliffside Eco-Lodge", Location = "Patagonia, Chile", PricePerNight = 310, Rating = 4.96, ImageUrl = "https://images.unsplash.com/photo-1469854523086-cc02fe5d8800?w=1200&q=80", Category = "Arctic", Description = "Sustainable dome lodge overlooking a glacier lake. Wind-powered, cozy wood-burning stove, and wild nature at your doorstep.", HostId = 2 },

            // John's Properties (HostId = 3)
            new Property { Title = "Minimalist Zen Loft", Location = "Tokyo, Japan", PricePerNight = 210, Rating = 4.89, ImageUrl = "https://images.unsplash.com/photo-1493976040374-85c8e12f0c0e?w=1200&q=80", Category = "Design", Description = "Sleek, functional, and perfectly located in Shibuya. This architect-designed loft maximizes space and light for a tranquil urban stay.", HostId = 3 },
            new Property { Title = "Arctic Aurora Dome", Location = "Reykjavik, Iceland", PricePerNight = 280, Rating = 4.97, ImageUrl = "https://images.unsplash.com/photo-1483347756197-71ef80e95f73?w=1200&q=80", Category = "Arctic", Description = "Watch the Northern Lights from your bed. This glass dome offers unparalleled views of the Icelandic sky while keeping you warm and cozy.", HostId = 3 },
            new Property { Title = "Amalfi Coast Villa", Location = "Positano, Italy", PricePerNight = 750, Rating = 4.96, ImageUrl = "https://images.unsplash.com/photo-1533105079780-92b9be482077?w=1200&q=80", Category = "Amazing Pools", Description = "A stunning cliffside villa with a private elevator to the beach. Includes a terraced garden, infinity pool, and the best views in all of Positano.", HostId = 3 },
            new Property { Title = "Redwood Treehouse", Location = "California, USA", PricePerNight = 220, Rating = 4.86, ImageUrl = "https://images.unsplash.com/photo-1508193638397-1c4234db14d8?w=1200&q=80", Category = "Treehouses", Description = "Suspended 30 feet above the forest floor among giant redwoods. Includes a suspension bridge and outdoor hot tub.", HostId = 3 },
            new Property { Title = "Moroccan Riad", Location = "Marrakech, Morocco", PricePerNight = 160, Rating = 4.94, ImageUrl = "https://images.unsplash.com/photo-1539650116574-8efeb43e2750?w=1200&q=80", Category = "Design", Description = "A traditional courtyard house featuring hand-carved tiles, a plunge pool, and a rooftop garden overlooking the Medina.", HostId = 3 },
            new Property { Title = "Medieval Tower", Location = "Tuscany, Italy", PricePerNight = 290, Rating = 4.87, ImageUrl = "https://images.unsplash.com/photo-1518005020951-eccb494ad742?w=1200&q=80", Category = "Castles", Description = "A fully renovated 12th-century tower. Enjoy local wine under exposed wooden beams with 360-degree views of Tuscan vineyards.", HostId = 3 },
            new Property { Title = "Floating Houseboat", Location = "Amsterdam, Netherlands", PricePerNight = 230, Rating = 4.90, ImageUrl = "https://images.unsplash.com/photo-1516216628859-9bccecab13ca?w=1200&q=80", Category = "Design", Description = "Sleek, modern floating house on the Prinsengracht canal. Floor-to-ceiling glass doors open to a water-level deck.", HostId = 3 },
            new Property { Title = "Sky High Infinity Studio", Location = "Singapore", PricePerNight = 260, Rating = 4.88, ImageUrl = "https://images.unsplash.com/photo-1522708323590-d24dbb6b0267?w=1200&q=80", Category = "City Views", Description = "High-floor studio with access to a stunning rooftop infinity pool, smart home features, and neon-lit city views.", HostId = 3 }
        };

        context.Properties.AddRange(properties);
        context.SaveChanges();

        // Seed property images for each property (7 images minimum per property)
        var propertyImages = new List<PropertyImage>();
        foreach (var property in properties)
        {
            propertyImages.AddRange(new List<PropertyImage>
            {
                new PropertyImage { PropertyId = property.Id, Category = "Bedroom", ImagePath = "https://images.unsplash.com/photo-1505691938895-1758d7feb511?w=800&q=80" },
                new PropertyImage { PropertyId = property.Id, Category = "Bathroom", ImagePath = "https://images.unsplash.com/photo-1584622650111-993a426fbf0a?w=800&q=80" },
                new PropertyImage { PropertyId = property.Id, Category = "LivingRoom", ImagePath = property.ImageUrl ?? "https://images.unsplash.com/photo-1522708323590-d24dbb6b0267?w=800&q=80" },
                new PropertyImage { PropertyId = property.Id, Category = "Kitchen", ImagePath = "https://images.unsplash.com/photo-1556911220-e15b29be8c8f?w=800&q=80" },
                new PropertyImage { PropertyId = property.Id, Category = "CommonArea", ImagePath = "https://images.unsplash.com/photo-1484154218962-a197022b5858?w=800&q=80" },
                new PropertyImage { PropertyId = property.Id, Category = "Balcony", ImagePath = "https://images.unsplash.com/photo-1533154683836-84ea7a0bc310?w=800&q=80" },
                new PropertyImage { PropertyId = property.Id, Category = "Exterior", ImagePath = property.ImageUrl ?? "https://images.unsplash.com/photo-1512917774080-9991f1c4c750?w=800&q=80" }
            });
        }

        context.PropertyImages.AddRange(propertyImages);
        context.SaveChanges();
    }
}


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
