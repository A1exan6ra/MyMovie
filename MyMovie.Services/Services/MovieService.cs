using MyMovie.Common.Interfaces;

namespace MyMovie.Services.Services
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _movieRepository;
        private readonly IGenreRepository _genreRepository;

        public MovieService(IMovieRepository movieRepository, IGenreRepository genreRepository)
        {
            _movieRepository = movieRepository;
            _genreRepository = genreRepository;
        }

        public async Task<MovieDto?> GetMovieByIdAsync(int id)
        {
            var movie = await _movieRepository.GetMovieWithDetailsAsync(id);
            if (movie == null) return null;

            return MapToDto(movie);
        }

        public async Task<MovieDto?> GetMovieByTmdbIdAsync(int tmdbId)
        {
            var movie = await _movieRepository.GetByTmdbIdAsync(tmdbId);
            if (movie == null) return null;

            return MapToDto(movie);
        }

        public async Task<List<MovieDto>> SearchMoviesAsync(string query, int page = 1, ContentType? type = null)
        {
            var movies = await _movieRepository.SearchByTitleAsync(query, 20);
            return movies.Select(MapToDto).ToList();
        }

        public async Task<List<MovieDto>> GetPopularMoviesAsync(int page = 1, ContentType? type = null)
        {
            var movies = await _movieRepository.GetPopularMoviesAsync(20);
            return movies.Select(MapToDto).ToList();
        }

        public async Task<List<MovieDto>> GetTopRatedMoviesAsync(int page = 1, ContentType? type = null)
        {
            // Используем тот же метод, сортировка по рейтингу уже есть в репозитории
            var movies = await _movieRepository.GetPopularMoviesAsync(20);
            return movies.Select(MapToDto).ToList();
        }

        public async Task<List<MovieDto>> GetUpcomingMoviesAsync(int page = 1)
        {
            // Заглушка, позже реализуем через API
            return new List<MovieDto>();
        }

        public async Task<List<MovieDto>> GetMoviesByGenreAsync(int genreId, int page = 1)
        {
            var movies = await _movieRepository.GetMoviesByGenreAsync(genreId, 20);
            return movies.Select(MapToDto).ToList();
        }

        public async Task<List<MovieDto>> GetRecommendationsForUserAsync(int userId, int count = 10)
        {
            // Заглушка, позже реализуем рекомендации
            return new List<MovieDto>();
        }

        public async Task<MovieDto> SaveMovieFromApiAsync(int tmdbId, ContentType type)
        {
            // Заглушка, позже реализуем через API
            return new MovieDto();
        }

        public async Task<bool> IsMovieInUserPlaylistAsync(int userId, int movieId, string playlistName)
        {
            // Заглушка
            return false;
        }

        public async Task<List<MovieDto>> GetSimilarMoviesAsync(int movieId, int count = 6)
        {
            // Заглушка
            return new List<MovieDto>();
        }

        private MovieDto MapToDto(Movie movie)
        {
            return new MovieDto
            {
                Id = movie.Id,
                TmdbId = movie.TmdbId,
                Title = movie.Title,
                OriginalTitle = movie.OriginalTitle,
                Description = movie.Description,
                ReleaseYear = movie.ReleaseYear,
                Director = movie.Director,
                Actors = movie.Actors?.Split(',').Select(a => a.Trim()).ToList(),
                Duration = movie.Duration,
                TmdbRating = movie.TmdbRating,
                PosterUrl = movie.PosterUrl,
                BackdropUrl = movie.BackdropUrl,
                TrailerUrl = movie.TrailerUrl,
                ContentType = movie.ContentType,
                AgeRating = movie.AgeRating,
                Genres = movie.MovieGenres?.Select(mg => mg.Genre?.Name).ToList() ?? new()
            };
        }
    }
}