using BelanjaYuk.Data;
using BelanjaYuk.DTOs.Auth;
using BelanjaYuk.Entities;
using BelanjaYuk.Helpers;
using BelanjaYuk.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BelanjaYuk.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly JwtService _jwtService;
    private readonly PasswordHasher<MsUser> _passwordHasher;

    public AuthService(
        AppDbContext context,
        JwtService jwtService)
    {
        _context = context;
        _jwtService = jwtService;
        _passwordHasher = new PasswordHasher<MsUser>();
    }

    public async Task<AuthResponseDto> RegisterAsync(
        RegisterRequestDto dto)
    {
        if (dto.Password != dto.ConfirmPassword)
        {
            throw new ArgumentException(
                "Kata sandi tidak sama.");
        }

        var usernameExists = await _context.MsUsers
            .AnyAsync(x =>
                x.UserName == dto.Username &&
                x.IsActive);

        if (usernameExists)
        {
            throw new InvalidOperationException(
                "Username sudah digunakan.");
        }

        var emailExists = await _context.MsUsers
            .AnyAsync(x =>
                x.Email == dto.Email &&
                x.IsActive);

        if (emailExists)
        {
            throw new InvalidOperationException(
                "Email sudah terdaftar.");
        }

        var phoneExists = await _context.MsUsers
            .AnyAsync(x =>
                x.PhoneNumber == dto.PhoneNumber &&
                x.IsActive);

        if (phoneExists)
        {
            throw new InvalidOperationException(
                "Nomor HP sudah terdaftar.");
        }

        var genderExists = await _context.LtGenders
            .AnyAsync(x =>
                x.IdGender == dto.IdGender &&
                x.IsActive);

        if (!genderExists)
        {
            throw new KeyNotFoundException(
                "Jenis kelamin tidak ditemukan.");
        }

        var fullNameParts = dto.FullName
            .Trim()
            .Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries);

        var firstName = fullNameParts[0];

        var lastName = fullNameParts.Length > 1
            ? string.Join(" ", fullNameParts.Skip(1))
            : string.Empty;

        var idUser = await IdGenerator.GenerateAsync(
            _context,
            _context.MsUsers,
            nameof(MsUser.IdUser),
            "U");

        var user = new MsUser
        {
            IdUser = idUser,
            UserName = dto.Username.Trim(),
            Email = dto.Email.Trim(),
            PhoneNumber = dto.PhoneNumber.Trim(),
            FirstName = firstName,
            LastName = lastName,
            IdGender = dto.IdGender,
            DOB = null,
            DateIn = DateTime.UtcNow,
            UserIn = dto.Username,
            IsActive = true
        };

        _context.MsUsers.Add(user);

        var passwordHash =
            _passwordHasher.HashPassword(
                user,
                dto.Password);

        var idUserPassword = await IdGenerator.GenerateAsync(
            _context,
            _context.MsUserPasswords,
            nameof(MsUserPassword.IdUserPassword),
            "UP");

        var password = new MsUserPassword
        {
            IdUserPassword = idUserPassword,
            IdUser = user.IdUser,
            PasswordHash = passwordHash,
            DateIn = DateTime.UtcNow,
            UserIn = dto.Username,
            IsActive = true
        };

        _context.MsUserPasswords.Add(password);

        if (!string.IsNullOrWhiteSpace(dto.Address))
        {
            if (dto.Address.Trim().Length < 10)
            {
                throw new ArgumentException(
                    "Alamat minimal 10 karakter.");
            }

            var idHomeAddress = await IdGenerator.GenerateAsync(
                _context,
                _context.TrHomeAddresses,
                nameof(TrHomeAddress.IdHomeAddress),
                "ADDR");

            var address = new TrHomeAddress
            {
                IdHomeAddress = idHomeAddress,
                IdUser = user.IdUser,
                HomeAddressDesc = dto.Address.Trim(),
                IsPrimaryAddress = true,
                DateIn = DateTime.UtcNow,
                UserIn = dto.Username,
                IsActive = true
            };

            _context.TrHomeAddresses.Add(address);
        }

        await _context.SaveChangesAsync();

        var (token, expiresAt) =
            _jwtService.GenerateToken(user);

        return new AuthResponseDto
        {
            Token = token,
            ExpiresAt = expiresAt,
            IdUser = user.IdUser,
            Username = user.UserName,
            Email = user.Email,
            FullName =
                $"{user.FirstName} {user.LastName}".Trim()
        };
    }

    public async Task<AuthResponseDto> LoginAsync(
        LoginRequestDto dto)
    {
        var identifier = dto.Identifier.Trim();

        var user = await _context.MsUsers
            .FirstOrDefaultAsync(x =>
                x.IsActive &&
                (x.Email == identifier ||
                 x.PhoneNumber == identifier));

        if (user == null)
        {
            throw new KeyNotFoundException(
                "Email atau nomor HP tidak terdaftar.");
        }

        var password = await _context.MsUserPasswords
            .FirstOrDefaultAsync(x =>
                x.IdUser == user.IdUser &&
                x.IsActive);

        if (password == null)
        {
            throw new UnauthorizedAccessException(
                "Kata sandi salah.");
        }

        var result =
            _passwordHasher.VerifyHashedPassword(
                user,
                password.PasswordHash,
                dto.Password);

        if (result == PasswordVerificationResult.Failed)
        {
            throw new UnauthorizedAccessException(
                "Kata sandi salah.");
        }

        var (token, expiresAt) =
            _jwtService.GenerateToken(
                user,
                dto.RememberMe);

        return new AuthResponseDto
        {
            Token = token,
            ExpiresAt = expiresAt,
            IdUser = user.IdUser,
            Username = user.UserName,
            Email = user.Email,
            FullName =
                $"{user.FirstName} {user.LastName}".Trim()
        };
    }
}