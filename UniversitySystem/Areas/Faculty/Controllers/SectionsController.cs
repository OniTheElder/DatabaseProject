using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace UniversitySystem.Areas.Faculty.Controllers;



[Area("Faculty")]
[Authorize(Roles = "Faculty")]
public class SectionsController:Controller {
    
}