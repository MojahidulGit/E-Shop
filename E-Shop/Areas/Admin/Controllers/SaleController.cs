using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using E_Shop.Models.User;
using E_Shop.Models.Admin;
using E_Shop.ViewModels.Admin;
using E_Shop.Services.Interface;
using E_Shop.Data;
using E_Shop.ViewModels;

namespace E_Shop.Controllers.Admin
{
    [Area("Admin")]
    public class SaleController : Controller
    {
        private readonly ISale sale;
        private readonly ICustomer customer;
        private readonly IProduct product;
        private readonly IStore store;

        private readonly ApplicationDbContext _context;

        public SaleController(
            ISale sale,
            ICustomer customer,
            IProduct product,
            IStore store,
            ApplicationDbContext context)
        {
            this.sale = sale;
            this.customer = customer;
            this.product = product;
            this.store = store;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var result = await sale.GetAll();
            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var customers = await Task.Run(() => _context.Customer.ToList());
            var products = await product.GetAllProducts() ?? new List<ProductModel>();
            var stores = await store.GetAllStores() ?? new List<StoreModel>();

            ViewBag.Customers = new SelectList(customers, "CustomerId", "Name");
            ViewBag.Products = new SelectList(products, "ProductId", "Name");
            ViewBag.Stores = new SelectList(stores, "StoreId", "Name");

            // ✅ Ensure this is returned with initialized list
            return View(new SaleViewModel
            {
                SaleDetailsViewModels = new List<SaleDetailsViewModel>
        {
            new SaleDetailsViewModel()
        }
            });
        }


        [HttpPost]
        public async Task<IActionResult> Create(SaleViewModel saleVM)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await sale.Create(saleVM);
                    return RedirectToAction("Index");
                }
                catch
                {
                    return new BadRequestResult();
                }
            }

            // 👇 Context theke data fetch
            var customers = await Task.Run(() => _context.Customer.ToList());
            var products = await product.GetAllProducts() ?? new List<ProductModel>();
            var stores = await store.GetAllStores() ?? new List<StoreModel>();

            ViewBag.Customers = new SelectList(customers, "CustomerId", "Name");
            ViewBag.Products = new SelectList(products, "ProductId", "Name");
            ViewBag.Stores = new SelectList(stores, "StoreId", "Name");

            return View(saleVM);
        }


        public async Task<IActionResult> Delete(int id)
        {
            var result = await sale.Delete(id);
            if (result is OkResult)
            {
                return RedirectToAction(nameof(Index));
            }
            else if (result is BadRequestResult)
            {
                return BadRequest();
            }
            else
            {
                return NotFound();
            }
        }
    }
}
