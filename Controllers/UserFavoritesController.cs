using Microsoft.AspNetCore.Mvc;
using TvShowTracker.Api.Services.Interfaces;

namespace TvShowTracker.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserFavoritesController : ControllerBase
    {
        private readonly IUserFavoriteService _favoriteService;

        public UserFavoritesController(IUserFavoriteService favoriteService)
        {
            _favoriteService = favoriteService;
        }

        [HttpPost("{tvShowId}")]
        public async Task<IActionResult> AddFavorite(int tvShowId)
        {
            string userId = "test-user";

            if (await _favoriteService.AddFavoriteAsync(userId, tvShowId))
            {
                return Ok("Favorite added.");
            }
            else
            {
                return Ok("Favorite already exists.");
            }
        }

        [HttpDelete("{tvShowId}")]
        public async Task<IActionResult> RemoveFavorite(int tvShowId)
        {
            string userId = "test-user"; 
            await _favoriteService.RemoveFavoriteAsync(userId, tvShowId);
            return Ok("Favorite removed");
        }

        [HttpGet]
        public async Task<IActionResult> GetFavorites()
        {
            string userId = "test-user"; 
            var favorites = await _favoriteService.GetFavoritesAsync(userId);
            return Ok(favorites);
        }
    }
}