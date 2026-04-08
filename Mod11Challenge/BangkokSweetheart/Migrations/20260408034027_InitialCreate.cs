using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BangkokSweetheart.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    UserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", nullable: true),
                    SecurityStamp = table.Column<string>(type: "TEXT", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumber = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Events",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                    Location = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    StartDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    EndDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ImageUrl = table.Column<string>(type: "TEXT", nullable: true),
                    IsPublished = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Events", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SiteContents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PageKey = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    SectionKey = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Label = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Content = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SiteContents", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Sweets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Category = table.Column<int>(type: "INTEGER", nullable: false),
                    ImageUrl = table.Column<string>(type: "TEXT", nullable: true),
                    IsAvailable = table.Column<bool>(type: "INTEGER", nullable: false),
                    StockQuantity = table.Column<int>(type: "INTEGER", nullable: false),
                    DietaryTags = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    Ingredients = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    Allergens = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sweets", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RoleId = table.Column<string>(type: "TEXT", nullable: false),
                    ClaimType = table.Column<string>(type: "TEXT", nullable: true),
                    ClaimValue = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    ClaimType = table.Column<string>(type: "TEXT", nullable: true),
                    ClaimValue = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                    ProviderKey = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "TEXT", nullable: true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    RoleId = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    LoginProvider = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                    Value = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CustomerName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: false),
                    PhoneNumber = table.Column<string>(type: "TEXT", nullable: true),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true),
                    OrderDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    EventId = table.Column<int>(type: "INTEGER", nullable: true),
                    PaymentConfirmed = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Events_EventId",
                        column: x => x.EventId,
                        principalTable: "Events",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "OrderItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    OrderId = table.Column<int>(type: "INTEGER", nullable: false),
                    SweetId = table.Column<int>(type: "INTEGER", nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderItems_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderItems_Sweets_SweetId",
                        column: x => x.SweetId,
                        principalTable: "Sweets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Events",
                columns: new[] { "Id", "CreatedAt", "Description", "EndDate", "ImageUrl", "IsPublished", "Location", "Name", "StartDate" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 3, 15, 0, 0, 0, 0, DateTimeKind.Utc), "Join us at the Mill City Farmers Market for our spring kickoff! We'll have our full menu of cookies and sweet rolls, plus a brand-new seasonal special. Live music, good vibes, and fresh-baked treats.", new DateTime(2026, 5, 3, 14, 0, 0, 0, DateTimeKind.Utc), null, true, "Mill City Farmers Market, 750 S 2nd St, Minneapolis, MN", "Spring Pop-Up at Mill City Farmers Market", new DateTime(2026, 5, 3, 9, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, new DateTime(2026, 3, 20, 0, 0, 0, 0, DateTimeKind.Utc), "A special one-day collaboration with Spyhouse Coffee! Pair our signature sweet rolls with expertly crafted espresso drinks. Limited quantities — arrive early for the best selection.", new DateTime(2026, 5, 17, 13, 0, 0, 0, DateTimeKind.Utc), null, true, "Spyhouse Coffee, 945 Broadway NE, Minneapolis, MN", "Sweet Rolls & Coffee Collab at Spyhouse", new DateTime(2026, 5, 17, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 3, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Celebrate Songkran with us! Special Thai New Year-inspired sweets including mango sticky rice rolls and pandan coconut cookies. Cultural performances and decorations throughout the venue.", new DateTime(2026, 4, 13, 16, 0, 0, 0, DateTimeKind.Utc), null, true, "Midtown Global Market, 920 E Lake St, Minneapolis, MN", "Thai New Year Celebration Pop-Up", new DateTime(2026, 4, 13, 10, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "SiteContents",
                columns: new[] { "Id", "Content", "Label", "PageKey", "SectionKey" },
                values: new object[,]
                {
                    { 1, "Pop-up Bakery • Minneapolis / St. Paul", "Hero Tagline", "Home", "HeroTagline" },
                    { 2, "Bangkok Sweetheart", "Hero Title", "Home", "HeroTitle" },
                    { 3, "Thai-inspired cookies and sweet rolls made with love, featuring bold flavors like ube, pandan, lychee, and dirty chai.", "Hero Subtitle", "Home", "HeroSubtitle" },
                    { 4, "What is Bangkok Sweetheart?", "About Section Title", "Home", "AboutTitle" },
                    { 5, "We're a Thai-inspired bakery pop-up bringing bold, creative flavors to the Twin Cities. From our signature ube pistachio cookies to our famous tiramisu sweet rolls (featured in the Minnesota Star Tribune), every item is baked fresh for each pop-up event.", "About Paragraph 1", "Home", "AboutParagraph1" },
                    { 6, "Our menu blends Southeast Asian flavors — pandan, lychee, butterfly pea, cardamom — with classic American bakery comfort. Think s'mores cookies with torched marshmallow, or a banoffee biscoff sweet roll dripping with caramel.", "About Paragraph 2", "Home", "AboutParagraph2" },
                    { 7, "Bangkok Sweetheart started as a passion project — a love letter to the bold, vibrant flavors of Thailand reimagined as cookies, sweet rolls, and pastries. Based in the Twin Cities of Minneapolis and St. Paul, Minnesota, we operate as a pop-up bakery, bringing fresh-baked treats to farmers markets, coffee shops, and special events.", "Our Story - Paragraph 1", "About", "StoryParagraph1" },
                    { 8, "Every item on our menu tells a story. Our Ube Pistachio Cookie celebrates the rich purple yam beloved across Southeast Asia. Our Pandan Coconut Sweet Roll captures the fragrant, tropical essence of Thai desserts. And our Campfire S'mores Cookie bridges cultures — a classic American treat made with our signature thick, chewy dough.", "Our Story - Paragraph 2", "About", "StoryParagraph2" },
                    { 9, "We were honored to be featured in the Minnesota Star Tribune for our Tiramisu Sweet Roll, which a reviewer praised for its pillowy layers of dough and espresso-mascarpone filling.", "Our Story - Paragraph 3", "About", "StoryParagraph3" },
                    { 10, "Fresh Ingredients", "Value 1 - Title", "About", "Value1Title" },
                    { 11, "We source real pandan, ube, butterfly pea flower, and Thai tea — no artificial flavoring or food coloring shortcuts.", "Value 1 - Description", "About", "Value1Text" },
                    { 12, "Community First", "Value 2 - Title", "About", "Value2Title" },
                    { 13, "We pop up at local coffee shops, markets, and events to stay connected with the people who inspire our flavors.", "Value 2 - Description", "About", "Value2Text" },
                    { 14, "Small Batch", "Value 3 - Title", "About", "Value3Title" },
                    { 15, "Every cookie and roll is baked fresh for each pop-up. Limited quantities mean you're getting the best of every batch.", "Value 3 - Description", "About", "Value3Text" },
                    { 16, "Minneapolis / St. Paul, MN (pop-up locations vary)", "Find Us - Location", "About", "FindUsLocation" },
                    { 17, "Follow us on Instagram @bangkoksweetheart for pop-up announcements", "Find Us - Schedule", "About", "FindUsSchedule" },
                    { 18, "hello@bangkoksweetheart.com", "Find Us - Contact", "About", "FindUsContact" },
                    { 19, "Pre-Order Sweets", "Page Title", "Order", "PageTitle" },
                    { 20, "Reserve your favorites before the next pop-up. Pick as many sweets as you like, set the quantity for each, and we'll have them ready for you at the event!", "Page Subtitle", "Order", "PageSubtitle" },
                    { 21, "Next Pop-Up", "Next Event Heading", "Order", "EventHeading" },
                    { 22, "Your order will be ready for pickup at this event.", "Next Event Subtext", "Order", "EventSubtext" },
                    { 23, "Place Your Order", "Form Heading", "Order", "FormHeading" },
                    { 24, "Choose Your Sweets", "Sweets Section Label", "Order", "SweetsLabel" },
                    { 25, "Set the quantity for each sweet you'd like to order (max 12 each). Leave at 0 for items you don't want.", "Sweets Help Text", "Order", "SweetsHelpText" },
                    { 26, "@Miley_Page", "Venmo Username", "Order", "VenmoUsername" },
                    { 27, "No refunds within 5 days of the event (we prep supplies in advance based on pre-order totals). No refunds for orders not picked up at the event. All sales final after the refund window closes.", "Refund Policy", "Order", "RefundPolicy" },
                    { 28, "https://www.instagram.com/bangkoksweetheart/", "Instagram URL", "About", "InstagramUrl" }
                });

            migrationBuilder.InsertData(
                table: "Sweets",
                columns: new[] { "Id", "Allergens", "Category", "CreatedAt", "Description", "DietaryTags", "ImageUrl", "Ingredients", "IsAvailable", "Name", "Price", "StockQuantity" },
                values: new object[,]
                {
                    { 1, "Dairy,Eggs,Wheat,Soy", 0, new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Utc), "A thick, chewy cookie loaded with graham cracker pieces and chocolate chips, topped with a torched marshmallow and a mini Hershey's bar. Campfire nostalgia in every bite.", "Nut-Free", "/Images/Campfire_Chai_Cookie.png", "Flour, Butter, Brown Sugar, Eggs, Chocolate Chips, Graham Cracker Pieces, Marshmallow, Vanilla Extract, Baking Soda, Salt", true, "Campfire Chai", 6.00m, 48 },
                    { 2, "Dairy,Eggs,Wheat,Tree Nuts", 0, new DateTime(2024, 2, 10, 0, 0, 0, 0, DateTimeKind.Utc), "A stunning purple ube cookie with white chocolate chips and roasted pistachios. The earthy sweetness of Filipino ube paired with the crunch of salted pistachios.", "Contains Nuts", "/Images/UbePistachio_Cookie.png", "Flour, Butter, Sugar, Eggs, Ube Extract, White Chocolate Chips, Roasted Pistachios, Vanilla Extract, Baking Powder, Salt", true, "Ube Pistachio", 6.00m, 36 },
                    { 3, "Dairy,Eggs,Wheat,Soy", 1, new DateTime(2024, 3, 5, 0, 0, 0, 0, DateTimeKind.Utc), "Caramelized banana and Biscoff cookie butter swirled into soft dough, topped with whipped cream and graham cracker crumble.", "Nut-Free", "/Images/BanoffeBiscoff_Sweetroll.png", "Flour, Butter, Sugar, Eggs, Banana, Biscoff Cookie Butter, Whipped Cream, Graham Cracker, Caramel, Yeast, Salt", true, "Banoffee Biscoff", 8.00m, 24 },
                    { 4, "Dairy,Eggs,Wheat", 1, new DateTime(2024, 4, 20, 0, 0, 0, 0, DateTimeKind.Utc), "A naturally blue butterfly pea-tinted roll with blueberry compote, lemon curd, and buttery streusel topping.", "Nut-Free", "/Images/BlueberryLemonButterflyPea_Sweetroll.png", "Flour, Butter, Sugar, Eggs, Blueberries, Lemon Curd, Butterfly Pea Flower, Streusel, Yeast, Vanilla, Salt", true, "Blueberry Lemon Butterfly Pea", 8.00m, 20 },
                    { 5, "Dairy,Eggs,Wheat", 1, new DateTime(2024, 5, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Warm cardamom dough swirled with tangy passion fruit curd, topped with whipped cream, dried flowers, and a passion fruit glaze.", "Nut-Free", "/Images/CardamomPassionFruit_Sweetroll.png", "Flour, Butter, Sugar, Eggs, Passion Fruit Curd, Cardamom, Whipped Cream, Dried Flowers, Yeast, Salt", true, "Cardamom Passion Fruit", 8.00m, 24 },
                    { 6, "Dairy,Eggs,Wheat", 1, new DateTime(2024, 5, 15, 0, 0, 0, 0, DateTimeKind.Utc), "A spiced chai-infused sweet roll with espresso swirl and a hint of cardamom. Bold, warm, and perfect with your morning coffee.", "Nut-Free", "/Images/DirtyChaiEspresso_Sweetroll.png", "Flour, Butter, Sugar, Eggs, Espresso, Chai Spice Blend, Cardamom, Cream Cheese Glaze, Yeast, Salt", true, "Dirty Chai Espresso", 8.00m, 40 },
                    { 7, "Wheat,Coconut", 1, new DateTime(2024, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc), "A fragrant pandan-infused roll topped with coconut cream and shredded coconut flakes. A tropical Thai classic reimagined as a pastry.", "Nut-Free", "/Images/PandanCoconut_Sweetroll.png", "Flour, Coconut Oil, Sugar, Pandan Extract, Coconut Cream, Shredded Coconut, Yeast, Salt", true, "Pandan Coconut", 8.00m, 24 },
                    { 8, "Dairy,Eggs,Wheat", 1, new DateTime(2024, 6, 15, 0, 0, 0, 0, DateTimeKind.Utc), "A delicate sweet roll filled with raspberry-lychee jam and topped with pink lychee cream and dried rose petals.", "Nut-Free", "/Images/RaspberryLychee_Sweetroll.png", "Flour, Butter, Sugar, Eggs, Raspberries, Lychee Puree, Cream, Rose Petals, Yeast, Vanilla, Salt", true, "Raspberry Lychee", 8.00m, 20 },
                    { 9, "Dairy,Eggs,Wheat", 2, new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), "A soft, pillowy bun filled with rich Thai-inspired custard. Golden on the outside, creamy on the inside — a sweet taste of Thailand.", "Nut-Free", "/Images/CrazyinThai_CustardBuns.jpg", "Flour, Butter, Sugar, Eggs, Thai Custard, Coconut Milk, Pandan, Vanilla, Yeast, Salt", true, "Crazy In Thai", 10.00m, 20 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_OrderId",
                table: "OrderItems",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_SweetId",
                table: "OrderItems",
                column: "SweetId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_EventId",
                table: "Orders",
                column: "EventId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "OrderItems");

            migrationBuilder.DropTable(
                name: "SiteContents");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Sweets");

            migrationBuilder.DropTable(
                name: "Events");
        }
    }
}
