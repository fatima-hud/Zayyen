using Zayyen.Application.Services.AesEncryption;
using Zayyen.Core.Helping;
using Zayyen.Infrastructure.Abstracts;


namespace Zayyen.Application.SuperAdmins.Commands.AddRole
{
    public class AddRoleCommandHandler : IRequestHandler<AddRoleCommand, Result>
    {

        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
     

        public AddRoleCommandHandler(UserManager<User> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
           
        }

        public async Task<Result> Handle(AddRoleCommand dto, CancellationToken cancellationToken)
        {
            
          
            var user = await _userManager.FindByIdAsync(dto.UserId);
            if (user == null || user.IsDeleted || !await _roleManager.RoleExistsAsync(dto.Role))
            {
                return Result.NotFound("المستخدم او الدور غير موجود");
            }
            if (user.IsBanned)
            {
                return Result.BadRequest("مستخدم محظور");
            }
            if (!user.EmailConfirmed)
            {
                return Result.BadRequest("الايميل غير مؤكد");
            }
            if (dto.Role != "EmployeeOfPayment")
            {
                return Result.BadRequest("غير مسموح سوى اضافة دور موظف دفع");
            }
            if (await _userManager.IsInRoleAsync(user, dto.Role))
            {
                return Result.BadRequest("المستخدم لديه الدور مسبقا");
            }

            var roles = await _userManager.GetRolesAsync(user);
            if (roles.Contains("Admin"))
            {
                return Result.BadRequest("لا يمكن اسناد دور موظف الدفع لصاحب متجر");
            }
            if (roles.Contains("SuperAdmin"))
            {
                return Result.BadRequest("لا يمكن اسناد دور موظف الدفع لسوبر ادمن");
            }

            if (user.BirthDate < BirthDateSettings.minDate || user.BirthDate > BirthDateSettings.maxDate)
            {
                return Result.BadRequest("تاريخ الميلاد غير صحيح");
            }

            var age = DateTime.Today.Year - user.BirthDate.Year;
            if (user.BirthDate.Date > DateTime.Today.AddYears(-age)) age--;
            if (age < 18)
            {
                return Result.BadRequest("عمر المستخدم يجب ان يكون على الاقل 18 سنة");
            }

            var res = await _userManager.AddToRoleAsync(user, dto.Role);
            if (!res.Succeeded)
            {
                return Result.BadRequest("لم يتم اضافة الدور");
            }

            return Result.Success("تم اضافة الدور بنجاح");
        }

     
    }
}
