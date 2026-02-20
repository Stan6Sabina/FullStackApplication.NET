using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Proiect.Data;
using Proiect.Models;

namespace Proiect.Pages.Orders
{
    public class EditModel : PageModel
    {
        private readonly Proiect.Data.NutBuddiesContext _context;

        public EditModel(Proiect.Data.NutBuddiesContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Order Order { get; set; } = default!;
        
        [BindProperty]
        public List<OrderItemEditInput> Items { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .Include(o => o.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (order == null)
            {
                return NotFound();
            }

            Order = order;
            Items = order.Items
                .OrderBy(i => i.Id)
                .Select(i => new OrderItemEditInput
                {
                    Id = i.Id,
                    ProductName = i.Product?.Name ?? "Unknown",
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice
                })
                .ToList();

            return Page();
        }
        
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var dbOrder = await _context.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == Order.Id);

            if (dbOrder == null)
                return NotFound();

            dbOrder.CustomerName = Order.CustomerName;
            dbOrder.Phone = Order.Phone;
            dbOrder.CreatedAt = Order.CreatedAt;
            dbOrder.Status = Order.Status;

            foreach (var postedItem in Items)
            {
                var dbItem = dbOrder.Items.FirstOrDefault(i => i.Id == postedItem.Id);
                if (dbItem != null)
                    dbItem.Quantity = postedItem.Quantity;
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OrderExists(Order.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("/OrderItems/Index");
        }

        private bool OrderExists(int id)
        {
            return _context.Orders.Any(e => e.Id == id);
        }

        public class OrderItemEditInput
        {
            public int Id { get; set; }
            public string ProductName { get; set; } = string.Empty;
            [Range(1, 1000)]
            public int Quantity { get; set; }
            public decimal UnitPrice { get; set; }
        }
    }
}
