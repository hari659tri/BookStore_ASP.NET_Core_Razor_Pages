using BookStore.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Stripe.Checkout;

namespace BookStore.Pages
{
    public class PaymentModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public PaymentModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> OnGetAsync(int orderId)
        {
            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
                return RedirectToPage("/");

            if (order.PaymentStatus == "Paid")
                return RedirectToPage("/PaymentSuccess", new { orderId });

            var options = new SessionCreateOptions
            {
                Mode = "payment",

                SuccessUrl =
                    $"{Request.Scheme}://{Request.Host}/PaymentSuccess?orderId={order.Id}",

                CancelUrl =
                    $"{Request.Scheme}://{Request.Host}/PaymentCancel?orderId={order.Id}",

                LineItems = new List<SessionLineItemOptions>
                {
                    new SessionLineItemOptions
                    {
                        Quantity = 1,

                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            Currency = "inr",

                            UnitAmountDecimal = order.TotalAmount * 100,

                            ProductData =
                                new SessionLineItemPriceDataProductDataOptions
                                {
                                    Name = $"BookStore Order #{order.Id}"
                                }
                        }
                    }
                }
            };

            var sessionService = new SessionService();

            var session = await sessionService.CreateAsync(options);

            order.PaymentId = session.Id;

            await _context.SaveChangesAsync();

            return Redirect(session.Url!);
        }
    }
}