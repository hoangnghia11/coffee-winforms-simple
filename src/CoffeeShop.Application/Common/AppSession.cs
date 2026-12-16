using CoffeeShop.Application.DTOs;
using CoffeeShop.Domain.Enums;

namespace CoffeeShop.Application.Common;

public class AppSession
{
    private readonly Dictionary<int, UserDto> _users = new();

    public UserDto? CurrentUser { get; private set; }
    public WorkSessionDto? ActiveSession { get; private set; }
    public IReadOnlyCollection<UserDto> Users => _users.Values;
    public long ProfileVersion { get; private set; }

    public bool IsAuthenticated => CurrentUser is not null;
    public bool IsAdmin => CurrentUser?.Role == UserRole.Admin;
    public bool IsStaff => CurrentUser?.Role == UserRole.Staff;
    public bool IsWarehouseStaff => CurrentUser?.Role == UserRole.WarehouseStaff;

    public void SetUser(UserDto user)
    {
        Clear();
        _users.Add(user.Id, user);
        CurrentUser = user;
    }

    public bool TryAddUser(UserDto user) => user.IsActive &&
        CurrentUser?.Role == user.Role && user.Role is UserRole.Staff or UserRole.WarehouseStaff &&
        _users.TryAdd(user.Id, user);

    public bool SelectUser(int userId)
    {
        if (!_users.TryGetValue(userId, out var user) || user == CurrentUser)
            return false;

        CurrentUser = user;
        ProfileVersion++;
        return true;
    }

    public void RemoveCurrentUser()
    {
        if (CurrentUser is null) return;

        _users.Remove(CurrentUser.Id);
        CurrentUser = _users.Values.FirstOrDefault();
        ProfileVersion++;
        if (CurrentUser is null)
            ActiveSession = null;
    }

    public void SetActiveSession(WorkSessionDto? session)
    {
        ActiveSession = session;
    }

    public void Clear()
    {
        _users.Clear();
        CurrentUser = null;
        ActiveSession = null;
        ProfileVersion++;
    }
}
