using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace UniversitySystem.Areas.Student.Controllers;


[Area("Student")]
[Authorize(Roles = "Student")]
public class EnrollmentsController:Controller {
    
}