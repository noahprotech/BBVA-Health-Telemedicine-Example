using BBVA.Health.Core.DTOs;
using BBVA.Health.Core.Entities;
using BBVA.Health.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BBVA.Health.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly UserManager<User> _userManager;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;
    private readonly ILogger<UsersController> _logger;

    public UsersController(
        UserManager<User> userManager,
        IUnitOfWork unitOfWork,
        IAuditService auditService,
        ILogger<UsersController> logger)
    {
        _userManager = userManager;
        _unitOfWork = unitOfWork;
        _auditService = auditService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetUsers([FromQuery] UserType? userType = null)
    {
        try
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(currentUserId))
                return Unauthorized();

            var users = await _unitOfWork.Users.FindAsync(u => 
                u.IsActive && (!userType.HasValue || u.UserType == userType.Value));

            var userDtos = users.Select(u => new UserDto
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email,
                PhoneNumber = u.PhoneNumber,
                LicenseNumber = u.LicenseNumber,
                Specialization = u.Specialization,
                UserType = u.UserType,
                CreatedAt = u.CreatedAt,
                LastLoginAt = u.LastLoginAt,
                IsActive = u.IsActive
            }).ToList();

            await _auditService.LogDataAccessAsync(currentUserId, "User", "List", "Read");
            return Ok(userDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting users");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UserDto>> GetUser(string id)
    {
        try
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(currentUserId))
                return Unauthorized();

            var user = await _unitOfWork.Users.GetByIdAsync(id);
            if (user == null)
                return NotFound();

            var userDto = new UserDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                LicenseNumber = user.LicenseNumber,
                Specialization = user.Specialization,
                UserType = user.UserType,
                CreatedAt = user.CreatedAt,
                LastLoginAt = user.LastLoginAt,
                IsActive = user.IsActive
            };

            await _auditService.LogDataAccessAsync(currentUserId, "User", id, "Read");
            return Ok(userDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user {UserId}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUser(string id, [FromBody] UpdateUserDto updateUserDto)
    {
        try
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(currentUserId))
                return Unauthorized();

            var user = await _unitOfWork.Users.GetByIdAsync(id);
            if (user == null)
                return NotFound();

            if (updateUserDto.FirstName != null)
                user.FirstName = updateUserDto.FirstName;

            if (updateUserDto.LastName != null)
                user.LastName = updateUserDto.LastName;

            if (updateUserDto.PhoneNumber != null)
                user.PhoneNumber = updateUserDto.PhoneNumber;

            if (updateUserDto.LicenseNumber != null)
                user.LicenseNumber = updateUserDto.LicenseNumber;

            if (updateUserDto.Specialization != null)
                user.Specialization = updateUserDto.Specialization;

            if (updateUserDto.IsActive.HasValue)
                user.IsActive = updateUserDto.IsActive.Value;

            await _unitOfWork.UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogActionAsync(currentUserId, "UpdateUser", "User", id, "Updated user profile");
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user {UserId}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("doctors")]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetDoctors()
    {
        try
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(currentUserId))
                return Unauthorized();

            var doctors = await _unitOfWork.Users.FindAsync(u => 
                u.IsActive && u.UserType == UserType.Doctor);

            var doctorDtos = doctors.Select(d => new UserDto
            {
                Id = d.Id,
                FirstName = d.FirstName,
                LastName = d.LastName,
                Email = d.Email,
                PhoneNumber = d.PhoneNumber,
                LicenseNumber = d.LicenseNumber,
                Specialization = d.Specialization,
                UserType = d.UserType,
                CreatedAt = d.CreatedAt,
                LastLoginAt = d.LastLoginAt,
                IsActive = d.IsActive
            }).ToList();

            await _auditService.LogDataAccessAsync(currentUserId, "User", "Doctors", "Read");
            return Ok(doctorDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting doctors");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("patients")]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetPatients()
    {
        try
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(currentUserId))
                return Unauthorized();

            var patients = await _unitOfWork.Users.FindAsync(u => 
                u.IsActive && u.UserType == UserType.Patient);

            var patientDtos = patients.Select(p => new UserDto
            {
                Id = p.Id,
                FirstName = p.FirstName,
                LastName = p.LastName,
                Email = p.Email,
                PhoneNumber = p.PhoneNumber,
                LicenseNumber = p.LicenseNumber,
                Specialization = p.Specialization,
                UserType = p.UserType,
                CreatedAt = p.CreatedAt,
                LastLoginAt = p.LastLoginAt,
                IsActive = p.IsActive
            }).ToList();

            await _auditService.LogDataAccessAsync(currentUserId, "User", "Patients", "Read");
            return Ok(patientDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting patients");
            return StatusCode(500, "Internal server error");
        }
    }
}
