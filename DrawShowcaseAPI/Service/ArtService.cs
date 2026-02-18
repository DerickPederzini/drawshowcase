using AutoMapper;
using DrawShowcaseAPI.Data.DTOs;
using DrawShowcaseAPI.Helpers;
using DrawShowcaseAPI.Models;
using DrawShowcaseAPI.Models.Helpers;
using DrawShowcaseAPI.Repositories.Interfaces;
using DrawShowcaseAPI.Service.Interfaces;

namespace DrawShowcaseAPI.Service {
    public class ArtService : IArtService{
        private readonly IArtRepository _repository;
        private readonly IArtistRepository _artistRepository;
        private readonly IMapper _mapper;
        private IArtService _artServiceImplementation;

        public ArtService(IArtRepository repository, IArtistRepository artistRepository, IMapper mapper) {
            _repository = repository;
            _artistRepository = artistRepository;
            _mapper = mapper;
        }
        
        public async Task<IEnumerable<ArtDTO>> GetAllArtAsync(QueryObject? queryObject) {
            var art = await _repository.GetAllAsync(queryObject);
            return art.Select(a => _mapper.Map<ArtDTO>(a));
        }


        public async Task<ArtDTO?> GetArtByIdAsync(int id) {
            var art = await _repository.GetByIdAsync(id);
            if (art == null) {
                throw new KeyNotFoundException("Id not found");
            }
            return _mapper.Map<ArtDTO>(art);
        }

        public async Task<ArtDTO> CreateArtAsync(CreateArtRequestDTO createArtDto) {
            if (!await _artistRepository.ArtistExists(createArtDto.ArtDto.artistId)) {
                throw new ("Artist does not exist");
            }
            Art mappedArt = _mapper.Map<Art>(createArtDto.ArtDto);

            if (createArtDto.Categories != null &&  createArtDto.Categories.Count > 0) {
                mappedArt.categories = createArtDto.Categories.Select(c => new CategoriesArt() {
                    categoryId = c
                }).ToList();
            } 
            
            var art = await _repository.AddAsync(mappedArt);
            return _mapper.Map<ArtDTO>(art);
        }
        

        public Task<bool> UpdateArtAsync(int id, UpdateArtDTO updateArtDTO) {
            throw new NotImplementedException();
        }
    }
}
