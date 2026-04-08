using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BangkokSweetheart.Data;
using BangkokSweetheart.Models;

namespace BangkokSweetheart.Pages
{
    /// <summary>
    /// Order page — allows customers to pre-order multiple sweets for pickup
    /// at an upcoming event. Payment is via Venmo; admin confirms payment manually.
    /// </summary>
    public class OrderModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        // Prevents concurrent orders from overselling stock.
        private static readonly SemaphoreSlim _orderLock = new(1, 1);

        // Minnesota sales tax rate (6.875% state + 0.5% Minneapolis = 7.375%)
        public const decimal TaxRate = 0.07375m;

        public OrderModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        [Required(ErrorMessage = "Please enter your name.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters.")]
        public string CustomerName { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Please enter your email address.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        public string? PhoneNumber { get; set; }

        [BindProperty]
        [StringLength(300, ErrorMessage = "Notes cannot exceed 300 characters.")]
        public string? Notes { get; set; }

        /// <summary>
        /// Dictionary of SweetId -> Quantity, posted from the form.
        /// </summary>
        [BindProperty]
        public Dictionary<int, int> SweetQuantities { get; set; } = new();

        public List<Sweet> AvailableSweets { get; set; } = new();
        public Event? NextEvent { get; set; }
        public Dictionary<string, string> PageContent { get; set; } = new();

        /// <summary>
        /// Set after a successful order to show Venmo payment instructions.
        /// </summary>
        public int? CompletedOrderId { get; set; }
        public decimal? CompletedOrderTotal { get; set; }

        public string GetContent(string sectionKey, string fallback = "")
        {
            return PageContent.TryGetValue(sectionKey, out var value) ? value : fallback;
        }

        public async Task OnGetAsync()
        {
            await LoadPageData();
        }

        /// <summary>
        /// POST: Validate and save the order, then show Venmo payment instructions.
        /// </summary>
        public async Task<IActionResult> OnPostAsync()
        {
            ModelState.Remove(nameof(AvailableSweets));
            ModelState.Remove(nameof(NextEvent));
            ModelState.Remove(nameof(PageContent));

            if (!ModelState.IsValid)
            {
                await LoadPageData();
                return Page();
            }

            var selectedItems = SweetQuantities
                .Where(sq => sq.Value > 0)
                .ToList();

            if (!selectedItems.Any())
            {
                ModelState.AddModelError(string.Empty,
                    "Please select at least one sweet with a quantity of 1 or more.");
                await LoadPageData();
                return Page();
            }

            // Acquire lock to prevent concurrent overselling
            await _orderLock.WaitAsync();
            try
            {
                var orderItems = new List<OrderItem>();
                foreach (var (sweetId, quantity) in selectedItems)
                {
                    if (quantity > 12)
                    {
                        ModelState.AddModelError(string.Empty,
                            "Maximum 12 per item to keep things fair for everyone.");
                        await LoadPageData();
                        return Page();
                    }

                    var sweet = await _context.Sweets.FindAsync(sweetId);
                    if (sweet == null || !sweet.IsAvailable)
                    {
                        ModelState.AddModelError(string.Empty,
                            "One of the selected sweets is no longer available.");
                        await LoadPageData();
                        return Page();
                    }

                    if (sweet.StockQuantity < quantity)
                    {
                        ModelState.AddModelError(string.Empty,
                            $"Only {sweet.StockQuantity} of '{sweet.Name}' remaining in stock.");
                        await LoadPageData();
                        return Page();
                    }

                    sweet.StockQuantity -= quantity;

                    orderItems.Add(new OrderItem
                    {
                        SweetId = sweetId,
                        Quantity = quantity
                    });
                }

                // Load the next event to link the order
                NextEvent = await _context.Events
                    .Where(e => e.IsPublished && e.EndDate >= DateTime.UtcNow)
                    .OrderBy(e => e.StartDate)
                    .FirstOrDefaultAsync();

                var order = new Order
                {
                    CustomerName = CustomerName,
                    Email = Email,
                    PhoneNumber = PhoneNumber,
                    Notes = Notes,
                    OrderDate = DateTime.UtcNow,
                    Status = OrderStatus.Pending,
                    EventId = NextEvent?.Id,
                    Items = orderItems
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                // Calculate subtotal, tax, and total for Venmo instructions
                decimal subtotal = 0;
                foreach (var item in orderItems)
                {
                    var sweet = await _context.Sweets.FindAsync(item.SweetId);
                    if (sweet != null) subtotal += sweet.Price * item.Quantity;
                }
                decimal tax = Math.Round(subtotal * TaxRate, 2);
                decimal total = subtotal + tax;

                var eventInfo = NextEvent != null ? $" for pickup at {NextEvent.Name}" : "";
                TempData["SuccessMessage"] =
                    $"Order #{order.Id} placed{eventInfo}! " +
                    $"Please send ${total:F2} via Venmo to complete your order.";
                TempData["OrderId"] = order.Id;
                TempData["OrderSubtotal"] = subtotal.ToString("F2");
                TempData["OrderTax"] = tax.ToString("F2");
                TempData["OrderTotal"] = total.ToString("F2");

                return RedirectToPage();
            }
            finally
            {
                _orderLock.Release();
            }
        }

        private async Task LoadPageData()
        {
            AvailableSweets = await _context.Sweets
                .Where(s => s.IsAvailable && s.StockQuantity > 0)
                .OrderBy(s => s.Category)
                .ThenBy(s => s.Name)
                .ToListAsync();

            NextEvent = await _context.Events
                .Where(e => e.IsPublished && e.EndDate >= DateTime.UtcNow)
                .OrderBy(e => e.StartDate)
                .FirstOrDefaultAsync();

            PageContent = await _context.SiteContents
                .Where(sc => sc.PageKey == "Order")
                .ToDictionaryAsync(sc => sc.SectionKey, sc => sc.Content);
        }
    }
}
