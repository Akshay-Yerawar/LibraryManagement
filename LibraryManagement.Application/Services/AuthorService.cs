using LibraryManagement.Application.DTOs;
using LibraryManagement.Application.Interfaces;
using LibraryManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Application.Services
{
    public class AuthorService : IAuthorService
    {
        private readonly IAuthorRepository _repository;

        public AuthorService(IAuthorRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<AuthorDto>> GetAllAsync()
        {
            var authors = await _repository.GetAllAsync();

            return authors.Select(a => new AuthorDto
            {
                Id = a.Id,
                Name = a.Name,
                Bio = a.Bio,
                DateOfBirth = a.DateOfBirth
            }).ToList();
        }

        public async Task<AuthorDto?> GetByIdAsync(int id)
        {
            var author = await _repository.GetByIdAsync(id);
            if (author == null) return null;

            return new AuthorDto
            {
                Id = author.Id,
                Name = author.Name,
                Bio = author.Bio,
                DateOfBirth = author.DateOfBirth
            };
        }

        public async Task<AuthorDto> CreateAsync(CreateAuthorDto dto)
        {
            var author = new Author
            {
                Name = dto.Name,
                Bio = dto.Bio,
                DateOfBirth = dto.DateOfBirth
            };

            await _repository.AddAsync(author);

            return new AuthorDto
            {
                Id = author.Id,
                Name = author.Name,
                Bio = author.Bio,
                DateOfBirth = author.DateOfBirth
            };
        }

        public async Task<bool> UpdateAsync(int id, UpdateAuthorDto dto)
        {
            var author = await _repository.GetByIdAsync(id);
            if (author == null) return false;

            author.Name = dto.Name;
            author.Bio = dto.Bio;
            author.DateOfBirth = dto.DateOfBirth;
            author.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(author);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var author = await _repository.GetByIdAsync(id);
            if (author == null) return false;

            author.IsDeleted = true;
            author.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(author);
            return true;
        }
    }
}
