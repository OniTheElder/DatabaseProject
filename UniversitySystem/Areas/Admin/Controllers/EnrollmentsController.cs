using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace UniversitySystem.Areas.Admin.Controllers;
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class EnrollmentsController:Controller  {
    
}