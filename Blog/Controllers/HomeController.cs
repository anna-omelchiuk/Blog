using Blog.Interfaces;
using Blog.Models;
using Blog.Models.Pages;
using Blog.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;

namespace Blog.Controllers
{
    public class HomeController : Controller
    {
        private readonly ICategory _categories;
        private readonly IPublication _publications;
        private readonly ISubscriber _subscribers;
        private readonly IWebHostEnvironment _appEnvironment;

        public HomeController(ICategory categories, IPublication publications, IWebHostEnvironment appEnvironment, ISubscriber subscribers)
        {
            _categories = categories;
            _publications = publications;
            _appEnvironment = appEnvironment;
            _subscribers = subscribers;
        }

        public async Task<IActionResult> Index(QueryOptions? options, string? categoryId)
        {
            options ??= new QueryOptions();

            var allCategories = await _categories.GetAllCategoriesAsync();
            var allPublications = categoryId is not null
                ? await _publications.GetAllPublicationsByCategoryWithCategories(options, categoryId)
                : _publications.GetAllPublicationsWithCategories(options);

            return View(new IndexViewModel
            {
                Categories = allCategories.ToList(),
                Publications = allPublications
            });
        }

        [Route("publication")]
        public async Task<IActionResult> GetPublication(string? id, string? returnUrl)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var currentPublication = await _publications.GetPublicationWithCategoriesAsync(id);
            if (currentPublication != null)
            {
                await _publications.UpdateViewsAsync(currentPublication.Id.ToString());
                currentPublication.TotalViews++;

                if (!Url.IsLocalUrl(returnUrl))
                {
                    returnUrl = null;
                }

                return View(new GetPublicationViewModel
                {
                    Publication = currentPublication,
                    ReturnUrl = returnUrl
                });
            }
            return NotFound();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Subscribe(string email)
        {
            if (string.IsNullOrWhiteSpace(email) || !new EmailAddressAttribute().IsValid(email))
            {
                return Content("Вкажіть коректну емейл адресу.");
            }

            email = email.Trim().ToLower();

            if (!await _subscribers.IsSubscribe(email))
            {
                await _subscribers.Subscribe(new Subscriber
                {
                    Email = email
                });
                return Content("Підписка успішно оформлена!");
            }
            else
            {
                return Content("Ви вже оформили передплату!");
            }
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}