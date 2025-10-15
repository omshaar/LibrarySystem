using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using LibrarySystem.Business.DTOs;
using LibrarySystem.Business.Interfaces;
using LibrarySystem.Data.Interfaces;
using LibrarySystem.Data.Models;

namespace LibrarySystem.Business.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public UserService(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
        {
            var users = await _userRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<UserDto>>(users);
        }

        public async Task<UserDto> GetUserByIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid user ID", nameof(id));

            var user = await _userRepository.GetByIdAsync(id);
            return _mapper.Map<UserDto>(user);
        }

        public async Task<UserDto> AddUserAsync(UserDto userDto)
        {
            if (userDto == null)
                throw new ArgumentNullException(nameof(userDto));

            // Validate required fields
            if (string.IsNullOrWhiteSpace(userDto.FirstName))
                throw new ArgumentException("First name is required", nameof(userDto.FirstName));

            if (string.IsNullOrWhiteSpace(userDto.LastName))
                throw new ArgumentException("Last name is required", nameof(userDto.LastName));

            if (string.IsNullOrWhiteSpace(userDto.Email))
                throw new ArgumentException("Email is required", nameof(userDto.Email));

            // Check if email already exists
            var existingUser = await _userRepository.GetUserByEmailAsync(userDto.Email);
            if (existingUser != null)
                throw new InvalidOperationException("A user with this email already exists");

            // Map DTO to entity
            var user = _mapper.Map<User>(userDto);
            user.RegistrationDate = DateTime.Now;
            
            // Add the user
            user.UserId = await _userRepository.AddAsync(user);
            
            return _mapper.Map<UserDto>(user);
        }

        public async Task<bool> UpdateUserAsync(UserDto userDto)
        {
            if (userDto == null)
                throw new ArgumentNullException(nameof(userDto));

            // Validate required fields
            if (string.IsNullOrWhiteSpace(userDto.FirstName))
                throw new ArgumentException("First name is required", nameof(userDto.FirstName));

            if (string.IsNullOrWhiteSpace(userDto.LastName))
                throw new ArgumentException("Last name is required", nameof(userDto.LastName));

            if (string.IsNullOrWhiteSpace(userDto.Email))
                throw new ArgumentException("Email is required", nameof(userDto.Email));

            // Get existing user
            var existingUser = await _userRepository.GetByIdAsync(userDto.UserId);
            if (existingUser == null)
                return false;

            // Check if email is being changed to an existing email
            if (!string.Equals(existingUser.Email, userDto.Email, StringComparison.OrdinalIgnoreCase))
            {
                var userWithSameEmail = await _userRepository.GetUserByEmailAsync(userDto.Email);
                if (userWithSameEmail != null)
                    throw new InvalidOperationException("A user with this email already exists");
            }

            // Update mutable fields on the existing entity
            existingUser.FirstName = userDto.FirstName;
            existingUser.LastName = userDto.LastName;
            existingUser.Email = userDto.Email;
            existingUser.Phone = userDto.Phone;

            // Persist update
            return await _userRepository.UpdateAsync(existingUser);
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid user ID", nameof(id));
            return await _userRepository.DeleteAsync(id);
        }

        public async Task<UserDto> GetUserByEmailAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email is required", nameof(email));

            var user = await _userRepository.GetUserByEmailAsync(email.Trim());
            return _mapper.Map<UserDto>(user);
        }
    }
}