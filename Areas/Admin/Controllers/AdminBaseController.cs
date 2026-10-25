using ChronoWatch.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace ChronoWatch.Areas.Admin.Controllers;

// Mọi controller trong khu Admin kế thừa lớp này -> tự động chỉ cho tài khoản có vai trò Admin vào.
// Thêm controller mới vào khu Admin chỉ cần ": AdminBaseController" là được bảo vệ, không thể quên.
[Authorize(Roles = AppRoles.Admin)]
public abstract class AdminBaseController : Controller { }
