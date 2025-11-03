using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using HW04.Models;
using ClosedXML.Excel;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace HW04.Controllers
{
    public class HomeController : Controller
    {
        // Database context
        private BikeStoresEntities db = new BikeStoresEntities();

        // HOME PAGE
        public async Task<ActionResult> Index(int? brandId, int? categoryId)
        {
            // Get all brands and categories for filters
            ViewBag.Brands = await db.brands.ToListAsync();
            ViewBag.Categories = await db.categories.ToListAsync();
            ViewBag.Stores = await db.stores.ToListAsync();

            // Create model with staff, customers, and products
            var model = new HomeViewModel();

            // Get staff with their store and manager info
            model.Staffs = await db.staffs
                .Include(s => s.store)
                .Include(s => s.staff1)
                .ToListAsync();

            // Get all customers
            model.Customers = await db.customers.ToListAsync();

            // Get products with brand and category info
            model.Products = await db.products
                .Include(p => p.brand)
                .Include(p => p.category)
                .ToListAsync();

            // Apply filters if selected
            if (brandId.HasValue)
            {
                model.Products = model.Products.Where(p => p.brand_id == brandId.Value).ToList();
            }

            if (categoryId.HasValue)
            {
                model.Products = model.Products.Where(p => p.category_id == categoryId.Value).ToList();
            }

            // Store selected filter values
            ViewBag.SelectedBrandId = brandId;
            ViewBag.SelectedCategoryId = categoryId;

            return View(model);
        }

        // CREATE NEW STAFF
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateStaff(staff staff)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    staff.active = (byte)(staff.active != 0 ? 1 : 0);
                    db.staffs.Add(staff);
                    await db.SaveChangesAsync();
                    TempData["Success"] = "Staff created successfully.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error creating staff: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        // CREATE NEW CUSTOMER
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateCustomer(customer customer)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.customers.Add(customer);
                    await db.SaveChangesAsync();
                    TempData["Success"] = "Customer created successfully.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error creating customer: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        // MAINTAIN PAGE
        public async Task<ActionResult> Maintain()
        {
            // Create model with all records
            var model = new MaintainViewModel();

            // Get staff with related data
            model.Staffs = await db.staffs
                .Include(s => s.store)
                .Include(s => s.staff1)
                .ToListAsync();

            // Get customers
            model.Customers = await db.customers.ToListAsync();

            // Get products with brand and category
            model.Products = await db.products
                .Include(p => p.brand)
                .Include(p => p.category)
                .ToListAsync();

            // Send dropdown data to view
            ViewBag.Stores = await db.stores.ToListAsync();
            ViewBag.Brands = await db.brands.ToListAsync();
            ViewBag.Categories = await db.categories.ToListAsync();

            return View(model);
        }

        // UPDATE STAFF
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> UpdateStaff(staff staff)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.Entry(staff).State = EntityState.Modified;
                    await db.SaveChangesAsync();
                    TempData["Success"] = "Staff updated successfully.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error updating staff: " + ex.Message;
            }
            return RedirectToAction("Maintain");
        }

        // DELETE STAFF
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteStaff(int id)
        {
            try
            {
                // Find staff by id
                var staff = await db.staffs.FindAsync(id);
                if (staff != null)
                {
                    db.staffs.Remove(staff);
                    await db.SaveChangesAsync();
                    TempData["Success"] = "Staff deleted successfully.";
                }
                else
                {
                    TempData["Error"] = "Staff member not found.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error deleting staff: " + ex.Message;
            }
            return RedirectToAction("Maintain");
        }

        // UPDATE CUSTOMER
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> UpdateCustomer(customer customer)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.Entry(customer).State = EntityState.Modified;
                    await db.SaveChangesAsync();
                    TempData["Success"] = "Customer updated successfully.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error updating customer: " + ex.Message;
            }
            return RedirectToAction("Maintain");
        }

        // DELETE CUSTOMER
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteCustomer(int id)
        {
            try
            {
                // Find customer by id
                var customer = await db.customers.FindAsync(id);
                if (customer != null)
                {
                    db.customers.Remove(customer);
                    await db.SaveChangesAsync();
                    TempData["Success"] = "Customer deleted successfully.";
                }
                else
                {
                    TempData["Error"] = "Customer not found.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error deleting customer: " + ex.Message;
            }
            return RedirectToAction("Maintain");
        }

        // UPDATE PRODUCT
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> UpdateProduct(product product)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.Entry(product).State = EntityState.Modified;
                    await db.SaveChangesAsync();
                    TempData["Success"] = "Product updated successfully.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error updating product: " + ex.Message;
            }
            return RedirectToAction("Maintain");
        }

        // DELETE PRODUCT
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteProduct(int id)
        {
            try
            {
                // Find product by id
                var product = await db.products.FindAsync(id);
                if (product != null)
                {
                    db.products.Remove(product);
                    await db.SaveChangesAsync();
                    TempData["Success"] = "Product deleted successfully.";
                }
                else
                {
                    TempData["Error"] = "Product not found.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error deleting product: " + ex.Message;
            }
            return RedirectToAction("Maintain");
        }

        // GET STAFF DATA FOR EDITING (AJAX)
        public async Task<JsonResult> GetStaff(int id)
        {
            var staff = await db.staffs.FindAsync(id);
            if (staff != null)
            {
                // Return staff data as JSON
                return Json(new
                {
                    staff_id = staff.staff_id,
                    first_name = staff.first_name,
                    last_name = staff.last_name,
                    email = staff.email,
                    phone = staff.phone,
                    active = staff.active,
                    store_id = staff.store_id,
                    manager_id = staff.manager_id
                }, JsonRequestBehavior.AllowGet);
            }
            return Json(null, JsonRequestBehavior.AllowGet);
        }

        // GET CUSTOMER DATA FOR EDITING (AJAX)
        public async Task<JsonResult> GetCustomer(int id)
        {
            var customer = await db.customers.FindAsync(id);
            if (customer != null)
            {
                // Return customer data as JSON
                return Json(new
                {
                    customer_id = customer.customer_id,
                    first_name = customer.first_name,
                    last_name = customer.last_name,
                    phone = customer.phone,
                    email = customer.email,
                    street = customer.street,
                    city = customer.city,
                    state = customer.state,
                    zip_code = customer.zip_code
                }, JsonRequestBehavior.AllowGet);
            }
            return Json(null, JsonRequestBehavior.AllowGet);
        }

        // GET PRODUCT DATA FOR EDITING (AJAX)
        public async Task<JsonResult> GetProduct(int id)
        {
            var product = await db.products.FindAsync(id);
            if (product != null)
            {
                // Return product data as JSON
                return Json(new
                {
                    product_id = product.product_id,
                    product_name = product.product_name,
                    brand_id = product.brand_id,
                    category_id = product.category_id,
                    model_year = product.model_year,
                    list_price = product.list_price
                }, JsonRequestBehavior.AllowGet);
            }
            return Json(null, JsonRequestBehavior.AllowGet);
        }

        // REPORT PAGE
        public async Task<ActionResult> Report()
        {
            // Generate report data
            var reportData = await GenerateReportData();

            // Get saved files from archive
            ViewBag.Files = GetArchiveFiles();

            return View(reportData);
        }

        // GENERATE REPORT DATA
        private async Task<ReportViewModel> GenerateReportData()
        {
            // Get all sales data with joins
            var salesData = await (from orderItem in db.order_items
                                   join order in db.orders on orderItem.order_id equals order.order_id
                                   join prod in db.products on orderItem.product_id equals prod.product_id
                                   join cust in db.customers on order.customer_id equals cust.customer_id
                                   join stf in db.staffs on order.staff_id equals stf.staff_id
                                   join br in db.brands on prod.brand_id equals br.brand_id
                                   join cat in db.categories on prod.category_id equals cat.category_id
                                   select new SalesReportItem
                                   {
                                       OrderId = order.order_id,
                                       OrderDate = order.order_date,
                                       CustomerName = cust.first_name + " " + cust.last_name,
                                       ProductName = prod.product_name,
                                       BrandName = br.brand_name,
                                       CategoryName = cat.category_name,
                                       Quantity = orderItem.quantity,
                                       UnitPrice = orderItem.list_price,
                                       Discount = orderItem.discount,
                                       TotalPrice = orderItem.quantity * orderItem.list_price * (1 - orderItem.discount),
                                       StaffName = stf.first_name + " " + stf.last_name
                                   }).ToListAsync();

            // Group sales by brand
            var brandSales = salesData
                .GroupBy(x => x.BrandName)
                .Select(g => new BrandSalesData
                {
                    BrandName = g.Key,
                    TotalSales = g.Sum(x => x.TotalPrice)
                })
                .OrderByDescending(x => x.TotalSales)
                .ToList();

            // Group sales by category
            var categorySales = salesData
                .GroupBy(x => x.CategoryName)
                .Select(g => new CategorySalesData
                {
                    CategoryName = g.Key,
                    TotalSales = g.Sum(x => x.TotalPrice)
                })
                .OrderByDescending(x => x.TotalSales)
                .ToList();

            // Get top 10 customers
            var topCustomers = salesData
                .GroupBy(x => x.CustomerName)
                .Select(g => new CustomerPerformance
                {
                    CustomerName = g.Key,
                    TotalOrders = g.Count(),
                    TotalSpent = g.Sum(x => x.TotalPrice)
                })
                .OrderByDescending(x => x.TotalSpent)
                .Take(10)
                .ToList();

            // Get staff performance
            var staffPerf = salesData
                .GroupBy(x => x.StaffName)
                .Select(g => new StaffPerformance
                {
                    StaffName = g.Key,
                    TotalSales = g.Count(),
                    TotalRevenue = g.Sum(x => x.TotalPrice)
                })
                .OrderByDescending(x => x.TotalRevenue)
                .ToList();

            // Return all report data
            return new ReportViewModel
            {
                SalesReport = salesData,
                BrandSales = brandSales,
                CategorySales = categorySales,
                TopCustomers = topCustomers,
                StaffPerformance = staffPerf
            };
        }

        // SAVE REPORT TO FILE
        [HttpPost]
        public async Task<ActionResult> SaveReport(string fileName, string fileType, string description)
        {
            try
            {
                // Get report data
                var reportData = await GenerateReportData();

                // Get archive folder path
                var archivePath = Server.MapPath("~/Archive");

                // Create folder if it doesn't exist
                if (!Directory.Exists(archivePath))
                {
                    Directory.CreateDirectory(archivePath);
                }

                // Create full file path
                string filePath = Path.Combine(archivePath, fileName + fileType);

                // Save as PDF or Excel
                if (fileType == ".pdf")
                {
                    SaveAsPDF(reportData, filePath);
                }
                else if (fileType == ".xlsx")
                {
                    SaveAsExcel(reportData, filePath);
                }

                // Save description if provided
                if (!string.IsNullOrEmpty(description))
                {
                    string descPath = Path.Combine(archivePath, fileName + "_description.txt");
                    System.IO.File.WriteAllText(descPath, description);
                }

                TempData["Success"] = "Report saved successfully.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error saving report: " + ex.Message;
            }

            return RedirectToAction("Report");
        }

        // SAVE REPORT AS PDF
        private void SaveAsPDF(ReportViewModel data, string filePath)
        {
            // Create PDF document
            Document doc = new Document(PageSize.A4.Rotate());
            PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create));
            doc.Open();

            // Add title
            doc.Add(new Paragraph("BikeStores Sales Report"));
            doc.Add(new Paragraph("Generated: " + DateTime.Now.ToString()));
            doc.Add(new Paragraph(" "));

            // Create table
            PdfPTable table = new PdfPTable(6);
            table.AddCell("Customer");
            table.AddCell("Product");
            table.AddCell("Brand");
            table.AddCell("Quantity");
            table.AddCell("Price");
            table.AddCell("Total");

            // Add data rows (first 50)
            foreach (var item in data.SalesReport.Take(50))
            {
                table.AddCell(item.CustomerName ?? "");
                table.AddCell(item.ProductName ?? "");
                table.AddCell(item.BrandName ?? "");
                table.AddCell(item.Quantity.ToString());
                table.AddCell(item.UnitPrice.ToString("C"));
                table.AddCell(item.TotalPrice.ToString("C"));
            }

            doc.Add(table);
            doc.Close();
        }

        // SAVE REPORT AS EXCEL
        private void SaveAsExcel(ReportViewModel data, string filePath)
        {
            // Create Excel workbook
            using (var workbook = new XLWorkbook())
            {
                // Add worksheet
                var worksheet = workbook.Worksheets.Add("Sales Report");

                // Add headers
                worksheet.Cell(1, 1).Value = "Customer";
                worksheet.Cell(1, 2).Value = "Product";
                worksheet.Cell(1, 3).Value = "Brand";
                worksheet.Cell(1, 4).Value = "Category";
                worksheet.Cell(1, 5).Value = "Quantity";
                worksheet.Cell(1, 6).Value = "Unit Price";
                worksheet.Cell(1, 7).Value = "Total Price";
                worksheet.Cell(1, 8).Value = "Order Date";

                // Add data rows
                int row = 2;
                foreach (var item in data.SalesReport)
                {
                    worksheet.Cell(row, 1).Value = item.CustomerName ?? "";
                    worksheet.Cell(row, 2).Value = item.ProductName ?? "";
                    worksheet.Cell(row, 3).Value = item.BrandName ?? "";
                    worksheet.Cell(row, 4).Value = item.CategoryName ?? "";
                    worksheet.Cell(row, 5).Value = item.Quantity;
                    worksheet.Cell(row, 6).Value = item.UnitPrice;
                    worksheet.Cell(row, 7).Value = item.TotalPrice;
                    worksheet.Cell(row, 8).Value = item.OrderDate;
                    row++;
                }

                // Save workbook
                workbook.SaveAs(filePath);
            }
        }

        // DOWNLOAD FILE FROM ARCHIVE
        public ActionResult DownloadFile(string fileName)
        {
            var filePath = Server.MapPath("~/Archive/" + fileName);

            // Check if file exists
            if (System.IO.File.Exists(filePath))
            {
                byte[] fileBytes = System.IO.File.ReadAllBytes(filePath);
                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
            }

            return HttpNotFound();
        }

        // DELETE FILE FROM ARCHIVE
        [HttpPost]
        public ActionResult DeleteFile(string fileName)
        {
            try
            {
                var filePath = Server.MapPath("~/Archive/" + fileName);

                // Delete file if it exists
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);

                    // Also delete description file if it exists
                    var descPath = Path.ChangeExtension(filePath, null) + "_description.txt";
                    if (System.IO.File.Exists(descPath))
                    {
                        System.IO.File.Delete(descPath);
                    }
                    TempData["Success"] = "File deleted successfully.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error deleting file: " + ex.Message;
            }

            return RedirectToAction("Report");
        }

        // GET LIST OF ARCHIVED FILES
        private List<FileInfo> GetArchiveFiles()
        {
            var archivePath = Server.MapPath("~/Archive");

            // Check if archive folder exists
            if (Directory.Exists(archivePath))
            {
                var directory = new DirectoryInfo(archivePath);
                return directory.GetFiles()
                    .Where(f => f.Extension == ".pdf" || f.Extension == ".xlsx")
                    .OrderByDescending(f => f.CreationTime)
                    .ToList();
            }

            return new List<FileInfo>();
        }

        // GET FILE DESCRIPTION
        public string GetFileDescription(string fileName)
        {
            var descPath = Server.MapPath("~/Archive/" + Path.GetFileNameWithoutExtension(fileName) + "_description.txt");

            if (System.IO.File.Exists(descPath))
            {
                return System.IO.File.ReadAllText(descPath);
            }

            return string.Empty;
        }

        // CLEANUP
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    // VIEW MODELS
    public class HomeViewModel
    {
        public List<staff> Staffs { get; set; }
        public List<customer> Customers { get; set; }
        public List<product> Products { get; set; }
    }

    public class MaintainViewModel
    {
        public List<staff> Staffs { get; set; }
        public List<customer> Customers { get; set; }
        public List<product> Products { get; set; }
    }

    public class ReportViewModel
    {
        public List<SalesReportItem> SalesReport { get; set; }
        public List<BrandSalesData> BrandSales { get; set; }
        public List<CategorySalesData> CategorySales { get; set; }
        public List<CustomerPerformance> TopCustomers { get; set; }
        public List<StaffPerformance> StaffPerformance { get; set; }
    }

    public class SalesReportItem
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string CustomerName { get; set; }
        public string ProductName { get; set; }
        public string BrandName { get; set; }
        public string CategoryName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Discount { get; set; }
        public decimal TotalPrice { get; set; }
        public string StaffName { get; set; }
    }

    public class BrandSalesData
    {
        public string BrandName { get; set; }
        public decimal TotalSales { get; set; }
    }

    public class CategorySalesData
    {
        public string CategoryName { get; set; }
        public decimal TotalSales { get; set; }
    }

    public class CustomerPerformance
    {
        public string CustomerName { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalSpent { get; set; }
    }

    public class StaffPerformance
    {
        public string StaffName { get; set; }
        public int TotalSales { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}