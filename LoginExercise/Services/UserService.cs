using LoginExercise.DTOs;
using LoginExercise.Models;
using LoginExercise.Repository;
using Microsoft.AspNetCore.Identity;

namespace LoginExercise.Services
{
    public class UserService(IRepository<User> repository, IPasswordHasher<User> passwordHasher) : ICommonService<UserDTO, UserCreateDTO, UserUpdateDTO>
    {
        private readonly IRepository<User> _repository = repository;
        private readonly IPasswordHasher<User> _passwordHasher = passwordHasher;
        public List<string> Errors => throw new NotImplementedException();

        public async Task<UserDTO> Add(UserCreateDTO userInsertDto)
        {
            //throw new NotImplementedException();
            User user = new()
            {
                Email = userInsertDto.Email,
                UserTypeId = userInsertDto.UserTypeId,
                CreatedDate = DateOnly.FromDateTime(DateTime.Now),
                UpdatedDate = DateOnly.FromDateTime(DateTime.Now),
            };

            user.HashedPassword = _passwordHasher.HashPassword(user, userInsertDto.Password);

            await _repository.Add(user);
            await _repository.Save();

            var userDTO = new UserDTO()
            {
                Id = user.Id,
                Email = user.Email,
                UserTypeId = user.UserTypeId,
                CreatedDate = user.CreatedDate,
                UpdatedDate = user.UpdatedDate,
            };

            return userDTO;
        }

        public Task<UserDTO> Delete(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<UserDTO>> Get()
        {
            throw new NotImplementedException();
        }

        public Task<UserDTO?> GetById(int id)
        {
            throw new NotImplementedException();
        }

        public Task<UserDTO> Update(int id, UserUpdateDTO skateUpdateDto)
        {
            throw new NotImplementedException();
        }

        public bool Validate(UserCreateDTO insertDto)
        {
            throw new NotImplementedException();
        }

        public bool Validate(UserUpdateDTO updateDto)
        {
            throw new NotImplementedException();
        }
    }
}
