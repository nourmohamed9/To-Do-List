using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Threading.Tasks;
using To_Do_List.Data;
using To_Do_List.Models;

namespace To_Do_List.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        ApplicationDbContext _context = new();

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create( string Name)
        {

            Response.Cookies.Append("UserName", Name, new CookieOptions
            {
                Expires = DateTimeOffset.Now.AddDays(1) // 
            });
            return RedirectToAction(nameof(Item));
        }
        public IActionResult Item()
        {
            string? userName = Request.Cookies["UserName"];//

            // 
            ViewBag.UserName = userName;//
            var tasks = _context.tasks.ToList();//
            TempData["sucessAdd"] = "addTask";
            return View(tasks);
        }
        [HttpGet]
        public IActionResult AddTask()
        {
            return View(new TaskItem());
        }
        [HttpPost]
        public IActionResult AddTask(TaskItem taskItem, IFormFile file)
        {
           
            if (file is not null && file.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString();
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images", fileName);

                using (var steam = System.IO.File.Create(filePath))
                {
                    file.CopyTo(steam);
                }
                taskItem.Img = fileName;

            }
            _context.tasks.Add(taskItem);
            _context.SaveChanges();
            TempData["sucessAdd"] = "addTask";
            return RedirectToAction(nameof(Item));
        }
        [HttpGet]
        public IActionResult EditTask(int Id)
        {
          var task=  _context.tasks.FirstOrDefault(e => e.Id == Id);
            return View(task);
        }
        [HttpPost]
        public IActionResult EditTask( TaskItem taskItem,IFormFile ?file)
        {
            var item = _context.tasks.FirstOrDefault(e => e.Id == taskItem.Id);
            item.Title = taskItem.Title;
            item.Description = taskItem.Description;
            item.CreatedDate = taskItem.CreatedDate;
            item.IsCompleted = taskItem.IsCompleted;
            if (file is not null && file.Length > 0){
                var fileName = Guid.NewGuid().ToString();
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images", fileName);

                using (var steam = System.IO.File.Create(filePath))
                {
                    file.CopyTo(steam);
                }
                var oldfile = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images", item.Img);
                if (System.IO.File.Exists(oldfile))
                {
                    System.IO.File.Delete(oldfile);
                }
                taskItem.Img = fileName;
            }
            else
            {
                taskItem.Img = item.Img;
            }
               // _context.tasks.Update(taskItem);
            _context.SaveChanges();
            TempData["edit"] = "editSuccessfully";
            return RedirectToAction(nameof(Item));
        }
        public IActionResult DeleteTask(int Id)
        {
            var task = _context.tasks.FirstOrDefault(e => e.Id == Id);
            if (task == null)
            {
                return NotFound();
            }
            var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images", task.Img);

            if (System.IO.File.Exists(oldFilePath))
                System.IO.File.Delete(oldFilePath);

            _context.tasks.Remove(task);
            _context.SaveChanges();

            return RedirectToAction(nameof(Item));//
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
