using System;
using System.IO;
using System.Net;
using System.Text;
using System.Web.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PhoneShop.Data;

namespace PhoneShop.Controllers
{
    public class AIController : Controller
    {
        // Trang chatbot
        public ActionResult Chatbot()
        {
            return View();
        }

        // Trang tim kiem thong minh
        public ActionResult SmartSearch()
        {
            return View();
        }

        // API: Chatbot tu van dien thoai
        [HttpPost]
        public JsonResult Chat(string message, string history)
        {
            try
            {
                // Lay danh sach san pham tu DB de AI biet
                var products = DatabaseHelper.GetProductsPaged(1, 100, null, null);
                var productList = new StringBuilder();
                foreach (var p in products.Items)
                {
                    productList.AppendLine($"- {p.ProductName}: gia {p.Price:N0}d, con {p.Quantity} chiec. Mo ta: {p.Description}");
                }

                string systemPrompt = $@"Ban la tro ly tu van dien thoai cua PhoneShop. 
Nhiem vu cua ban la giup khach hang chon mua dien thoai phu hop.
Hay tra loi bang tieng Viet, than thien va huu ich.
Danh sach san pham hien co:
{productList}
Neu khach hoi ve san pham khong co trong danh sach, hay noi khong co trong kho va goi y san pham tuong tu.
Tra loi ngan gon, ro rang, toi da 3-4 cau.";

                // Goi Claude API
                var requestBody = new
                {
                    model = "claude-sonnet-4-20250514",
                    max_tokens = 500,
                    system = systemPrompt,
                    messages = new[]
                    {
                        new { role = "user", content = message }
                    }
                };

                var json = JsonConvert.SerializeObject(requestBody);
                var request = (HttpWebRequest)WebRequest.Create("https://api.anthropic.com/v1/messages");
                request.Method = "POST";
                request.ContentType = "application/json";
                request.Headers.Add("x-api-key", GetApiKey());
                request.Headers.Add("anthropic-version", "2023-06-01");

                using (var sw = new StreamWriter(request.GetRequestStream()))
                    sw.Write(json);

                using (var response = (HttpWebResponse)request.GetResponse())
                using (var sr = new StreamReader(response.GetResponseStream()))
                {
                    var responseText = sr.ReadToEnd();
                    var obj = JObject.Parse(responseText);
                    var reply = obj["content"][0]["text"].ToString();
                    return Json(new { success = true, reply = reply });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, reply = "Xin loi, toi dang gap su co. Vui long thu lai sau. " + ex.Message });
            }
        }

        // API: Tim kiem thong minh bang AI
        [HttpPost]
        public JsonResult SmartSearchApi(string query)
        {
            try
            {
                var products = DatabaseHelper.GetProductsPaged(1, 100, null, null);
                var productList = new StringBuilder();
                foreach (var p in products.Items)
                    productList.AppendLine($"ID:{p.ProductID}|Ten:{p.ProductName}|Gia:{p.Price:N0}|Loai:{p.TypeName}|Mo ta:{p.Description}");

                string prompt = $@"Nguoi dung tim kiem: ""{query}""
Danh sach san pham:
{productList}
Hay tra ve danh sach ID cac san pham phu hop nhat (toi da 6 san pham), cach nhau dau phay.
Chi tra ve so ID, khong co gi them. Vi du: 1,3,5";

                var requestBody = new
                {
                    model = "claude-sonnet-4-20250514",
                    max_tokens = 100,
                    messages = new[] { new { role = "user", content = prompt } }
                };

                var json = JsonConvert.SerializeObject(requestBody);
                var request = (HttpWebRequest)WebRequest.Create("https://api.anthropic.com/v1/messages");
                request.Method = "POST";
                request.ContentType = "application/json";
                request.Headers.Add("x-api-key", GetApiKey());
                request.Headers.Add("anthropic-version", "2023-06-01");

                using (var sw = new StreamWriter(request.GetRequestStream()))
                    sw.Write(json);

                using (var response = (HttpWebResponse)request.GetResponse())
                using (var sr = new StreamReader(response.GetResponseStream()))
                {
                    var responseText = sr.ReadToEnd();
                    var obj = JObject.Parse(responseText);
                    var idsText = obj["content"][0]["text"].ToString().Trim();

                    // Parse IDs
                    var ids = new System.Collections.Generic.List<int>();
                    foreach (var id in idsText.Split(','))
                        if (int.TryParse(id.Trim(), out int pid))
                            ids.Add(pid);

                    // Lay san pham theo ID
                    var result = new System.Collections.Generic.List<object>();
                    foreach (var p in products.Items)
                        if (ids.Contains(p.ProductID))
                            result.Add(new {
                                p.ProductID, p.ProductName, p.PathImage,
                                Price = p.Price.ToString("N0"),
                                p.TypeName, p.Quantity, p.Unit
                            });

                    return Json(new { success = true, products = result });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        private string GetApiKey()
        {
            // Doc API key tu Web.config
            return System.Web.Configuration.WebConfigurationManager.AppSettings["ClaudeApiKey"] ?? "";
        }
    }
}
