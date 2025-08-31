using EntitiesApp.Application.Interfaces;
using EntitiesApp.Domain.Common;
using EntitiesApp.Domain.Entities;
using EntitiesApp.Infrastructure.Configurations;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using CSharpFunctionalExtensions;

namespace EntitiesApp.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly IMongoCollection<User> _users;

    public UserRepository(IMongoClient mongoClient, IOptions<MongoDbSettings> settings)
    {
        var database = mongoClient.GetDatabase(settings.Value.DatabaseName);
        _users = database.GetCollection<User>("users");
    }

    public async Task<Result<User, Error>> GetByIdAsync(Guid id)
    {
        if (id == Guid.Empty)
        {
            return Errors.General.ValueIsRequired("Id");
        }

        try
        {
            var user = await _users.Find(x => x.Id == id).FirstOrDefaultAsync();
            return user is null ? Errors.General.NotFound(id) : user;
        }
        catch (MongoConnectionException ex)
        {
            return Errors.Database.ConnectionProblem(ex.Message);
        }
        catch (Exception ex)
        {
            return Errors.Database.OperationFailed(ex.Message);
        }
    }

    public async Task<Result<User, Error>> GetByUsernameAsync(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            return Errors.General.ValueIsRequired("Username");
        }

        try
        {
            var user = await _users.Find(x => x.Username == username).FirstOrDefaultAsync();
            return user is null ? Errors.General.NotFound() : user;
        }
        catch (MongoConnectionException ex)
        {
            return Errors.Database.ConnectionProblem(ex.Message);
        }
        catch (Exception ex)
        {
            return Errors.Database.OperationFailed(ex.Message);
        }
    }

    public async Task<Result<User, Error>> GetByEmailAsync(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return Errors.General.ValueIsRequired("Email");
        }

        try
        {
            var user = await _users.Find(x => x.Email == email).FirstOrDefaultAsync();
            return user is null ? Errors.General.NotFound() : user;
        }
        catch (MongoConnectionException ex)
        {
            return Errors.Database.ConnectionProblem(ex.Message);
        }
        catch (Exception ex)
        {
            return Errors.Database.OperationFailed(ex.Message);
        }
    }

    public async Task<Result<User, Error>> CreateAsync(User user)
    {
        if (string.IsNullOrWhiteSpace(user.Username))
        {
            return Errors.General.ValueIsRequired("Username");
        }

        if (string.IsNullOrWhiteSpace(user.Email))
        {
            return Errors.General.ValueIsRequired("Email");
        }

        try
        {
            if (user.Id == Guid.Empty)
                user.Id = Guid.NewGuid();

            await _users.InsertOneAsync(user);
            return user;
        }
        catch (MongoWriteException ex) when (ex.WriteError?.Category == ServerErrorCategory.DuplicateKey)
        {
            return Errors.Authentication.UserAlreadyExists();
        }
        catch (MongoConnectionException ex)
        {
            return Errors.Database.ConnectionProblem(ex.Message);
        }
        catch (Exception ex)
        {
            return Errors.Database.OperationFailed(ex.Message);
        }
    }

    public async Task<Result<User, Error>> UpdateAsync(Guid id, User user)
    {
        if (id == Guid.Empty)
        {
            return Errors.General.ValueIsRequired("Id");
        }

        try
        {
            user.Id = id;
            var result = await _users.ReplaceOneAsync(x => x.Id == id, user);
            
            if (result.IsAcknowledged && result.ModifiedCount > 0)
            {
                return user;
            }

            return Errors.General.NotFound(id);
        }
        catch (MongoConnectionException ex)
        {
            return Errors.Database.ConnectionProblem(ex.Message);
        }
        catch (Exception ex)
        {
            return Errors.Database.OperationFailed(ex.Message);
        }
    }

    public async Task<Result<bool, Error>> DeleteAsync(Guid id)
    {
        if (id == Guid.Empty)
        {
            return Errors.General.ValueIsInvalid("Id");
        }

        try
        {
            var result = await _users.DeleteOneAsync(x => x.Id == id);
            
            if (result.IsAcknowledged && result.DeletedCount > 0)
            {
                return true;
            }

            return Errors.General.NotFound(id);
        }
        catch (MongoConnectionException ex)
        {
            return Errors.Database.ConnectionProblem(ex.Message);
        }
        catch (Exception ex)
        {
            return Errors.Database.OperationFailed(ex.Message);
        }
    }

    public async Task<Result<bool, Error>> ExistsAsync(string username, string email)
    {
        try
        {
            var count = await _users.CountDocumentsAsync(
                x => x.Username == username || x.Email == email);
            
            return count > 0;
        }
        catch (MongoConnectionException ex)
        {
            return Errors.Database.ConnectionProblem(ex.Message);
        }
        catch (Exception ex)
        {
            return Errors.Database.OperationFailed(ex.Message);
        }
    }
}