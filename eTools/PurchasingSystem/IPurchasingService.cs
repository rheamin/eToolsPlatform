using System;
using PurchasingSystem.ViewModels;

namespace PurchasingSystem;

public interface IPurchasingService
{
    public Task<List<VendorView>> GetVendorsAsync();
    
}
