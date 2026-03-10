using Microsoft.EntityFrameworkCore;
using MyMovie.Common.Models;
using MyMovie.DataAccess.Database;

namespace MyMovie.DataAccess.Seeds
{
    public static class DatabaseSeeder
    {
        public static async Task SeedAsync(MyMovieDbContext context)
        {
            Console.WriteLine("🌱 Начинаем заполнение базы данных...");

            await using var transaction = await context.Database.BeginTransactionAsync();

            try
            {
                await SeedGenresAsync(context);
                await SeedUsersAsync(context);
                await SeedPlaylistsAsync(context);
                await SeedMoviesAsync(context);
                await SeedPlaylistItemsAsync(context);
                await SeedWatchHistoryAsync(context);
                await SeedContinueWatchingAsync(context);

                await transaction.CommitAsync();
                Console.WriteLine("✅ База данных успешно заполнена!");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Console.WriteLine($"❌ Ошибка при заполнении: {ex.Message}");
                throw;
            }
        }

        private static async Task SeedGenresAsync(MyMovieDbContext context)
        {
            if (await context.Genres.AnyAsync()) return;

            var genres = new List<Genre>
            {
                new() { Name = "боевик", TmdbGenreId = 28 },
                new() { Name = "приключения", TmdbGenreId = 12 },
                new() { Name = "фантастика", TmdbGenreId = 878 },
                new() { Name = "фэнтези", TmdbGenreId = 14 },
                new() { Name = "драма", TmdbGenreId = 18 },
                new() { Name = "комедия", TmdbGenreId = 35 },
                new() { Name = "триллер", TmdbGenreId = 53 },
                new() { Name = "ужасы", TmdbGenreId = 27 },
                new() { Name = "романтика", TmdbGenreId = 10749 },
                new() { Name = "детектив", TmdbGenreId = 9648 },
                new() { Name = "мультфильм", TmdbGenreId = 16 },
                new() { Name = "семейный", TmdbGenreId = 10751 },
                new() { Name = "документальный", TmdbGenreId = 99 },
                new() { Name = "история", TmdbGenreId = 36 },
                new() { Name = "вестерн", TmdbGenreId = 37 },
                new() { Name = "военный", TmdbGenreId = 10752 },
                new() { Name = "музыка", TmdbGenreId = 10402 },
                new() { Name = "криминал", TmdbGenreId = 80 }
            };

            await context.Genres.AddRangeAsync(genres);
            await context.SaveChangesAsync();
            Console.WriteLine($"   Добавлено {genres.Count} жанров");
        }

        private static async Task SeedUsersAsync(MyMovieDbContext context)
        {
            if (await context.Users.AnyAsync()) return;

            var users = new List<User>
            {
                new()
                {
                    Username = "Александра И.",
                    Email = "alex@example.com",
                    PasswordHash = "test_hash_123",
                    SubscriptionType = "Premium",
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true,
                    PushNotificationsEnabled = true,
                    EmailDigestEnabled = false,
                    RemindersEnabled = true,
                    ThemeMode = "Dark",
                    AccentColor = "#00BFFF",
                    AutoSaveHistory = true
                },
                new()
                {
                    Username = "Иван Петров",
                    Email = "ivan@example.com",
                    PasswordHash = "test_hash_456",
                    SubscriptionType = "Free",
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true,
                    PushNotificationsEnabled = false,
                    EmailDigestEnabled = true,
                    RemindersEnabled = false,
                    ThemeMode = "Light",
                    AccentColor = "#32CD32",
                    AutoSaveHistory = true
                }
            };

            await context.Users.AddRangeAsync(users);
            await context.SaveChangesAsync();
            Console.WriteLine($"   Добавлено {users.Count} пользователей");
        }

        private static async Task SeedPlaylistsAsync(MyMovieDbContext context)
        {
            if (await context.Playlists.AnyAsync()) return;

            var user = await context.Users.FirstOrDefaultAsync(u => u.Username == "Александра И.");
            if (user == null) return;

            var playlists = new List<Playlist>
            {
                new()
                {
                    UserId = user.Id,
                    Name = "Смотреть позже",
                    Description = "Фильмы, которые нужно посмотреть",
                    Icon = "❤️",
                    IsPublic = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new()
                {
                    UserId = user.Id,
                    Name = "Любимое кино",
                    Description = "Мои любимые фильмы",
                    Icon = "⭐",
                    IsPublic = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new()
                {
                    UserId = user.Id,
                    Name = "Топ 100 шедевров",
                    Description = "Лучшие фильмы всех времен",
                    Icon = "🏆",
                    IsPublic = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            };

            await context.Playlists.AddRangeAsync(playlists);
            await context.SaveChangesAsync();
            Console.WriteLine($"   Добавлено {playlists.Count} плейлистов");
        }

        private static async Task SeedMoviesAsync(MyMovieDbContext context)
        {
            if (await context.Movies.AnyAsync()) return;

            var movies = new List<Movie>
            {
                new()
                {
                    TmdbId = 603,
                    Title = "Матрица",
                    OriginalTitle = "The Matrix",
                    Description = "Жизнь Томаса Андерсона разделена на две реальности: днём он — обычный программист, а ночью — хакер Нео.",
                    ReleaseYear = 1999,
                    Director = "Лана Вачовски, Лилли Вачовски",
                    Actors = "Киану Ривз, Лоренс Фишбёрн, Кэрри-Энн Мосс",
                    Duration = 136,
                    TmdbRating = 8.7m,
                    VoteCount = 25000,
                    PosterUrl = "https://image.tmdb.org/t/p/w500/matrix.jpg",
                    ContentType = "Movie",
                    AgeRating = "16+",
                    Status = "Released"
                },
                new()
                {
                    TmdbId = 157336,
                    Title = "Интерстеллар",
                    OriginalTitle = "Interstellar",
                    Description = "Когда засуха, пыльные бури и вымирание растений приводит человечество к продовольственному кризису...",
                    ReleaseYear = 2014,
                    Director = "Кристофер Нолан",
                    Actors = "Мэттью МакКонахи, Энн Хэтэуэй, Джессика Честейн",
                    Duration = 169,
                    TmdbRating = 8.4m,
                    VoteCount = 35000,
                    PosterUrl = "https://image.tmdb.org/t/p/w500/interstellar.jpg",
                    ContentType = "Movie",
                    AgeRating = "12+",
                    Status = "Released"
                },
                new()
                {
                    TmdbId = 155,
                    Title = "Темный рыцарь",
                    OriginalTitle = "The Dark Knight",
                    Description = "Бэтмен поднимает ставки в войне с криминалом.",
                    ReleaseYear = 2008,
                    Director = "Кристофер Нолан",
                    Actors = "Кристиан Бэйл, Хит Леджер, Аарон Экхарт",
                    Duration = 152,
                    TmdbRating = 8.5m,
                    VoteCount = 32000,
                    PosterUrl = "https://image.tmdb.org/t/p/w500/dark-knight.jpg",
                    ContentType = "Movie",
                    AgeRating = "16+",
                    Status = "Released"
                }
            };

            await context.Movies.AddRangeAsync(movies);
            await context.SaveChangesAsync();
            Console.WriteLine($"   Добавлено {movies.Count} фильмов");

            await SeedMovieGenresAsync(context);
        }

        private static async Task SeedMovieGenresAsync(MyMovieDbContext context)
        {
            var matrix = await context.Movies.FirstOrDefaultAsync(m => m.TmdbId == 603);
            var interstellar = await context.Movies.FirstOrDefaultAsync(m => m.TmdbId == 157336);
            var darkKnight = await context.Movies.FirstOrDefaultAsync(m => m.TmdbId == 155);

            var sciFi = await context.Genres.FirstOrDefaultAsync(g => g.TmdbGenreId == 878);
            var action = await context.Genres.FirstOrDefaultAsync(g => g.TmdbGenreId == 28);
            var drama = await context.Genres.FirstOrDefaultAsync(g => g.TmdbGenreId == 18);
            var thriller = await context.Genres.FirstOrDefaultAsync(g => g.TmdbGenreId == 53);

            var movieGenres = new List<MovieGenre>();

            if (matrix != null && sciFi != null && action != null)
            {
                movieGenres.Add(new MovieGenre { MovieId = matrix.Id, GenreId = sciFi.Id });
                movieGenres.Add(new MovieGenre { MovieId = matrix.Id, GenreId = action.Id });
            }

            if (interstellar != null && sciFi != null && drama != null)
            {
                movieGenres.Add(new MovieGenre { MovieId = interstellar.Id, GenreId = sciFi.Id });
                movieGenres.Add(new MovieGenre { MovieId = interstellar.Id, GenreId = drama.Id });
            }

            if (darkKnight != null && action != null && thriller != null && drama != null)
            {
                movieGenres.Add(new MovieGenre { MovieId = darkKnight.Id, GenreId = action.Id });
                movieGenres.Add(new MovieGenre { MovieId = darkKnight.Id, GenreId = thriller.Id });
                movieGenres.Add(new MovieGenre { MovieId = darkKnight.Id, GenreId = drama.Id });
            }

            if (movieGenres.Any())
            {
                await context.MovieGenres.AddRangeAsync(movieGenres);
                await context.SaveChangesAsync();
                Console.WriteLine($"   Добавлено {movieGenres.Count} связей фильмов с жанрами");
            }
        }

        private static async Task SeedPlaylistItemsAsync(MyMovieDbContext context)
        {
            if (await context.PlaylistItems.AnyAsync()) return;

            var user = await context.Users.FirstOrDefaultAsync(u => u.Username == "Александра И.");
            if (user == null) return;

            var watchLater = await context.Playlists
                .FirstOrDefaultAsync(p => p.UserId == user.Id && p.Name == "Смотреть позже");
            var favorite = await context.Playlists
                .FirstOrDefaultAsync(p => p.UserId == user.Id && p.Name == "Любимое кино");
            var top100 = await context.Playlists
                .FirstOrDefaultAsync(p => p.UserId == user.Id && p.Name == "Топ 100 шедевров");

            var interstellar = await context.Movies.FirstOrDefaultAsync(m => m.TmdbId == 157336);
            var matrix = await context.Movies.FirstOrDefaultAsync(m => m.TmdbId == 603);
            var darkKnight = await context.Movies.FirstOrDefaultAsync(m => m.TmdbId == 155);

            var items = new List<PlaylistItem>();

            if (watchLater != null && interstellar != null)
            {
                items.Add(new PlaylistItem
                {
                    PlaylistId = watchLater.Id,
                    MovieId = interstellar.Id,
                    AddedAt = DateTime.UtcNow
                });
            }

            if (favorite != null && matrix != null && darkKnight != null)
            {
                items.Add(new PlaylistItem
                {
                    PlaylistId = favorite.Id,
                    MovieId = matrix.Id,
                    AddedAt = DateTime.UtcNow,
                    UserRating = 5
                });

                items.Add(new PlaylistItem
                {
                    PlaylistId = favorite.Id,
                    MovieId = darkKnight.Id,
                    AddedAt = DateTime.UtcNow,
                    UserRating = 5
                });
            }

            if (top100 != null && matrix != null && interstellar != null && darkKnight != null)
            {
                items.Add(new PlaylistItem
                {
                    PlaylistId = top100.Id,
                    MovieId = matrix.Id,
                    AddedAt = DateTime.UtcNow
                });

                items.Add(new PlaylistItem
                {
                    PlaylistId = top100.Id,
                    MovieId = interstellar.Id,
                    AddedAt = DateTime.UtcNow
                });

                items.Add(new PlaylistItem
                {
                    PlaylistId = top100.Id,
                    MovieId = darkKnight.Id,
                    AddedAt = DateTime.UtcNow
                });
            }

            if (items.Any())
            {
                await context.PlaylistItems.AddRangeAsync(items);
                await context.SaveChangesAsync();
                Console.WriteLine($"   Добавлено {items.Count} фильмов в плейлисты");
            }
        }

        private static async Task SeedWatchHistoryAsync(MyMovieDbContext context)
        {
            if (await context.WatchHistory.AnyAsync()) return;

            var user = await context.Users.FirstOrDefaultAsync(u => u.Username == "Александра И.");
            if (user == null) return;

            var matrix = await context.Movies.FirstOrDefaultAsync(m => m.TmdbId == 603);
            var darkKnight = await context.Movies.FirstOrDefaultAsync(m => m.TmdbId == 155);

            if (matrix != null && darkKnight != null)
            {
                var history = new List<WatchHistory>
                {
                    new()
                    {
                        UserId = user.Id,
                        MovieId = matrix.Id,
                        WatchedAt = DateTime.UtcNow.AddHours(-5),
                        ProgressSeconds = 7200,
                        ProgressPercentage = 88.5m,
                        IsCompleted = false,
                        DeviceInfo = "Windows PC"
                    },
                    new()
                    {
                        UserId = user.Id,
                        MovieId = darkKnight.Id,
                        WatchedAt = DateTime.UtcNow.AddDays(-1),
                        ProgressSeconds = 9120,
                        ProgressPercentage = 100,
                        IsCompleted = true,
                        DeviceInfo = "Windows PC"
                    }
                };

                await context.WatchHistory.AddRangeAsync(history);
                await context.SaveChangesAsync();
                Console.WriteLine($"   Добавлено {history.Count} записей в историю");
            }
        }

        private static async Task SeedContinueWatchingAsync(MyMovieDbContext context)
        {
            if (await context.ContinueWatching.AnyAsync()) return;

            var user = await context.Users.FirstOrDefaultAsync(u => u.Username == "Александра И.");
            if (user == null) return;

            var matrix = await context.Movies.FirstOrDefaultAsync(m => m.TmdbId == 603);

            if (matrix != null)
            {
                var continueWatching = new ContinueWatching
                {
                    UserId = user.Id,
                    MovieId = matrix.Id,
                    ProgressSeconds = 5040, // 1 час 24 минуты
                    ProgressPercentage = 67.0m,
                    LastWatched = DateTime.UtcNow.AddHours(-5)
                };

                await context.ContinueWatching.AddAsync(continueWatching);
                await context.SaveChangesAsync();
                Console.WriteLine($"   Добавлена запись 'Продолжить просмотр'");
            }
        }
    }
}