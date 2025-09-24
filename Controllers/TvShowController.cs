using Microsoft.AspNetCore.Mvc;
using TvShowTracker.Api.Models;
using TvShowTracker.Api.Services;
using TvShowTracker.Api.Services.Interfaces;

namespace TvShowTracker.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TvShowsController : ControllerBase
    {
        private readonly ITvShowService _tvShowService;


        public TvShowsController(ITvShowService tvShowService)
        {
            _tvShowService = tvShowService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TvShow>>> GetTvShows(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string sortBy = "Name",
            [FromQuery] string sortOrder = "asc")

        {
            if (page <= 0 || pageSize <= 0)
                return BadRequest("Page and pageSize must be greater than 0.");

            var shows = await _tvShowService.GetAllAsync(page, pageSize, sortBy, sortOrder);
            return Ok(shows);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TvShow>> GetTvShow(int id)
        {
            var tvShow = await _tvShowService.GetByIdAsync(id);
            if (tvShow == null)
                return NotFound();

            return Ok(tvShow);
        }

        [HttpGet("details/{id}")]
        public async Task<ActionResult<TvShowDetails>> GetTvShowDetails(int id)
        {
            var tvShowDetails = await _tvShowService.FetchTvShowsDetailsAsync(id);
            if (tvShowDetails == null)
                return NotFound();

            return Ok(tvShowDetails);
        }

        #region Genre
        [HttpGet("genre/{genreName}")]
        public async Task<ActionResult<IEnumerable<TvShow>>> GetByGenre(
           string genreName,
           [FromQuery] int page = 1,
           [FromQuery] int pageSize = 20)
        {
           var shows = await _tvShowService.GetByGenreAsync(genreName, page, pageSize);
           return Ok(shows);
        }
        #endregion
    }
}
