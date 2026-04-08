using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using BangkokSweetheart.Models;

namespace BangkokSweetheart.Data
{
    /// <summary>
    /// Application database context that extends IdentityDbContext to include
    /// both Identity tables (users, roles, etc.) and our custom tables (Sweets, Orders).
    /// Uses SQLite for simple local development — no server setup needed.
    /// </summary>
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSet properties expose each table for CRUD operations via EF Core
        public DbSet<Sweet> Sweets => Set<Sweet>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<Event> Events => Set<Event>();
        public DbSet<SiteContent> SiteContents => Set<SiteContent>();

        /// <summary>
        /// Configure entity relationships and seed the database with
        /// Bangkok Sweetheart's signature menu items.
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // IMPORTANT: Must call base to configure Identity tables
            base.OnModelCreating(modelBuilder);

            // Configure Order -> OrderItems relationship
            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.Items)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure OrderItem -> Sweet relationship
            // When a Sweet is deleted, restrict deletion if order items exist
            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Sweet)
                .WithMany()
                .HasForeignKey(oi => oi.SweetId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure Order -> Event relationship (optional FK)
            // If an event is deleted, orders keep their data but lose the event link
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Event)
                .WithMany(e => e.Orders)
                .HasForeignKey(o => o.EventId)
                .OnDelete(DeleteBehavior.SetNull);

            // Configure decimal precision for Price column
            modelBuilder.Entity<Sweet>()
                .Property(s => s.Price)
                .HasColumnType("decimal(18,2)");

            // Seed the database with Bangkok Sweetheart's signature items
            // These are based on the actual pop-up menu from Minneapolis/St. Paul
            modelBuilder.Entity<Sweet>().HasData(
                // === COOKIES ===
                new Sweet
                {
                    Id = 1,
                    Name = "Campfire Chai",
                    Description = "A thick, chewy cookie loaded with graham cracker pieces and chocolate chips, topped with a torched marshmallow and a mini Hershey's bar. Campfire nostalgia in every bite.",
                    Price = 6.00m,
                    Category = SweetCategory.Cookie,
                    ImageUrl = "/Images/Campfire_Chai_Cookie.png",
                    DietaryTags = "Nut-Free",
                    Ingredients = "Flour, Butter, Brown Sugar, Eggs, Chocolate Chips, Graham Cracker Pieces, Marshmallow, Vanilla Extract, Baking Soda, Salt",
                    Allergens = "Dairy,Eggs,Wheat,Soy",
                    IsAvailable = true,
                    StockQuantity = 48,
                    CreatedAt = new DateTime(2024, 1, 15, 0, 0, 0, DateTimeKind.Utc)
                },
                new Sweet
                {
                    Id = 2,
                    Name = "Ube Pistachio",
                    Description = "A stunning purple ube cookie with white chocolate chips and roasted pistachios. The earthy sweetness of Filipino ube paired with the crunch of salted pistachios.",
                    Price = 6.00m,
                    Category = SweetCategory.Cookie,
                    ImageUrl = "/Images/UbePistachio_Cookie.png",
                    DietaryTags = "Contains Nuts",
                    Ingredients = "Flour, Butter, Sugar, Eggs, Ube Extract, White Chocolate Chips, Roasted Pistachios, Vanilla Extract, Baking Powder, Salt",
                    Allergens = "Dairy,Eggs,Wheat,Tree Nuts",
                    IsAvailable = true,
                    StockQuantity = 36,
                    CreatedAt = new DateTime(2024, 2, 10, 0, 0, 0, DateTimeKind.Utc)
                },

                // === SWEET ROLLS ===
                new Sweet
                {
                    Id = 3,
                    Name = "Banoffee Biscoff",
                    Description = "Caramelized banana and Biscoff cookie butter swirled into soft dough, topped with whipped cream and graham cracker crumble.",
                    Price = 8.00m,
                    Category = SweetCategory.SweetRoll,
                    ImageUrl = "/Images/BanoffeBiscoff_Sweetroll.png",
                    DietaryTags = "Nut-Free",
                    Ingredients = "Flour, Butter, Sugar, Eggs, Banana, Biscoff Cookie Butter, Whipped Cream, Graham Cracker, Caramel, Yeast, Salt",
                    Allergens = "Dairy,Eggs,Wheat,Soy",
                    IsAvailable = true,
                    StockQuantity = 24,
                    CreatedAt = new DateTime(2024, 3, 5, 0, 0, 0, DateTimeKind.Utc)
                },
                new Sweet
                {
                    Id = 4,
                    Name = "Blueberry Lemon Butterfly Pea",
                    Description = "A naturally blue butterfly pea-tinted roll with blueberry compote, lemon curd, and buttery streusel topping.",
                    Price = 8.00m,
                    Category = SweetCategory.SweetRoll,
                    ImageUrl = "/Images/BlueberryLemonButterflyPea_Sweetroll.png",
                    DietaryTags = "Nut-Free",
                    Ingredients = "Flour, Butter, Sugar, Eggs, Blueberries, Lemon Curd, Butterfly Pea Flower, Streusel, Yeast, Vanilla, Salt",
                    Allergens = "Dairy,Eggs,Wheat",
                    IsAvailable = true,
                    StockQuantity = 20,
                    CreatedAt = new DateTime(2024, 4, 20, 0, 0, 0, DateTimeKind.Utc)
                },
                new Sweet
                {
                    Id = 5,
                    Name = "Cardamom Passion Fruit",
                    Description = "Warm cardamom dough swirled with tangy passion fruit curd, topped with whipped cream, dried flowers, and a passion fruit glaze.",
                    Price = 8.00m,
                    Category = SweetCategory.SweetRoll,
                    ImageUrl = "/Images/CardamomPassionFruit_Sweetroll.png",
                    DietaryTags = "Nut-Free",
                    Ingredients = "Flour, Butter, Sugar, Eggs, Passion Fruit Curd, Cardamom, Whipped Cream, Dried Flowers, Yeast, Salt",
                    Allergens = "Dairy,Eggs,Wheat",
                    IsAvailable = true,
                    StockQuantity = 24,
                    CreatedAt = new DateTime(2024, 5, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Sweet
                {
                    Id = 6,
                    Name = "Dirty Chai Espresso",
                    Description = "A spiced chai-infused sweet roll with espresso swirl and a hint of cardamom. Bold, warm, and perfect with your morning coffee.",
                    Price = 8.00m,
                    Category = SweetCategory.SweetRoll,
                    ImageUrl = "/Images/DirtyChaiEspresso_Sweetroll.png",
                    DietaryTags = "Nut-Free",
                    Ingredients = "Flour, Butter, Sugar, Eggs, Espresso, Chai Spice Blend, Cardamom, Cream Cheese Glaze, Yeast, Salt",
                    Allergens = "Dairy,Eggs,Wheat",
                    IsAvailable = true,
                    StockQuantity = 40,
                    CreatedAt = new DateTime(2024, 5, 15, 0, 0, 0, DateTimeKind.Utc)
                },
                new Sweet
                {
                    Id = 7,
                    Name = "Pandan Coconut",
                    Description = "A fragrant pandan-infused roll topped with coconut cream and shredded coconut flakes. A tropical Thai classic reimagined as a pastry.",
                    Price = 8.00m,
                    Category = SweetCategory.SweetRoll,
                    ImageUrl = "/Images/PandanCoconut_Sweetroll.png",
                    DietaryTags = "Nut-Free",
                    Ingredients = "Flour, Coconut Oil, Sugar, Pandan Extract, Coconut Cream, Shredded Coconut, Yeast, Salt",
                    Allergens = "Wheat,Coconut",
                    IsAvailable = true,
                    StockQuantity = 24,
                    CreatedAt = new DateTime(2024, 6, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Sweet
                {
                    Id = 8,
                    Name = "Raspberry Lychee",
                    Description = "A delicate sweet roll filled with raspberry-lychee jam and topped with pink lychee cream and dried rose petals.",
                    Price = 8.00m,
                    Category = SweetCategory.SweetRoll,
                    ImageUrl = "/Images/RaspberryLychee_Sweetroll.png",
                    DietaryTags = "Nut-Free",
                    Ingredients = "Flour, Butter, Sugar, Eggs, Raspberries, Lychee Puree, Cream, Rose Petals, Yeast, Vanilla, Salt",
                    Allergens = "Dairy,Eggs,Wheat",
                    IsAvailable = true,
                    StockQuantity = 20,
                    CreatedAt = new DateTime(2024, 6, 15, 0, 0, 0, DateTimeKind.Utc)
                },

                // === CUSTARD BUNS ===
                new Sweet
                {
                    Id = 9,
                    Name = "Crazy In Thai",
                    Description = "A soft, pillowy bun filled with rich Thai-inspired custard. Golden on the outside, creamy on the inside — a sweet taste of Thailand.",
                    Price = 10.00m,
                    Category = SweetCategory.CustardBun,
                    ImageUrl = "/Images/CrazyinThai_CustardBuns.jpg",
                    DietaryTags = "Nut-Free",
                    Ingredients = "Flour, Butter, Sugar, Eggs, Thai Custard, Coconut Milk, Pandan, Vanilla, Yeast, Salt",
                    Allergens = "Dairy,Eggs,Wheat",
                    IsAvailable = true,
                    StockQuantity = 20,
                    CreatedAt = new DateTime(2024, 7, 1, 0, 0, 0, DateTimeKind.Utc)
                }
            );

            // Seed the database with upcoming Bangkok Sweetheart events
            modelBuilder.Entity<Event>().HasData(
                new Event
                {
                    Id = 1,
                    Name = "Spring Pop-Up at Mill City Farmers Market",
                    Description = "Join us at the Mill City Farmers Market for our spring kickoff! We'll have our full menu of cookies and sweet rolls, plus a brand-new seasonal special. Live music, good vibes, and fresh-baked treats.",
                    Location = "Mill City Farmers Market, 750 S 2nd St, Minneapolis, MN",
                    StartDate = new DateTime(2026, 5, 3, 9, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2026, 5, 3, 14, 0, 0, DateTimeKind.Utc),
                    IsPublished = true,
                    CreatedAt = new DateTime(2026, 3, 15, 0, 0, 0, DateTimeKind.Utc)
                },
                new Event
                {
                    Id = 2,
                    Name = "Sweet Rolls & Coffee Collab at Spyhouse",
                    Description = "A special one-day collaboration with Spyhouse Coffee! Pair our signature sweet rolls with expertly crafted espresso drinks. Limited quantities — arrive early for the best selection.",
                    Location = "Spyhouse Coffee, 945 Broadway NE, Minneapolis, MN",
                    StartDate = new DateTime(2026, 5, 17, 8, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2026, 5, 17, 13, 0, 0, DateTimeKind.Utc),
                    IsPublished = true,
                    CreatedAt = new DateTime(2026, 3, 20, 0, 0, 0, DateTimeKind.Utc)
                },
                new Event
                {
                    Id = 3,
                    Name = "Thai New Year Celebration Pop-Up",
                    Description = "Celebrate Songkran with us! Special Thai New Year-inspired sweets including mango sticky rice rolls and pandan coconut cookies. Cultural performances and decorations throughout the venue.",
                    Location = "Midtown Global Market, 920 E Lake St, Minneapolis, MN",
                    StartDate = new DateTime(2026, 4, 13, 10, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2026, 4, 13, 16, 0, 0, DateTimeKind.Utc),
                    IsPublished = true,
                    CreatedAt = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc)
                }
            );

            // Seed editable site content for Home and About pages
            modelBuilder.Entity<SiteContent>().HasData(
                // === HOME PAGE ===
                new SiteContent { Id = 1, PageKey = "Home", SectionKey = "HeroTagline", Label = "Hero Tagline", Content = "Pop-up Bakery \u2022 Minneapolis / St. Paul" },
                new SiteContent { Id = 2, PageKey = "Home", SectionKey = "HeroTitle", Label = "Hero Title", Content = "Bangkok Sweetheart" },
                new SiteContent { Id = 3, PageKey = "Home", SectionKey = "HeroSubtitle", Label = "Hero Subtitle", Content = "Thai-inspired cookies and sweet rolls made with love, featuring bold flavors like ube, pandan, lychee, and dirty chai." },
                new SiteContent { Id = 4, PageKey = "Home", SectionKey = "AboutTitle", Label = "About Section Title", Content = "What is Bangkok Sweetheart?" },
                new SiteContent { Id = 5, PageKey = "Home", SectionKey = "AboutParagraph1", Label = "About Paragraph 1", Content = "We're a Thai-inspired bakery pop-up bringing bold, creative flavors to the Twin Cities. From our signature ube pistachio cookies to our famous tiramisu sweet rolls (featured in the Minnesota Star Tribune), every item is baked fresh for each pop-up event." },
                new SiteContent { Id = 6, PageKey = "Home", SectionKey = "AboutParagraph2", Label = "About Paragraph 2", Content = "Our menu blends Southeast Asian flavors \u2014 pandan, lychee, butterfly pea, cardamom \u2014 with classic American bakery comfort. Think s'mores cookies with torched marshmallow, or a banoffee biscoff sweet roll dripping with caramel." },

                // === ABOUT PAGE ===
                new SiteContent { Id = 7, PageKey = "About", SectionKey = "StoryParagraph1", Label = "Our Story - Paragraph 1", Content = "Bangkok Sweetheart started as a passion project \u2014 a love letter to the bold, vibrant flavors of Thailand reimagined as cookies, sweet rolls, and pastries. Based in the Twin Cities of Minneapolis and St. Paul, Minnesota, we operate as a pop-up bakery, bringing fresh-baked treats to farmers markets, coffee shops, and special events." },
                new SiteContent { Id = 8, PageKey = "About", SectionKey = "StoryParagraph2", Label = "Our Story - Paragraph 2", Content = "Every item on our menu tells a story. Our Ube Pistachio Cookie celebrates the rich purple yam beloved across Southeast Asia. Our Pandan Coconut Sweet Roll captures the fragrant, tropical essence of Thai desserts. And our Campfire S'mores Cookie bridges cultures \u2014 a classic American treat made with our signature thick, chewy dough." },
                new SiteContent { Id = 9, PageKey = "About", SectionKey = "StoryParagraph3", Label = "Our Story - Paragraph 3", Content = "We were honored to be featured in the Minnesota Star Tribune for our Tiramisu Sweet Roll, which a reviewer praised for its pillowy layers of dough and espresso-mascarpone filling." },
                new SiteContent { Id = 10, PageKey = "About", SectionKey = "Value1Title", Label = "Value 1 - Title", Content = "Fresh Ingredients" },
                new SiteContent { Id = 11, PageKey = "About", SectionKey = "Value1Text", Label = "Value 1 - Description", Content = "We source real pandan, ube, butterfly pea flower, and Thai tea \u2014 no artificial flavoring or food coloring shortcuts." },
                new SiteContent { Id = 12, PageKey = "About", SectionKey = "Value2Title", Label = "Value 2 - Title", Content = "Community First" },
                new SiteContent { Id = 13, PageKey = "About", SectionKey = "Value2Text", Label = "Value 2 - Description", Content = "We pop up at local coffee shops, markets, and events to stay connected with the people who inspire our flavors." },
                new SiteContent { Id = 14, PageKey = "About", SectionKey = "Value3Title", Label = "Value 3 - Title", Content = "Small Batch" },
                new SiteContent { Id = 15, PageKey = "About", SectionKey = "Value3Text", Label = "Value 3 - Description", Content = "Every cookie and roll is baked fresh for each pop-up. Limited quantities mean you're getting the best of every batch." },
                new SiteContent { Id = 16, PageKey = "About", SectionKey = "FindUsLocation", Label = "Find Us - Location", Content = "Minneapolis / St. Paul, MN (pop-up locations vary)" },
                new SiteContent { Id = 17, PageKey = "About", SectionKey = "FindUsSchedule", Label = "Find Us - Schedule", Content = "Follow us on Instagram @bangkoksweetheart for pop-up announcements" },
                new SiteContent { Id = 18, PageKey = "About", SectionKey = "FindUsContact", Label = "Find Us - Contact", Content = "hello@bangkoksweetheart.com" },
                new SiteContent { Id = 28, PageKey = "About", SectionKey = "InstagramUrl", Label = "Instagram URL", Content = "https://www.instagram.com/bangkoksweetheart/" },

                // === ORDER PAGE ===
                new SiteContent { Id = 19, PageKey = "Order", SectionKey = "PageTitle", Label = "Page Title", Content = "Pre-Order Sweets" },
                new SiteContent { Id = 20, PageKey = "Order", SectionKey = "PageSubtitle", Label = "Page Subtitle", Content = "Reserve your favorites before the next pop-up. Pick as many sweets as you like, set the quantity for each, and we'll have them ready for you at the event!" },
                new SiteContent { Id = 21, PageKey = "Order", SectionKey = "EventHeading", Label = "Next Event Heading", Content = "Next Pop-Up" },
                new SiteContent { Id = 22, PageKey = "Order", SectionKey = "EventSubtext", Label = "Next Event Subtext", Content = "Your order will be ready for pickup at this event." },
                new SiteContent { Id = 23, PageKey = "Order", SectionKey = "FormHeading", Label = "Form Heading", Content = "Place Your Order" },
                new SiteContent { Id = 24, PageKey = "Order", SectionKey = "SweetsLabel", Label = "Sweets Section Label", Content = "Choose Your Sweets" },
                new SiteContent { Id = 25, PageKey = "Order", SectionKey = "SweetsHelpText", Label = "Sweets Help Text", Content = "Set the quantity for each sweet you'd like to order (max 12 each). Leave at 0 for items you don't want." },
                new SiteContent { Id = 26, PageKey = "Order", SectionKey = "VenmoUsername", Label = "Venmo Username", Content = "@Miley_Page" },
                new SiteContent { Id = 27, PageKey = "Order", SectionKey = "RefundPolicy", Label = "Refund Policy", Content = "No refunds within 5 days of the event (we prep supplies in advance based on pre-order totals). No refunds for orders not picked up at the event. All sales final after the refund window closes." }
            );
        }
    }
}
