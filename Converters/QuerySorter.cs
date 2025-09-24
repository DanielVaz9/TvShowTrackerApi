using System.Linq;
using TvShowTracker.Api.Models;

namespace TvShowTracker.Api.Helpers
{
    public static class QuerySorter
    {
        public static IQueryable<TvShow> ApplySorting(
            IQueryable<TvShow> query, string sortBy, string sortOrder)
        {
            if (string.IsNullOrEmpty(sortBy))
                sortBy = "Name";
            if (string.IsNullOrEmpty(sortOrder))
                sortOrder = "asc";

            return (sortBy.ToLower(), sortOrder.ToLower()) switch
            {
                ("name", "asc") => query.OrderBy(s => s.Name),
                ("name", "desc") => query.OrderByDescending(s => s.Name),
                ("startdate", "asc") => query.OrderBy(s => s.StartDate),
                ("startdate", "desc") => query.OrderByDescending(s => s.StartDate),
                ("enddate", "asc") => query.OrderBy(s => s.EndDate),
                ("enddate", "desc") => query.OrderByDescending(s => s.EndDate),
                ("country", "asc") => query.OrderBy(s => s.Country),
                ("country", "desc") => query.OrderByDescending(s => s.Country),
                ("network", "asc") => query.OrderBy(s => s.Network),
                ("network", "desc") => query.OrderByDescending(s => s.Network),
                _ => query.OrderBy(s => s.Name),
            };
        }
    }
}