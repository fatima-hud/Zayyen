using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Zayyen.Application.Abstacts;
using Zayyen.Application.Dto.Driver;
using Zayyen.Core.Entity.Identity;
using Zayyen.Core.Enums;
using Zayyen.Core.Results;

namespace Zayyen.Application.Services.Drivers
{
    public class DriverService : IDriverService
    {
        private readonly UserManager<User> _userManager;
        // ⚠️ كلاس المستخدم عندك
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IOrderRepository _orderRepository;

        public DriverService(
            UserManager<User> userManager,
            RoleManager<IdentityRole> roleManager,
            IOrderRepository orderRepository)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _orderRepository = orderRepository;
        }

        public async Task<Result<List<ResponseDriverDto>>> GetDriversAsync()
        {
            var users = await _userManager.GetUsersInRoleAsync("Driver");
            return Result<List<ResponseDriverDto>>.Success(users.Select(u => new ResponseDriverDto
            {
                Id = u.Id,
                FullName = $"{u.FirstName} {u.LastName}".Trim(),
                Email = u.Email,
                PhoneNumber = u.PhoneNumber
            }).ToList());
        }

        public async Task<Result<bool>> ConvertUserToDriverAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null) return Result<bool>.NotFound("المستخدم غير موجود");
            var roles = await _userManager.GetRolesAsync(user);
            if (roles.Contains("SuperAdmin")) return Result<bool>.BadRequest("لا يمكن تحويل حساب أدمن");
            if (roles.Contains("Driver")) return Result<bool>.BadRequest("المستخدم سائق مسبقاً");
            if (roles.Contains("Admin")) return Result<bool>.BadRequest("المستخدم صاحب متجر");
            var hasActive = await _orderRepository.HasActiveOrderAsync(user.Id);
            if (hasActive) return Result<bool>.BadRequest("المستخدم عنده طلبات شغّالة كزبون");
            if (!await _roleManager.RoleExistsAsync("Driver"))
                await _roleManager.CreateAsync(new IdentityRole("Driver"));
            var remove = await _userManager.RemoveFromRolesAsync(user, roles);
            if (!remove.Succeeded) return Result<bool>.BadRequest("فشل إزالة الأدوار الحالية");
            var add = await _userManager.AddToRoleAsync(user, "Driver");
            if (!add.Succeeded)
            {
                await _userManager.AddToRolesAsync(user, roles);
                // تراجع
                return Result<bool>.BadRequest("فشل إسناد دور السائق");
            }
            await _userManager.UpdateSecurityStampAsync(user);
            return Result<bool>.Success(true);
        }

        public async Task<Result<bool>> ConvertDriverToUserAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null) return Result<bool>.NotFound("المستخدم غير موجود");
            if (!await _userManager.IsInRoleAsync(user, "Driver"))
                return Result<bool>.BadRequest("المستخدم ليس سائقاً");
            var hasActive = await _orderRepository.HasActiveDeliveryOrderAsync(user.Id);
            if (hasActive) return Result<bool>.BadRequest("السائق عنده طلبات غير مكتملة");
            var remove = await _userManager.RemoveFromRoleAsync(user, "Driver");
            if (!remove.Succeeded) return Result<bool>.BadRequest("فشل إزالة دور السائق");
            var add = await _userManager.AddToRoleAsync(user, "User");
            // ⚠️ اسم دور الزبون عندك
            if (!add.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "Driver");
                // تراجع
                return Result<bool>.BadRequest("فشل إسناد دور المستخدم");
            }
            await _userManager.UpdateSecurityStampAsync(user);
            return Result<bool>.Success(true);
        }
    }
}