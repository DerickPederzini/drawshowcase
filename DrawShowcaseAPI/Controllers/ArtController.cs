using AutoMapper;
using DrawShowcaseAPI.Data;
using DrawShowcaseAPI.Data.DTOs;
using DrawShowcaseAPI.Helpers;
using DrawShowcaseAPI.Models;
using DrawShowcaseAPI.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DrawShowcaseAPI.Controllers
{

    [ApiController]
    [Route("[controller]")]
    public class ArtController : Controller {

        private readonly ArtDbContext _context;
        private readonly IMapper _mapper;
        private readonly IArtRepository _repository;
        private readonly IArtistRepository _artistRepository;

        public ArtController(ArtDbContext context, IMapper mapper, IArtRepository repository, IArtistRepository artistRepository) {
            _context = context;
            _mapper = mapper;
            _repository = repository;
            _artistRepository = artistRepository;
        }

        [HttpPost]
        public async Task<IActionResult> createArt([FromBody] CreateArtDTO createArtDTO) {

            if (!ModelState.IsValid) {
                return BadRequest(ModelState);
            }


            var art = _mapper.Map<Art>(createArtDTO);


            if (! await _artistRepository.ArtistExists(art.ArtistId)) {
                return BadRequest("Artist does not exist");
            }

            art = await _repository.AddAsync(art);
                
            return CreatedAtAction(nameof(GetArtById), new {id = art.Id}, _mapper.Map<CreateArtDTO>(art));
        }

        [HttpPost("name")]
        public async Task<IActionResult> createArtWithArtistName([FromBody] CreateArtDTOWithArtistName createArtDTO) {

            if (!ModelState.IsValid) {
                return BadRequest(ModelState);
            }


            var art = _mapper.Map<Art>(createArtDTO);
            
            if (! await _artistRepository.ArtistExists(art.ArtistId)) {
                return BadRequest("Artist does not exist");
            }

            _context.Add(art);
            var artist = await _context.Artists.FirstOrDefaultAsync(e => e.name.Contains(createArtDTO.artistName));
            if (artist != null) {
                art.Artist = artist;    
            }
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetArtById), new {id = art.Id}, _mapper.Map<CreateArtDTO>(art));
        }


        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetArtById ([FromRoute] int id) {
            var art = await _repository.GetByIdAsync(id);
            if (art == null) {
                NotFoundResult notFoundResult = NotFound();
                return notFoundResult; 
            }
            var artDTO = _mapper.Map<ArtDTO>(art);

            return Ok(artDTO);
        }



        [HttpGet]
        public async Task<IActionResult> getAllArt([FromQuery] QueryObject queryObject) {
            if (!ModelState.IsValid) {
                return BadRequest(ModelState);
            }

            var arts = await _repository.GetAllAsync(queryObject);

            var artDTOs = arts.Select(s => _mapper.Map<ArtDTO>(s)).ToList  ();

            return Ok(artDTOs);
        }

    }
}
