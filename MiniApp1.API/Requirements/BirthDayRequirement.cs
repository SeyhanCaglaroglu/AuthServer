using Microsoft.AspNetCore.Authorization;

namespace MiniApp1.API.Requirements
{
    public class BirthDayRequirement : IAuthorizationRequirement
    {
        public int Age { get; set; }

        public BirthDayRequirement(int age)
        {
            Age = age;
        }

        public class BirthDayRequirementHandler : AuthorizationHandler<BirthDayRequirement>
        {
            protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, BirthDayRequirement requirement)
            {
                //Dogum tarihini al
                var birthDate = context.User.FindFirst("birth-date");

                if (birthDate == null)
                {
                    context.Fail();
                    return Task.CompletedTask;
                }

                //Yasi bul
                var today = DateTime.Now;

                var age = today.Year - Convert.ToDateTime(birthDate.Value).Year;

                //Sarti saglarsa policy i gec
                if(age >= requirement.Age)
                {
                    context.Succeed(requirement);
                }
                else
                {
                    context.Fail();
                }
                return Task.CompletedTask;
            }
        }
    }
}
