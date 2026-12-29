using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WheelInspect.Application.Constants;
using WheelInspect.Application.DTOs.Staff;
using WheelInspect.Application.Exceptions;
using WheelInspect.Application.Interfaces;
using WheelInspect.Infrastructure.Persistence;

namespace WheelInspect.Infrastructure.Authentication;

public sealed class StaffManagementService(
    UserManager<ApplicationUser> userManager,
    WheelInspectDbContext context,
    ICurrentUser currentUser)
    : IStaffManagementService
{
    public async Task<StaffDto> CreateAsync(
        CreateStaffRequest request,
        CancellationToken cancellationToken)
    {
        if (request.Role is not (Roles.Manager or Roles.Technician))
        {
            throw new StaffValidationException(
                "Invalid staff role.");
        }


        if (string.IsNullOrWhiteSpace(request.FirstName) ||
            string.IsNullOrWhiteSpace(request.LastName))
        {
            throw new StaffValidationException(
                "First name and last name are required.");
        }


        var email = request.Email.Trim();

        await using var transaction =
            await context.Database.BeginTransactionAsync(
                cancellationToken);

        var existing = await userManager.FindByEmailAsync(email);

        if (existing is not null)
        {
            throw new StaffValidationException(
                "Email is already registered.");
        }

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            UserName = email,
            Email = email,
            IsActive = true,
            MustChangePassword = true,
            CreatedAt = DateTimeOffset.UtcNow
        };

        EnsureSuccess(
            await userManager.CreateAsync(user, request.Password));

        EnsureSuccess(
            await userManager.AddToRoleAsync(user, request.Role));

        var staff = await GetByIdAsync(
            user.Id, cancellationToken);
        await SaveStaffAuditAsync(
    user.Id, "Created", cancellationToken, $"Role: {request.Role}");

        await transaction.CommitAsync(cancellationToken);

        return staff;
    }


    public async Task<StaffDto> GetByIdAsync(
     Guid id,
     CancellationToken cancellationToken)
    {
        var users = await ReadStaffAsync(
            context.Users.Where(x => x.Id == id),
            cancellationToken);

        return users.SingleOrDefault()
            ?? throw new NotFoundException("Staff member not found.");
    }
    public async Task<StaffPageDto> GetAllAsync(
      int page,
      int pageSize,
      CancellationToken cancellationToken)
    {
        if (page < 1 || page > 100000 ||
            pageSize < 1 || pageSize > 100)
        {
            throw new StaffValidationException(
                "Invalid pagination parameters.");
        }

        var totalCount = await context.Users
            .CountAsync(cancellationToken);

        var query = context.Users
            .OrderBy(x => x.FirstName)
            .ThenBy(x => x.LastName)
            .ThenBy(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize);

        var items = await ReadStaffAsync(
            query, cancellationToken);

        return new StaffPageDto(
            items, page, pageSize, totalCount);
    }

    public async Task DeactivateAsync(
     Guid id,
     CancellationToken cancellationToken)
    {
        await using var transaction =
            await context.Database.BeginTransactionAsync(
                cancellationToken);

        var user = await GetManageableUserAsync(id);

        user.IsActive = false;

        EnsureSuccess(await userManager.UpdateAsync(user));

        await RevokeSessionsAsync(user, cancellationToken);
        await SaveStaffAuditAsync(user.Id, "Deactivated", cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    private async Task<List<StaffDto>> ReadStaffAsync(
    IQueryable<ApplicationUser> query,
    CancellationToken cancellationToken)
    {
        var users = await query
            .AsNoTracking()
            .Select(user => new
            {
                user.Id,
                user.FirstName,
                user.LastName,
                user.Email,
                user.IsActive,
                user.CreatedAt,
                user.MustChangePassword
            })
            .ToListAsync(cancellationToken);

        var userIds = users.Select(x => x.Id).ToList();

        var roles = await context.UserRoles
            .Where(x => userIds.Contains(x.UserId))
            .Join(
                context.Roles,
                userRole => userRole.RoleId,
                role => role.Id,
                (userRole, role) => new
                {
                    userRole.UserId,
                    RoleName = role.Name!
                })
            .ToListAsync(cancellationToken);

        var rolesByUser = roles.ToLookup(
            x => x.UserId,
            x => x.RoleName);

        return users.Select(user => new StaffDto(
            user.Id,
            user.FirstName,
            user.LastName,
            user.Email!,
            user.IsActive,
            user.CreatedAt,
            rolesByUser[user.Id].ToList(),
            user.MustChangePassword
        )).ToList();

    }

    private static void EnsureSuccess(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new StaffValidationException(
                string.Join(
                    " ",
                    result.Errors.Select(x => x.Description)));
        }
    }
    public async Task<StaffDto> UpdateAsync(
    Guid id,
    UpdateStaffRequest request,
    CancellationToken cancellationToken)
    {
        if (request.Role is not (Roles.Manager or Roles.Technician))
            throw new StaffValidationException("Invalid staff role.");

        if (string.IsNullOrWhiteSpace(request.FirstName) ||
            string.IsNullOrWhiteSpace(request.LastName))
        {
            throw new StaffValidationException(
                "First name and last name are required.");
        }

        await using var transaction =
            await context.Database.BeginTransactionAsync(
                cancellationToken);

        var user = await GetManageableUserAsync(id);

        var email = request.Email.Trim();

        var existing = await userManager.FindByEmailAsync(email);

        if (existing is not null && existing.Id != id)
            throw new StaffValidationException("Email is already registered.");

        if (!string.Equals(
                user.Email, email, StringComparison.OrdinalIgnoreCase))
        {
            user.EmailConfirmed = false;
        }

        user.FirstName = request.FirstName.Trim();
        user.LastName = request.LastName.Trim();
        user.Email = email;
        user.UserName = email;

        EnsureSuccess(await userManager.UpdateAsync(user));

        var currentRoles = await userManager.GetRolesAsync(user);

        var rolesToRemove = currentRoles
            .Where(role => role != request.Role)
            .ToList();

        if (rolesToRemove.Count > 0)
        {
            EnsureSuccess(
                await userManager.RemoveFromRolesAsync(user, rolesToRemove));
        }

        if (!currentRoles.Contains(request.Role))
        {
            EnsureSuccess(
                await userManager.AddToRoleAsync(user, request.Role));
        }

        await RevokeSessionsAsync(user, cancellationToken);

        var roleChanged = currentRoles.Count != 1 ||
            !currentRoles.Contains(request.Role);

        var details = roleChanged
            ? $"Previous roles: {string.Join(", ", currentRoles)}. New role: {request.Role}."
            : null;

        await SaveStaffAuditAsync(user.Id, "Updated", cancellationToken, details);

        var staff = await GetByIdAsync(id, cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return staff;
    }
    public async Task ActivateAsync(
    Guid id,
    CancellationToken cancellationToken)
    {
        await using var transaction =
            await context.Database.BeginTransactionAsync(
                cancellationToken);

        var user = await GetManageableUserAsync(id);

        if (!user.IsActive)
        {
            user.IsActive = true;

            EnsureSuccess(await userManager.UpdateAsync(user));

            await RevokeSessionsAsync(user, cancellationToken);
            await SaveStaffAuditAsync(user.Id, "Activated", cancellationToken);

        }

        await transaction.CommitAsync(cancellationToken);
    }
    public async Task ResetPasswordAsync(
    Guid id,
    ResetStaffPasswordRequest request,
    CancellationToken cancellationToken)
    {
        await using var transaction =
            await context.Database.BeginTransactionAsync(
                cancellationToken);

        var user = await GetManageableUserAsync(id);

        var resetToken =
            await userManager.GeneratePasswordResetTokenAsync(user);

        user.MustChangePassword = true;
        user.AccessFailedCount = 0;
        user.LockoutEnd = null;

        EnsureSuccess(
            await userManager.ResetPasswordAsync(
                user,
                resetToken,
                request.TemporaryPassword));

        await RevokeSessionsAsync(user, cancellationToken);
        await SaveStaffAuditAsync(user.Id, "Password Reset", cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    private async Task<ApplicationUser> GetManageableUserAsync(Guid id)
    {
        var user = await userManager.FindByIdAsync(id.ToString())
            ?? throw new NotFoundException("Staff member not found.");

        if (await userManager.IsInRoleAsync(user, Roles.Admin))
        {
            throw new StaffValidationException(
                "Administrator accounts cannot be managed here.");
        }

        return user;
    }
    private async Task RevokeSessionsAsync(
    ApplicationUser user,
    CancellationToken cancellationToken)
    {
        EnsureSuccess(
            await userManager.UpdateSecurityStampAsync(user));

        var now = DateTimeOffset.UtcNow;

        await context.RefreshTokens
            .Where(x => x.UserId == user.Id && x.RevokedAt == null)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    x => x.RevokedAt,
                    (DateTimeOffset?)now),
                cancellationToken);

    }
    private async Task SaveStaffAuditAsync(
    Guid staffId,
    string action,
    CancellationToken cancellationToken,
    string? details = null)
    {
        context.AuditLogs.Add(
            new AuditLog(currentUser.UserId, "Staff", staffId, action, details));

        await context.SaveChangesAsync(cancellationToken);
    }
}