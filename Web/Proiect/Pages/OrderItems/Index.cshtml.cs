using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Proiect.Data;
using Proiect.Models;

namespace Proiect.Pages.OrderItems
{
    public class IndexModel : PageModel
    {
        private readonly Proiect.Data.NutBuddiesContext _context;

        public IndexModel(Proiect.Data.NutBuddiesContext context)
        {
            _context = context;
        }

        public IList<OrderItemsRowVm> Rows { get; set; } = new List<OrderItemsRowVm>();

        public async Task OnGetAsync()
        {
            var orderItems = await _context.OrderItems
                .Include(o => o.Order)
                .Include(o => o.Product)
                .ToListAsync();

            Rows = orderItems
                .GroupBy(i => new
                {
                    i.OrderId,
                    CustomerName = i.Order?.CustomerName ?? $"Order #{i.OrderId}"
                })
                .Select(g => new OrderItemsRowVm
                {
                    OrderId = g.Key.OrderId,
                    CustomerName = g.Key.CustomerName,
                    TotalQuantity = g.Sum(x => x.Quantity),
                    TotalAmount = g.Sum(x => x.Quantity * x.UnitPrice),
                    Products = string.Join(", ", g.Select(x => $"{x.Product?.Name ?? "Unknown"} x{x.Quantity}"))
                })
                .OrderByDescending(x => x.OrderId)
                .ToList();
        }

        public class OrderItemsRowVm
        {
            public int OrderId { get; set; }
            public string CustomerName { get; set; } = string.Empty;
            public int TotalQuantity { get; set; }
            public decimal TotalAmount { get; set; }
            public string Products { get; set; } = string.Empty;
        }
    }
}
