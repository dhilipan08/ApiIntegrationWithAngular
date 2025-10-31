using APIProject.DTO;
using APIProject.Models;
using APIProject.Repository;
using AutoMapper;

namespace APIProject.Service
{
    public class UserService
    {
        private readonly UserRepository _repo;
        private readonly IMapper _mapper;

        public UserService(UserRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }


        public async Task<IEnumerable<GetAllUserDTO>> GetAll()
        {
            var users = await _repo.Getall();
            return _mapper.Map<IEnumerable<GetAllUserDTO>>(users);
        }
        public async Task<UserDTO?> GetBy(int id)
        {
            var user = await _repo.GetBy(id);
            return user == null ? null : _mapper.Map<UserDTO>(user);
        }
        public async Task<UserDTO> Add(CreateUserDTO dto)
        {
            var user = _mapper.Map<User>(dto);
            var created = await _repo.Add(user);
            return _mapper.Map<UserDTO>(created);
        }
        public async Task<UserDTO> Put(int id, UserDTO dto)
        {
            var user = _mapper.Map<User>(dto);
            var updated = await _repo.Put(id, user);
            return _mapper.Map<UserDTO>(updated);
        }

        public Task<User> Delete(int id) => _repo.Delete(id);
    }
}
