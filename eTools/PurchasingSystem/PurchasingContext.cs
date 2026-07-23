using System;
using Microsoft.EntityFrameworkCore;
using PurchasingSystem.Entities;

namespace PurchasingSystem;

public class PurchasingContext : DbContext
{
    public PurchasingContext()
    {
    }

    public PurchasingContext(DbContextOptions<PurchasingContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<Position> Positions { get; set; }

    public virtual DbSet<Province> Provinces { get; set; }

    public virtual DbSet<PurchaseOrder> PurchaseOrders { get; set; }

    public virtual DbSet<PurchaseOrderDetail> PurchaseOrderDetails { get; set; }

    public virtual DbSet<StockItem> StockItems { get; set; }

    public virtual DbSet<Vendor> Vendors { get; set; }
}
