using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TB3.AjaxMvc.Database.DotNetTrainingBatch0DbContextModels;

namespace TB3.AjaxMvc.Controllers
{
    public class BlogController : Controller
    {
        private readonly DotNetTrainingBatch0DbContext _db;

        public BlogController(DotNetTrainingBatch0DbContext db)
        {
            _db = db;
        }

        // Returns the main page view
        // Page ကိုပြသပေးမယ့် Action ပါ။
        public IActionResult Index()
        {
            //dynamic obj = new { };
            //obj.New();

            //ViewBag.ErHee = new { };
            //ViewData[""] = new { };
            return View();
        }

        // Returns blog data as JSON for AJAX call
        // AJAX ကနေ Data တောင်းရင် JSON နဲ့ ပြန်ပေးမယ့် Action ပါ။
        [HttpGet]
        public async Task<IActionResult> List()
        {
            var blogs = await _db.TblBlogs
                                 .AsNoTracking()
                                 .OrderByDescending(x => x.BlogId)
                                 .ToListAsync();
            return Json(blogs);
        }

        // Returns the create page view
        public IActionResult Create()
        {
            return View();
        }

        // Saves new blog data received from AJAX
        // AJAX ကနေ ပို့လိုက်တဲ့ Data ကို Database မှာ သိမ်းပါမယ်။
        [HttpPost]
        public async Task<IActionResult> Save(TblBlog blog)
        {
            await _db.TblBlogs.AddAsync(blog);
            var result = await _db.SaveChangesAsync();

            var response = new
            {
                IsSuccess = result > 0,
                Message = result > 0 ? "Saving Successful." : "Saving Failed."
            };
            return Json(response);
        }

        // Returns a single blog's data as JSON for populating the edit form
        // ပြင်မယ့် Blog ရဲ့ Data ကို JSON အနေနဲ့ ပြန်ပေးပါမယ်။
        [HttpGet]
        public async Task<IActionResult> EditBlog(int id)
        {
            var blog = await _db.TblBlogs.AsNoTracking().FirstOrDefaultAsync(x => x.BlogId == id);
            if (blog is null)
            {
                return Json(new { IsSuccess = false, Message = "Blog not found." });
            }
            return Json(blog);
        }

        // Returns the edit page view
        public async Task<IActionResult> EditAsync(int id)
        {
            var blog = await _db.TblBlogs.AsNoTracking().FirstOrDefaultAsync(x => x.BlogId == id);
            if (blog is null)
            {
                HttpContext.Session.SetString("ErrorMessage", "Blog not found.");
                TempData["ErrorMessage"] = "Blog not found.";
                //ViewBag.ErrorMessage = "Blog not found.";
                return Redirect("/Blog");
            }
            ViewBag.BlogId = id;
            return View();
        }

        // Updates blog data received from AJAX
        // AJAX ကနေ ပို့လိုက်တဲ့ ပြင်ဆင်ပြီးသား Data ကို သိမ်းပါမယ်။
        [HttpPost]
        public async Task<IActionResult> Update(int id, TblBlog blog)
        {
            var item = await _db.TblBlogs.FirstOrDefaultAsync(x => x.BlogId == id);
            if (item is null)
            {
                return Json(new { IsSuccess = false, Message = "Blog not found." });
            }

            item.BlogTitle = blog.BlogTitle;
            item.BlogAuthor = blog.BlogAuthor;
            item.BlogContent = blog.BlogContent;

            var result = await _db.SaveChangesAsync();
            var response = new
            {
                IsSuccess = result > 0,
                Message = result > 0 ? "Updating Successful." : "Updating Failed."
            };
            return Json(response);
        }

        // Deletes a blog based on ID from AJAX call
        // AJAX ကနေ ဖျက်ခိုင်းလိုက်တဲ့ Data ကို Database ကနေ ဖယ်ရှားပါမယ်။
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _db.TblBlogs.FirstOrDefaultAsync(x => x.BlogId == id);
            if (item is null)
            {
                return Json(new { IsSuccess = false, Message = "Blog not found." });
            }

            _db.TblBlogs.Remove(item);
            var result = await _db.SaveChangesAsync();

            var response = new
            {
                IsSuccess = result > 0,
                Message = result > 0 ? "Deleting Successful." : "Deleting Failed."
            };
            return Json(response);
        }
    }
}
