# Smart Shop Ordering and Stock Management System
### Build guide for .NET Backend Development (25BCA403)

---

## 1. Project in one line
A web app for a small shop. The **Customer** checks if an item is available and orders it. The **Vendor (Admin)** manages stock and gets a notification when an order comes.

## 2. Sir's deadlines
| What | Date |
|---|---|
| Topic finalisation | 19-12-2026 |
| Synopsis email (college email ID, all teammates in CC) | 26-12-2026 |
| Synopsis hard copy | 31-12-2026 |

## 3. Sir's 6 rules and where we do them
| Rule | Where it is done |
|---|---|
| 1. Equal team contribution | Split the steps, everyone codes, tests and writes documentation |
| 2. Minimum 2 user roles | Vendor and Customer with `[Authorize(Roles = "...")]` |
| 3. Minimum 5 working modules | See section 4 |
| 4. Login and Forgot Password | ASP.NET Core Identity plus password reset token |
| 5. Real database in appsettings.json | SQL Server LocalDB |
| 6. Syllabus: MVC, DI with interfaces, REST API (Swagger and Postman), middleware, logging, unit tests | Steps 8 to 12 |

## 4. The 5 modules
1. **Login and Forgot Password**: vendor and customer see different pages
2. **Stock Management**: vendor adds, edits and deletes items, prices and quantity
3. **Item Search and Availability**: customer sees "Available (12 left)" or "Out of stock"
4. **Orders and Notifications**: customer orders, stock reduces, vendor is notified, status goes Pending, Ready, Collected
5. **Complaints and Reports**: customer sends a complaint, vendor replies and sees low-stock and order history

---

## Step 1. Install tools (DONE)
- Visual Studio Community with the **ASP.NET and web development** workload
- Tick **SQL Server Express LocalDB** under Individual components

**Create the project:** Create a new project, then choose **ASP.NET Core Web App (Model-View-Controller)** with the **C#** tag. Framework **.NET 10.0**, Authentication **None**, Configure for HTTPS ticked.

**Run it:** press the green **https** button. Click **Yes** on both certificate popups. A "Welcome" page opens.

### If Windows says "An Application Control policy has blocked this file"
Turn off **Smart App Control**: Windows Security, App and browser control, Smart App Control settings, Off. (This cannot be turned back on without resetting Windows.)

> Note: the project name has spaces, so Visual Studio uses `SmartShop_Ordering_System` as the namespace inside the code. Use that name wherever the code shows a namespace.

---

## Step 2. Install database packages
Open **Tools, NuGet Package Manager, Package Manager Console**. Run these **one at a time**:

```
Install-Package Microsoft.EntityFrameworkCore.SqlServer -Version 10.0.0
Install-Package Microsoft.EntityFrameworkCore.Tools -Version 10.0.0
Install-Package Microsoft.AspNetCore.Identity.EntityFrameworkCore -Version 10.0.0
```

> Why `-Version 10.0.0`? Without it, NuGet downloads version 11, which does not work with a .NET 10 project (error NU1202). Always add this when installing packages.

---

## Step 3. Create the models (database blueprints)
Right-click the **Models** folder, then Add, Class. Make one file per class.

**Item.cs**
```csharp
public class Item
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public int Quantity { get; set; }
}
```

**Order.cs**
```csharp
public class Order
{
    public int Id { get; set; }
    public string CustomerId { get; set; } = "";
    public int ItemId { get; set; }
    public Item? Item { get; set; }
    public int Quantity { get; set; }
    public string Status { get; set; } = "Pending"; // Pending, Ready, Collected
    public DateTime OrderDate { get; set; } = DateTime.Now;
}
```

**Notification.cs**
```csharp
public class Notification
{
    public int Id { get; set; }
    public string Message { get; set; } = "";
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
```

**Complaint.cs**
```csharp
public class Complaint
{
    public int Id { get; set; }
    public string CustomerId { get; set; } = "";
    public string Message { get; set; } = "";
    public string? Reply { get; set; }
}
```

---

## Step 4. Database connection
Create a folder **Data**, then add **AppDbContext.cs**:
```csharp
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : IdentityDbContext<IdentityUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Item> Items => Set<Item>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<Complaint> Complaints => Set<Complaint>();
}
```

Add the database address to **appsettings.json** (sir asked for this file by name):
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=SmartShopDb;Trusted_Connection=True;TrustServerCertificate=True"
}
```
(Put it above the `"Logging"` section, with a comma after the closing brace.)

Create the tables. In Package Manager Console:
```
Add-Migration Init
Update-Database
```

---

## Step 5. Program.cs (login, roles, services)
Replace the default content:
```csharp
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<IdentityUser, IdentityRole>(o =>
{
    o.Password.RequiredLength = 6;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();   // needed for Forgot Password tokens

// Dependency Injection: interface -> class
builder.Services.AddScoped<IOrderService, OrderService>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

app.UseMiddleware<ErrorLoggingMiddleware>();   // custom middleware
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");

// create the two roles and one vendor account on first run
using (var scope = app.Services.CreateScope())
{
    var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var users = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
    foreach (var r in new[] { "Vendor", "Customer" })
        if (!await roles.RoleExistsAsync(r)) await roles.CreateAsync(new IdentityRole(r));

    if (await users.FindByEmailAsync("vendor@shop.com") == null)
    {
        var v = new IdentityUser { UserName = "vendor@shop.com", Email = "vendor@shop.com" };
        await users.CreateAsync(v, "Vendor@123");
        await users.AddToRoleAsync(v, "Vendor");
    }
}
app.Run();
```
This will show red errors until Steps 6 and 9 add `IOrderService`, `OrderService` and `ErrorLoggingMiddleware`. That is normal.

---

## Step 6. Login, register and Forgot Password (module 1)
Create **AccountController** with Register, Login, Logout, ForgotPassword and ResetPassword actions.

**Register (customer):**
```csharp
var user = new IdentityUser { UserName = model.Email, Email = model.Email };
var result = await _userManager.CreateAsync(user, model.Password);
if (result.Succeeded)
    await _userManager.AddToRoleAsync(user, "Customer");
```

**Forgot Password, part 1 (make the token):**
```csharp
var user = await _userManager.FindByEmailAsync(email);
var token = await _userManager.GeneratePasswordResetTokenAsync(user);
var link = Url.Action("ResetPassword", "Account",
              new { email = email, token = token }, Request.Scheme);
// Real life: email this link. College demo: show the link on the page.
```

**Forgot Password, part 2 (set the new password):**
```csharp
var result = await _userManager.ResetPasswordAsync(user, token, newPassword);
```

**Lock pages by role:**
```csharp
[Authorize(Roles = "Vendor")]
public class ItemsController : Controller { ... }
```

---

## Step 7. Stock management and search (modules 2 and 3)
**Vendor stock pages:** right-click **Controllers**, Add, New Scaffolded Item, **MVC Controller with views, using Entity Framework**. Choose model `Item` and context `AppDbContext`. It generates add, edit, delete and list pages. Add `[Authorize(Roles = "Vendor")]` on top.

**Customer search:**
```csharp
public async Task<IActionResult> Search(string q)
{
    var items = await _db.Items
        .Where(i => string.IsNullOrEmpty(q) || i.Name.Contains(q))
        .ToListAsync();
    return View(items);
}
```
In the view:
```html
@if (item.Quantity > 0) { <span>Available (@item.Quantity left)</span> }
else { <span>Out of stock</span> }
```

---

## Step 8. Orders and notifications (module 4) with Dependency Injection

**Services/IOrderService.cs**
```csharp
public interface IOrderService
{
    Task<(bool ok, string message)> PlaceOrderAsync(string customerId, int itemId, int qty);
}
```

**Services/OrderService.cs**
```csharp
using Microsoft.EntityFrameworkCore;

public class OrderService : IOrderService
{
    private readonly AppDbContext _db;
    public OrderService(AppDbContext db) { _db = db; }

    public async Task<(bool ok, string message)> PlaceOrderAsync(string customerId, int itemId, int qty)
    {
        var item = await _db.Items.FindAsync(itemId);
        if (item == null) return (false, "Item not found.");
        if (qty <= 0 || qty > item.Quantity) return (false, "Not enough stock.");

        item.Quantity -= qty;                       // reduce stock
        _db.Orders.Add(new Order { CustomerId = customerId, ItemId = itemId, Quantity = qty });
        _db.Notifications.Add(new Notification     // notify the vendor
        {
            Message = $"New order: {qty} x {item.Name}"
        });
        await _db.SaveChangesAsync();
        return (true, "Order placed!");
    }
}
```

**OrdersController** (asks for the interface, not the class):
```csharp
using System.Security.Claims;

[Authorize(Roles = "Customer")]
public class OrdersController : Controller
{
    private readonly IOrderService _orders;
    public OrdersController(IOrderService orders) { _orders = orders; }

    [HttpPost]
    public async Task<IActionResult> Place(int itemId, int qty)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var (ok, msg) = await _orders.PlaceOrderAsync(userId, itemId, qty);
        TempData["Message"] = msg;
        return RedirectToAction("Search", "Items");
    }
}
```

**Vendor side:** a page listing unread `Notifications` (with a "mark read" button) and a page listing orders with buttons to change `Status` to Ready and Collected.

---

## Step 9. Custom middleware, exception handling and logging
**Middleware/ErrorLoggingMiddleware.cs**
```csharp
public class ErrorLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorLoggingMiddleware> _logger;

    public ErrorLoggingMiddleware(RequestDelegate next, ILogger<ErrorLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error on {Path}", context.Request.Path);
            context.Response.StatusCode = 500;
            await context.Response.WriteAsync("Something went wrong. Please try again.");
        }
    }
}
```

---

## Step 10. Complaints and reports (module 5)
- **Customer:** a form saves a `Complaint`.
- **Vendor:** a list of complaints with a reply box that saves `Reply`.
- **Reports page (vendor):** items with `Quantity < 5` (low stock) and the list of all orders.

---

## Step 11. RESTful Web API (tested with Swagger and Postman)
```csharp
[ApiController]
[Route("api/[controller]")]
public class ItemsApiController : ControllerBase
{
    private readonly AppDbContext _db;
    public ItemsApiController(AppDbContext db) { _db = db; }

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _db.Items.ToListAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var item = await _db.Items.FindAsync(id);
        return item == null ? NotFound() : Ok(item);
    }
}
```

**Swagger:** install the package with the right version, then register it in `Program.cs`.
```
Install-Package Swashbuckle.AspNetCore
```
If this gives a version error like before, send the error to Claude and ask for the compatible version.

Add to `Program.cs` (before `builder.Build()`):
```csharp
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
```
And after `var app = builder.Build();`:
```csharp
app.UseSwagger();
app.UseSwaggerUI();
```
Open `/swagger` in the browser to test. Then call the same URL in **Postman** and take screenshots for the documentation.

---

## Step 12. Unit tests with xUnit
In Visual Studio: right-click the Solution, Add, New Project, **xUnit Test Project**, name it `SmartShop.Tests`. Add a project reference to the main project. In Package Manager Console (choose `SmartShop.Tests` as the Default project):
```
Install-Package Microsoft.EntityFrameworkCore.InMemory -Version 10.0.0
```

**OrderServiceTests.cs**
```csharp
using Microsoft.EntityFrameworkCore;
using Xunit;

public class OrderServiceTests
{
    private AppDbContext NewDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task PlaceOrder_ReducesStock()
    {
        var db = NewDb();
        db.Items.Add(new Item { Id = 1, Name = "Rice", Price = 50, Quantity = 10 });
        await db.SaveChangesAsync();

        var service = new OrderService(db);
        var (ok, _) = await service.PlaceOrderAsync("user1", 1, 3);

        Assert.True(ok);
        Assert.Equal(7, (await db.Items.FindAsync(1))!.Quantity);
    }

    [Fact]
    public async Task PlaceOrder_FailsWhenStockIsLow()
    {
        var db = NewDb();
        db.Items.Add(new Item { Id = 1, Name = "Rice", Price = 50, Quantity = 2 });
        await db.SaveChangesAsync();

        var service = new OrderService(db);
        var (ok, _) = await service.PlaceOrderAsync("user1", 1, 5);

        Assert.False(ok);
    }
}
```
Run all tests from **Test, Run All Tests**.

---

## Suggested work plan
| Days | Task |
|---|---|
| 1 to 2 | Setup, models, database |
| 3 to 4 | Login, roles, forgot password |
| 5 to 6 | Stock management and search |
| 7 to 8 | Orders and notifications |
| 9 | Complaints and reports |
| 10 | API, middleware, logging |
| 11 | Unit tests |
| 12+ | Fix bugs, improve the look, write documentation |

## Extra features to choose from (pick 2 or 3)
- Low stock alert
- Order history for customers
- Cancel order (stock returns)
- Stop ordering more than available stock (already handled in `OrderService`)
- Categories for items
- Vendor dashboard with today's orders

## Questions sir may ask
**How are passwords protected?** Identity stores them hashed, not as plain text.

**What is Dependency Injection here?** The controller asks for `IOrderService`, and ASP.NET provides `OrderService`. We can change the service without changing the controller.

**How does the vendor get a notification?** The order is saved together with a notification row in the database, and the vendor's page shows unread notifications.

**What does the middleware do?** It wraps every request, catches errors, writes them to the log, and shows a friendly message.

## Common problems
| Problem | Fix |
|---|---|
| Windows blocks the app (Application Control policy) | Turn off Smart App Control |
| NU1202 package not compatible with net10.0 | Add `-Version 10.0.0` to the install command |
| Strange file errors | Move the project out of OneDrive, for example to `C:\Projects` |
| `dotnet ef` not found | Use `Add-Migration` and `Update-Database` in Package Manager Console instead |
