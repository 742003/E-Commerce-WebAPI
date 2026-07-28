using EcommerceAPP.Application.Common;
using EcommerceAPP.Application.Contracts;
using EcommerceAPP.Application.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Options;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceAPP.Infrastructure.Payments
{
    public class StripePaymentGateway : IPaymentGateway
    {
        private readonly PaymentIntentService _paymentIntentService = new();


        public StripePaymentGateway(IOptions<PaymentgateWaySettings>options)
        {
            StripeConfiguration.ApiKey = options.Value.SecretKey;
        }

        public async Task<PaymentIntentResult> CreatePaymentIntentAsync(decimal amount, string currency, CancellationToken ct = default)
        {

            var IntendOPtions = new PaymentIntentCreateOptions
            {
                Amount = (long)amount,
                Currency = currency.ToLower(),
                PaymentMethodTypes = ["card"]
            };

            var intend = await _paymentIntentService.CreateAsync(IntendOPtions, cancellationToken: ct);
            return new PaymentIntentResult(intend.Id , intend.ClientSecret); 
        }

        public async Task<PaymentIntentResult> UpdatePaymentIntentAsync(string paymentIntentId, decimal amount, CancellationToken ct = default)
        {
            var IntendOPtions = new PaymentIntentUpdateOptions  
            {
                Amount = (long)amount, 
            };
            var intend = await _paymentIntentService.UpdateAsync(paymentIntentId, IntendOPtions, cancellationToken: ct);
            return new PaymentIntentResult(intend.Id, intend.ClientSecret);

        }
    }

   
}
