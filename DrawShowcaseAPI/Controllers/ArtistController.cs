using AutoMapper;
using DrawShowcaseAPI.Data;
using DrawShowcaseAPI.Data.DTOs;
using DrawShowcaseAPI.Helpers;
using DrawShowcaseAPI.Models;
using DrawShowcaseAPI.Repositories.Interfaces;
using DrawShowcaseAPI.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DrawShowcaseAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ArtistController : Controller {

        private readonly ArtDbContext _context;
        private readonly IMapper _mapper;
        private readonly IArtistService _artistService;

        public ArtistController(ArtDbContext context, IMapper mapper,  IArtistService artistService){
            _context = context;
            _mapper = mapper;
            _artistService = artistService;
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> createArtist([FromBody] CreateArtistDTO createArtistDTO) {

            if (!ModelState.IsValid) {
                return BadRequest(ModelState);
            }

            var artist = await _artistService.CreateArtistAsync(createArtistDTO);
            return CreatedAtAction(nameof(GetArtistById), new {id = artist.Id}, _mapper.Map<ArtistDTO>(artist));
        }

        [HttpPost("categories")]
        [Authorize]
        public async Task<IActionResult> createArtistWithCategory([FromBody]CreateArtistDTO createArtistDTO) {

            if (!ModelState.IsValid) {
                return BadRequest(ModelState);
            }

            var artist = await _artistService.CreateArtistWithCategoriesAsync(createArtistDTO);

            return CreatedAtAction(nameof(GetArtistById), new {id = artist.Id}, _mapper.Map<ArtistDTO>(artist));
        }


        [HttpPut("{id:int}")]
        [Authorize]
        public async Task<IActionResult> updateArtist([FromBody] UpdateArtistDTO updateArtistDTO,[FromRoute] int id) {

            if (!ModelState.IsValid) {
                return BadRequest(ModelState);
            }


            var updatedArtist = await _artistService.UpdateArtistAsync(id, updateArtistDTO);
            if (!updatedArtist) return BadRequest("Artist does not exist");

            return Ok("Informações atualizadas");
        }

        [HttpGet("{id:int}")]
        [Authorize]
        public async Task<IActionResult> GetArtistById ([FromRoute] int id) {
            var artist = await _artistService.GetArtistByIdAsync(id);
            if (artist == null) {
                return NotFound(); 
            }
            return Ok(artist);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> getAllArtists([FromQuery] QueryObject queryObject) {
            var artists = await _artistService.GetAllArtistsAsync(queryObject);
            return Ok(artists);
        }

    }
}
