using AutoMapper;
using Books.Application.DTOs;
using Books.Domain.Entities;
using Books.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly LibraryDbContext _context;
    private readonly IMapper _mapper;

    public UsersController(LibraryDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpPost]
    public async Task<IActionResult> Create(UserCreateDto dto)
    {
        if (dto.Password != dto.PasswordRepeat)
            return BadRequest("Passwords do not match");

        var user = _mapper.Map<UserEntity>(dto);

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        var result = _mapper.Map<UserViewDto>(user);

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = await _context.Users.ToListAsync();

        var result = _mapper.Map<List<UserViewDto>>(users);

        return Ok(result);
    }
}