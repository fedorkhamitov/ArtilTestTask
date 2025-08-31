using CSharpFunctionalExtensions;
using EntitiesApp.Domain.Common;
using EntitiesApp.Domain.Entities;

namespace EntitiesApp.Application.Interfaces;

public interface IUserRepository
{
    Task<Result<User, Error>> GetByIdAsync(Guid id);
    Task<Result<User, Error>> GetByUsernameAsync(string username);
    Task<Result<User, Error>> GetByEmailAsync(string email);
    Task<Result<User, Error>> CreateAsync(User user);
    Task<Result<User, Error>> UpdateAsync(Guid id, User user);
    Task<Result<bool, Error>> DeleteAsync(Guid id);
    Task<Result<bool, Error>> ExistsAsync(string username, string email);
}