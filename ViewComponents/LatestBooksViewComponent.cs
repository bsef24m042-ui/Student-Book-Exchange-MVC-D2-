using Deliverable_2_StudentBookExchangeMVC.Models;
using Deliverable_2_StudentBookExchangeMVC.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace Deliverable_2_StudentBookExchangeMVC.ViewComponents
{
    public class LatestBooksViewComponent : ViewComponent
    {
        private readonly IRepository<Book> _books;
        private readonly IMemoryCache _cache;

        public LatestBooksViewComponent(IRepository<Book> books, IMemoryCache cache)
        {
            _books = books;
            _cache = cache;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            const string cacheKey = "home-latest-books";
            if (!_cache.TryGetValue(cacheKey, out List<Book>? latestBooks) || latestBooks == null)
            {
                latestBooks = (await _books.GetAllAsync())
                    .OrderByDescending(book => book.Id)
                    .Take(4)
                    .ToList();

                _cache.Set(cacheKey, latestBooks, new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(2)
                });
            }

            return View(latestBooks);
        }
    }
}
