using Microsoft.AspNetCore.Mvc;
using Modul10_103022300012;

namespace Modul10_103022300012.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class GameController : ControllerBase
    {
        private static List<Game> games = new List<Game>
        {
            new Game{Id = 1,Nama = "Valorant", Developer = "Riot Games", TahunRilis = 2020, Genre = "FPS", Rating = 8.5, Platform = new List<String> { "PC" }, Mode = new List<String> { "Multiplayer" }, isOnline = true, Harga = 0 },
            new Game{Id = 2,Nama = "GTA V", Developer = "Rockstar Games", TahunRilis = 2013, Genre = "Open World", Rating = 9.5, Platform = new List<String> { "PC", "PS4", "PS5", "Xbox"}, Mode = new List<String> {"Singleplayer", "Multiplayer" }, isOnline = true, Harga = 300000 },
            new Game{Id = 3,Nama = "The Witcher 3", Developer = "CD Projekt Red", TahunRilis = 2015, Genre = "RPG", Rating = 9.7, Platform = new List<String> { "PC", "PS4", "PS5", "Xbox", "Switch" }, Mode = new List<String> { "Singleplayer" }, isOnline = false, Harga = 250000 }
        };
        
        [HttpGet]
        public ActionResult<List<Game>> GetAllGames()
        {
            return Ok(games);
        }

        [HttpGet("{id}")]
        public ActionResult<Game> getGamesByIndex(int id)
        {
          return Ok(games[id - 1]);
        }

        [HttpPost]
        public ActionResult<List<Game>> AddGame(Game game)
        {
            games.Add(game);
            return Ok(games);
        }

        [HttpPut("{id}")]
        public ActionResult<List<Game>> UpdateGame(int id, Game updatedGame)
        {
            games[id - 1] = updatedGame;
            return Ok(games);
        }

        [HttpDelete("{id}")]
        public ActionResult<List<Game>> DeleteGame(int id)
        {
            games.RemoveAt(id - 1);
            return Ok(games);
        }
    }

}