using Microsoft.AspNetCore.Mvc;
using MVCWebAppProject.Models;
using Newtonsoft.Json;
using System.Net.Http;
namespace MVCWebAppProject.Controllers
{
    public class StudentController : Controller
    {
        private string url = "https://localhost:7177/api/Student";
        private HttpClient httpClient = new HttpClient();

        [HttpGet]
        public IActionResult Index()
        {
            List<Student> students = new List<Student>();
            HttpResponseMessage response = httpClient.GetAsync(url).Result;
            if (response.IsSuccessStatusCode)
            {
                string result = response.Content.ReadAsStringAsync().Result;
                var data = JsonConvert.DeserializeObject<List<Student>>(result);
                if (data != null)
                {
                    students = data;
                }
            }

            return View(students);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Student student)
        {
            HttpResponseMessage response = httpClient.PostAsJsonAsync(url, student).Result;
            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Student created successfully.";
                return RedirectToAction("Index");
            }
            return View();
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            Student student = null;
            HttpResponseMessage response = httpClient.GetAsync(url + "/" + id).Result;
            if (response.IsSuccessStatusCode)
            {
                string result = response.Content.ReadAsStringAsync().Result;
                var data = JsonConvert.DeserializeObject<Student>(result);
                if (data != null)
                {
                    student = data;
                }
            }
            return View(student);
        }

        [HttpPost]
        public IActionResult Edit(Student student)
        {
            HttpResponseMessage response = httpClient.PutAsJsonAsync(url + "/" + student.id, student).Result;
            if (response.IsSuccessStatusCode)
            {
                TempData["UpdateMessage"] = "Student updated successfully.";
                return RedirectToAction("Index");
            }
            return View();
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            Student student = null;
            HttpResponseMessage response = httpClient.GetAsync(url + "/" + id).Result;
            if (response.IsSuccessStatusCode)
            {
                string result = response.Content.ReadAsStringAsync().Result;
                var data = JsonConvert.DeserializeObject<Student>(result);
                if (data != null)
                {
                    student = data;
                }
            }
            return View(student);
        }

        [HttpGet]
        public IActionResult Delete()
        {
            return View();
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            HttpResponseMessage response = httpClient.DeleteAsync(url + "/" + id).Result;
            if (response.IsSuccessStatusCode)
            {
                TempData["DeleteMessage"] = "Student deleted successfully.";
                return RedirectToAction("Index");
            }
            return View();
        }


     

    }
}
