using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web;
using System.Web.Mvc;
using Newtonsoft.Json;
using PhoneShop.Data;
using PhoneShop.Filters;
using PhoneShop.Models;
using OfficeOpenXml;

namespace PhoneShop.Controllers
{
    [SessionAuthorize(Roles = "Admin")]
    public class ProductController : Controller
    {
        // 1. DANH SÁCH phân trang + tìm kiếm + lọc
        public ActionResult Index(int page = 1, int pageSize = 10,
                                  string search = null, int? type = null)
        {
            var data  = DatabaseHelper.GetProductsPaged(page, pageSize, search, type);
            var types = DatabaseHelper.GetAllProductTypes();
            ViewBag.ProductTypes = new SelectList(types, "ProductTypeID", "TypeName", type);
            ViewBag.CurrentType  = type;
            return View(data);
        }

        // 2. THÊM MỚI
        public ActionResult Create()
        {
            ViewBag.ProductTypes = new SelectList(
                DatabaseHelper.GetAllProductTypes(), "ProductTypeID", "TypeName");
            return View(new Product { CreateDate = DateTime.Now, UpdateDate = DateTime.Now });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Product p, HttpPostedFileBase imageFile)
        {
            if (imageFile != null && imageFile.ContentLength > 0)
                p.PathImage = SaveImage(imageFile);

            if (ModelState.IsValid)
            {
                DatabaseHelper.InsertProduct(p);
                TempData["Success"] = "Thêm sản phẩm thành công!";
                return RedirectToAction("Index");
            }
            ViewBag.ProductTypes = new SelectList(
                DatabaseHelper.GetAllProductTypes(), "ProductTypeID", "TypeName", p.ProductType);
            return View(p);
        }

        // 3. CẬP NHẬT
        public ActionResult Edit(int id)
        {
            var product = DatabaseHelper.GetProductByID(id);
            if (product == null) return HttpNotFound();
            ViewBag.ProductTypes = new SelectList(
                DatabaseHelper.GetAllProductTypes(), "ProductTypeID", "TypeName", product.ProductType);
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Product p, HttpPostedFileBase imageFile)
        {
            if (imageFile != null && imageFile.ContentLength > 0)
                p.PathImage = SaveImage(imageFile);
            else
            {
                var existing = DatabaseHelper.GetProductByID(p.ProductID);
                if (existing != null) p.PathImage = existing.PathImage;
            }

            if (ModelState.IsValid)
            {
                DatabaseHelper.UpdateProduct(p);
                TempData["Success"] = "Cập nhật thành công!";
                return RedirectToAction("Index");
            }
            ViewBag.ProductTypes = new SelectList(
                DatabaseHelper.GetAllProductTypes(), "ProductTypeID", "TypeName", p.ProductType);
            return View(p);
        }

        // 4. XEM CHI TIẾT
        public ActionResult Details(int id)
        {
            var product = DatabaseHelper.GetProductByID(id);
            if (product == null) return HttpNotFound();
            return View(product);
        }

        // 5. XÓA 1 BẢN GHI
        [HttpPost]
        public JsonResult Delete(int id)
        {
            try
            {
                DatabaseHelper.DeleteProduct(id);
                return Json(new { success = true, message = "Xóa thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // 5b. XÓA NHIỀU
        [HttpPost]
        public JsonResult DeleteMultiple(List<int> ids)
        {
            try
            {
                if (ids == null || ids.Count == 0)
                    return Json(new { success = false, message = "Chưa chọn bản ghi nào!" });
                DatabaseHelper.DeleteMultipleProducts(ids);
                return Json(new { success = true, message = $"Đã xóa {ids.Count} sản phẩm!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // 7. SAO CHÉP 1
        [HttpPost]
        public JsonResult Copy(int id)
        {
            try
            {
                var newId = DatabaseHelper.CopyProduct(id);
                return Json(new { success = true, message = "Sao chép thành công!", newId });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // 8. SAO CHÉP NHIỀU
        [HttpPost]
        public JsonResult CopyMultiple(List<int> ids)
        {
            try
            {
                if (ids == null || ids.Count == 0)
                    return Json(new { success = false, message = "Chưa chọn bản ghi nào!" });
                foreach (var id in ids)
                    DatabaseHelper.CopyProduct(id);
                return Json(new { success = true, message = $"Đã sao chép {ids.Count} sản phẩm!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // 9. XUẤT EXCEL
        public ActionResult ExportExcel(string search = null, int? type = null)
        {
            var data = DatabaseHelper.GetProductsPaged(1, 10000, search, type);
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (var package = new ExcelPackage())
            {
                var ws = package.Workbook.Worksheets.Add("SanPham");
                string[] headers = { "STT", "Mã SP", "Tên sản phẩm", "Loại SP",
                                     "Số lượng", "Đơn vị", "Giá bán", "Mô tả", "Ngày tạo" };
                for (int i = 0; i < headers.Length; i++)
                {
                    ws.Cells[1, i + 1].Value = headers[i];
                    ws.Cells[1, i + 1].Style.Font.Bold = true;
                }
                int row = 2;
                foreach (var p in data.Items)
                {
                    ws.Cells[row, 1].Value = row - 1;
                    ws.Cells[row, 2].Value = p.ProductID;
                    ws.Cells[row, 3].Value = p.ProductName;
                    ws.Cells[row, 4].Value = p.TypeName;
                    ws.Cells[row, 5].Value = p.Quantity;
                    ws.Cells[row, 6].Value = p.Unit;
                    ws.Cells[row, 7].Value = (double)p.Price;
                    ws.Cells[row, 8].Value = p.Description;
                    ws.Cells[row, 9].Value = p.CreateDate.ToString("dd/MM/yyyy");
                    row++;
                }
                ws.Cells[ws.Dimension.Address].AutoFitColumns();
                var bytes = package.GetAsByteArray();
                return File(bytes,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    "DanhSachSanPham.xlsx");
            }
        }

        // 9b. XUẤT JSON
        public ActionResult ExportJson(string search = null, int? type = null)
        {
            var data = DatabaseHelper.GetProductsPaged(1, 10000, search, type);
            var json = JsonConvert.SerializeObject(data.Items, Formatting.Indented);
            return File(Encoding.UTF8.GetBytes(json), "application/json", "SanPham.json");
        }

        // 9c. IMPORT EXCEL
        [HttpPost]
        public JsonResult ImportExcel(HttpPostedFileBase file)
        {
            if (file == null || file.ContentLength == 0)
                return Json(new { success = false, message = "Vui lòng chọn file Excel!" });
            try
            {
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                int count = 0;
                using (var package = new ExcelPackage(file.InputStream))
                {
                    var ws   = package.Workbook.Worksheets[0];
                    int rows = ws.Dimension?.Rows ?? 0;
                    for (int r = 2; r <= rows; r++)
                    {
                        var name = ws.Cells[r, 3].Text?.Trim();
                        if (string.IsNullOrEmpty(name)) continue;
                        var p = new Product
                        {
                            ProductName = name,
                            Quantity    = int.TryParse(ws.Cells[r, 5].Text, out int qty) ? qty : 0,
                            Unit        = ws.Cells[r, 6].Text,
                            Price       = decimal.TryParse(ws.Cells[r, 7].Text, out decimal price) ? price : 0,
                            Description = ws.Cells[r, 8].Text,
                            CreateDate  = DateTime.Now,
                            UpdateDate  = DateTime.Now
                        };
                        DatabaseHelper.InsertProduct(p);
                        count++;
                    }
                }
                return Json(new { success = true, message = $"Import thành công {count} sản phẩm!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        private string SaveImage(HttpPostedFileBase file)
        {
            var ext      = Path.GetExtension(file.FileName);
            var fileName = Guid.NewGuid().ToString("N") + ext;
            var dir      = Server.MapPath("~/wwwroot/images/products");
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            file.SaveAs(Path.Combine(dir, fileName));
            return "/wwwroot/images/products/" + fileName;
        }
    }
}
