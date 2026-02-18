using AutoMapper;
using DrawShowcaseAPI.Data.DTOs;
using DrawShowcaseAPI.Helpers;
using DrawShowcaseAPI.Models;
using DrawShowcaseAPI.Models.Helpers;
using DrawShowcaseAPI.Repositories.Interfaces;
using DrawShowcaseAPI.Service.Interfaces;

namespace DrawShowcaseAPI.Service {
    public class ArtistService : IArtistService {

        private readonly IArtistRepository _repository;
        private readonly ICategoryArtistRepository _categoryArtistRepository;
        private readonly IMapper _mapper;

        public ArtistService(IArtistRepository repository, ICategoryArtistRepository categoryArtistRepository, IMapper mapper) {
            _repository = repository;
            _categoryArtistRepository = categoryArtistRepository;
            _mapper = mapper;
        }

        public async Task<ArtistDTO> CreateArtistAsync(CreateArtistDTO createArtistDTO) {
            var artist = _mapper.Map<Artist>(createArtistDTO);
            var created = await _repository.AddAsync(artist);
            return _mapper.Map<ArtistDTO>(created);
        }

        public async Task<ArtistDTO> CreateArtistWithCategoriesAsync(CreateArtistDTO createArtistDTO) {
            var artist = _mapper.Map<Artist>(createArtistDTO);
            var created = await _repository.AddAsync(artist);

            List<int> lis = new List<int>();
            foreach (var category in createArtistDTO.categories) {
                lis.Add(category.Id);
            }

            await _categoryArtistRepository.addTagsAsync(created.Id, lis);

            return _mapper.Map<ArtistDTO>(created);
        }

        public async Task<IEnumerable<ArtistDTO>> GetAllArtistsAsync(QueryObject? queryObject) {
            var artists = await _repository.GetAllAsync();
            return artists.Select(a => _mapper.Map<ArtistDTO>(a));
        }

        public async Task<ArtistDTO?> GetArtistByIdAsync(int id) { 
            var artist = await _repository.GetByIdAsync(id);
            return artist == null ? null : _mapper.Map<ArtistDTO>(artist);
        }

        public async Task<bool> UpdateArtistAsync(int id, UpdateArtistDTO updateArtistDTO) {
            if (!await _repository.ArtistExists(id)) {
                return false;
            }

            await _repository.Update(id, updateArtistDTO);
            return true;
        }
    }
}
