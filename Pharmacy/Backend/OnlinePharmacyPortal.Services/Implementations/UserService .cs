using OnlinePharmacyPortal.Core.DTOs;
using OnlinePharmacyPortal.Core.Entities;
using OnlinePharmacyPortal.Core.Enums;
using OnlinePharmacyPortal.Core.Interfaces;
using OnlinePharmacyPortal.Services.Helpers;
using OnlinePharmacyPortal.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace OnlinePharmacyPortal.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UserService> _logger;

        public UserService(IUserRepository userRepository, IUnitOfWork unitOfWork, ILogger<UserService> logger)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        // =======================
        // Admin Operations
        // =======================
        public async Task<UserReadDto> CreateAsync(UserCreateDto dto)
        {
            _logger.LogInformation("Creating user: {Email}, Role: {Role}", dto.Email, dto.Role);
            
            try
            {
                // Prevent creating new admin users
                if (dto.Role == UserRole.Admin)
                {
                    _logger.LogWarning("Attempt to create admin user blocked: {Email}", dto.Email);
                    throw new Exception("Cannot create admin users. Only one static admin exists.");
                }

                _logger.LogDebug("Validating user data for: {Email}", dto.Email);
                
                var user = new User
                {
                    Name = dto.Name,
                    Email = dto.Email,
                    Role = dto.Role,
                    Phone = dto.Phone,
                    DateOfBirth = dto.DateOfBirth,
                    Gender = dto.Gender,
                    EmergencyContact = dto.EmergencyContact,
                    PreferredPaymentMethod = dto.PreferredPaymentMethod,
                    HealthNotes = dto.HealthNotes,
                    PasswordHash = PasswordHasher.Hash(dto.Password),
                    CreatedDate = DateTime.UtcNow
                };

                _logger.LogDebug("Adding user to repository: {Email}", dto.Email);
                await _unitOfWork.UserRepository.AddAsync(user);
                await _unitOfWork.CompleteAsync();
                
                _logger.LogInformation("User created successfully: {UserId}, Email: {Email}, Role: {Role}", user.Id, user.Email, user.Role);
                return MapToReadDto(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create user: {Email}, Error: {ErrorMessage}", dto.Email, ex.Message);
                throw;
            }
        }

        public async Task<UserReadDto> UpdateAsync(int id, UserCreateDto dto)
        {
            _logger.LogInformation("Updating user: {UserId}, Email: {Email}", id, dto.Email);
            
            try
            {
                var user = await _userRepository.GetByIdAsync(id);
                if (user == null)
                {
                    _logger.LogWarning("User not found for update: {UserId}", id);
                    throw new Exception("User not found");
                }

                // Prevent modifying admin user or promoting to admin
                if (user.Role == UserRole.Admin)
                {
                    _logger.LogWarning("Attempt to modify admin user blocked: {UserId}", id);
                    throw new Exception("Cannot modify admin user. Admin is static.");
                }
                if (dto.Role == UserRole.Admin)
                {
                    _logger.LogWarning("Attempt to promote user to admin blocked: {UserId}", id);
                    throw new Exception("Cannot promote users to admin role.");
                }

                _logger.LogDebug("Updating user fields for: {UserId}", id);
                
                user.Name = dto.Name;
                user.Email = dto.Email;
                user.Role = dto.Role;
                user.Phone = dto.Phone;
                user.DateOfBirth = dto.DateOfBirth;
                user.Gender = dto.Gender;
                user.EmergencyContact = dto.EmergencyContact;
                user.PreferredPaymentMethod = dto.PreferredPaymentMethod;
                user.HealthNotes = dto.HealthNotes;
                
                if (!string.IsNullOrWhiteSpace(dto.Password) && dto.Password != "unchanged")
                {
                    _logger.LogDebug("Updating password for user: {UserId}", id);
                    user.PasswordHash = PasswordHasher.Hash(dto.Password);
                }

                await _unitOfWork.CompleteAsync();
                _logger.LogInformation("User updated successfully: {UserId}", id);
                return MapToReadDto(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update user: {UserId}, Error: {ErrorMessage}", id, ex.Message);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            _logger.LogInformation("Deleting user: {UserId}", id);
            
            try
            {
                var user = await _userRepository.GetByIdAsync(id);
                if (user == null)
                {
                    _logger.LogWarning("User not found for deletion: {UserId}", id);
                    return false;
                }

                // Prevent deleting admin user
                if (user.Role == UserRole.Admin)
                {
                    _logger.LogWarning("Attempt to delete admin user blocked: {UserId}", id);
                    throw new Exception("Cannot delete admin user. Admin is static.");
                }

                _logger.LogDebug("Soft deleting user: {UserId}", id);
                user.IsDeleted = true;
                await _unitOfWork.CompleteAsync();
                
                _logger.LogInformation("User deleted successfully: {UserId}", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete user: {UserId}, Error: {ErrorMessage}", id, ex.Message);
                throw;
            }
        }

        public async Task<UserReadDto> GetByIdAsync(int id)
        {
            _logger.LogDebug("Getting user by ID: {UserId}", id);
            
            try
            {
                var user = await _userRepository.GetByIdAsync(id);
                if (user == null)
                {
                    _logger.LogWarning("User not found: {UserId}", id);
                    throw new Exception("User not found");
                }
                
                _logger.LogTrace("User retrieved successfully: {UserId}", id);
                return MapToReadDto(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get user: {UserId}, Error: {ErrorMessage}", id, ex.Message);
                throw;
            }
        }

        public async Task<IEnumerable<UserReadDto>> GetAllAsync()
        {
            _logger.LogDebug("Getting all users");
            
            try
            {
                var users = await _userRepository.GetAllAsync();
                var activeUsers = users.Where(u => !u.IsDeleted).OrderByDescending(u => u.CreatedDate);
                
                _logger.LogInformation("Retrieved {UserCount} active users", activeUsers.Count());
                return activeUsers.Select(MapToReadDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get all users: {ErrorMessage}", ex.Message);
                throw;
            }
        }

        // =======================
        // Public Operations
        // =======================
        // Customer Registration (Public)
        public async Task<UserReadDto> RegisterCustomerAsync(UserRegisterDto dto)
        {
            _logger.LogInformation("Customer registration attempt: {Email}", dto.Email);
            
            try
            {
                // Check if user exists
                _logger.LogDebug("Checking if user exists: {Email}", dto.Email);
                var existing = (await _unitOfWork.UserRepository.FindAsync(u => u.Email == dto.Email)).FirstOrDefault();
                if (existing != null)
                {
                    _logger.LogWarning("Registration failed - user already exists: {Email}", dto.Email);
                    throw new Exception("User already exists");
                }

                var user = new User
                {
                    Name = dto.Name,
                    Email = dto.Email,
                    Role = UserRole.Customer, // Always Customer
                    Phone = dto.Phone ?? "", // Required for customers
                    DateOfBirth = dto.DateOfBirth,
                    Gender = dto.Gender,
                    EmergencyContact = dto.EmergencyContact,
                    PreferredPaymentMethod = dto.PreferredPaymentMethod,
                    HealthNotes = dto.HealthNotes,
                    PasswordHash = PasswordHasher.Hash(dto.Password),
                    CreatedDate = DateTime.UtcNow
                };

                await _unitOfWork.UserRepository.AddAsync(user);
                await _unitOfWork.CompleteAsync();
                
                _logger.LogInformation("Customer registered successfully: {UserId}, Email: {Email}", user.Id, user.Email);
                return MapToReadDto(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Customer registration failed: {Email}, Error: {ErrorMessage}", dto.Email, ex.Message);
                throw;
            }
        }

        // Pharmacist Registration (Admin Only)
        public async Task<UserReadDto> RegisterPharmacistAsync(UserCreateDto dto)
        {
            _logger.LogInformation("Pharmacist registration attempt: {Email}", dto.Email);
            
            try
            {
                // Check if user exists
                _logger.LogDebug("Checking if pharmacist exists: {Email}", dto.Email);
                var existing = (await _unitOfWork.UserRepository.FindAsync(u => u.Email == dto.Email)).FirstOrDefault();
                if (existing != null)
                {
                    _logger.LogWarning("Pharmacist registration failed - user already exists: {Email}", dto.Email);
                    throw new Exception("User already exists");
                }

                var user = new User
                {
                    Name = dto.Name,
                    Email = dto.Email,
                    Role = UserRole.Pharmacist, // Always Pharmacist
                    Phone = dto.Phone,
                    DateOfBirth = dto.DateOfBirth,
                    Gender = dto.Gender,
                    EmergencyContact = dto.EmergencyContact,
                    PreferredPaymentMethod = dto.PreferredPaymentMethod,
                    HealthNotes = dto.HealthNotes,
                    PasswordHash = PasswordHasher.Hash(dto.Password),
                    CreatedDate = DateTime.UtcNow
                };

                await _unitOfWork.UserRepository.AddAsync(user);
                await _unitOfWork.CompleteAsync();
                
                _logger.LogInformation("Pharmacist registered successfully: {UserId}, Email: {Email}", user.Id, user.Email);
                return MapToReadDto(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Pharmacist registration failed: {Email}, Error: {ErrorMessage}", dto.Email, ex.Message);
                throw;
            }
        }

        public async Task<UserReadDto?> LoginAsync(UserLoginDto dto)
        {
            _logger.LogInformation("Login attempt for email: {Email}", dto.Email);
            
            try
            {
                _logger.LogDebug("Searching for user: {Email}", dto.Email);
                var user = (await _unitOfWork.UserRepository.FindAsync(u => u.Email.ToLower() == dto.Email.ToLower())).FirstOrDefault();
                
                if (user == null)
                {
                    _logger.LogWarning("Login failed - user not found: {Email}", dto.Email);
                    return null;
                }
                
                if (user.IsDeleted)
                {
                    _logger.LogWarning("Login failed - user is deleted: {Email}", dto.Email);
                    return null;
                }
                
                _logger.LogDebug("Verifying password for user: {UserId}", user.Id);
                if (!PasswordHasher.Verify(dto.Password, user.PasswordHash))
                {
                    _logger.LogWarning("Login failed - invalid password for user: {Email}", dto.Email);
                    return null;
                }

                _logger.LogInformation("Successful login for user: {UserId}, Role: {Role}", user.Id, user.Role);
                return MapToReadDto(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Login error for email: {Email}, Error: {ErrorMessage}", dto.Email, ex.Message);
                return null;
            }
        }

        // Internal method to get User entity
        public async Task<User?> GetEntityByEmailAsync(string email)
        {
            return await _userRepository.GetByEmailAsync(email);
        }

        public async Task<UserReadDto?> GetByEmailAsync(string email)
        {
            var user = await _userRepository.GetByEmailAsync(email);
            return user == null ? null : MapToReadDto(user);
        }

        public async Task<UserReadDto> UpdateProfileAsync(int id, UserProfileUpdateDto dto)
        {
            _logger.LogInformation("Updating profile for user: {UserId}", id);
            
            try
            {
                var user = await _userRepository.GetByIdAsync(id);
                if (user == null)
                {
                    _logger.LogWarning("Profile update failed - user not found: {UserId}", id);
                    throw new Exception("User not found");
                }

                _logger.LogDebug("Updating profile fields for user: {UserId}", id);
                
                user.Name = dto.Name;
                user.Phone = dto.Phone;
                user.DateOfBirth = dto.DateOfBirth;
                user.Gender = dto.Gender;
                user.EmergencyContact = dto.EmergencyContact;
                user.PreferredPaymentMethod = dto.PreferredPaymentMethod;
                user.HealthNotes = dto.HealthNotes;
                user.ProfileImageUrl = dto.ProfileImageUrl;

                await _unitOfWork.CompleteAsync();
                _logger.LogInformation("Profile updated successfully for user: {UserId}", id);
                return MapToReadDto(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Profile update failed for user: {UserId}, Error: {ErrorMessage}", id, ex.Message);
                throw;
            }
        }

        // =======================
        // Helper
        // =======================
        private UserReadDto MapToReadDto(User user) => new()
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Role = user.Role,
            Phone = user.Phone,
            DateOfBirth = user.DateOfBirth,
            Gender = user.Gender,
            EmergencyContact = user.EmergencyContact,
            PreferredPaymentMethod = user.PreferredPaymentMethod,
            HealthNotes = user.HealthNotes,
            ProfileImageUrl = user.ProfileImageUrl,
            CreatedDate = user.CreatedDate
        };
    }
}
