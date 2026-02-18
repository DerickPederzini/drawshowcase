using AutoMapper;
using DrawShowcaseAPI.Data;
using DrawShowcaseAPI.Data.DTOs;
using DrawShowcaseAPI.Helpers;
using DrawShowcaseAPI.Models;
using DrawShowcaseAPI.Models.Helpers;
using DrawShowcaseAPI.Repositories.Interfaces;
using DrawShowcaseAPI.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace DrawShowcaseAPI.Controllers
{

    [ApiController]
    [Route("[controller]")]
    public class ArtController : Controller {

        private readonly ArtDbContext _context;
        private readonly IMapper _mapper;
        private readonly IArtService _artService;
        
        private readonly IArtRepository _repository;
        private readonly IArtistRepository _artistRepository;

        public ArtController(ArtDbContext context, IMapper mapper, IArtRepository repository, IArtistRepository artistRepository, IArtService artService) {
            _context = context;
            _mapper = mapper;
            _repository = repository;
            _artistRepository = artistRepository;
            _artService = artService;
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> createArt([FromBody] CreateArtRequestDTO createArtDTO) {
            if (!ModelState.IsValid) {
                return BadRequest(ModelState);
            }

            var art = await _artService.CreateArtAsync(createArtDTO);
            
            return CreatedAtAction(nameof(GetArtById), new {id = art.Id}, _mapper.Map<CreateArtDTO>(art));
        }

        [HttpGet("{id:int}")]
        [Authorize]
        public async Task<IActionResult> GetArtById ([FromRoute] int id) {
            var art = await _artService.GetArtByIdAsync(id);
            return Ok(art);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> getAllArt([FromQuery] QueryObject? queryObject) {
            if (!ModelState.IsValid) {
                return BadRequest(ModelState);
            }
            var arts = await _artService.GetAllArtAsync(queryObject);

            return Ok(arts);
        }

    }
}
